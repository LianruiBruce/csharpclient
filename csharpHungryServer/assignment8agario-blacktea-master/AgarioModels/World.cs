using FileLogger;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AgarioModels
{
    /// <summary>
    /// Author: Xinyang Wang
    /// Date: 04/13/2023
    /// Partner: Lianrui Geng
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
    /// The World class creates a entire world of the Agario Game, which including the size
    /// of the world and all the Game Object in this Agario Game. It contains all the players
    /// and food, width, height, and the current player's id of the client. The world is the
    /// main of the Agario model, all the communication between server and clients that need to 
    /// deal with will change in the world.
    /// The World class is one of the model of the Agario Game, and it creates a entire detail of
    /// the World of the game. All the change which communicate between server and clients need to
    /// show in the world object.
    /// </summary>
    public class World
    {
        /// <summary>
        /// <variable name="Default_Width"/> the default world's width--it is constant and should always be 5,000
        /// <variable name="Default_Height"/> the default world's height--it is constant and should be always 5,000
        /// <variable name="world_width"/> the world width which can be get in other class--should always equals to "Default_Width"
        /// <variable name="world_height"/> the world height which can be get in other class--should always equals to "Default_Height"
        /// <variable name="world_PlayerID"/> the current player's id which current client has
        /// <variable name="players"/> the dictionary link the whole players' ids and the players in the world 
        /// <variable name="foods"/> the dictionary link the whole foods' ids and the foods in the world
        /// <variable name="Logger"/> the Logger which contain the information which communicate
        /// </summary>
        public const int Default_Width = 5000;
        public const int Default_Height = 5000;
        public int world_width = Default_Width;
        public int world_height = Default_Height;
        public long world_PlayerID;
        public Dictionary<long, Player> players;
        public Dictionary<long, Food> foods;    
        public ILogger Logger { get; private set; }


        /// <summary>
        /// Constructor of the World object. It contains the initialization of the field which is not read only.
        /// The World will not serialized and deserialized while communicate between server and client.
        /// </summary>
        public World() { 
            players = new Dictionary<long, Player>();
            foods = new Dictionary<long, Food>();
            Logger = new CustomFileLogger("World_Class");
        }
    }
}
