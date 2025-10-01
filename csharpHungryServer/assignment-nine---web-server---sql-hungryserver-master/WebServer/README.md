# WebServer Project
```
Author:     Lianrui Geng
Partner:    Xinyang Wang
Course:     CS 3500, University of Utah, School of Computing
GitHub ID:  LianruiBruce & XinyangSally
Repo:       https://github.com/uofu-cs3500-spring23/assignment-nine---web-server---sql-hungryserver and https://github.com/uofu-cs3500-spring23/assignment8agario-blacktea
Date:       04/26/2023
Solution:   WebServer
Copyright:  CS 3500 and Lianrui Geng & Xinyang Wang - This work may not be copied for use in Academic Coursework.
```

# Summary
	This code provides a simple web server to handle HTTP requests for a game's leaderboard, player scores, and data visualization. It interacts with a SQL database to store and retrieve player data such as high scores, game times, and other related information. The server supports the following requests:

	/highscores: Displays the high scores of all players.
	/scores/[name]: Displays the scores and related data for a specific player.
	/create: Creates and seeds the database.
	/fancy: Displays a data visualization with players' names, IDs, high ranks, and ARGB colors.

# WebServer Usage and API Endpoints
	To use the web server, start the application and wait for it to listen for connections on port 11001. Open a web browser and enter the appropriate URLs to access the different API endpoints.
	Attention: you should create a new database if you didn't have any database in the SSMS. Click the create database button on the website. If there is error, the error will print on the command
	window. The default table is empty and default database is not empty.
## Main Page
	Access the main page using any of the following URLs:

	http://localhost:11001
	http://localhost:11001/
	http://localhost:11001/index.html
	http://localhost:11001/index
	The main page displays a welcome message and a summary of supported requests, providing links to other API endpoints.

## High Scores Page
	To view the high scores page, visit the following URL:

	http://localhost:11001/highscores
	The high scores page lists the top score for each player in the database. It may also display additional statistics such as time alive and highest rank.

## Score for a Particular Player Page
	To view the scores for a specific player, use the following URL format:

	http://localhost:11001/scores/[name]
	Replace [name] with the desired player's name, e.g., http://localhost:11001/scores/Jim.

## Create and Seed Database
	To create and seed the database, visit the following URL:

	http://localhost:11001/create
	This endpoint attempts to build the required database tables and seed them with dummy data. If the tables already exist, the server returns a page stating as much.
	We first add dummy data in the database which is required by the instruction. The default color of the player is light gray.

## Custom API Endpoint
	To access the custom API endpoint, visit:

	http://localhost:11001/fancy
	This page will show each color of the players in the database.

## Insert into Database Endpoint
	To insert data into the database, use the following URL format:

	http://localhost:11001/scores/[name]/[highmass]/[highrank]/[starttime]/[endtime]
	Replace the placeholders with appropriate values:

	[name]: Player's name
	[highmass]: Integer > 0
	[highrank]: Highest place the player was in the game (1 means first, 2 means 2nd, etc.)
	[starttime] and [endtime]: Milliseconds since the start of the UNIX epoch (see https://currentmillis.com)
	For example:

	http://localhost:11001/scores/Jim/15300/1/1682010830733/1682010843268
## Page not found
	For any other request, the server returns a "Page Not Found" message. After responding to a request with the
	appropriate data, the connection closes and the server waits for another request. Note that there could be multiple
	simultaneous requests. All GET requests return web pages displaying data in HTML. The create and insert requests 
	return a short web page acknowledging successful data storage in the database.

# Database Table Summary
## DB Architecture
	Our database consists of the following tables:

	1. Game: This table stores information about each game, including the PlayerId (primary key), Name, and EndTime.
	2. Scores: This table stores the high mass score for each player, with columns for PlayerId and HighMass.
	3. Rank: This table stores the high rank for each player, with columns for PlayerId and HighRank.
	4. Color: This table stores the color information for each player, with columns for PlayerId and ARGBColor.
	5. ExistTime: This table stores the existence time information for each player, with columns for PlayerId, StartTime, and ExistTime.
## Non-standard Data
	We decided to include the following non-standard pieces of data in our database:

	1. ARGBColor: This data represents the color of each player, stored as a BIGINT value.
	1. ExistTime: This data stores the existence time for each player in the game, represented as a FLOAT value.

# Extent of Work
	In this project, we accomplished the following:

	Implemented a web server that serves a basic welcome page (index.html).
	Created a web page displaying a chart of highscores.
	Developed the functionality to accept requests for storing highscores.
	Implemented a web page that shows a chart/graph of other types of information saved in the database.
	Enabled the client-side code to interact with the database and store information.
# Partnership Information
	Lianrui Geng: Build the basic frame of the webserver and finish the SQLConnection with the database. Fix bugs in the server class and change 
		the client class by using some same logic in the server class. (Base on the basic frame build by Xinyang Wang)
	Xinyang Wang: Design and create all the database in the webserver, check the server's running by using debug tools. Build the client frame for the whole solution.
# Branching
	My partner and I spent exact same time and effort on this project. We write the all the code in person. So we only use main thread and we didn't create
	other branches. The main thread is useful enough to let us finish the project.

# Testing
	We tested our code using the following methods:
		we changed our client and use client to add data in the database, then we start the server to connect to the database. Then we 
		check if the data is passed successfully by the SQLConnection. The database is managed by SSMS. 
# Time Tracking (Personal Software Practice)
	We estimated this project would take 20 hours to complete.
	It actually took about 30 hours.

# Time Spent
	My partner and I spent exact same time and effort on this project. We write the all the code in person.

# Reflection
	Below are some resources we found helpful during the development of this project:
	HTML5 Template: A Basic Boilerplate for Any Project
		https://www.sitepoint.com/a-basic-html5-template/
	HTTP - Responses
		https://www.tutorialspoint.com/http/http_responses.htm
	SqlConnectionStringBuilder Constructors
		https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqlconnectionstringbuilder.-ctor?f1url=%3FappId%3DDev16IDEF1%26l%3DEN-US%26k%3Dk(Microsoft.Data.SqlClient.SqlConnectionStringBuilder.%2523ctor)%3Bk(DevLang-csharp)%26rd%3Dtrue&view=sqlclient-dotnet-standard-5.1
	ConfigurationBuilder Constructor
		https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.configuration.configurationbuilder.-ctor?f1url=%3FappId%3DDev16IDEF1%26l%3DEN-US%26k%3Dk(Microsoft.Extensions.Configuration.ConfigurationBuilder.%2523ctor)%3Bk(DevLang-csharp)%26rd%3Dtrue&view=dotnet-plat-ext-7.0
	String interpolation using $
		https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/interpolated?f1url=%3FappId%3DDev16IDEF1%26l%3DEN-US%26k%3Dk(%24_CSharpKeyword)%3Bk(DevLang-csharp)%26rd%3Dtrue
	SqlCommand.ExecuteNonQuery Method
		https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqlcommand.executenonquery?f1url=%3FappId%3DDev16IDEF1%26l%3DEN-US%26k%3Dk(Microsoft.Data.SqlClient.SqlCommand.ExecuteNonQuery)%3Bk(DevLang-csharp)%26rd%3Dtrue&view=sqlclient-dotnet-standard-5.1
	SqlCommand Class
		https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqlcommand?f1url=%3FappId%3DDev16IDEF1%26l%3DEN-US%26k%3Dk(Microsoft.Data.SqlClient.SqlCommand)%3Bk(DevLang-csharp)%26rd%3Dtrue&view=sqlclient-dotnet-standard-5.1
