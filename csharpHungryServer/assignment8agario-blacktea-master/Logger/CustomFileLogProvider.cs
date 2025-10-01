using Microsoft.Extensions.Logging;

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
    /// Custom File Logger Provider implement the ILoggerProvider interface and represents a type used to perform logging. The 
    /// methods in the interface all implemented. The CreateLogger method create a way to create a certain CustomFileLogger, and
    /// the Dispose method create a way to delete the File which the CustomFileLogger created yet.
    /// 
    /// </summary>
    public class CustomFileLogProvider : ILoggerProvider
    {
        /// <summary>
        /// <varaible name = "logger"/> the CustomFileLogger which the provider create
        /// </summary>
        private CustomFileLogger logger;

        /// <summary>
        /// create the logger
        /// </summary>
        /// <param name="categoryName"></param> the logger's category name
        /// <returns></returns> the ILogger which method created
        public ILogger CreateLogger(string categoryName)
        {
            logger = new CustomFileLogger(categoryName);
            return logger;
        }

        /// <summary>
        /// delete the file which the CustomFileLogger created
        /// </summary>
        public void Dispose()
        {
            logger.Dispose();
        }
    }
}