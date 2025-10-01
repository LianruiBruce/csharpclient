# Agario Model Project
```
Author: Xinyang Wang
Partner: Lianrui Geng
Date: April 13, 2023
Course: CS 3500, University of Utah, School of Computing
GitHub ID: XinyangSally && LianruiBruce
Repo: https://github.com/uofu-cs3500-spring23/assignment8agario-blacktea.git
Project: Agario Model
Copyright: CS 3500 and Xinyang Wang && Lianrui Geng - This work may not be copied for use in Academic Coursework.
```

# Comments to Evaluators
	 The Agario Model project is the Model of the Agario Game, including all the objects/models that Agario Game needed.
	 The project contains 5 different classes, focusing on the the models to complete the game, including Player, which
	 is the player object in the game, Food, which can be eaten by player to increasing the mass, Game Object, which is the
	 superclass of the Food and Player and contains the common fields, World, which contains all the objects and game world
	 properties , Protocols, which include the way to communicate between server and clients.

# Assignment Specific Topics
	 Game Object
		superclass of Food and Player, include the common fields. None of the method written in the class.
	 Food
		subclass of Game Object, include nothing special but inherent from the Game Object. None of the method in the class.
	 Player
		subclass of Game Object, include special field named "PlayerName" and the fields inherent from the Game Object.
		None of the method in the class.
	 World
		include all the Game Object in the game world, and the properties, such as width and height, of the game world.
		The fields which is not from the requirement is the "world_PlayerID", which is the current client's/player's id
		setting from the server while communication, and the "world_Width"/"world_Height" which is the same value of the 
		default width and height but can be get from other classes. And the lists of the foods and players in the game
		world set to be Dictionary, which link the id and the object.
	 Protocols
		include all the language/command which communicate between server and clients.

# Consulted Peers
	Xinyang Wang & Lianrui Geng & Zhuofei Lyu

# References
	1. How to serialize and deserialize (marshal and unmarshal) JSON in .NET
		https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/how-to?pivots=dotnet-8-0
	2. all the requirements and materials from professor and the assignment document