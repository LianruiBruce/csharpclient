using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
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
    /// The Player class is one of the subclass of the Game Object class, it has one of the
    /// field named "PlayerName" which does not contain in the fields of Game Object class, 
    /// since the food does not need the name. Other fields--Player's ID, Mass, Location,
    /// X, Y, ARGBColor, Radius, Diameter--are inherent from the Game Object class. As well
    /// as the Food class, The Player class also can be serialized and deserialized
    /// into Json style, which helps to communicate between server and clients.
    /// The Player class is one of the model of the Agario Game, and it creates the Player from 
    /// the same server in the same game.
    /// </summary>
    public class Player : GameObject
    {
        /// <summary>
        /// <variable name="PlayerName"/> The name of each players, and the name of variable in the
        ///                               Json file is named "Name"
        /// </summary>
        [JsonProperty("Name")]
        public string Name { get; set; }

        /// <summary>
        /// Constructor of Player which can be serialized and deserialized. There is not any initialized
        /// variable in the constructor, since the fields are setting from the communication between server
        /// and clients.
        /// </summary>
        [JsonConstructor]
        public Player() : base() { 
            
        }
    }
}
