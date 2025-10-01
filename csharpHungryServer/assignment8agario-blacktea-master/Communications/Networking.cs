/// <summary>
/// Author: Lianrui geng
/// Date: 04/01/2023
/// Partner: Xinyang Wang
/// Course: CS3500, University of Utah, School of Computing
///  Copyright: CS 3500 and Xinyang Wang & Lianrui Geng - This work may not 
///            be copied for use in Academic Coursework.
///
/// I, Lianrui Geng & Xinyang Wang, certify that I wrote this code from scratch and
/// did not copy it in part or whole from another source.  All 
/// references used in the completion of the assignments are cited 
/// in my README file.
/// 
/// File Contents:
/// The class handles connection, disconnection, message sending and receiving, and waiting 
/// for clients using TCP sockets. It also contains events for reporting connection established,
/// message arrival, and disconnection. The code is well-documented and includes error handling and logging.
/// 
/// </summary>
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;


namespace Communications
{
    /// <summary>
    /// networking class, which contains branch of methods
    /// </summary>
    public class Networking
    {
        public delegate void ReportMessageArrived(Networking channel, string message);
        private event ReportMessageArrived reportMessageArrive;

        public delegate void ReportDisconnect(Networking channel);
        private event ReportDisconnect reportDisconnect;

        public delegate void ReportConnectionEstablished(Networking channel);
        private event ReportConnectionEstablished reportConnectionEstablished;

        private CancellationTokenSource cancellationTokenSource;
        // create a new object for the lock purpose
        private readonly object eventLock = new object();
        // check if the server call the stop action
        public bool IsServer { get; set; }
        // create a new logger to track the error and record in the logger file
        private ILogger Logger;
        // this is the terminal symbol in the passing message
        private char Termination;
        TcpClient tcpClient;

        public string ID { get; set; }
        private List<Networking> server = new List<Networking>();
        private TcpListener listener;

        /// <summary>
        /// This is the networking constructor, which pass these parameters in the networking object
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="onConnect"></param>
        /// <param name="onDisconnect"></param>
        /// <param name="onMessage"></param>
        /// <param name="terminationCharacter"></param>
        public Networking(ILogger logger,
            ReportConnectionEstablished onConnect,
            ReportDisconnect onDisconnect,
            ReportMessageArrived onMessage,
            char terminationCharacter)
        {
            Logger = logger;
            Termination = terminationCharacter;
            reportConnectionEstablished = onConnect;
            reportDisconnect = onDisconnect;
            reportMessageArrive = onMessage;
            // initialize the ID by using RemoteEndPoint
            ID = tcpClient?.Client?.RemoteEndPoint?.ToString() ?? "";
        }

        /// <summary>
        /// Connects to the specified host and port using a TcpClient. If successful, it invokes the 
        /// reportConnectionEstablished event.
        /// </summary>
        /// <param name="host"></param>
        /// <param name="port"></param>
        public void Connect(string host, int port)
        {
            try
            {
                tcpClient = new TcpClient(host, port);
                // check the client is connect or not, put a lock here to avoid race condition.
                if (tcpClient.Connected)
                {
                    lock (eventLock)
                    {
                        reportConnectionEstablished.Invoke(this);
                    }                  
                }
            }
            // if get the error, put the exception and the reason in the logger file.
            catch (SocketException ex)
            {
                Logger.LogError(ex, "Error connecting to host: No connection could be made because the target machine actively refused it.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error connecting to host.");
                throw;
            }
        }

        /// <summary>
        /// Asynchronously awaits incoming messages and processes them. If a termination character is found,
        /// it invokes the reportMessageArrive event.
        /// </summary>
        /// <param name="infinite"></param>
        public async void AwaitMessagesAsync(bool infinite = true)
        {
            try
            {
                // create stringbuilder and buffer to store and deal with the data.
                StringBuilder sb = new StringBuilder();
                byte[] buffer = new byte[1024];
                // get the message stream from the client
                NetworkStream stream = tcpClient.GetStream();

                do
                {
                    // read the stream
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    // check if empty, and lock the event to avoid race condition
                    if (bytesRead == 0)
                    {
                        lock (eventLock)
                        {
                            reportDisconnect.Invoke(this);
                        }
                        break;
                    }
                    // by using Encoding to append the message in stringBuilder
                    sb.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));
                    string data = sb.ToString();
                    // check if the data has \n, if not ,wait for it
                    if (data.Contains(Termination))
                    {
                        // split the message by checking the terminal 
                        string[] messages = data.Split(Termination);
                        for (int i = 0; i < messages.Length - 1; i++)
                        {
                            lock (eventLock)
                            {
                                reportMessageArrive.Invoke(this, messages[i]);
                            }
                        }
                        sb = new StringBuilder();
                        // append the message
                        sb.Append(messages[messages.Length - 1]);
                    }

                } while (infinite);
            }
            catch (Exception)
            {
                lock (eventLock)
                {
                    reportDisconnect.Invoke(this);
                }
            }
        }

        /// <summary>
        /// Asynchronously waits for clients to connect to the specified port, and manages their connections.
        /// </summary>
        /// <param name="port"></param>
        /// <param name="infinite"></param>
        public async void WaitForClients(int port, bool infinite)
        {
            cancellationTokenSource = new CancellationTokenSource();
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            IsServer = true;
            try
            {
                while (!cancellationTokenSource.Token.IsCancellationRequested)
                {
                    if (!infinite)
                    {
                        break;
                    }
                    // wait for client to connect
                    TcpClient client = await listener.AcceptTcpClientAsync();
                    // create a new networking object for the new client
                    Networking networking = new Networking(Logger, reportConnectionEstablished, reportDisconnect, reportMessageArrive, Termination);
                    // pass the parameter to this class
                    networking.tcpClient = client;
                    // send the event
                    reportConnectionEstablished.Invoke(networking);
                    // lock the server to avoid race condition
                    lock (server)
                    {
                        server.Add(networking);
                    }
                    // wait for the message
                    await Task.Run(() => networking.AwaitMessagesAsync(), cancellationTokenSource.Token);
                }
            }
            catch (Exception)
            {
                return;
            }
        }


        /// <summary>
        /// call the cancellationTokenSource object and set to cancel
        /// </summary>
        public void StopWaitingForClients()
        {
            cancellationTokenSource?.Cancel();
        }

        /// <summary>
        ///  Disconnects the current client or server, and invokes the reportDisconnect event.
        /// </summary>
        public void Disconnect()
        {
            if (tcpClient != null && tcpClient.Connected)
            {
                // shut down the tcpCLient
                tcpClient.GetStream().Close();
                tcpClient.Close();
                lock (eventLock)
                {
                    // report and pass the event
                    reportDisconnect.Invoke(this);
                }
            }
            else
            {
                if (IsServer)
                {
                    lock (server)
                    {
                        foreach (Networking client in server)
                        {
                            client.Disconnect();
                        }
                    }
                    listener.Stop();
                }
            }
        }

        /// <summary>
        /// Asynchronously sends a message to the connected client or server, appending the termination character.
        /// </summary>
        /// <param name="text"></param>
        public async void Send(string text)
        {
            if (text.Contains(Termination))
            {
                Logger.LogError($"Text contains termination character: {Termination}");
                return;
            }

            byte[] bytes = Encoding.UTF8.GetBytes(text + Termination);
            try
            {
                // write the message
                await tcpClient.GetStream().WriteAsync(bytes, 0, bytes.Length);
            }
            catch (Exception)
            {
                lock (eventLock)
                {
                    reportDisconnect.Invoke(this);
                }
            }
        }
    }
}