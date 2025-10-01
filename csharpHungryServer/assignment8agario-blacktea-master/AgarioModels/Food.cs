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
    /// The Food class create food object of one of the game object, and it have nothing but
    /// can be serialize and deserialize into the Json, to help client and server communicate
    /// with the food station. Since the Food class is one of the subclass of the Game Object
    /// class, all the fields in food is inherent from the Game Object--Food's ID, Mass, Location,
    /// X, Y, ARGBColor, Radius, Diameter are all public and can use in other class--client.
    /// This is one of the Game Object model for Agario Game--the food model. The player can eaten
    /// the food to increase its mass.
    /// 
    /// </summary>
    public class Food : GameObject
    {
        /// <summary>
        /// The constructor of the Food class. There is not any initialized field including in,
        /// since all the fields are public and get information while communicate with server or
        /// clients.
        /// </summary>
        [JsonConstructor]
        public Food() : base() {
        }
    }
}
