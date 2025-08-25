namespace ModbusServer_Simulator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            groupBoxData = new GroupBox();
            listBox1 = new ListBox();
            buttonStartServer = new Button();
            buttonSelectFile = new Button();
            textBoxDeviceID = new TextBox();
            labelDeviceID = new Label();
            labelTcpPort = new Label();
            textBoxTcpPort = new TextBox();
            labelProto = new Label();
            comboBoxProto = new ComboBox();
            groupBoxModbusSettings = new GroupBox();
            groupBoxTLS = new GroupBox();
            labelCertServerPassword = new Label();
            textBoxCertServerPassword = new TextBox();
            textBoxClientCertPath = new TextBox();
            textBoxServerCertPath = new TextBox();
            buttonSelectFile2 = new Button();
            groupBoxDataSettings = new GroupBox();
            textBoxLastReg = new TextBox();
            labelLastReg = new Label();
            textBoxStartReg = new TextBox();
            labelStartReg = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBoxData.SuspendLayout();
            groupBoxModbusSettings.SuspendLayout();
            groupBoxTLS.SuspendLayout();
            groupBoxDataSettings.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 19);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(752, 528);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellEndEdit += DataGridView1_CellEndEdit;
            dataGridView1.CellValidating += DataGridView1_CellValidating;
            // 
            // groupBoxData
            // 
            groupBoxData.Controls.Add(dataGridView1);
            groupBoxData.Location = new Point(12, 12);
            groupBoxData.Name = "groupBoxData";
            groupBoxData.Size = new Size(758, 550);
            groupBoxData.TabIndex = 1;
            groupBoxData.TabStop = false;
            groupBoxData.Text = "Modbus Data";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(15, 568);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(1036, 124);
            listBox1.TabIndex = 3;
            // 
            // buttonStartServer
            // 
            buttonStartServer.Location = new Point(53, 155);
            buttonStartServer.Name = "buttonStartServer";
            buttonStartServer.Size = new Size(148, 23);
            buttonStartServer.TabIndex = 4;
            buttonStartServer.Text = "Start Server";
            buttonStartServer.UseVisualStyleBackColor = true;
            buttonStartServer.Click += buttonStartServer_Click;
            // 
            // buttonSelectFile
            // 
            buttonSelectFile.Location = new Point(50, 22);
            buttonSelectFile.Name = "buttonSelectFile";
            buttonSelectFile.Size = new Size(148, 23);
            buttonSelectFile.TabIndex = 5;
            buttonSelectFile.Text = "Select Server Cert File";
            buttonSelectFile.UseVisualStyleBackColor = true;
            buttonSelectFile.Click += buttonSelectFile_Click_1;
            // 
            // textBoxDeviceID
            // 
            textBoxDeviceID.Location = new Point(126, 84);
            textBoxDeviceID.Name = "textBoxDeviceID";
            textBoxDeviceID.Size = new Size(100, 23);
            textBoxDeviceID.TabIndex = 6;
            // 
            // labelDeviceID
            // 
            labelDeviceID.AutoSize = true;
            labelDeviceID.Location = new Point(33, 92);
            labelDeviceID.Name = "labelDeviceID";
            labelDeviceID.Size = new Size(59, 15);
            labelDeviceID.TabIndex = 7;
            labelDeviceID.Text = "Device ID:";
            // 
            // labelTcpPort
            // 
            labelTcpPort.AutoSize = true;
            labelTcpPort.Location = new Point(37, 63);
            labelTcpPort.Name = "labelTcpPort";
            labelTcpPort.Size = new Size(55, 15);
            labelTcpPort.TabIndex = 9;
            labelTcpPort.Text = "TCP Port:";
            // 
            // textBoxTcpPort
            // 
            textBoxTcpPort.Location = new Point(126, 55);
            textBoxTcpPort.Name = "textBoxTcpPort";
            textBoxTcpPort.Size = new Size(100, 23);
            textBoxTcpPort.TabIndex = 8;
            // 
            // labelProto
            // 
            labelProto.AutoSize = true;
            labelProto.Location = new Point(53, 121);
            labelProto.Name = "labelProto";
            labelProto.Size = new Size(39, 15);
            labelProto.TabIndex = 11;
            labelProto.Text = "Proto:";
            // 
            // comboBoxProto
            // 
            comboBoxProto.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxProto.FormattingEnabled = true;
            comboBoxProto.Items.AddRange(new object[] { "TCP", "TLS" });
            comboBoxProto.Location = new Point(126, 113);
            comboBoxProto.Name = "comboBoxProto";
            comboBoxProto.Size = new Size(100, 23);
            comboBoxProto.TabIndex = 12;
            comboBoxProto.SelectedIndexChanged += comboBoxProto_SelectedIndexChanged;
            // 
            // groupBoxModbusSettings
            // 
            groupBoxModbusSettings.Controls.Add(comboBoxProto);
            groupBoxModbusSettings.Controls.Add(buttonStartServer);
            groupBoxModbusSettings.Controls.Add(labelProto);
            groupBoxModbusSettings.Controls.Add(labelTcpPort);
            groupBoxModbusSettings.Controls.Add(textBoxDeviceID);
            groupBoxModbusSettings.Controls.Add(textBoxTcpPort);
            groupBoxModbusSettings.Controls.Add(labelDeviceID);
            groupBoxModbusSettings.Location = new Point(776, 12);
            groupBoxModbusSettings.Name = "groupBoxModbusSettings";
            groupBoxModbusSettings.Size = new Size(260, 209);
            groupBoxModbusSettings.TabIndex = 2;
            groupBoxModbusSettings.TabStop = false;
            groupBoxModbusSettings.Text = "Modbus Settings";
            // 
            // groupBoxTLS
            // 
            groupBoxTLS.Controls.Add(labelCertServerPassword);
            groupBoxTLS.Controls.Add(textBoxCertServerPassword);
            groupBoxTLS.Controls.Add(textBoxClientCertPath);
            groupBoxTLS.Controls.Add(textBoxServerCertPath);
            groupBoxTLS.Controls.Add(buttonSelectFile2);
            groupBoxTLS.Controls.Add(buttonSelectFile);
            groupBoxTLS.Location = new Point(779, 227);
            groupBoxTLS.Name = "groupBoxTLS";
            groupBoxTLS.Size = new Size(272, 229);
            groupBoxTLS.TabIndex = 6;
            groupBoxTLS.TabStop = false;
            groupBoxTLS.Text = "TLS Settings";
            // 
            // labelCertServerPassword
            // 
            labelCertServerPassword.AutoSize = true;
            labelCertServerPassword.Location = new Point(50, 86);
            labelCertServerPassword.Name = "labelCertServerPassword";
            labelCertServerPassword.Size = new Size(147, 15);
            labelCertServerPassword.TabIndex = 10;
            labelCertServerPassword.Text = "Enter Server Cert Password";
            // 
            // textBoxCertServerPassword
            // 
            textBoxCertServerPassword.Location = new Point(6, 104);
            textBoxCertServerPassword.Name = "textBoxCertServerPassword";
            textBoxCertServerPassword.PasswordChar = '*';
            textBoxCertServerPassword.Size = new Size(260, 23);
            textBoxCertServerPassword.TabIndex = 9;
            // 
            // textBoxClientCertPath
            // 
            textBoxClientCertPath.Location = new Point(6, 196);
            textBoxClientCertPath.Name = "textBoxClientCertPath";
            textBoxClientCertPath.ReadOnly = true;
            textBoxClientCertPath.Size = new Size(260, 23);
            textBoxClientCertPath.TabIndex = 8;
            // 
            // textBoxServerCertPath
            // 
            textBoxServerCertPath.Location = new Point(6, 50);
            textBoxServerCertPath.Name = "textBoxServerCertPath";
            textBoxServerCertPath.ReadOnly = true;
            textBoxServerCertPath.Size = new Size(260, 23);
            textBoxServerCertPath.TabIndex = 7;
            // 
            // buttonSelectFile2
            // 
            buttonSelectFile2.Location = new Point(50, 167);
            buttonSelectFile2.Name = "buttonSelectFile2";
            buttonSelectFile2.Size = new Size(148, 23);
            buttonSelectFile2.TabIndex = 6;
            buttonSelectFile2.Text = "Select Client Cert File";
            buttonSelectFile2.UseVisualStyleBackColor = true;
            buttonSelectFile2.Click += buttonSelectFile_Click_2;
            // 
            // groupBoxDataSettings
            // 
            groupBoxDataSettings.Controls.Add(textBoxLastReg);
            groupBoxDataSettings.Controls.Add(labelLastReg);
            groupBoxDataSettings.Controls.Add(textBoxStartReg);
            groupBoxDataSettings.Controls.Add(labelStartReg);
            groupBoxDataSettings.Location = new Point(779, 462);
            groupBoxDataSettings.Name = "groupBoxDataSettings";
            groupBoxDataSettings.Size = new Size(272, 100);
            groupBoxDataSettings.TabIndex = 7;
            groupBoxDataSettings.TabStop = false;
            groupBoxDataSettings.Text = "Data Settings";
            // 
            // textBoxLastReg
            // 
            textBoxLastReg.Location = new Point(98, 57);
            textBoxLastReg.Name = "textBoxLastReg";
            textBoxLastReg.Size = new Size(100, 23);
            textBoxLastReg.TabIndex = 3;
            textBoxLastReg.Validating += textBoxStartReg_Validating;
            textBoxLastReg.Validated += textBoxStartReg_Validated;
            // 
            // labelLastReg
            // 
            labelLastReg.AutoSize = true;
            labelLastReg.Location = new Point(33, 65);
            labelLastReg.Name = "labelLastReg";
            labelLastReg.Size = new Size(54, 15);
            labelLastReg.TabIndex = 2;
            labelLastReg.Text = "Last Reg:";
            // 
            // textBoxStartReg
            // 
            textBoxStartReg.Location = new Point(98, 24);
            textBoxStartReg.Name = "textBoxStartReg";
            textBoxStartReg.Size = new Size(100, 23);
            textBoxStartReg.TabIndex = 1;
            textBoxStartReg.Validating += textBoxStartReg_Validating;
            textBoxStartReg.Validated += textBoxStartReg_Validated;
            // 
            // labelStartReg
            // 
            labelStartReg.AutoSize = true;
            labelStartReg.Location = new Point(30, 32);
            labelStartReg.Name = "labelStartReg";
            labelStartReg.Size = new Size(57, 15);
            labelStartReg.TabIndex = 0;
            labelStartReg.Text = "Start Reg:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1083, 704);
            Controls.Add(groupBoxDataSettings);
            Controls.Add(groupBoxTLS);
            Controls.Add(listBox1);
            Controls.Add(groupBoxData);
            Controls.Add(groupBoxModbusSettings);
            Name = "Form1";
            Text = "Secure Modbus Server Simulator";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBoxData.ResumeLayout(false);
            groupBoxModbusSettings.ResumeLayout(false);
            groupBoxModbusSettings.PerformLayout();
            groupBoxTLS.ResumeLayout(false);
            groupBoxTLS.PerformLayout();
            groupBoxDataSettings.ResumeLayout(false);
            groupBoxDataSettings.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private GroupBox groupBoxData;
        private ListBox listBox1;
        private Button buttonStartServer;
        private Button buttonSelectFile;
        private TextBox textBoxDeviceID;
        private Label labelDeviceID;
        private Label labelTcpPort;
        private TextBox textBoxTcpPort;
        private Label labelProto;
        private ComboBox comboBoxProto;
        private GroupBox groupBoxModbusSettings;
        private GroupBox groupBoxTLS;
        private TextBox textBoxServerCertPath;
        private Button buttonSelectFile2;
        private TextBox textBoxClientCertPath;
        private GroupBox groupBoxDataSettings;
        private TextBox textBoxStartReg;
        private Label labelStartReg;
        private Label labelLastReg;
        private TextBox textBoxLastReg;
        private Label labelCertServerPassword;
        private TextBox textBoxCertServerPassword;
    }
}
