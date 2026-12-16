
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;

namespace cis_580_game;

public class SpritePool
{
    private Resources _resources;

    [JsonProperty]
    public List<Projectile> ProjectilePool = [];

    [JsonProperty]
    public List<ISprite> NonProjectilePool = [];

    [JsonIgnore]
    protected List<ISprite> SpritesPendingRemoval = [];

    [JsonIgnore]
    protected IEnumerable<ISprite> _playerIfExists => _resources is not null && _resources.PlayerShip is not null ? [_resources.PlayerShip] : Array.Empty<ISprite>();

    /// <summary>
    /// An enumerator for every sprite
    /// </summary>
    [JsonIgnore]
    public IEnumerable<ISprite> AllSprites =>
    [
        ..AllSpritesNonPlayer,
        .._playerIfExists
    ];

    /// <summary>
    /// An enumerator for every sprite that isn't the player
    /// </summary>
    [JsonIgnore]
    public IEnumerable<ISprite> AllSpritesNonPlayer =>
    [
        ..ProjectilePool,
        ..NonProjectilePool
    ];

    /// <summary>
    /// All sprites that aren't projectiles
    /// </summary>
    [JsonIgnore]
    public IEnumerable<ISprite> AllSpritesNonProjectile =>
    [
        ..NonProjectilePool,
        .._playerIfExists
    ];

    public SpritePool(Resources resources)
    {
        Initialize(resources);
    }

    public void Initialize(Resources resources)
    {
        _resources = resources;

        // Ensure any existing sprites (loaded) are initialized
        foreach (ISprite sprite in AllSprites) sprite.Initialize(resources);
    }

    public void Add(params ISprite[] sprites)
    {
        foreach (ISprite sprite in sprites)
        {
            sprite.DeathEvent += HandleEvent_SpriteDeath;
            switch(sprite)
            {
                case Projectile p:
                    ProjectilePool.Add(p);
                    break;
                case PlayerShip p:
                    // PlayerShip is special, auto-added by this class
                    break;
                default:
                    NonProjectilePool.Add(sprite);
                    break;
            }
        }
    }

    public void QueueRemove(params ISprite[] sprites)
    {
        SpritesPendingRemoval.AddRange(sprites);
    }

    public void RemoveQueued()
    {
        foreach (ISprite sprite in SpritesPendingRemoval) Remove(sprite);
        SpritesPendingRemoval.Clear();
    }

    protected void Remove(params ISprite[] sprites)
    {
        foreach (ISprite sprite in sprites)
        {
            switch(sprite)
            {
                case Projectile p:
                    ProjectilePool.Remove(p);
                    break;
                case PlayerShip p:
                    // PlayerShip is special, auto-added by this class
                    break;
                default:
                    NonProjectilePool.Remove(sprite);
                    break;
            }
        }
    }

    public void Clear()
    {
        SpritesPendingRemoval.Clear();
        ProjectilePool.Clear();
        NonProjectilePool.Clear();
    }

    /// <summary>
    /// Checks all sprites for collisions. Currently only handles collisions between projectiles and non-projectiles.
    /// </summary>
    /// <param name="gt"></param>
    public void HandleAllCollisions(GameTime gt)
    {
        TimeSpan timestamp = gt.TotalGameTime;
        List<ISprite> AllSpritesList = [..AllSprites];
        //HashSet<int> destroyedProjectileIndices = [];
        foreach ((int, int) possibleCollision in CollisionHelper.FastAABBPreCheck([..AllSpritesList.Select(s => s.Hitbox.AABB)]))
        {
            // if (destroyedProjectileIndices.Contains(possibleCollision.Item1) || destroyedProjectileIndices.Contains(possibleCollision.Item2)) return;

            // Handle projectile-sprite collisions
            ISprite sprite1 = AllSpritesList[possibleCollision.Item1];
            ISprite sprite2 = AllSpritesList[possibleCollision.Item2];
            if (sprite1.Team == sprite2.Team) continue;
            bool p1 = sprite1 is Projectile;
            bool p2 = sprite2 is Projectile;
            if (p1 && p2) continue;
            if (p1 != p2)
            {
                Projectile p = p1 ? (Projectile)sprite1 : (Projectile)sprite2;
                ISprite other = p1 ? sprite2 : sprite1;

                //destroyedProjectileIndices.Add(p1 ? possibleCollision.Item1 : possibleCollision.Item2);

                if (CollisionHelper.Collides(p.Hitbox, other.Hitbox))
                {
                    other.Damage(p.ProjectileDamage, timestamp);
                    Remove(p);
                    RemoveQueued();
                }
            }

            // Handle ship-structure collisions
            bool s1 = sprite1 is PlayerShip;
            bool s2 = sprite2 is PlayerShip;
            bool t1 = sprite1 is TileableStructure;
            bool t2 = sprite2 is TileableStructure;
            if (!(s1 && t2 || s2 && t1)) continue;

            PlayerShip ship = s1 ? (PlayerShip)sprite1 : (PlayerShip)sprite2;
            TileableStructure structure = t1 ? (TileableStructure)sprite1 : (TileableStructure)sprite2;

            if (CollisionHelper.Collides(ship.Hitbox, structure.Hitbox))
            {
                ship.Velocity = Vector2.FromPolar(ship.Velocity.Length(), (ship.Position - structure.Position).Angle);
            }
        }
    }

    public void Update(GameTime gt)
    {
        foreach (ISprite sprite in AllSprites)
        {
            if (MathF.Max(MathF.Abs(sprite.Position.X), MathF.Abs(sprite.Position.Y)) >= _resources.WorldBorderRadius)
            {
                bool processSprite = true;
                switch(sprite.WorldBorderBehavior)
                {
                    case WorldBorderBehavior.Delete:
                        QueueRemove(sprite);
                        processSprite = false;
                        break;
                    case WorldBorderBehavior.ForceInside:
                        // Project sprite position onto world border and point velocity towards origin
                        sprite.Position = Vector2.FromPolar(_resources.WorldBorderRadius, sprite.Position.Angle);
                        sprite.Velocity = Vector2.FromPolar(sprite.Velocity.Length(), (-sprite.Position).Angle);
                        break;
                }
                if (!processSprite) continue;
            }
            sprite.Update(gt);
        }

        RemoveQueued();

        HandleAllCollisions(gt);

        RemoveQueued();
    }

    public void Draw(GameTime gt, SpriteBatch sb)
    {
        foreach (ISprite sprite in AllSprites) sprite.Draw(gt, sb);
    }

    public void DrawHealthBars(GameTime gt, SpriteBatch sb)
    {
        foreach (ISprite sprite in AllSprites) sprite.DrawHealthBar(gt, sb);
    }

    public void HandleEvent_SpriteDeath(object sender, EventArgs e)
    {
        if (sender is ISprite sprite)
        {
            QueueRemove(sprite);
            _resources.Explosions.PlaceExplosion(sprite.Position);
        }
    }
}

