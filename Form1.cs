using FtdiDriver.AppServices.Communication;
using FtdiDriver.Core.Communication;
using FtdiDriver.Infrastructure.Communication.Ftdi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FtdiDriverDevelopment
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
             var mgr = new CommunicationManager();

            // Example: FTDI
            var ftdiCfg = new FtdiConfig
            {
                BaudRate = 115200,
                TimeoutMs = 1000,
                // SerialNumber = "FT123456" // optional selector
            };

            mgr.InitializeCommunication(CommInterface.FTDI, ftdiCfg);
            var req = Encoding.ASCII.GetBytes("*IDN?");
            var rsp = mgr.RequestResponse(req, responseMaxLen: 1024, timeoutMs: 500, terminator: new byte[] { (byte)' ' }, idleGapMs: 50);
            Console.WriteLine(rsp != null ? Encoding.ASCII.GetString(rsp) : "No response");

            mgr.Close();
        }
    }
}
