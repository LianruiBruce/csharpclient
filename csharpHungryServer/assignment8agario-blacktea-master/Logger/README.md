# Logger Project
```
Author: Xinyang Wang
Partner: Lianrui Geng
Date: April 13, 2023
Course: CS 3500, University of Utah, School of Computing
GitHub ID: XinyangSally && LianruiBruce
Repo: https://github.com/uofu-cs3500-spring23/assignment8agario-blacktea.git
Project: Logger
Copyright: CS 3500 and Xinyang Wang && Lianrui Geng - This work may not be copied for use in Academic Coursework.
```

# Comments to Evaluators
	 The Logger project create the CustomFileLogger object and the CustomFileLogProvider object to create a way to create log to
	 determine the error or exception while running the program, and delete the file which created by the logger. The CustomFileLogger
	 object implement the ILogger, but does not implement the BeginScope and IsEnabled yet, but only implement the Log method which can
	 write the error or exception into the file which CustomFileLogger object auto-created. The CustomfileLogProvider implement the 
	 ILoggerProvider and complete all the method in the interface, which can create the logger and dispose the file which logger created.

# Assignment Specific Topics
	 The project used an internal dispose method in the CustomFileLogger, to delete the file which the logger created, and used in the
	 public CustomFileLogProvider's Dispose method.
	 1. internal void Dispose() --in CustomFileLogger
		used File.Delete to delete the file created by the certain logger

# Consulted Peers
	Xinyang Wang & Lianrui Geng & Zhuofei Lyu

# References
	1. Lab 10 - Dependency Injection and Logging
	2. File.Delete(String) Method
		https://learn.microsoft.com/en-us/dotnet/api/system.io.file.delete?view=net-7.0#system-io-file-delete(system-string)
	3. AppendAllText(String, String)
		https://learn.microsoft.com/en-us/dotnet/api/system.io.file.appendalltext?view=net-7.0#system-io-file-appendalltext(system-string-system-string)
	4. ILogger.BeginScope<TState>(TState)
		https://learn.microsoft.com/zh-cn/dotnet/api/microsoft.extensions.logging.ilogger.beginscope?view=dotnet-plat-ext-7.0
