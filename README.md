# TempCleaner

A lightweight Windows desktop application built with C# and WinForms that helps users free up disk space by removing temporary files, system caches, and diagnostic files safely and efficiently.

## Features

* Clean Windows temporary files (`C:\Windows\Temp`)
* Clean user temporary files (`%TEMP%`)
* Clean Windows Prefetch files
* Clean Windows Update download cache
* Clean DirectX Shader Cache
* Clean Windows Minidump files
* Real-time cleaning progress indicator
* Display the currently processed path during cleanup
* Simple and user-friendly interface
* Fast asynchronous cleaning operations

## Technologies Used

* C#
* .NET Framework / WinForms
* Async/Await Programming
* File System Operations

## Cleaned Locations

| Category             | Path                                       |
| -------------------- | ------------------------------------------ |
| Windows Temp         | `C:\Windows\Temp`                          |
| User Temp            | `%TEMP%`                                   |
| Prefetch             | `C:\Windows\Prefetch`                      |
| Windows Update Cache | `C:\Windows\SoftwareDistribution\Download` |
| DirectX Shader Cache | `%LOCALAPPDATA%\D3DSCache`                 |
| Minidump Files       | `C:\Windows\Minidump`                      |

## How It Works

The application performs the cleanup process asynchronously to keep the UI responsive.

During execution it:

1. Cleans temporary system files.
2. Updates the progress bar.
3. Displays the current path being processed.
4. Continues through all configured cleanup locations.
5. Shows a success message when completed.

## Screenshots

Add screenshots here after uploading them to the repository.

### Main Window

![Main Window](images/main-window.png)

## Getting Started

### Prerequisites

* Windows 10 / Windows 11
* .NET Runtime (if required)

### Run the Application

1. Clone the repository

```bash
git clone https://github.com/AhmedSaid56/TempCleaner.git
```

2. Open the solution in Visual Studio.

3. Build and run the project.

## Future Improvements

* Recycle Bin cleanup
* Browser cache cleanup
* Space recovery statistics
* Selective cleanup options
* Cleanup reports and logs

## Author

Ahmed Said

GitHub:
https://github.com/AhmedSaid56

## License

This project is available for educational and personal use.
