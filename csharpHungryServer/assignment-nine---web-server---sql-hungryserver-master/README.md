# A9 Solution
```
Author: Xinyang Wang
Partner: Lianrui Geng
Date: 04/26/2022
Course: CS 3500, University of Utah, School of Computing
GitHub ID:LianruiBruce && XinyangSally 
Repo: https://github.com/uofu-cs3500-spring23/assignment-nine---web-server---sql-hungryserver.git and https://github.com/uofu-cs3500-spring23/assignment8agario-blacktea
Project: a9
Copyright: CS 3500 and Xinyang Wang && Lianrui Geng - This work may not be copied for use in Academic Coursework.
```

#  Overview of the Solution
	This solution consists of a simple web server designed to handle HTTP requests and interact with a SQL database for a game's leaderboard,
	player scores, and data visualization. The project contains two main classes: WebServer and Program. The WebServer class handles incoming 
	requests and communicates with the database, while the Program class is the entry point for the application, initializing the web server.

# Partnership Information
	Xinyang Wang: Focused on implementing the main logic for the web server, including handling HTTP requests and interacting with the SQL database.

	Lianrui Geng: Assisted in the development of the WebServer class, tested the solution, and contributed to debugging and refining the code.

## Partner Time
	Both partners contributed equal time and effort to the project, working together on the development and testing of the solution.

# Branching
	The project was developed using a single main branch as both partners worked closely together, and a single branch was sufficient for managing the codebase.

# Testing
	The solution was tested using various HTTP requests to ensure the web server responded correctly and interacted with 
	the SQL database as expected. Debugging tools were also used to identify and fix any issues encountered during development.
	we changed our client and use client to add data in the database, then we start the server to connect to the database. Then we 
	check if the data is passed successfully by the SQLConnection. The database is managed by SSMS.
# Time Expenditures
## Assignment 9
	Predicted Hours: 20 hours
	Actual Hours: 30 hours

# some we could improve
	Further optimization of the web server performance for handling multiple simultaneous requests.
	Implement additional error handling and exception management to improve the robustness of the solution.
	Enhance the UI for better user experience and data presentation.
	Add more comprehensive automated tests to ensure the reliability of the solution during future development.

# Extent of Work
	In this project, we accomplished the following:

	Implemented a web server that serves a basic welcome page (index.html).
	Created a web page displaying a chart of highscores.
	Developed the functionality to accept requests for storing highscores.
	Implemented a web page that shows a chart/graph of other types of information saved in the database.
	Enabled the client-side code to interact with the database and store information.

# Study Group
	Lianrui Geng & Xinyang Wang & Zhuofei Lyu
	