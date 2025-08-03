using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SFML.Window;
using SFML.Graphics;
using SFML.System;

namespace GameEngine.Engine
{
    internal class Engine
    {
        // Height and width of the window
        public uint height = 800;
        public uint width = 800;

        //window title
        public string title = "Game Engine";

        //window colour
        public SFML.Graphics.Color windowColor = SFML.Graphics.Color.Black;

        //window renderer
        public static RenderWindow window = null!;
        
        // View for maintaining consistent rendering
        private SFML.Graphics.View gameView = null!;
        
        // Rectangle position for movement
        private SFML.System.Vector2f rectanglePosition = new SFML.System.Vector2f(100, 100);
        private float moveSpeed = 200.0f; // pixels per second

        public Engine(uint height, uint width, string title, SFML.Graphics.Color windowColor)
        {
            this.height = height;
            this.width = width;
            this.title = title;
            this.windowColor = windowColor;

            window = new RenderWindow(new VideoMode(width, height), title, Styles.Resize | Styles.Close);  
            window.SetVerticalSyncEnabled(true);
            window.SetFramerateLimit(60);
            window.KeyPressed += App_KeyPressed;
            window.KeyReleased += App_KeyReleased;
            window.Closed += App_Closed;
            window.Resized += App_Resized;
            
            // Initialize the game view with the original window size
            gameView = new SFML.Graphics.View(new SFML.Graphics.FloatRect(0, 0, width, height));
            window.SetView(gameView);
            
            GameLoop();
        }

        private void App_Resized (object? sender, SizeEventArgs e)
        {
            // Handle window resize - maintain aspect ratio and consistent object sizes
            Console.WriteLine($"Window resized to: {e.Width}x{e.Height}");
            
            // Update the view to maintain the original aspect ratio and size
            // This keeps objects the same size regardless of window size
            gameView = new SFML.Graphics.View(new SFML.Graphics.FloatRect(0, 0, width, height));
            window.SetView(gameView);
        }

        private void App_Closed (object? sender, EventArgs e)
        {
            // Close the window when the close button is clicked
            window.Close();
        }

        private void App_KeyReleased (object? sender, KeyEventArgs e)
        {
            // Handle key release events
            Console.WriteLine($"Key released: {e.Code}");
        }

        private void App_KeyPressed (object? sender, KeyEventArgs e)
        {
            // Handle key press events
            Console.WriteLine($"Key pressed: {e.Code}");
            
            // Close window when Escape is pressed
            if (e.Code == SFML.Window.Keyboard.Key.Escape)
            {
                window.Close();
            }
         }

         void GameLoop()
         {
            SFML.System.Clock clock = new SFML.System.Clock();
            
            while (window.IsOpen)
            {
                float deltaTime = clock.Restart().AsSeconds();
                
                window.DispatchEvents();
                
                // Handle input for movement
                HandleMovementInput(deltaTime);
                
                window.Clear(windowColor);

                // Create and draw the movable rectangle
                RectangleShape shape = new RectangleShape(new SFML.System.Vector2f(100, 100));
                shape.Position = rectanglePosition;
                shape.FillColor = SFML.Graphics.Color.Red;
                window.Draw(shape);
                
                window.Display();
            }
         }
         
         private void HandleMovementInput(float deltaTime)
         {
            float moveDistance = moveSpeed * deltaTime;
            
            // WASD movement
            if (SFML.Window.Keyboard.IsKeyPressed(SFML.Window.Keyboard.Key.W) || 
                SFML.Window.Keyboard.IsKeyPressed(SFML.Window.Keyboard.Key.Up))
            {
                rectanglePosition.Y -= moveDistance;
            }
            if (SFML.Window.Keyboard.IsKeyPressed(SFML.Window.Keyboard.Key.S) || 
                SFML.Window.Keyboard.IsKeyPressed(SFML.Window.Keyboard.Key.Down))
            {
                rectanglePosition.Y += moveDistance;
            }
            if (SFML.Window.Keyboard.IsKeyPressed(SFML.Window.Keyboard.Key.A) || 
                SFML.Window.Keyboard.IsKeyPressed(SFML.Window.Keyboard.Key.Left))
            {
                rectanglePosition.X -= moveDistance;
            }
            if (SFML.Window.Keyboard.IsKeyPressed(SFML.Window.Keyboard.Key.D) || 
                SFML.Window.Keyboard.IsKeyPressed(SFML.Window.Keyboard.Key.Right))
            {
                rectanglePosition.X += moveDistance;
            }
            
            // Keep rectangle within window bounds
            if (rectanglePosition.X < 0) rectanglePosition.X = 0;
            if (rectanglePosition.Y < 0) rectanglePosition.Y = 0;
            if (rectanglePosition.X > width - 100) rectanglePosition.X = width - 100;
            if (rectanglePosition.Y > height - 100) rectanglePosition.Y = height - 100;
         }

    }
}