using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace cis_580_game;

/// <summary>
/// Main class for handling all GUI elements and interactions
/// </summary>
public class DeathScreen
{
    private Resources _resources;

    public DeathScreen(Resources resources)
    {
        _resources = resources;
    }

    public List<MenuButton> ClickableButtons = [];


    private bool _visible = true;
    public bool Visible
    {
        get => _visible;
        set
        {
            _visible = value;
            foreach (MenuButton button in ClickableButtons) button.Visible = value;
        }
    }

    /// <summary>
    /// Loads all necessary content
    /// </summary>
    /// <param name="content">The ContentManager</param>
    public void LoadContent(ContentManager content)
    {
        MenuButton restartButton     = new(_resources, new Vector2(VirtualScreen.HorizontalCenter, 500+0*200), 600, 150, "Restart",     _resources.ArialFont, GameColors.ButtonTextColor, _resources.MenuButtonTexture, HorizontalAlignment.Center, Alignment.TrueCentered);
        MenuButton exitButton     = new(_resources, new Vector2(VirtualScreen.HorizontalCenter, 500+1*200), 600, 150, "Exit",     _resources.ArialFont, GameColors.ButtonTextColor, _resources.MenuButtonTexture, HorizontalAlignment.Center, Alignment.TrueCentered);

        ClickableButtons.AddRange(
            restartButton,
            exitButton
        );

        foreach (MenuButton button in ClickableButtons) button.LoadContent(content);

        restartButton.ClickEvent += HandleRestartButtonClick;
        exitButton.ClickEvent += HandleExitButtonClick;

        Visible = true;
    }

    /// <summary>
    /// Updates everything in the screen
    /// </summary>
    /// <param name="gt">The GameTime</param>
    public void Update(GameTime gt)
    {
        foreach (MenuButton button in ClickableButtons) button.Update(gt);
    }

    /// <summary>
    /// Draws this screen
    /// </summary>
    /// <param name="sb">SpriteBatch to draw using</param>
    /// <param name="gt">The GameTime</param>
    public void Draw(GameTime gt, SpriteBatch sb)
    {
        sb.DrawString(_resources.ArialFont, "You have died. Try again?", new Vector2(1330, 200), Color.White, 0f, Vector2.Zero, 1.5f*Vector2.One, SpriteEffects.None, Layers.GuiObjectsForeground);
        foreach (MenuButton button in ClickableButtons) button.Draw(gt, sb);
    }

    public void HandleRestartButtonClick(object sender, EventArgs e)
    {
        if (_resources.CurrentGameState != GameState.Playing || !_resources.PlayerShip.Dead) return;
        _resources.CurrentGameState = GameState.Playing;

        _resources.ResetGame();
    }

    public void HandleExitButtonClick(object sender, EventArgs e)
    {
        if (_resources.CurrentGameState != GameState.Playing || !_resources.PlayerShip.Dead) return;
        _resources.Game.Exit();
    }
}
