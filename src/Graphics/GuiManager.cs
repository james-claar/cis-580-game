using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using System;

namespace cis_580_game;

/// <summary>
/// Main class for handling all GUI elements and interactions
/// </summary>
public class GuiManager
{
    private Resources _resources;
    private MainMenuScreen _mainMenuScreen;
    private DeathScreen _deathScreen;
    private WinScreen _winScreen;

    public GuiManager(Resources resources)
    {
        _resources = resources;

        _mainMenuScreen = new(resources);
        _deathScreen = new(resources);
        _winScreen = new(resources);
    }

    /// <summary>
    /// Loads all necessary content
    /// </summary>
    /// <param name="content">The ContentManager</param>
    public void LoadContent(ContentManager content)
    {
        _mainMenuScreen.LoadContent(content);
        _deathScreen.LoadContent(content);
        _winScreen.LoadContent(content);
    }

    /// <summary>
    /// Updates everything in the screen
    /// </summary>
    /// <param name="gt">The GameTime</param>
    public void Update(GameTime gt)
    {
        if (_resources.CurrentGameState == GameState.TitleScreen) _mainMenuScreen.Update(gt);
        if (_resources.CurrentGameState == GameState.Playing && _resources.PlayerShip.Dead) _deathScreen.Update(gt);
        if (_resources.CurrentGameState == GameState.Win) _winScreen.Update(gt);
    }

    /// <summary>
    /// Draws this screen
    /// </summary>
    /// <param name="gt">The GameTime</param>
    /// <param name="sb">The SpriteBatch to draw using</param>
    public void Draw(GameTime gt, SpriteBatch sb)
    {
        if (_resources.CurrentGameState == GameState.TitleScreen) _mainMenuScreen.Draw(gt, sb);
        if (_resources.CurrentGameState == GameState.Playing && _resources.PlayerShip.Dead) _deathScreen.Draw(gt, sb);
        if (_resources.CurrentGameState == GameState.Win) _winScreen.Draw(gt, sb);
    }
}
