using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NModbus;
using NModbus.BasicServer;
using NModbus.BasicServer.Interfaces;
using NModbus.Interfaces;
using NModbus.Transport.IP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LSY.Utilities
{

    public class ModbusServerConfig
    {
        public byte DeviceID = 1;
        public int TcpPort = 502;
        public string Proto = "TCP"; // TCP (502) or TLS (802)
        public string CertServerPath = "";
        public string CertServerPassword = "";
        public string CertClientPath = "";

        //public uint HoldingRegAddressStart = 0;
        //public uint HoldingRegAddressEnd = 20;

        // Add IP hosts (NIC based, All, Local host, ect)

    }



    public class ModbusServer
    {

        public ModbusServer()
        {
            Config = new ModbusServerConfig();
        }

        public ModbusServerConfig Config { get; set; }

        public SparsePointStorage<UInt16>? HoldingRegs { get; set; }

        public bool IsServerStarted = false;


        public ModbusTcpServerNetworkTransport? transport { get; private set; }
        public ModbusServerNetwork serverNetwork { get; private set; }

        

        public async Task StartServer()
        {

            if (IsServerStarted)
            {
                // Print log that server is running
                return;
            }
                


            var loggerFactory = NullLoggerFactory.Instance;
            serverNetwork = new ModbusServerNetwork(loggerFactory);

            var tcpListener = new TcpListener(IPAddress.Any, Config.TcpPort);

            if (Config.Proto == "TLS")
            {
                string cert_file_path = Path.GetFullPath(Config.CertServerPath);

                // With Secure (TLS)
                var options = new SslServerAuthenticationOptions()
                {
                    ServerCertificate = new X509Certificate2(cert_file_path, Config.CertServerPassword),
                    EnabledSslProtocols = System.Security.Authentication.SslProtocols.Tls13 | System.Security.Authentication.SslProtocols.Tls12
                    //ClientCertificateRequired = false,
                    //CertificateRevocationCheckMode = X509RevocationMode.NoCheck
                };

                // This delegate is called once the client cert has been sent back to the server. (I think)
                //options.RemoteCertificateValidationCallback = (sender, clientCert, chain, sslPolicyErrors) =>
                //{
                //    // Write client cert validation logic in here
                //    return true;
                //};

                transport = new ModbusTcpServerNetworkTransport(tcpListener, serverNetwork, loggerFactory, options);
            }
            else
            {
                //Without Security (TCP)
                transport = new ModbusTcpServerNetworkTransport(tcpListener, serverNetwork, loggerFactory);
            }





            // Create storage object
            if (HoldingRegs == null)
                HoldingRegs = new SparsePointStorage<ushort>();
            var storage = new Storage(HoldingRegs, null, null, null);

            // Subscribe to events when a modbus client device polls the data.
            // This event will do the required range checking and throw a modbus exception if data is out of range.
            HoldingRegs.BeforeDeviceRead += HoldingRegs_BeforeDeviceRead_EventCallback;

            // This basic object configures all functions modbus codes to work.
            // Note: I need to write my own response here to disable certain functions codes from working.
            var serverFunctions = ServerFunctionFactory.CreateBasicServerFunctions(storage, loggerFactory);

            // Create the application data part of the modbus server (for slave id 1)
            byte slave_id = Config.DeviceID;
            var server = new NModbus.ModbusServer(slave_id, serverFunctions, loggerFactory);
            
            // Bind the application data part to the network part
            serverNetwork.TryAddServer(server);

            IsServerStarted = true;

        }

        public async Task StopServer()
        {

            if(serverNetwork != null)
            {
                serverNetwork.TryRemoveServer(Config.DeviceID);
                serverNetwork = null;
            }

            if (transport != null)
            {
                await transport.DisposeAsync();
                transport = null;
            }



            HoldingRegs = null;

            IsServerStarted = false;
        }

        void HoldingRegs_BeforeDeviceRead_EventCallback(object? sender, DeviceReadArgs args)
        {

            // This doesn't do anything now

            /*
            // To Do: Make the range dynamic

            // Check if start register address is in range
            if (args.StartingAddress < Config.HoldingRegAddressStart || args.StartingAddress > Config.HoldingRegAddressEnd)
            {
                // The NModbus lib doesn't currently implement illegal address modbus return messages.
                // Throwing an exception here is kind of useless.
                //throw new ModbusServerException(ModbusExceptionCode.IllegalDataAddress);

                // To Do: Print a log
            }

            // Check if last register address is in range
            ushort end_address = (ushort)(args.StartingAddress + args.NumberOfPoints);
            if(end_address  < Config.HoldingRegAddressStart || end_address > Config.HoldingRegAddressEnd)
            {
                // The NModbus lib doesn't currently implement illegal address modbus return messages.
                // Throwing an exception here is kind of useless.
                //throw new ModbusServerException(ModbusExceptionCode.IllegalDataAddress);

                // To Do: Print a log
            }

            */

        }



    }
}
