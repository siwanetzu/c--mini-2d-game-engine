using System;
using SFML.Graphics;
using SFML.Window;
using SFML.System;

namespace GameEngine.Examples
{
    /// <summary>
    /// Example game that demonstrates how to extend the base Game class
    /// This shows the basic structure for creating games with the engine
    /// </summary>
    internal class SimpleGame : Game
    {
        private SFML.Graphics.CircleShape? player;
        private SFML.System.Vector2f playerPosition;
        private float playerSpeed = 200f; // pixels per second
        
        public SimpleGame() : base()
        {
            // Constructor - base Game class handles engine initialization
        }
        
        public override void Initialize()
        {
            base.Initialize();
            
            // Initialize game objects
            player = new SFML.Graphics.CircleShape(25f)
            {
                FillColor = SFML.Graphics.Color.Red,
                Origin = new SFML.System.Vector2f(25f, 25f) // Center the origin
            };
            
            playerPosition = new SFML.System.Vector2f(400f, 300f); // Center of 800x600 window
            player.Position = playerPosition;
            
            Console.WriteLine("SimpleGame initialized! Use WASD keys to move the red circle.");
        }
        
        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);
            
            // Update game logic here
            // For now, just update player position based on input
            player.Position = playerPosition;
        }
        
        public override void Render(SFML.Graphics.RenderWindow window)
        {
            base.Render(window);
            
            // Render game objects
            if (player != null)
            {
                window.Draw(player);
            }
        }
        
        public override void HandleInput(SFML.Window.KeyEventArgs e)
        {
            base.HandleInput(e);
            
            // Handle game-specific input
            float moveDistance = playerSpeed * 0.016f; // Assuming ~60 FPS
            
            switch (e.Code)
            {
                case Keyboard.Key.W:
                case Keyboard.Key.Up:
                    playerPosition.Y -= moveDistance;
                    break;
                case Keyboard.Key.S:
                case Keyboard.Key.Down:
                    playerPosition.Y += moveDistance;
                    break;
                case Keyboard.Key.A:
                case Keyboard.Key.Left:
                    playerPosition.X -= moveDistance;
                    break;
                case Keyboard.Key.D:
                case Keyboard.Key.Right:
                    playerPosition.X += moveDistance;
                    break;
            }
            
            // Keep player within window bounds
            playerPosition.X = Math.Max(25f, Math.Min(775f, playerPosition.X));
            playerPosition.Y = Math.Max(25f, Math.Min(575f, playerPosition.Y));
        }
        
        public override void Cleanup()
        {
            base.Cleanup();
            
            // Clean up game resources
            player?.Dispose();
            Console.WriteLine("SimpleGame cleanup completed.");
        }
    }
}
