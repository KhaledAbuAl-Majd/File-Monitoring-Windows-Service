using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;

namespace File_Monitoring_Windows_Service
{
    [RunInstaller(true)]
    public partial class ProjectInstaller : Installer
    {
        ServiceProcessInstaller processInstaller;
        ServiceInstaller serviceInstaller;
        public ProjectInstaller()
        {
            InitializeComponent();

            processInstaller = new ServiceProcessInstaller()
            {
                Account = ServiceAccount.LocalService
            };

            serviceInstaller = new ServiceInstaller()
            {
                ServiceName = "FileMonitoringService",
                DisplayName = "File Monitoring Service",
                StartType = ServiceStartMode.Automatic,
                Description = "File Monitoring Service (new files)",
                ServicesDependedOn = new string[] { "RPCSS", "EventLog", "LanmanWorkstation" }//depended on (important)
            };

            Installers.Add(processInstaller);
            Installers.Add(serviceInstaller);
        }

        protected override void OnAfterInstall(IDictionary savedState)
        {
            base.OnAfterInstall(savedState);

            string command = $"failure \"{serviceInstaller.ServiceName}\" reset= 86400 actions= restart/6000/restart/10000/\"\"/0";

            //execute without try..catch (it's mandotry to executes successfully)
            using (var process = new System.Diagnostics.Process())
            {
                process.StartInfo.FileName = "sc";
                process.StartInfo.Arguments = command;
                process.StartInfo.Verb = "runas";
                process.Start();
                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    throw new Exception("Configuration failed with Exit Code: " + process.ExitCode);
                }
            }
        }
    }
}
