# Agario Solution
```
Author: Xinyang Wang
Partner: Lianrui Geng
Date: 04/13/2022
Course: CS 3500, University of Utah, School of Computing
GitHub ID:LianruiBruce && XinyangSally 
Repo: https://github.com/uofu-cs3500-spring23/assignment8agario-blacktea.git
Project: Agario
Copyright: CS 3500 and Xinyang Wang && Lianrui Geng - This work may not be copied for use in Academic Coursework.
```

#  Overview of the Solution
	Updated by 04/13/2023
	This solution consists of one Maui project named ClientGUI, and three class libraries named Agario Model, Communications, and Logger. The project
		is developed using C# and ASP.NET 7. The solution has achieve the view of the Agario Game and the communication with the special server which
		user choose to connect with. While running the program, the user can write the name and the server id to connect with the server. After connect
		successfully, player can control the game by moving the mouse. The player will move with the same direction of the mouse. Moreover, the player
		can zoom-in the view by pressing "m", zoom-out the view by pressing "n", split the player object by pressing the space.
	Agario Model
		The Agario Model project is the model of Agario Game which contains all the models which the game need to, including the Player, Food, 
		Game Object, Protocols, World. Both of Player and Food can be serialized and deserialized, in order to communicate with the server.
	ClientGUI
		The ClientGUI project creates the view of the Agario Game, and the current player to control the current player in the game. The ClientGUI
		creates the view of the game based on the information from the server, and send the requirement based on the control from the user.
	Communications
		The Communications project creates a way to communicate between server and client. The project is same as the Communications project in 
		Networking and Logging program.
	Logger
		The Logger project creates an instance of ILogger implement, and creates a way to make a file which contain any debug information. The 
		project is same as the File Logger project in Networking and Logging program.

# How to Play 		
	Right after running the program, there will be a welcome page to enter the name which user choose to be and the server id which user choose
	to connect. If all the information fill in and fill in the correct way, the game page will be open and user can control the player right after
	the game page show up; else, the warning window will pop out, and the user allow to enter the correct information again. While the game page
	show up, at the top of the page, there are information to show where the user is in the world, the mouse position/direction which user want
	the player object to move to in the whole world, the close game button which allows player to disconnect to the current server and return to
	the welcome page, and the small entry to enter the space, "m", and "n" in to control the player object to split, zoom-in, zoom-out.
	The player object will move toward the direction where mouse is; it will split while the user enter the space in the entry; the view will
	zoom in 1.5x by enter the "m" in the entry; the view will zoom out 1.5x by enter the "n" in the entry. The entry will only accept one input at
	one time.(User do not need to delete, but at the beginning of the game, user should press the Entry first to enter control while play game)
	While the player is dead/eaten by other player, the display window will show out to ask if the player want to re-play the game or not. If the
	user want to replay, then the game will re-start; if the user does not want to replay, then the welcome page will show out, and let user to 
	connect to the other server.

# Partnership Information
	We follow the partner principle. 
	Both partners contributed equally to the project. All code was completed via pair programming. All files that were worked on together have 
	both partners' names in the header comment. 
	Before each time working on the program, we will first communicate together to decide who is the driver and who is the navigator, when 
	will the role change during the work, and what we need to solve at that time. Then we will follow the rule which we all agree at the beginning
	and work with the task we decided to solve together.

## Partner Time
	We always work together, from the Monday to Wednesday about 6 - 7 hours per day, so the total hours are about 20 hours to finished the 
	work. While pair-programing, one of us will be the driver and one of us will be the navigator, which can make the pair-programming more
	helpful for the efficiency and make both of us participate in the program equally.

# Branching
	In this assignment, we didn't use branch because we write the code together so we just use main thread to push and pull

# Testing
	Agario Model
		There is not any method in the Agario Model project, and the only thing we need to test is whether the Food and Player class can be serialized
		and deserialized in the correct way. We tested it while running the program, and add debug button in the ClientGUI while the server send the 
		station of Food and Player, in order to see whether our client can get the correct information from the server--if the serialize/deserialize
		work as the expected way.
	ClientGUI
		There are many things we need to test in the project.
		1. race condition: we connected several different client to the same server, including the client which written from us and from professor, and
						the game view looks as normal
		2. connection: we tried to connect with exist server and non-exist server, and try to stay one of or both of the Entries to be empty. The results 
						were the same as the expected.
		3. disconnection: we tried to close the server while running the game, and it exactly show the disconnect information and return to the welcome
						page.
		4. processing data from the server: we tried to play the game to see whether we deal the data in the right way, and add the debug button inside each
										of the if statement, in order to see if any of them are deal with in the wrong way, or if missing any of the message.
		5. send the correct requirement to server: we tried to play the game, and control the player object several time, in order to see if we send the 
											correct requirement, or if we deal with the control statement from user correctly. Moreover, we also tried to
											add debug button in each of the send statement and control the player again and again to see if we get into the
											if statement correctly and send the requirement.
		6. game over: we tried to play the game and let the larger one eaten the player, to see if the game over display window show out, and if the user
				want to re-tried, whether the game can be restart correctly; or if the user does not want to play again, whether the game can return to the
				welcome page and disconnect to the server.
		7. convert from world to panel: we tried to play the game and control the player to get near or cover the foods and other players, to see if the player
								will eat the food, eat the other player or be eaten by other player, in order to see if the view is the correct view from the
								server.
		8. convert from panel to world: we tried to play the game and fix the mouse on a spot, in order to see if the player will move in the correct direction
								or not, or if it can keep moving.
	Communications
		Since the Communication project is same as the Communication project in Networking and Logging program, which we test before, we did not test
		the project this time.
	Logger
		Since the Logger project is same as the File Logger project in Networking and Logging program, which we test before, we did not test the project
		this time.

# Time Expenditures
## Assignment Eight
	Predicted Hours: 18
	Actual Hours: 20

## some we could improve
	The actual hours is a little bit longer than the predicted hours, and it reflect the lack of understanding of the program. During the program, we
	changed some of the part which we already finished since the misunderstanding or the ignoring part of the program. For example, we first design the
	game over part to be disconnect to the server and back to the welcome page. However, after we had achieve the design, we went over the requirement
	document, which said that we could not design to disconnect, but to re-play the game, so we re-wrote the part again. There are several same problem
	with that, which waste a lot of time that we can avoid.
	