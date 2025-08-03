# Mini 2D Game Engine

A simple 2D game engine built with C# and SFML.NET.

## Features

- **Core Game Engine**: Basic game loop with update and render cycles
- **GameObject System**: Base class for all game objects with position, velocity, rotation, and scale
- **Scene Management**: Organize and manage collections of game objects
- **Sprite Rendering**: Support for texture-based sprites with transformations
- **Event Handling**: Window and keyboard event management

## Project Structure

```
GameEngine/
├── Engine/
│   ├── GameEngine.cs     # Core game engine class
│   ├── GameObject.cs     # Base game object class
│   ├── SpriteObject.cs   # Sprite-based game object
│   └── Scene.cs          # Scene management
├── Program.cs            # Entry point and example game
└── GameEngine.csproj     # Project file with SFML.NET dependency
```

## Getting Started

### Prerequisites

- .NET 9.0 or later
- SFML.NET (automatically installed via NuGet)

### Running the Engine

```bash
cd GameEngine
dotnet run
```

This will launch a test window with an animated green circle demonstrating the engine's capabilities.

### Controls

- **Escape**: Close the application
- **X button**: Close the application

## Building Your Own Game

1. Create a class that inherits from `GameEngine.Engine.GameEngine`
2. Override the `Update(float deltaTime)` method for game logic
3. Override the `Render(RenderWindow window)` method for custom rendering
4. Create `GameObject` instances and add them to a `Scene`
5. Call `Run()` to start the game loop

## Example

```csharp
public class MyGame : GameEngine.Engine.GameEngine
{
    private Scene scene;
    
    public MyGame() : base(800, 600, "My Game")
    {
        scene = new Scene("Main Scene");
        // Add game objects to scene
    }
    
    protected override void Update(float deltaTime)
    {
        scene.Update(deltaTime);
    }
    
    protected override void Render(RenderWindow window)
    {
        scene.Render(window);
    }
}
```

## Next Steps

- Add input management system
- Implement collision detection
- Add audio support
- Create asset management system
- Add animation system
- Implement physics integration
