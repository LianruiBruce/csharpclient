using Newtonsoft.Json;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json.Serialization;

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
    /// The Game Object class is the super class for the Food class and the Player class,
    /// and it includes all the fields that both of Food class and Player class should have.
    /// Since the Food object and Player object need to serialize and deserialize themselves,
    /// all the common fields, which need to communicate with the server or clients, such as
    /// ID, X, Y, Mass, ARG color, should be the Json Property--which is one of the part of the
    /// Json string when they serialize.
    /// The Game Object class is one of the Model for the Agario Game--all kinds of object in the
    /// game should be its subclass.
    /// </summary>
    public class GameObject
    {
        /// <summary>
        /// <variable name="ID"/> The unique ID of the game object
        /// <variable name="X"/> The x location of the game object
        /// <variable name="Y"/> The y location of the game object
        /// <variable name="ARGBColor"/> The color of the game object
        /// <variable name="Location"/> The location of the game object. It is based on the value of the
        ///                             "X" value and "Y" value--cannot set but can be get
        /// <variable name="Mass"/> The mass of the game object
        /// <variable name="Radius"/> The radius of the game object. It is calculated from the value of the "Mass"
        ///                           object--cannot set but can be get
        /// <variable name="Diameter"/> The diameter of the game object. It is calculated from the value of the
        ///                             "Radius" object--cannot set but can be get
        /// </summary>
        [JsonProperty("ID")]
        public long ID { get; set; }

        [JsonProperty("X")]
        public float X { get; set; }// => Location.X;
        [JsonProperty("Y")]
        public float Y { get; set; } //=> Location.Y;
        [JsonProperty("ARGBColor")]
        public int ARGBColor { get; set; }

        public Vector2 Location => new Vector2(X, Y);

        [JsonProperty("Mass")]
        public float Mass { get; set; }

        public float Radius => (float)Math.Sqrt(Mass / Math.PI);
        public float Diameter => Radius * 2;

        /// <summary>
        /// Constructor of Game Object class. There is not any initialized fields in it, since
        /// all the fields are from the server's and clients' communications.
        /// </summary>
        public GameObject() { 
            
        }
    }
}