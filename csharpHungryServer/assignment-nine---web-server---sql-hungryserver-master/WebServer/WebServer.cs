using Communications;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text;
using System.Numerics;
using static System.Formats.Asn1.AsnWriter;

namespace WebServerProgram
{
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
    /// The Web Server class in WebServerProgram namespace represents the simple web server which 
    /// could figure out the Agario Game's data for each players in the clients which connect and
    /// send data to database. The server receive the request from the web and then send the request
    /// to database to get the special data in order to send the data back to web. The main functionality
    /// of the Web Server project is get the data from the database and create a html file to show out
    /// the data which can send back and show on the website. There are 8 different page which Web Server
    /// can hold within the page not find page, which have functionality of creating tables, showing
    /// the high score of the certain game/player, showing the score for certain player, inserting the
    /// extra data for certain player, backing the main page, getting the css file, showing the fancy table
    /// and the page not find if the web want to get to other page which not showing above.
    /// 
    /// </summary>
    class WebServer
    {
        /// <summary>
        /// <variable name="connectionString"/> the connection string which used to connect to certain database
        /// <variable name="networking"/> the server networking which wait for web client to connect
        /// </summary>
        static private readonly string connectionString = "";
        static private readonly Networking networking;

        /// <summary>
        /// The Construction of Web Server object is to connect with the database and wait
        /// for web client to connect with the server
        /// </summary>
        static WebServer()
        {
            try
            {
                //create a configuration builder to get the secrete data in the secrete file
                var builder = new ConfigurationBuilder();
                
                builder.AddUserSecrets<WebServer>();
                IConfigurationRoot Configuration = builder.Build();

                //create a connection to sql database with the server, database name, user, password from the secrete file
                connectionString = new SqlConnectionStringBuilder()
                {
                    DataSource = Configuration["ServerURL"],
                    InitialCatalog = Configuration["DBName"],
                    UserID = Configuration["UserName"],
                    Password = Configuration["DBPassword"],
                    Encrypt = false
                }.ConnectionString;

                //if connect the database successfully, then show in the command window for reminder
                Console.WriteLine("connect success");
            }
            catch (Exception)
            {
                //if connect the data base unsuccessfully, also show in the command window for reminder
                Console.WriteLine("Fail to connect to database");
            }

            //initialize the networking for the web server and start wait for clients to connect
            var nulllogger = new NullLogger<object>();
            networking = new Networking(nulllogger, OnClientConnect, OnDisconnect, onMessage, '\n');
            networking.WaitForClients(11001, true);
        }

        /// <summary>
        /// Basic connect handler - i.e., a browser has connected!
        /// Print an information message
        /// </summary>
        /// <param name="channel"> the Networking connection</param>
        internal static void OnClientConnect(Networking channel)
        {
            //if connect to client successfully, print the message for reminder
            Console.WriteLine("A browser has connected!");
        }

        /// <summary>
        /// Create the HTTP response header, containing items such as
        /// the "HTTP/1.1 200 OK" line.
        /// 
        /// See: https://www.tutorialspoint.com/http/http_responses.htm
        /// 
        /// Warning, don't forget that there have to be new lines at the
        /// end of this message!
        /// </summary>
        /// <param name="length"> how big a message are we sending</param>
        /// <param name="type"> usually html, but could be css</param>
        /// <returns>returns a string with the response header</returns>
        private static string BuildHTTPResponseHeader(int length, string type = "text/html")
        {
            //create the http response header with the information in parameter
            return $"HTTP/1.1 200 OK\r\nContent-Type: {type}\r\nContent-Length: {length}\r\n\r\n";
        }

        /// <summary>
        /// The method create the web page body for the main page of the website
        /// </summary>
        /// <returns> A string the represents a main web page.</returns>
        private static string BuildHTTPBody()
        {
            //create a default http body with the welcome header and the certain links--high score page, certain player's score page
            //create table page, and fancy page--which help user to get to page quicker. It does not contain every pages which can
            //get into, but the pages which may click/get frequently.
            return @"
    <!DOCTYPE html>
    <html>
    <head>
        <title>Welcome</title>
        <link rel='stylesheet' type='text/css' href='/css/styles.css'>
    </head>
    <body>
        <h1>Agario Game</h1>
        <p>Summary of supported requests:</p>
        <ul>
            <li><a href='/highscores'>High Scores</a></li>
            <li><a href='/scores/[name]'>Scores for a particular player</a></li>
            <li><a href='/create'>Create and seed database</a></li>
            <li><a href='/fancy'>Fancy data visualization</a></li>
        </ul>
    </body>
    </html>";
        }


        /// <summary>
        /// Create a response message string to send back to the connecting
        /// program (i.e., the web browser).  The string is of the form:
        /// 
        ///   HTTP Header
        ///   [new line]
        ///   HTTP Body
        ///  
        ///  The Header must follow the header protocol.
        ///  The body should follow the HTML doc protocol.
        /// </summary>
        /// <returns> the complete main page HTTP response</returns>
        private static string BuildMainPage()
        {
            string message = BuildHTTPBody();
            string header = BuildHTTPResponseHeader(message.Length);

            return header + message;
        }



        /// <summary>
        ///   <para>
        ///     When a request comes in (from a browser) this method will
        ///     be called by the Networking code.  Each line of the HTTP request
        ///     will come as a separate message.  The "line" we are interested in
        ///     is a PUT or GET request.  
        ///   </para>
        ///   <para>
        ///     The following messages are actionable:
        ///   </para>
        ///   <para>
        ///      get highscore - respond with a highscore page
        ///   </para>
        ///   <para>
        ///      get favicon - don't do anything (we don't support this)
        ///   </para>
        ///   <para>
        ///      get scores/name - along with a name, respond with a list of scores for the particular user
        ///   <para>
        ///      get scores/name/highmass/highrank/startime/endtime - insert the appropriate data
        ///      into the database.
        ///   </para>
        ///   </para>
        ///   <para>
        ///     create - contact the DB and create the required tables and seed them with some dummy data
        ///   </para>
        ///   <para>
        ///     get index (or "", or "/") - send a happy home page back
        ///   </para>
        ///   <para>
        ///     get css/styles.css?v=1.0  - send your sites css file data back
        ///   </para>
        ///   <para>
        ///     otherwise send a page not found error
        ///   </para>
        ///   <para>
        ///     Warning: when you send a response, the web browser is going to expect the message to
        ///     be line by line (new line separated) but we use new line as a special character in our
        ///     networking object.  Thus, you have to send _every line of your response_ as a new Send message.
        ///   </para>
        /// </summary>
        /// <param name="network_message_state"> provided by the Networking code, contains socket and message</param>
        internal static void onMessage(Networking channel, string message)
        {
            // Parse the incoming HTTP request line.
            string[] parts = message.Split(' ');
            //check if the requirement is a complete request
            if (parts.Length < 2)
            {
                return;
            }
            //Upper the request and lower the request message for easier checking
            string method = parts[0].ToUpper();
            string path = parts[1].ToLower();

            //if the request are not GET or PUT, then does not need to deal with the message
            if (method != "GET" && method != "PUT")
            {
                return;
            }

            // the variable store the complete response to the web page
            string response;

            //if the path is /highscore, then store the high score page complete response
            if (path == "/highscores")
            {
                response = GetHighScoresPage();
            }
            //else if the path is /scores/, then check if the link is certain player's score or the insert page
            else if (path.StartsWith("/scores/"))
            {
                //get the rest of the path
                string name = path.Substring("/scores/".Length);
                //if the rest of the path also contain the '/', check if it's an "Insert into Database" request
                if (name.Contains('/'))
                {
                    //split the rest of the value
                    string[] values = name.Split('/');
                    //if the number of rest of value is equals to 5, then it can be the insert,
                    //then store the insert data page complete response
                    if (values.Length == 5)
                    {
                        response = InsertScore(values);
                    }
                    //if not, store the page not found page complete response
                    else
                    {
                        response = PageNotFound();
                    }
                }
                //if not contain any more '/', then it should be the certain player's score page, store the entire page response
                else
                {
                    response = GetPlayerScoresPage(name);
                }
            }
            //else if the path is /create, then store the create table page complete response
            else if (path == "/create")
            {
                response = CreateDBTablesPage();
            }
            //else if the path is /fancy, then store the fancy table page complete response
            else if (path == "/fancy")
            {
                response = GetFancyDataPage();
            }
            //else if the path is /index, /, or empty string, then store the main page complete response
            else if (path == "/index" || path == "" || path == "/")
            {
                response = BuildMainPage();
            }
            //else if the path is /css/styles.css?v=1.0, then store the css file page complete response
            else if (path == "/css/styles.css?v=1.0")
            {
                response = SendCSSResponse();
            }
            //else if the path is /favicon, then do nothing
            else if (path == "/favicon")
            {
                channel.Disconnect();
                return;
            }
            //if none of the above receive, then store the page not found complete response
            else
            {
                response = PageNotFound();
            }

            // split the response with '\n', and send each of the response back
            string[] responseLines = response.Split('\n');
            foreach (string line in responseLines)
            {
                channel.Send(line);
            }

            // Close the connection after responding to the request.
            channel.Disconnect();
        }

        /// <summary>
        /// Handle some CSS to make our pages beautiful
        /// </summary>
        /// <returns>HTTP Response Header with CSS file contents added</returns>
        private static string SendCSSResponse()
        {
            //create the css string file
            string cssContent = @"
    * {
        box-sizing: border-box;
        margin: 0;
        padding: 0;
    }

    body {
        font-family: Arial, sans-serif;
        line-height: 1.6;
        background-color: #f4f4f4;
    }

    .container {
        max-width: 1170px;
        margin: auto;
        padding: 20px;
        background-color: #fff;
        box-shadow: 0 1px 3px rgba(0, 0, 0, 0.12), 0 1px 2px rgba(0, 0, 0, 0.24);
    }

    h1 {
        font-size: 24px;
        color: #333;
        padding: 10px 0;
        text-align: center;
    }

    p {
        font-size: 14px;
        color: #666;
        padding: 10px 0;
    }

    a {
        color: #1a0dab;
        text-decoration: none;
    }

    a:hover {
        text-decoration: underline;
    }

    ";
            //create the header and send the header + body which is the entire response back
            string header = BuildHTTPResponseHeader(cssContent.Length, "text/css");
            return header + cssContent;
        }
        /// <summary>
        /// create the database tables by 'talking' with the DB server and then return an informative web page
        ///    (1) Instruct the DB to seed itself (build tables, add data)
        ///    (2) Report to the web browser on the success
        /// </summary>
        /// <returns> the HTTP response header followed by some informative information</returns>
        private static string CreateDBTablesPage()
        {
            //store the information with if the database create the table correctly
            string infoMessage;

            try
            {
                lock (connectionString)
                {
                    // Connect to the database and create tables.
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        // create Game table if there are not table named Game
                        //there are three column in which are PlayerId--bigint with player id, Name--varchar with player name, EndTime--datetime with end time
                        string createGameTable = @"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Game')
            CREATE TABLE Game (
                PlayerId BIGINT PRIMARY KEY IDENTITY,
                Name NVARCHAR(50) NOT NULL,
                EndTime DateTime
            )";
                        // create Score table if there are not table named Score
                        //there are two column in which are PlayerId--bigint with player id, HighMass--int with player score/mass
                        string createScoresTable = @"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Scores')
            CREATE TABLE Scores (
                PlayerId BIGINT ,
                HighMass INT
            )";
                        // create Score table if there are not table named Rank
                        //there are two column in which are PlayerId--bigint with player id, HighRank--int with player rank
                        string createRankTable = @"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Rank')
            CREATE TABLE Rank (
                PlayerId BIGINT,
                HighRank INT
            )";
                        // create Score table if there are not table named Color
                        //there are two column in which are PlayerId--bigint with player id, ARGBColor--int with player color
                        string createColorTable = @"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Color')
            CREATE TABLE Color (
                PlayerId BIGINT ,
                ARGBColor BIGINT
            )";
                        // create Score table if there are not table named ExistTime
                        //there are three column in which are PlayerId--bigint with player id, StartTime--datetime with start time, ExistTime--datetime with player exist time
                        string createExistTimeTable = @"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ExistTime')
            CREATE TABLE ExistTime (
                PlayerId BIGINT ,
                StartTime DATETIME,
                ExistTime FLOAT
            )";

                        // Execute the SQL commands.
                        using (SqlCommand command = new SqlCommand())
                        {
                            command.Connection = connection;
                            //create Game table
                            command.CommandText = createGameTable;
                            command.ExecuteNonQuery();

                            //create Score table
                            command.CommandText = createScoresTable;
                            command.ExecuteNonQuery();

                            //create Color table
                            command.CommandText = createColorTable;
                            command.ExecuteNonQuery();

                            //create ExistTime table
                            command.CommandText = createExistTimeTable;
                            command.ExecuteNonQuery();

                            //create Rank table
                            command.CommandText = createRankTable;
                            command.ExecuteNonQuery();


                            //create some dummy data into the tables
                            for (int i = 0; i < 5; i++)
                            {
                                //set start time
                                DateTime startTime = DateTime.Now;
                                //set end time
                                DateTime endTime = DateTime.Now;

                                //insert dummy data
                                string addDummyData = $@"
    SET IDENTITY_INSERT Game ON
IF NOT EXISTS (SELECT * FROM Game WHERE PlayerId = '{i}')
BEGIN
    INSERT INTO Game (PlayerId, Name, EndTime) VALUES ('{i}','a{i}', '{endTime}')
    INSERT INTO Scores (PlayerId, HighMass) VALUES ('{i}','{i*150}')
    INSERT INTO Color (PlayerId, ARGBColor) VALUES ('{i}','{0xFF808080}')
    INSERT INTO ExistTime (PlayerId, StartTime, ExistTime) VALUES ('{i}','{startTime}', '{(endTime-startTime).TotalMilliseconds}')
    INSERT INTO Rank (PlayerId, HighRank) VALUES ('{i}', '{i}')
END";
                                command.CommandText = addDummyData;
                                command.ExecuteNonQuery();

                                //reset the identity insert in Game table to be off
                                command.CommandText = "SET IDENTITY_INSERT Game OFF";
                                command.ExecuteNonQuery();
                            }
                        }

                        //if there are no error, then show the message below to reminder in website
                        infoMessage = "Database tables created successfully.";
                    }
                }
            }
            catch (Exception ex)
            {
                //if there are any exception, then show the message below to reminder in website
                infoMessage = $"Error: {ex.Message}";
            }

            // Build the informative web page body.
            string body = $@"
    <!DOCTYPE html>
    <html>
    <head>
        <title>Create DB Tables</title>
        <link rel='stylesheet' type='text/css' href='/css/styles.css'>
    </head>
    <body>
        <h1>Create Database Tables</h1>
        <p>{infoMessage}</p>
        <a href='/'>Return to main page</a>
    </body>
    </html>";

            //create the response header
            string header = BuildHTTPResponseHeader(body.Length);
            //return the entire create page response
            return header + body;
        }

        /// <summary>
        /// Print the information if the web client is not disconnected anymore
        /// </summary>
        /// <param name="channel"></param> the networking which connect to client
        internal static void OnDisconnect(Networking channel)
        {
            Debug.WriteLine($"Goodbye {channel.RemoteAddressPort}");
        }

        /// <summary>
        /// Create a high score page with all player name, id, high mass/score, and end time in the database,
        /// and return the entire high score page response--include the http header response
        /// </summary>
        /// <returns></returns> the entire high score page response
        private static string GetHighScoresPage()
        {
            //build the entire table with data from database
            StringBuilder table = new StringBuilder();
            try
            {
                lock (connectionString)
                {
                    // connect to certain database to get data
                    using SqlConnection con = new SqlConnection(connectionString);

                    con.Open();

                    //create a sql command to get all player name, id, high mass/score, and endtime--name, id, and endtime are from the Game table
                    //and the high mass/score are from the Score table which join with the same player id
                    using SqlCommand command = new SqlCommand("SELECT * FROM Game JOIN Scores ON Game.PlayerId = Scores.PlayerId\r\n", con);
                    using SqlDataReader reader = command.ExecuteReader();

                    // get all the data from the temp table which created with the sql command
                    while (reader.Read())
                    {
                        //get the player id, name, high mass, and end time
                        string id = reader["PlayerId"].ToString()!;
                        string name = reader["Name"].ToString()!;
                        string score = reader["HighMass"].ToString()!;
                        string endtime = reader["EndTime"].ToString()!;
                        //append the current information to create one of the line in web table
                        table.Append($"<tr>\r\n      <td>{id}</td>\r\n      <td>{name}</td>\r\n   <td>{score}</td>\r\n <td>{endtime}</td>\r\n </tr>");
                    }
                }
            }
            catch (SqlException exception)
            {
                //if there are any sql exception, then print the exception in command window
                Console.WriteLine($"Error in SQL connection:\n   - {exception.Message}");
            }

            // get the entire table row and convert into string
            string highScores = table.ToString();
            //create the web page body
            string body = $@"
<!DOCTYPE html>
<html>
<head>
  <title>High Scores</title>
</head>
<body>
  <h1>High Scores</h1>
  <table>
    <thead>
      <tr>
        <th>PlayerId</th>
        <th>Player</th>
        <th>Score</th>
        <th>EndTime</th>
      </tr>
    </thead>
    <tbody>
      {highScores}
    </tbody>
  </table>
</body>
</html>";
            //create the http response header
            string header = BuildHTTPResponseHeader(body.Length);
            //return the entire high scores page response
            return header + body;
        }

        /// <summary>
        /// Create the insert data page with the information whether the information insert successfully,
        /// the return string include the http header response
        /// </summary>
        /// <param name="values"></param> the list of the data to insert
        /// <returns></returns> the entire insert web page response
        private static string InsertScore(string[] values)
        {
            //track if the insert is successful or not
            bool success = false;
            //get the certain player name
            string name = values[0];
            //store the high mass/score which user want to insert
            float highmass;
            //store the high rank which user want to insert
            int highrank;
            //store the start time which user want to insert
            DateTime starttime;
            //store the end time which user want to insert
            DateTime endtime;
            //add the default color of the player
            long default_color = 0xFF808080;

            try
            {
                //parse the user input into certain data information
                highmass = float.Parse(values[1]);
                highrank = int.Parse(values[2]);
                long start = long.Parse(values[3]);
                starttime = new DateTime(621355968000000000 + start * 10000L, DateTimeKind.Utc);
                long end = long.Parse(values[4]);
                endtime = new DateTime(621355968000000000 + end * 10000L, DateTimeKind.Utc);

                lock (connectionString)
                {
                    //connect to database
                    using SqlConnection con = new SqlConnection(connectionString);


                    con.Open();

                    //get the player id which insert into the game
                    using SqlCommand command = new SqlCommand($@"DECLARE @PlayerId BIGINT;
    INSERT INTO Game (Name) OUTPUT INSERTED.PlayerId VALUES ('{name}')", con);

                    using SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        //parse the player id
                        BigInteger.TryParse(reader["PlayerId"].ToString(), out BigInteger playerid);

                        reader.Close();

                        //insert the endtime into Game table
                        using SqlCommand insertGame = new SqlCommand($@"UPDATE Game SET EndTime = '{endtime}' WHERE PlayerId = '{playerid}'", con);
                        insertGame.ExecuteNonQuery();

                        //insert the high mass into Score table
                        using SqlCommand insertScore = new SqlCommand($@"
    INSERT INTO Scores (PlayerId, HighMass) VALUES ('{playerid}','{highmass}')", con);
                        insertScore.ExecuteNonQuery();

                        //insert exist time into ExistTime table
                        using SqlCommand insertExistTime = new SqlCommand($@"
    INSERT INTO ExistTime (PlayerId,StartTime, ExistTime) VALUES ('{playerid}', '{starttime}','{(float)(endtime - starttime).TotalMilliseconds}')", con);
                        insertExistTime.ExecuteNonQuery();

                        //insert high rank into Rank table
                        using SqlCommand insertRank = new SqlCommand($@"
    INSERT INTO Rank (PlayerId,HighRank) VALUES ('{playerid}', '{highrank}')", con);
                        insertRank.ExecuteNonQuery();

                        //insert default color into Color table
                        using SqlCommand insertColor = new SqlCommand($@"
    INSERT INTO Color (PlayerId,ARGBCoLor) VALUES ('{playerid}', '{default_color}')", con);
                        insertColor.ExecuteNonQuery();

                        //if insert all successfully, then set success to be true
                        success = true;
                    }
                }
            }
            catch (SqlException exception)
            {
                //if any exception in sql command, print the error message into the command window and set success to be false
                Console.WriteLine($"Error in SQL connection:\n   - {exception.Message}");
                success = false;
            }
            catch (Exception e)
            {
                //if any exception in parse, print the error message into the command window and set success to be false
                Console.WriteLine($"Error in insert data:\n      - {e.Message}");
                success= false;
            }

            //if success is true, create the entire insert page response with success information
            if (success)
            {
                string body = $@"
    <!DOCTYPE html>
    <html>
    <head>
        <title>Insert Score</title>
        <link rel='stylesheet' type='text/css' href='/css/styles.css'>
    </head>
    <body>
        <h1>Insert {name}'s Score</h1>
        <p>Score inserted successfully!</p>
        <a href='/'>Return to main page</a>
    </body>
    </html>";

                string header = BuildHTTPResponseHeader(body.Length);
                return header + body;
            }
            //if success is false, create the entire insert page response with unsuccessful information
            else
            {
                string body = $@"
    <!DOCTYPE html>
    <html>
    <head>
        <title>Insert Score</title>
        <link rel='stylesheet' type='text/css' href='/css/styles.css'>
    </head>
    <body>
        <h1>Insert {name}'s Score</h1>
        <p>Error inserting score.</p>
        <a href='/'>Return to main page</a>
    </body>
    </html>";

                string header = BuildHTTPResponseHeader(body.Length);
                return header + body;
            }
        }

        /// <summary>
        /// Create the page not found page with the information page not found,
        /// the return string include the http header response
        /// </summary>
        /// <returns></returns> the entire page not found web response
        private static string PageNotFound()
        {
            //create the page not found body
            string body = @"
<!DOCTYPE html>
<html>
<head>
  <title>Page Not Found</title>
</head>
<body>
  <h1>404 Page Not Found</h1>
  <p>The requested page was not found on this server.</p>
</body>
</html>";
            //create the page not found http header response
            string header = BuildHTTPResponseHeader(body.Length);
            //return the entire page not found page response
            return header + body;
        }

        /// <summary>
        /// Create the get certain player's score data page with the data in database。
        /// There are 7 different data in the page, which are player id, name, high mass/score, high rank, start time, end time, exist time
        /// the return string include the http header response
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private static string GetPlayerScoresPage(string name)
        {
            //build the entire table with data from database
            StringBuilder table = new StringBuilder();
            try
            {
                lock (connectionString)
                {
                    //create a connection with database
                    using SqlConnection con = new SqlConnection(connectionString);

                    con.Open();

                    //create a temp table with data from the Scores, Game, ExistTime and Rank table with the same player id
                    using SqlCommand command = new SqlCommand($@"
    SELECT * FROM Scores 
    JOIN Game ON Game.PlayerId = Scores.PlayerId 
    JOIN ExistTime ON ExistTime.PlayerId = Game.PlayerId     
    JOIN Rank ON Rank.PlayerId = Game.PlayerId 
    WHERE Game.Name = '{name}'", con);
                    using SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        //get the player id, name, high mass, high rank, start time, end time and exist time from the database
                        string id = reader["PlayerId"].ToString()!;
                        string player = reader["Name"].ToString()!;
                        string mass = reader["HighMass"].ToString()!;
                        string rank = reader["HighRank"].ToString()!;
                        string StartTime = reader["StartTime"].ToString()!;
                        string EndTime = reader["EndTime"].ToString()!;
                        string ExistTime = reader["ExistTime"].ToString()!;

                        //create the table with the player's information above
                        table.Append($"<tr>\r\n      <td>{id}</td>\r\n      <td>{player}</td>\r\n   <td>{mass}</td>\r\n " +
                            $"<td>{rank}</td>\r\n <td>{StartTime}</td>\r\n  <td>{EndTime}</td>\r\n <td>{ExistTime}</td>\r\n </tr>");
                    }
                }
            }
            catch (SqlException exception)
            {
                //if there are any trouble with sql command, print the error in the command window
                Console.WriteLine($"Error in SQL connection:\n   - {exception.Message}");
            }
            //convert the string builder to string to get the table
            string playerScores = table.ToString();
            //create the player's score page web body
            string body = $@"
<!DOCTYPE html>
<html>
<head>
  <title>Scores for {name}</title>
</head>
<body>
  <h1>Scores for {name}</h1>
  <table>
    <thead>
      <tr>
        <th>PlayerId</th>
        <th>Name</th>
        <th>Mass</th>
        <th>Rank</th>
        <th>StartTime</th>
        <th>EndTime</th>
        <th>ExistTime</th>
      </tr>
    </thead>
    <tbody>
      {playerScores}
    </tbody>
  </table>
</body>
</html>";
            //create the http header response
            string header = BuildHTTPResponseHeader(body.Length);
            //return the entire score page response
            return header + body;
        }

        /// <summary>
        /// Create the fancy data page with the data in database。
        /// There are 4 different data in the page, which are player id, name, high rank, and ARGB color
        /// the return string include the http header response
        /// </summary>
        /// <returns></returns> the entire fancy data page
        private static string GetFancyDataPage()
        {
            //create a connection with database
            StringBuilder table = new StringBuilder();
            try
            {
                lock (connectionString)
                {
                    //create a connection with database
                    using SqlConnection con = new SqlConnection(connectionString);

                    con.Open();

                    //create a temp table with data from the Game, Rank and Color table with the same player id
                    using SqlCommand command = new SqlCommand($@"
            SELECT * FROM Game 
            JOIN Color ON Color.PlayerId = Game.PlayerId
            JOIN Rank ON Rank.PlayerId = Game.PlayerId", con);
                    using SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        //get the player id, name, high rank, and ARGB color from the database
                        string id = reader["PlayerId"].ToString()!;
                        string player = reader["Name"].ToString()!;
                        long argbColor = Convert.ToInt64(reader["ARGBCoLor"]);
                        string rank = reader["HighRank"].ToString()!;

                        // Convert the ARGB color value to a CSS-compatible string
                        long alpha = (argbColor >> 24) & 0xFF;
                        long red = (argbColor >> 16) & 0xFF;
                        long green = (argbColor >> 8) & 0xFF;
                        long blue = argbColor & 0xFF;
                        string cssColor = $"rgba({red}, {green}, {blue}, {alpha / 255.0})";

                        // Set the background color of the table cell using the CSS-compatible color string
                        //append one of the table line with the data above
                        table.Append($"<tr>\r\n   <td>{rank}</td>\r\n   <td>{id}</td>\r\n      <td>{player}</td>\r\n   <td style='background-color: {cssColor}'>{argbColor}</td>\r\n  </tr>");
                    }
                }
            }
            catch (SqlException exception)
            {
                //if any exception from the sql command, print the error in the command window
                Console.WriteLine($"Error in SQL connection:\n   - {exception.Message}");
            }

            //convert the string builder to string to get the table
            string playercolor = table.ToString();

            //create the fancy data page web body
            string body = $@"
        <!DOCTYPE html>
        <html>
        <head>
          <title>Fancy Data</title>
        </head>
        <body>
          <h1>Fancy Data</h1>
          <table>
            <thead>
              <tr>
                <th>HighRank</th>
                <th>PlayerId</th>
                <th>Name</th>
                <th>ARGBCoLor</th>
              </tr>
            </thead>
            <tbody>
              {playercolor}
            </tbody>
          </table>
        </body>
        </html>";
            //create the http header response
            string header = BuildHTTPResponseHeader(body.Length);
            //return the entire fancy page response
            return header + body;
        }
    }
}