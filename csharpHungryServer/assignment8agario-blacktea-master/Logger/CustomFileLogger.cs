using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace FileLogger
{
    /// <summary>
    /// Author: Xinyang Wang
    /// Date: January 23, 2023
    /// Partner: Lianrui Geng
    /// Course: CS3500, University of Utah, School of Computing
    ///  Copyright: CS 3500 and Xinyang Wang & Lianrui Geng - This work may not 
    ///            be copied for use in Academic Coursework.
    ///
    /// I, Xinyang Wang & Lianrui Geng, certify that I wrote this code from scratch and
    /// did not copy it in part or whole from another source.  All 
    /// references used in the completion of the assignments are cited 
    /// in my README file.
    /// 
    /// File Contents:
    /// Custom File Logger implement the ILogger interface and represents a type used to perform logging. The 
    /// methods BeginScope and IsEnabled does not implement yet, and the Log method create a way to write the
    /// log level exception or warning in the certain file. In the class, it also has a internal method dispose 
    /// to delete the file which created while the file need to delete.
    /// 
    /// </summary>
    public class CustomFileLogger : ILogger
    {
        /// <summary>
        /// <variable name = "filename"> the specific file that write in
        /// <variable name = "name"> the category name
        /// </summary>
        private readonly string filename;
        private readonly string name;

        /// <summary>
        /// create a constructor to create a new custom file logger object
        /// and define the read only fields
        /// </summary>
        /// <param name="categoryName"></param>
        public CustomFileLogger(string categoryName)
        {
            name = categoryName;
            filename = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
               + Path.DirectorySeparatorChar
               + $"CS3500-{categoryName}.log";
        }

        /// <summary>
        /// Begins a logical operation scope.
        /// </summary>
        /// <typeparam name="TState"></typeparam> The type of the state to begin scope for.
        /// <param name="state"></param> The identifier for the scope.
        /// <returns></returns> A disposable object that ends the logical operation scope on dispose.
        /// <exception cref="NotImplementedException"></exception>
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull
        {
            throw new NotImplementedException();
        }

        //no need and no comment
        public bool IsEnabled(LogLevel logLevel)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The method create a way to write the log message into the certain file, the message form are like this:
        /// time + thread name + log level + : + message itself
        /// e.g. 
        ///     2020-03-20 1:38:35 PM (1) - Infor - This message was produced by a LogTrace call
        ///     2020-03-20 1:38:35 PM(1) - Debug - This message was produced by a LogDebug call
        ///     2020-03-20 1:38:35 PM(1) - Error - This message was produced by a LogError call
        /// </summary>
        /// <typeparam name="TState"></typeparam> The type of the object to be written.
        /// <param name="logLevel"></param> Entry will be written on this level.
        /// <param name="eventId"></param> Id of the event
        /// <param name="state"></param> The entry to be written. Can also be an object
        /// <param name="exception"></param> The exception related to this entry
        /// <param name="formatter"></param> Function to create a String message of the state and exception
        /// <exception cref="NotImplementedException"></exception>
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            string logMessage = $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss.fff} {name} [{logLevel}] : {formatter(state, exception)}{Environment.NewLine}";
            File.AppendAllText(filename, logMessage);
        }

        /// <summary>
        /// The method used to delete the file which created by the class
        /// </summary>
        internal void Dispose()
        {
            File.Delete(filename);
        }
    }
}