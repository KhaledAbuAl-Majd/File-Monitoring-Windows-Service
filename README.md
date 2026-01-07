# 📄 File Monitoring Windows Service

A robust **C# Windows Service** designed to monitor a specific source directory for new files and directories using `FileSystemWatcher`. Once a change is detected, the service automatically moves the item to a destination folder and renames it with a **GUID** to prevent naming conflicts.

## 🚀 Key Features
* **Real-time Monitoring**: Uses `FileSystemWatcher` to track file and directory creations.
* **Asynchronous Processing**: Runs the monitoring logic in a dedicated **Background Thread** to ensure the service starts instantly without timeouts.
* **Smart Conflict Resolution**: Renames moved files using `Guid.NewGuid()` while preserving the original file extension.
* **System Integration**:
    * Configured with **Service Dependencies** (`RPCSS`, `LanmanWorkstation`, `EventLog`) for maximum stability.
    * Automated **Failure Recovery** settings via `sc failure` command.
* **Detailed Logging**: Maintains a local log file with timestamps and supports **Console Mode** for easy debugging.

## 🛠️ Built With
* **.NET Framework / C#**
* **System.ServiceProcess**: For Windows Service implementation.
* **System.IO**: For advanced file and directory manipulation.
* **System.Configuration**: For dynamic path management via `App.config`.

## ⚙️ Configuration
Before installing, update the `App.config` file with your desired paths:
```xml
<appSettings>
  <add key="SourceFolder" value="C:\Monitoring\Source" />
  <add key="DestinationFolder" value="C:\Monitoring\Destination" />
  <add key="LogFolder" value="C:\Monitoring\Logs" />
</appSettings>Visual representation of the tree in the console.
```
> **Note**: This project is configured to run in **Console Mode** by default to allow immediate testing and debugging. To deploy as a formal service, use the provided Setup Project.
