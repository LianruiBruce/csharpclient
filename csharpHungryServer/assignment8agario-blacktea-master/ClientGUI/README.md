# ClientGUI Project
	Author: Lianrui Geng
	Partner: Xinyang Wang
	Date: April 13, 2023
	Course: CS 3500, University of Utah, School of Computing
	GitHub ID: XinyangSally && LianruiBruce
	Repo: https://github.com/uofu-cs3500-spring23/assignment8agario-blacktea.git
	Project: ClientGUI
	Copyright: CS 3500 and Xinyang Wang && Lianrui Geng - This work may not be copied for use in Academic Coursework.

# Comments to Evaluators
	The ClientGUI project is the front-end part of the Agario Game, providing a graphical user interface for users to
	interact with the game. The project consists of two main classes, MainPage.xaml.cs and WorldPanel.cs. MainPage.xaml.cs
	handles user input, establishes connections with the server, and updates game state based on server messages. WorldPanel.cs is 
	responsible for drawing the game objects on the canvas.

# Assignment Specific Topics
## MainPage.xaml.cs
	Handles user input, connects to the server, and updates game state according to server messages. This class provides callback methods
	for establishing connections, disconnecting, and receiving messages. Additionally, it contains methods for converting screen coordinates
	to world coordinates, and event handlers for button clicks, pointer changes, and keyboard inputs.
## WorldPanel.cs
	Draws game objects (Players and Food) on the canvas. The class utilizes a World instance to access the objects, and updates the canvas as 
	needed. It also handles zooming in and out of the game view.

# Consulted Peers
	 Lianrui Geng & Xinyang Wang & Zhuofei Lyu

# Reference
	How to serialize and deserialize (marshal and unmarshal) JSON in .NET
		https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/how-to?pivots=dotnet-8-0
	All the requirements and materials from professor and the assignment document
		https://docs.google.com/document/d/1QPzfH5IOh2N7p6dSHnnV9uUaDL7rNvF5OBmBIr1JLDY/edit