using Communications;
using WebServerProgram;

/// <summary>
/// Author: Xinyang Wang
/// Date: 04/26/2023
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
/// The Program class is represents to start the web server. There are only one
/// main method in to running the program until close the command window or stop running
/// 
/// </summary>
internal class Program
{
    /// <summary>
    /// main method to start the web server until stop running or close the command window
    /// </summary>
    /// <param name="args"></param>
    private static void Main(string[] args)
    {
        WebServer server = new WebServer();
        //in order to keep running
        Console.Read();
    }
}