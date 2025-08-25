using LSY.Utilities;
using NModbus.BasicServer;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Xml.Schema;

namespace ModbusServer_Simulator
{
    public partial class Form1 : Form
    {
        private DataServer _my_data_server = new DataServer();
        private ModbusServer? _mb_server;
        private SparsePointStorage<UInt16> _mb_data_regs = new SparsePointStorage<UInt16>();

        public Form1()
        {
            // Note: This is automatically generated
            InitializeComponent();


            InitDataInComponets();

            // Subscribe to server events before starting data server
            //_my_data_server.DataHasChangedEvent += _my_data_server_DataHasChangedEvent;

            // Start the data server
            //_my_data_server.StartServer();

        }

        private void _my_data_server_DataHasChangedEvent(object? sender, bool e)
        {
            // Note: We have to assume this event could be called for a threads that is 
            // not the UI thread.

            string msg = $"The server has detected a change in data {e}";

            // This line below crashes as its called from a thread outside of the GUI thread
            //listBox1.Items.Add(msg);

            if (listBox1.InvokeRequired)
            {
                // The code that called this event is running in a non GUI thread.
                // We must tell the GUI to update the list box but this lambda will be called in the UI thread later on.
                listBox1.Invoke(() => listBox1.Items.Add(msg));
            }
            else
            {
                // The code that called this event is running in the GUI thread.
                // We can update the list box now (no need to invoke).
                listBox1.Items.Add(msg);
            }
        }

        private void InitDataInComponets()
        {

            // "Modbus Settings"
            textBoxTcpPort.Text = $"{502}";
            textBoxDeviceID.Text = $"{1}";
            comboBoxProto.SelectedIndex = 0;    // TCP
            //comboBoxProto.DropDownStyle = ComboBoxStyle.DropDownList;   // Stops user entering text

            // "TLS Settings"
            // Temp disable until I implement client cert checking
            buttonSelectFile2.Enabled = false;
            textBoxClientCertPath.Enabled = false;
            // Disable these settings until proto "TLS" is selected.
            groupBoxTLS.Enabled = false;


            // "Data Settings"
            textBoxStartReg.Text = $"{0}";
            textBoxLastReg.Text = $"{100}";


            // "Data Grid View"
            //groupBoxData.Enabled = false; // Disable the grid
            dataGridView1.RowHeadersVisible = true;
            dataGridView1.ColumnHeadersVisible = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridView1.RowHeadersWidth = 120; // Set the width of the intersection hearer (0,0)
            SetupDataGrid(0, 100);


            // "List Box"
            listBox1.Items.Add("Information List:");

        }

        private void SetupDataGrid(uint startReg, uint lastReg)
        {

            int num_data_cols = 10;
            dataGridView1.ColumnCount = num_data_cols;

            // Calculate number of rows needed
            // Note: There is no range checking or valid checking here
            Decimal num_data_rows = (((Decimal)lastReg - (Decimal)startReg) / (Decimal)num_data_cols);
            dataGridView1.RowCount = (int)num_data_rows + 1; // +1 for column label row

            // Set the data in all the cells
            ushort current_reg_num = (ushort)startReg;
            for (int r = 0; r < dataGridView1.RowCount; r++)
            {
                int row_text = (r * dataGridView1.ColumnCount) + (int)startReg;
                dataGridView1.Rows[r].HeaderCell.Value = $"{row_text}";

                for (int c = 0; c < dataGridView1.ColumnCount; c++)
                {
                    // Update headers (I know this is called alot)
                    dataGridView1.Columns[c].SortMode = DataGridViewColumnSortMode.NotSortable;
                    dataGridView1.Columns[c].Resizable = DataGridViewTriState.False;
                    dataGridView1.Columns[c].HeaderText = $"+{c}";

                    dataGridView1[c, r].Value = _mb_data_regs[current_reg_num];

                    current_reg_num++;
                }
            }

        }


        /// <summary>
        /// This event is called when a new valid number has been added to the data grid.
        /// The new data is then added to a shared object so that the modbus server can serve the new data to its clients.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DataGridView1_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            UpdateSharedData();
        }

        private void UpdateSharedData()
        {
            // Create a list of all cell values
            // the list will be created by reading the cells left to right then top to bottom
            List<UInt16> regs = new List<UInt16>();
            for (int r = 0; r < dataGridView1.RowCount; r++)
            {
                for (int c = 0; c < dataGridView1.ColumnCount; c++)
                {
                    string value_str = dataGridView1[c, r].Value.ToString() ?? "0";
                    UInt16 value = UInt16.Parse(value_str);

                    // Update the modbus server data
                    // Using regs as a counter here

                    ushort reg_num = (ushort)(regs.Count + int.Parse(textBoxStartReg.Text));
                    _mb_data_regs[reg_num] = value;

                    // Add to list
                    regs.Add(value);

                }
            }

            // Get shared object singleton
            //SharedDataSingleton<ImmutableList<UInt16>> shared_data = SharedDataSingleton<ImmutableList<UInt16>>.Instance;

            // Push the new data to a shared object
            //shared_data.Set(ImmutableList.CreateRange(regs));




        }

        /// <summary>
        ///  This event is called in-between the user entering a cell value and value being committed to
        ///  the cell. The logic makes sure that the value is a valid UInt16.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DataGridView1_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            int val;
            if (!int.TryParse(e.FormattedValue.ToString(), out val))
            {
                // Not an integer
                MessageBox.Show("Please enter a valid integer.");
                e.Cancel = true; // Prevent leaving the cell
            }
            else if (val < UInt16.MinValue || val > UInt16.MaxValue) // Your valid range
            {
                MessageBox.Show($"Value must be between [{UInt16.MinValue}] and [{UInt16.MaxValue}].");
                e.Cancel = true;
            }

        }


        private async void buttonStartServer_Click(object sender, EventArgs e)
        {
            // This is where the modbus start/stop server logic runs.
            // Note: I'm not too happy about running the "async void" return.
            // This event returns void so we need to catch all exceptions.

            try
            {
                if (buttonStartServer.Text == "Start Server")
                {
                    // Start the server
                    listBox1.Items.Add("Starting Modbus Server");
                    _mb_server = new ModbusServer();
                    _mb_server.HoldingRegs = _mb_data_regs;

                    // Create Modbus Server Config
                    ModbusServerConfig mb_config = new ModbusServerConfig()
                    {
                        DeviceID = byte.Parse(textBoxDeviceID.Text),
                        TcpPort = int.Parse(textBoxTcpPort.Text),
                        Proto = comboBoxProto.Text,
                        CertServerPath = textBoxServerCertPath.Text,
                        CertServerPassword = textBoxCertServerPassword.Text,
                        CertClientPath = textBoxClientCertPath.Text

                    };
                    _mb_server.Config = mb_config;

                    await _mb_server.StartServer();
                    buttonStartServer.Text = "Stop Server";
                    listBox1.Items.Add("Started Modbus Server");
                }
                else
                {
                    // Add stop logic
                    listBox1.Items.Add("Stopping Modbus Server");
                    await _mb_server?.StopServer();
                    _mb_server = null;
                    buttonStartServer.Text = "Start Server";
                    listBox1.Items.Add("Stopped Modbus Server");

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Modbus Server Crashed");
            }

        }

        // Server cert button clicked
        private void buttonSelectFile_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Must select a .pfx certificate and enter a cert password below before starting the server.");

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    listBox1.Items.Add($"Selected file path:\n{filePath}");

                    // Maybe do some validation logic here?
                    textBoxServerCertPath.Text = filePath;
                }
            }
        }

        // Client cert button clicked
        private void buttonSelectFile_Click_2(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    listBox1.Items.Add($"Selected file path:\n{filePath}");

                    // Maybe do some validation logic here?
                    textBoxClientCertPath.Text = filePath;
                }
            }
        }




        private void comboBoxProto_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (comboBoxProto.Text == "TLS")
            {
                groupBoxTLS.Enabled = true;
            }
            else
            {
                groupBoxTLS.Enabled = false;
            }

        }




        private void textBoxStartReg_Validating(object sender, CancelEventArgs e)
        {
            bool is_valid_start_num = uint.TryParse(textBoxStartReg.Text, out uint start_reg);
            bool is_valid_last_num = uint.TryParse(textBoxLastReg.Text, out uint last_reg);

            if (!is_valid_start_num || !is_valid_last_num)
            {
                MessageBox.Show("Register Must Be A Number");
                e.Cancel = true; // Prevent leaving the cell
            }
            else if (start_reg >= last_reg)
            {
                MessageBox.Show("Start Register Must Be Less Than End Register");
                e.Cancel = true; // Prevent leaving the cell
            }
            else if ((last_reg - start_reg) > 1000)
            {
                MessageBox.Show("Number Of Registers Must Be Less Than 1000");
                e.Cancel = true; // Prevent leaving the cell
            }
        }

        private void textBoxStartReg_Validated(object sender, EventArgs e)
        {
            // Update The Grid View
            SetupDataGrid(uint.Parse(textBoxStartReg.Text), uint.Parse(textBoxLastReg.Text));
        }


    }
}
