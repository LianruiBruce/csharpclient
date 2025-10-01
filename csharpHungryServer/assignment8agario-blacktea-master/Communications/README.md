# Communications Project
```
Author: Lianrui Geng
Partner: Xinyang Wang
Date: 04/13/2022
Course: CS 3500, University of Utah, School of Computing
GitHub ID:LianruiBruce && XinyangSally 
Repo: https://github.com/uofu-cs3500-spring23/assignment8agario-blacktea.git
Project: Communications
Copyright: CS 3500 and Lianrui Geng && Xinyang Wang - This work may not be copied for use in Academic Coursework.
```

# Comments to Evaluators
	This project focuses on creating a networking class that handles connection, disconnection, message sending
	and receiving, and waiting for clients using TCP sockets. It also contains events for reporting connection 
	established, message arrival, and disconnection.
	 
# Assignment Specific Topics
	TCP sockets
	Asynchronous programming
	Event-driven programming
	Error handling and logging
# Key Methods

## Connect
	Establishes a connection to a specified host and port using a TcpClient. If successful, it invokes the reportConnectionEstablished event.

## AwaitMessagesAsync
	Asynchronously awaits incoming messages and processes them. If a termination character is found, it invokes the reportMessageArrive event.

## WaitForClients
	Asynchronously waits for clients to connect to the specified port and manages their connections.

## StopWaitingForClients
	Calls the cancellationTokenSource object and sets it to cancel, stopping the server from waiting for new clients.

## Disconnect
	Disconnects the current client or server and invokes the reportDisconnect event.

## Send
	Asynchronously sends a message to the connected client or server, appending the termination character.

# Consulted Peers
	Lianrui Geng
	Xinyang Wang
	Zhuofei Lyu

# References
	CancellationTokenSource Class
		https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtokensource?f1url=%3FappId%3DDev16IDEF1%26l%3DEN-US%26k%3Dk(System.Threading.CancellationTokenSource)%3Bk(DevLang-csharp)%26rd%3Dtrue&view=net-7.0
	ILogger<TCategoryName> Interface
		https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.logging.ilogger-1?f1url=%3FappId%3DDev16IDEF1%26l%3DEN-US%26k%3Dk(Microsoft.Extensions.Logging.ILogger)%3Bk(DevLang-csharp)%26rd%3Dtrue&view=dotnet-plat-ext-7.0
	LoggerExtensions.LogError Method
		https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.logging.loggerextensions.logerror?f1url=%3FappId%3DDev16IDEF1%26l%3DEN-US%26k%3Dk(Microsoft.Extensions.Logging.LoggerExtensions.LogError)%3Bk(DevLang-csharp)%26rd%3Dtrue&view=dotnet-plat-ext-7.0
	NetworkStream Class
		https://learn.microsoft.com/en-us/dotnet/api/system.net.sockets.networkstream?f1url=%3FappId%3DDev16IDEF1%26l%3DEN-US%26k%3Dk(System.Net.Sockets.NetworkStream)%3Bk(DevLang-csharp)%26rd%3Dtrue&view=net-7.0
	CancellationTokenSource Constructors	
		https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtokensource.-ctor?f1url=%3FappId%3DDev16IDEF1%26l%3DEN-US%26k%3Dk(System.Threading.CancellationTokenSource.%2523ctor)%3Bk(DevLang-csharp)%26rd%3Dtrue&view=net-7.0