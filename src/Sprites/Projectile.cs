
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cis_580_game;

public class Projectile : Sprite
{
    AnimatedTile Tile;

    TimeSpan ShootAnimationLength = new(0,0,0,0,500);

    static float DefaultScale = 4f;

    bool FirstDrawn = false;

    protected Circle _hitbox = new(Vector2.Zero, 5f*DefaultScale);

    public override IShape Hitbox => _hitbox;

    public override WorldBorderBehavior WorldBorderBehavior => WorldBorderBehavior.Delete;

    public override Vector2 Drag => Vector2.Zero;

    /// <summary>
    /// Amount of damage per hit
    /// </summary>
    public int ProjectileDamage = 10;

    public float MaxDistance = 5000f;

    public float TextureAngleOffset = MathHelper.PiOver2;

    public bool Special = false;

    private Vector2 _startLocation = Vector2.NaN;


    private bool _hasFirstUpdated = false;

    public Projectile()
    {

    }

    public override void Initialize(Resources resources)
    {
        base.Initialize(resources);

        Tile = new(_resources, _resources.MainShipProjectiles[0], [true], [ShootAnimationLength]);
    }

    public override void Update(GameTime gt)
    {
        if (!_isInitialized) return;

        if (!_hasFirstUpdated)
        {
            _startLocation = Position;
            _hasFirstUpdated = true;
        }

        base.Update(gt);

        if ((Position - _startLocation).LengthSquared() > MaxDistance*MaxDistance) _resources.SpritePool.QueueRemove(this);

        _hitbox.Center = Position;
    }

    public override void Draw(GameTime gt, SpriteBatch sb)
    {
        if (!_isInitialized) return;

        if (!FirstDrawn)
        {
            Tile.Play(0, gt);
            FirstDrawn = true;
        }
        Tile.Draw(sb, gt, Position, Color.White, Angle + TextureAngleOffset, DefaultScale, SpriteEffects.None, Layers.GameplayStructures);
    }
}
