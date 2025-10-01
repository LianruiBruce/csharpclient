using AgarioModels;

/// <summary>
/// Author: Lianrui geng
/// Date: 04/12/2023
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
/// File Contents:This file contains the WorldPanel class which is responsible for drawing the game 
/// world elements such as players and food on the screen. It converts the world coordinates
/// to screen coordinates and renders them on a canvas with specified colors.
/// 
/// </summary>
namespace ClientGUI
{
    /// <summary>
    /// the WorldPanel class which is responsible for drawing the game 
    /// world elements such as players and food on the screen.
    /// </summary>
    public class WorldPanel : IDrawable
    {
        // Zoom factor for the view
        public float zoom = 1;
        // Width and height of the WorldPanel
        public readonly float Width = 500;
        public readonly float Height = 500;
        // Reference to the game world and graphics view
        private readonly World world;
        private readonly GraphicsView gv;

        /// <summary>
        /// Initializes a new instance of the WorldPanel class.
        /// </summary>
        /// <param name="world">The game world to be drawn.</param>
        /// <param name="gv">The graphics view used for rendering.</param>
        public WorldPanel(World world, GraphicsView gv)
        {
            this.world = world;
            this.gv = gv;
        }

        /// <summary>
        /// Converts world coordinates to screen coordinates for drawing.
        /// </summary>
        /// <param name="world_x">The x-coordinate in the game world.</param>
        /// <param name="world_y">The y-coordinate in the game world.</param>
        /// <param name="world_r">The radius of an object in the game world.</param>
        /// <param name="center_x">The x-coordinate of the center of the screen.</param>
        /// <param name="center_y">The y-coordinate of the center of the screen.</param>
        /// <param name="screen_x">Output x-coordinate on the screen.</param>
        /// <param name="screen_y">Output y-coordinate on the screen.</param>
        /// <param name="screen_r">Output radius on the screen.</param>
        private void convert_from_world_to_screen(
        in float world_x, in float world_y, in float world_r, in float center_x, in float center_y,
        out float screen_x, out float screen_y, out float screen_r)
        {
            screen_x = (world_x - center_x) * zoom + this.Width / 2;
            screen_y = (world_y - center_y) * zoom + this.Height / 2;
            screen_r = (world_r * zoom);
        }

        /// <summary>
        /// Draws the game world elements (players and food) on the screen.
        /// </summary>
        /// <param name="canvas">The canvas used for drawing.</param>
        /// <param name="dirtyRect">The area of the screen that needs to be redrawn.</param>
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            // reset the canvas
            canvas.ResetState();
            // Set the background color and draw the background
            canvas.FillColor = Colors.WhiteSmoke;
            canvas.FillRectangle(0, 0, Width, Height);
            lock (world)
            {
                float centerx = 0.0F;
                float centery = 0.0F;

                // Determine the center of the view based on the player's position
                if (world.players.ContainsKey(world.world_PlayerID))
                {
                    centerx = world.players[world.world_PlayerID].X;
                    centery = world.players[world.world_PlayerID].Y;
                }

                // Draw each player in the world
                foreach (var player in world.players.Values)
                {
                    float x;
                    float y;
                    float r;
                    // Calculate screen position and size for the current player
                    if (player.ID == world.world_PlayerID)
                    {
                        x = this.Width / 2;
                        y = this.Height / 2;
                        r = zoom * player.Radius;
                    }
                    else {
                        convert_from_world_to_screen(player.X, player.Y, player.Radius, centerx,centery, out x, out y, out r);
                    }

                    // Convert player's color from ARGB to a Color object
                    int argb = player.ARGBColor;
                    Color playerColor = Color.FromRgba((argb >> 16) & 0xFF, (argb >> 8) & 0xFF, argb & 0xFF, (argb >> 24) & 0xFF);

                    // Set fill and stroke colors, and draw the player's circle
                    canvas.FillColor = playerColor;
                    canvas.StrokeColor = Colors.Black;
                    canvas.DrawCircle(x, y, r);
                    canvas.FillCircle(x, y, r);
                }
                // Draw each food item in the world
                foreach (var food in world.foods.Values)
                { 
                    // Calculate screen position and size for the current food item
                    convert_from_world_to_screen(food.X, food.Y, food.Radius, centerx, centery, out float x, out float y, out float r);
                    int argb = food.ARGBColor;
                    Color foodColor = Color.FromRgba((argb >> 16) & 0xFF, (argb >> 8) & 0xFF, argb & 0xFF, (argb >> 24) & 0xFF);
                    
                    // Set fill and stroke colors, and draw the food's circle
                    canvas.FillColor = foodColor;
                    canvas.StrokeColor = Colors.Black;
                    canvas.DrawCircle(x, y, r);
                    canvas.FillCircle(x, y, r);
                }
            }
            // Refresh the graphics view
            gv.Invalidate();
        }
    }
}
