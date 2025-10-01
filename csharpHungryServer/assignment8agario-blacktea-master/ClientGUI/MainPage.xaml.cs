using Communications;
using AgarioModels;
using System.Text.Json;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using Microsoft.Maui.Controls;
using System.Security;

/// <summary>
/// Author: Lianrui geng
/// Date: 04/25/2023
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
/// The MainPage class in the ClientGUI namespace represents the main page of the client-side 
/// application for an Agar.io-like game. It manages the game state, user interface, and network 
/// communication with the server. Key functionalities include connecting to the server, receiving
/// and sending messages, updating game elements like players and food, handling user input, and 
/// rendering the game world on the screen.
/// </summary>

namespace ClientGUI
{
    /// <summary>
    /// The constructor of the mainPage, which include all the image should be showed from the client side
    /// </summary>
    public partial class MainPage : ContentPage
    {
        // create the new networking object
        private Networking networkClient;
        private WorldPanel worldPanel;
        private World world = new();
        // check the client is in the gaming page or the welcome page
        private bool isGame = false;
        private long playerId;
        // check the client is connected to the server
        private bool isConnect = false;
        // store the direct
        private float directX;
        private float directY;
        // to check the window is running 
        private bool isrunning = true;

        private string connectionString;

        private DateTime startTime;

        /// <summary>
        /// this is the default constructor of the mainPage class, which initialize the user page
        /// </summary>
        public MainPage()
        {
            InitializeComponent();
            // now pass the worldPanel playSurface, this class is ready to draw the image
            worldPanel = new WorldPanel(world, PlaySurface);
            PlaySurface.Drawable = worldPanel;

            try
            {
                var builder = new ConfigurationBuilder();

                builder.AddUserSecrets<MainPage>();
                IConfigurationRoot Configuration = builder.Build();
                
                connectionString = new SqlConnectionStringBuilder()
                {
                    DataSource = Configuration["ServerURL"],
                    InitialCatalog = Configuration["DBName"],
                    UserID = Configuration["UserName"],
                    Password = Configuration["DBPassword"],
                    Encrypt = false
                }.ConnectionString;

            }
            catch (Exception)
            {
                DisplayAlert("Warning", "Fail to connect to database", "OK");
            }

            int frameCounter = 0;
            DateTime lastTime = DateTime.Now;
            IDispatcherTimer Timer = Dispatcher.CreateTimer();
            Timer.Interval = TimeSpan.FromMilliseconds(30);
            Timer.Tick += (s, e) =>
            {
                frameCounter++;

                DateTime currentTime = DateTime.Now;

                TimeSpan timeSinceLastFrame = currentTime - lastTime;

                if (timeSinceLastFrame.TotalSeconds >= 1.0)
                {
                    double fps = (double)frameCounter / timeSinceLastFrame.TotalSeconds;
                    if (GameScreen.IsEnabled)
                        Dispatcher.Dispatch(() => FPSLabel.Text = "FPS:" + fps);
                    frameCounter = 0;
                    lastTime = currentTime;
                }

                Dispatcher.Dispatch(() => PlaySurface.Invalidate());
            };
            Timer.Start();
        }

        /// <summary>
        /// This method handles the connection established event by updating the UI, setting the game state to connected,
        /// and starting the message listening and game update processes.
        /// </summary>
        /// <param name="channel">The network channel used for the connection.</param>
        private void ConnectionEstablished(Networking channel)
        {
            // Initialize and render the game here
            Dispatcher.Dispatch(() => WelcomeScreen.IsVisible = false);
            Dispatcher.Dispatch(() => GameScreen.IsVisible = true);
            isConnect = true;

            // Start listening for messages from the server
            networkClient.AwaitMessagesAsync();
            // send to the server as the protocol class required.
            networkClient.Send(String.Format(Protocols.CMD_Start_Game, networkClient.ID));

        }

        /// <summary>
        /// This method handles the disconnection event by updating the UI, setting the game state to not connected,
        /// and displaying a warning if the player was in-game when the disconnection occurred.
        /// </summary>
        /// <param name="channel">The network channel used for the connection.</param>
        private void DisconnectOccurred(Networking channel)
        {
            // check if the user is in the gaming page, which could be died and back to the welcome page
            if (isGame)
            {
                DisplayAlert("Warning:", "Disconnected from the server", "OK");
            }
            // set the bool value and change the user's page, have to use dispatcher to avoid race condition.
            isConnect = false;
            Dispatcher.Dispatch(() => WelcomeScreen.IsVisible = true);
            Dispatcher.Dispatch(() => GameScreen.IsVisible = false);
        }

        /// <summary>
        /// This method processes messages received from the server, updating the game state and UI as necessary.
        /// </summary>
        /// <param name="channel">The network channel used for the connection.</param>
        /// <param name="message">The message received from the server.</param>
        private async void MessageReceived(Networking channel, string message)
        {
            // according to the Protocol class required, we have to send its commend.
            if (message.StartsWith(Protocols.CMD_Player_Object))
            {
                isGame = true;
                // get the current ID of the player 
                playerId = long.Parse(message.Substring(Protocols.CMD_Player_Object.Length));
                // pass id to the world class
                world.world_PlayerID = playerId;
            }
            else if (message.StartsWith(Protocols.CMD_Food))
            {
                // get the JSON
                string foodJson = message.Substring(Protocols.CMD_Food.Length);
                // Deserialize to the object type
                List<Food> foodList = JsonSerializer.Deserialize<List<Food>>(foodJson);
                lock (world)
                {
                    foreach (Food food in foodList)
                    {
                        // reset the food list
                        world.foods[food.ID] = food;
                    }
                }

            }
            else if (message.StartsWith(Protocols.CMD_Dead_Players))
            {
                // same with food
                string deadPlayersJson = message.Substring(Protocols.CMD_Dead_Players.Length);
                List<long> deadPlayers = JsonSerializer.Deserialize<List<long>>(deadPlayersJson);
                lock (world)
                {
                    int rank = 1;
                    // inform all the players, and remove the dead players
                    foreach (long deadPlayer in deadPlayers)
                    {

                        // check the current player, and sent the died message
                        if (deadPlayer == playerId)
                        {
                            // If the dead player is the current player, end the game and display a message
                            isGame = false;
                            //for each the player in the world
                            foreach (Player player_rank in world.players.Values)
                            {
                                //if the other player is larger than the player, rank + 1
                                if (player_rank.Mass > world.players[playerId].Mass)
                                {
                                    rank++;
                                }
                            }

                            // send message to the database.
                            // put the code from the heart beat.
                            try
                            {
                                lock (connectionString)
                                {
                                    //connect to the database
                                    using SqlConnection con = new SqlConnection(connectionString);
                                    con.Open();

                                    //update the player id, name and end time in the Game table
                                    //&update the player id, high score/mass in Scores table
                                    //&update the player id, high rank in Rank table
                                    //&update the player id, start time and exist time in ExistTime table
                                    //&update the player id and color in Color table
                                    string insertOrUpdatePlayer = @"
SET IDENTITY_INSERT Game ON
IF NOT EXISTS (SELECT * FROM Game WHERE PlayerId = @playerId)
BEGIN
    INSERT INTO Game (PlayerId, Name, EndTime) VALUES (@playerId, @name, @endTime)
END;

IF NOT EXISTS (SELECT * FROM Scores WHERE PlayerId = @playerId)
BEGIN
    INSERT INTO Scores (PlayerId, HighMass) VALUES (@playerId, @mass)
END;

IF NOT EXISTS (SELECT * FROM Rank WHERE PlayerId = @playerId)
BEGIN
    INSERT INTO Rank (PlayerId, HighRank) VALUES (@playerId, @highRank)
END;

IF NOT EXISTS (SELECT * FROM ExistTime WHERE PlayerId = @playerId)
BEGIN
    INSERT INTO ExistTime (PlayerId, StartTime, ExistTime) VALUES (@playerId,@startTime ,@ExistTime)
END;

IF NOT EXISTS (SELECT * FROM Color WHERE PlayerId = @playerId)
BEGIN
    INSERT INTO Color (PlayerId, ARGBColor) VALUES (@playerId, @ARGBColor)
END;

";
                                    //get the high mass with the player
                                    float highMass = world.players[playerId].Mass;
                                    //calculate the exist time
                                    TimeSpan ExistTime = DateTime.Now - startTime;
                                    using SqlCommand command = new SqlCommand(insertOrUpdatePlayer, con);

                                    //insert each of the sata in the command string named insertOrUpdatePlayer above
                                    command.Parameters.AddWithValue("@playerId", playerId);
                                    command.Parameters.AddWithValue("@name", world.players[playerId].Name);
                                    command.Parameters.AddWithValue("@mass", (int)highMass);
                                    command.Parameters.AddWithValue("@highRank", rank);
                                    command.Parameters.AddWithValue("@startTime", startTime);
                                    command.Parameters.AddWithValue("@endTime", DateTime.Now);
                                    command.Parameters.AddWithValue("@highScore", (int)world.players[playerId].Mass);
                                    command.Parameters.AddWithValue("@ExistTime", ExistTime.Microseconds);
                                    command.Parameters.AddWithValue("@ARGBColor", world.players[playerId].ARGBColor);

                                    command.ExecuteNonQuery();
                                    //reset the identity insert to be off
                                    command.CommandText = "SET IDENTITY_INSERT Game OFF";
                                    command.ExecuteNonQuery();
                                }
                            }
                            catch (SqlException exception)
                            {
                                //if there are any exception in sql command, pop out the window
                                DisplayAlert("Warning:", $"Error in SQL connection:\n   - {exception.Message}", "OK");
                            }

                        }
                        //remove the dead player in the world player dictionary
                        if (world.players.ContainsKey(deadPlayer))
                        {
                            world.players.Remove(deadPlayer);
                        }
                    }
                }
                if (!isGame && deadPlayers.Count != 0)
                {
                    // jump the window and jump to the welcome page
                    bool reGame = await DisplayAlert("Game Over", "Do you want to try again?", "Yes", "No");
                    if (reGame)
                    {
                        networkClient.Send(String.Format(Protocols.CMD_Start_Game, networkClient.ID));
                    }
                    else
                    {
                        networkClient.Disconnect();
                    }

                }
            }

            else if (message.StartsWith(Protocols.CMD_Eaten_Food))
            {
                // if the food is eaten, update the list
                string deadFoodJson = message.Substring(Protocols.CMD_Eaten_Food.Length);
                // transfer the information from the server, make it into object and store the information.
                List<long> deadFoods = JsonSerializer.Deserialize<List<long>>(deadFoodJson);
                lock (world)
                {
                    // update the food list.
                    foreach (long deadFood in deadFoods)
                    {
                        world.foods.Remove(deadFood);
                    }
                }

            }
            else if (message.StartsWith(Protocols.CMD_HeartBeat))
            {
                // to show when we should update the information
                if (isGame)
                {
                    //send direction
                    convert_from_screen_to_world(directX, directY, world.players[world.world_PlayerID].X, world.players[world.world_PlayerID].Y, out float worldx, out float worldy);
                    string direction = String.Format(Protocols.CMD_Move, (int)worldx, (int)worldy);
                    // check the program is running to avoid exception.
                    if (isrunning)
                        Dispatcher.Dispatch(() => Direction.Text = $"Direction: {worldx}, {worldy}");
                    networkClient.Send(direction);
                }
            }


            else if (message.StartsWith(Protocols.CMD_Update_Players))
            {
                // Deserialize the JSON-ized list of player objects and update the game
                string playersJson = message.Substring(Protocols.CMD_Update_Players.Length);
                List<Player> players = JsonSerializer.Deserialize<List<Player>>(playersJson);
                lock (world)
                {
                    // inform all the client
                    foreach (Player player in players)
                    {
                        world.players[player.ID] = player;

                    }
                    if (world.players.ContainsKey(playerId))
                    {
                        // check the program is running or not.
                        if (isrunning)
                            Dispatcher.Dispatch(() => CircleCenter.Text = "Center:" + world.players[playerId].Location.ToString());
                    }
                }
            }
        }
        /// <summary>
        /// This method converts screen coordinates to world coordinates, taking into account the player's position and zoom level.
        /// </summary>
        /// <param name="screen_x">The x-coordinate on the screen.</param>
        /// <param name="screen_y">The y-coordinate on the screen.</param>
        /// <param name="center_x">The x-coordinate of the player's position in the world.</param>
        /// <param name="center_y">The y-coordinate of the player's position in the world.</param>
        /// <param name="world_x">The resulting x-coordinate in world coordinates.</param>
        /// <param name="world_y">The resulting y-coordinate in world coordinates.</param>
        private void convert_from_screen_to_world(
        in float screen_x, in float screen_y, in float center_x, in float center_y,
        out float world_x, out float world_y)
        {
            world_x = (screen_x - worldPanel.Width / 2) / worldPanel.zoom + center_x;
            world_y = (screen_y - worldPanel.Height / 2) / worldPanel.zoom + center_y;
        }

        /// <summary>
        /// This method handles the Connect button click event, setting up and starting the connection to the server.
        /// </summary>
        /// <param name="sender">The event source.</param>
        /// <param name="e">The event arguments.</param>
        private void ConnectButton_Clicked(object sender, EventArgs e)
        {
            startTime = DateTime.Now;
            // if the window is closed, which means the program is not running.
            Window.Destroying += (s, e) =>
            {
                isrunning = false;
            };

            // set the playerName and IP
            string playerName = PlayerNameEntry.Text;
            string hostIP = HostIPEndPoint.Text;
            // the default port is 11000
            int port = 11000;

            try
            {
                // Connect to the server and start playing
                StartGame(playerName, hostIP, port);
            }
            catch (Exception ex)
            {
                DisplayAlert("Warning:", $"Connect Error {ex.Message}", "OK");
            }
        }

        /// <summary>
        /// This method initializes the game by connecting to the server and starting the game loop.
        /// </summary>
        /// <param name="playerName">The player's name.</param>
        /// <param name="hostIP">The server IP address to connect to.</param>
        /// <param name="port">The port number to use for the connection.</param>
        private void StartGame(string playerName, string hostIP, int port)
        {
            // Initialize the networking object with your ILogger instance
            var logger = new Microsoft.Extensions.Logging.LoggerFactory().CreateLogger("ClientGUI");
            // create the new networking object to help to connect to the server
            networkClient = new Networking(logger, ConnectionEstablished, DisconnectOccurred, MessageReceived, '\n');
            networkClient.ID = playerName;
            // connect to the server
            networkClient.Connect(hostIP, port);

            if (!isConnect)
            {
                DisplayAlert("Warning:", "Connect Error", "OK");
            }
        }

        /// <summary>
        /// This method handles the Close button click event, disconnecting from the server and resetting the game state.
        /// </summary>
        /// <param name="sender">The event source.</param>
        /// <param name="e">The event arguments.</param>
        private void CloseButton_Clicked(object sender, EventArgs e)
        {
            if (isConnect)
            {
                // Close the connection to the server
                isGame = false;
                networkClient.Disconnect();

                // Reset game state variables        
                playerId = 0;
                world = new World();
                worldPanel = new WorldPanel(world, PlaySurface);
                // let the worldPanel class draw the gaming screen
                PlaySurface.Drawable = worldPanel;

                // Switch back to the welcome screen
                Dispatcher.Dispatch(() => WelcomeScreen.IsVisible = true);
                Dispatcher.Dispatch(() => GameScreen.IsVisible = false);
            }
        }


        /// <summary>
        /// This method handles pointer (mouse) movement events, updating the player's direction in the game.
        /// </summary>
        /// <param name="sender">The event source.</param>
        /// <param name="e">The event arguments.</param>
        private void PointerChanged(object sender, PointerEventArgs e)
        {
            // Only handle events if the game is currently running
            if (isGame)
            {
                // Get the current mouse position on the canvas
                Point? position = e.GetPosition(PlaySurface)!;
                directX = (float)(position.Value.X);
                directY = (float)(position.Value.Y);
            }
        }

        /// <summary>
        /// This method handles tap (click) events on the game surface, giving focus to the keyboard control.
        /// </summary>
        /// <param name="sender">The event source.</param>
        /// <param name="e">The event arguments.</param>
        private void OnTap(object sender, EventArgs e)
        {
            // Only handle events if the game is currently running
            if (isGame)
            {
                keyboard.Focus();
            }
        }

        /// <summary>
        /// This method handles pan (drag) events on the game surface, updating the player's direction in the game.
        /// </summary>
        /// <param name="sender">The event source.</param>
        /// <param name="e">The event arguments.</param>
        private void PanUpdated(object sender, PanUpdatedEventArgs e)
        {
            // Only handle events if the game is currently running
            if (isGame)
            {
                directX += (float)e.TotalX;
                directY += (float)e.TotalY;
            }
        }

        /// <summary>
        /// This method handles space, 'n', and 'm' keypress events for splitting and zooming in-game.
        /// </summary>
        /// <param name="sender">The event source.</param>
        /// <param name="args">The event arguments.</param>
        private void TapSpace(object sender, TextChangedEventArgs args)
        {
            Entry entry = (Entry)sender;
            String text = entry.Text;
            // send the new location and update to the server 
            if (text == " ")
            {
                convert_from_screen_to_world(directX, directY, world.players[world.world_PlayerID].X, world.players[world.world_PlayerID].Y, out float worldx, out float worldy);
                networkClient.Send(String.Format(Protocols.CMD_Split, (int)worldx, (int)worldy));
            }
            // reset the canvas to draw the new image after zoom
            else if (text == "m" || text == "M")
                worldPanel.zoom *= 1.5F;
            else if (text == "n" || text == "N")
                worldPanel.zoom /= 1.5F;

            Dispatcher.Dispatch(() => keyboard.Text = "");
        }
    }
}