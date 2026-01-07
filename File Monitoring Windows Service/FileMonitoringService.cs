using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace File_Monitoring_Windows_Service
{
    public partial class FileMonitoringService : ServiceBase
    {
        FileSystemWatcher fileWatcher;
        string sourceFolder;
        string destinationFolder;
        string logFilePath;
        public FileMonitoringService()
        {
            InitializeComponent();

            CanPauseAndContinue = true;
            CanShutdown = true;//raise event when system shutdow
            

            sourceFolder = ConfigurationManager.AppSettings["SourceFolder"];
            destinationFolder = ConfigurationManager.AppSettings["DestinationFolder"];
            string logFolder = ConfigurationManager.AppSettings["LogFolder"];

            try
            {
                if (string.IsNullOrWhiteSpace(sourceFolder))
                {
                    throw new ArgumentException("source folder is empty");
                }

                if (string.IsNullOrWhiteSpace(destinationFolder))
                {
                    throw new ArgumentException("destination folder is empty");
                }

                if (string.IsNullOrWhiteSpace(logFolder))
                {
                    throw new ArgumentException("log folder is empty");
                }

                if (!Directory.Exists(sourceFolder))
                {
                    Directory.CreateDirectory(sourceFolder);
                }

                if (!Directory.Exists(destinationFolder))
                {
                    Directory.CreateDirectory(destinationFolder);
                }

                if (!Directory.Exists(logFolder))
                {
                    Directory.CreateDirectory(logFolder);
                }
            }
            catch (Exception ex)
            {
                LogEvent(ex.Message);
                Environment.Exit(1);
            }

            logFilePath = Path.Combine(logFolder, "ServiceLog.txt");
        }

        private void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            try
            {
                LogEvent($"File detected: {e.FullPath}");
                var newPath = Path.Combine(destinationFolder, $"{Guid.NewGuid()}{Path.GetExtension(e.Name)}");

                Thread.Sleep(5000);

                if (File.GetAttributes(e.FullPath).HasFlag(FileAttributes.Directory))//it's directory
                {
                    Directory.Move(e.FullPath, newPath);
                }
                else//it's file
                {
                    File.Move(e.FullPath, newPath);
                }

                LogEvent($"File moved:{e.FullPath} -> {newPath}");
            }
            catch (Exception ex)
            {
                LogEvent($"Error processing file: {e.FullPath}. Exception: {ex.Message}");
            }
        }

        void LogEvent(string message)
        {
            string logMessage = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] {message}\n";

            try
            {
                File.AppendAllText(logFilePath, logMessage);
            }
            catch
            {

            }

            if (Environment.UserInteractive)
            {
                Console.WriteLine(logMessage);
            }
        }

        protected override void OnStart(string[] args)
        {
            LogEvent("Service Started.");
            var current = Process.GetCurrentProcess();
            current.PriorityClass = ProcessPriorityClass.BelowNormal;//below normal process

            Thread watherThread = new Thread(FileWatcher);
            watherThread.Start();
        }

        private void FileWatcher()
        {
            fileWatcher = new FileSystemWatcher();
            fileWatcher.Path = sourceFolder;
            //fileWatcher.Filter = "*.*";//all (default)

            fileWatcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName;

            fileWatcher.Created += OnFileCreated;
            //fileWatcher.IncludeSubdirectories = true;//to monitor also sub directories
            fileWatcher.IncludeSubdirectories = false;
            fileWatcher.EnableRaisingEvents = true;

            LogEvent("File monitoring started on folder: " + sourceFolder);
        }

        protected override void OnStop()
        {
            if (fileWatcher != null)
            {
                fileWatcher.EnableRaisingEvents = false;
                fileWatcher.Dispose();
            }
            LogEvent("Service Stopped.");
        }

        protected override void OnPause()
        {
            fileWatcher.EnableRaisingEvents = false;
            LogEvent("Service is Paused");
        }

        protected override void OnContinue()
        {
            fileWatcher.EnableRaisingEvents = true;
            LogEvent("Service is resumed");
        }

        protected override void OnShutdown()
        {
            if (fileWatcher != null)
            {
                fileWatcher.EnableRaisingEvents = false;
                fileWatcher.Dispose();
            }
            LogEvent("Serivce is shutdown due to system shutdown");
        }

        public void ShowInConsole()
        {
            OnStart(null);
            Console.WriteLine("press any key to stop..");
            Console.ReadLine();
            OnStop();
        }
    }
}
