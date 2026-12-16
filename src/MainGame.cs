using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace cis_580_game;

public class MainGame : Game
{
    private Resources _resources;
    private GuiManager _guiManager;
    private MusicManager _musicManager;
    private List<Vector2> _starPositions = [];

    public int RemainingStructures = int.MaxValue;

    public MainGame()
    {
        _resources = new(this)
        {
            Graphics = new GraphicsDeviceManager(this)
            {
                PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width,
                PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height,
                SynchronizeWithVerticalRetrace = true
            }
        };
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
    }

    protected override void Initialize()
    {
        _guiManager = new(_resources);
        _musicManager = new(_resources);

        // Generate stars

        int spacing = 200;
        for (int i = -(int)_resources.WorldBorderRadius; i < _resources.WorldBorderRadius; i += spacing)
        {
            for (int j = -(int)_resources.WorldBorderRadius; j < _resources.WorldBorderRadius; j += spacing)
            {
                _starPositions.Add(new((float)i + _resources.RNG.NextSingle()*spacing, (float)j + _resources.RNG.NextSingle()*spacing));
            }
        }

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _resources.BaseRenderer = new(GraphicsDevice);
        _resources.GuiRenderer = new(GraphicsDevice);
        _resources.GameplayRenderer = new(GraphicsDevice);

        _resources.VirtualScreen = new(_resources);
        _resources.Camera = new(_resources);

        _resources.LoadContent(Content);
        _guiManager.LoadContent(Content);
        _musicManager.LoadContent(Content);
    }

    protected override void Update(GameTime gameTime)
    {
        // Allow user to exit using buttons
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
        {
            Exit();
        }

        RemainingStructures = _resources.TileableStructureManager.NumCores();

        if (_resources.CurrentGameState == GameState.Playing && RemainingStructures == 0) _resources.CurrentGameState = GameState.Win;

        _resources.Update(gameTime);
        _resources.Input.Update(gameTime);
        _guiManager.Update(gameTime);


        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(GameColors.BackgroundColor);

        if (!_resources.IsLoaded)
        {
            base.Draw(gameTime);
            return;
        }

        // Update input when drawing, instead of game tick

        // Update camera position
        Matrix nextInvertedRelativeTransformationMatrix = Matrix.Invert(_resources.Camera.GetRelativeTransformationMatrix(_resources.PlayerShip.Angle - MathHelper.PiOver2, _resources.Camera.Zoom));
        Vector2 newCameraPosition =
            _resources.PlayerShip.Position
            + Vector2.Transform(new(0f, -0.2f*VirtualScreen.Height), nextInvertedRelativeTransformationMatrix)
            // + 0.3f * _resources.PlayerShip.Velocity
            // + 0.25f * Vector2.Transform(_resources.Input.VirtualMousePosition - VirtualScreen.Center, nextInvertedRelativeTransformationMatrix)
        ;
        _resources.Camera.SetCameraPosition(newCameraPosition, _resources.PlayerShip.Angle - MathHelper.PiOver2, _resources.Camera.Zoom);
        _resources.Input.UpdateMousePosition();


        // Gameplay layer: background
        _resources.GameplayRenderer.Begin(SpriteSortMode.Deferred, samplerState: SamplerState.LinearWrap, transformMatrix: _resources.Camera.TransformationMatrix, rasterizerState: RasterizerState.CullClockwise, blendState: BlendState.AlphaBlend);
        if (_resources.CurrentGameState == GameState.Playing)
        {
            int radius = 4;
            foreach (Vector2 starPosition in _starPositions)
            {
                float twinkleBrightness = _resources.RNG.NextSingle(0.7f, 1f);
                _resources.GameplayRenderer.DrawFilledRectangle(new RectangleF(starPosition.X-(radius-1),starPosition.Y-(radius-1),2*(radius-1)+1,2*(radius-1)+1), Color.White * twinkleBrightness, Layers.GameplayStructures);
            }
        }

        _resources.GameplayRenderer.End();

        // Gameplay layer: foreground
        _resources.GameplayRenderer.Begin(SpriteSortMode.Deferred, samplerState: SamplerState.PointClamp, transformMatrix: _resources.Camera.TransformationMatrix, rasterizerState: RasterizerState.CullClockwise, blendState: BlendState.AlphaBlend);

        if (_resources.CurrentGameState == GameState.Playing)
        {
            // Debug: Render mouse cursor
            RectangleF mouseCursor = new(_resources.Input.GameWorldMousePosition.X - 10f, _resources.Input.GameWorldMousePosition.Y - 10f, 20f, 20f);
            _resources.GameplayRenderer.DrawFilledRectangle(mouseCursor, Color.Yellow, _resources.Camera.Angle, Vector2.Zero, Layers.ForcedFront);

            _resources.SpritePool.Draw(gameTime, _resources.GameplayRenderer);

            _resources.Explosions.Draw(gameTime, _resources.GameplayRenderer);
        }

        _resources.GameplayRenderer.End();

        // GUI layer
        _resources.GuiRenderer.Begin(SpriteSortMode.BackToFront, samplerState: SamplerState.PointClamp, transformMatrix: _resources.VirtualScreen.TransformationMatrix);

        _guiManager.Draw(gameTime, _resources.GuiRenderer);

        if (_resources.CurrentGameState == GameState.Playing)
        {
            _resources.SpritePool.DrawHealthBars(gameTime, _resources.GuiRenderer);

            _resources.GuiRenderer.DrawStringInBoxVirtualScreen(_resources.ArialFont, "WASD/Arrows to move", Color.CornflowerBlue, 1f, SpriteEffects.None, Layers.ForcedFront, new(15f, 0f, 1000f, 100f), Alignment.Default, 0f);
            _resources.GuiRenderer.DrawStringInBoxVirtualScreen(_resources.ArialFont, "Scroll Wheel to zoom", Color.CornflowerBlue, 1f, SpriteEffects.None, Layers.ForcedFront, new(15f, 100f, 1000f, 100f), Alignment.Default, 0f);
            _resources.GuiRenderer.DrawStringInBoxVirtualScreen(_resources.ArialFont, "Left click to shoot", Color.CornflowerBlue, 1f, SpriteEffects.None, Layers.ForcedFront, new(15f, 200f, 1000f, 100f), Alignment.Default, 0f);
            _resources.GuiRenderer.DrawStringInBoxVirtualScreen(_resources.ArialFont, "Objective: Destroy all enemy structures.", Color.White, 1f, SpriteEffects.None, Layers.ForcedFront, new(0f, 0f, VirtualScreen.Width - 15f, 100f), new Alignment(HorizontalAlignment.Right), 0f);
            _resources.GuiRenderer.DrawStringInBoxVirtualScreen(_resources.ArialFont, "Remaining Structures: " + RemainingStructures, Color.White, 1f, SpriteEffects.None, Layers.ForcedFront, new(0f, 100f, VirtualScreen.Width - 15f, 100f), new Alignment(HorizontalAlignment.Right), 0f);
        }

        _resources.GuiRenderer.End();


        // Front layer (border bars)
        _resources.BaseRenderer.Begin(SpriteSortMode.BackToFront, samplerState: SamplerState.PointClamp);

        _resources.VirtualScreen.DrawBorderBars(gameTime, _resources.BaseRenderer);

        _resources.BaseRenderer.End();


        base.Draw(gameTime);
    }
}
