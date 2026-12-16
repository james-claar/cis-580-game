
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cis_580_game;

public enum Team
{
    None = 0,
    Player = 1,
    Enemy = 2
}

public enum WorldBorderBehavior
{
    ForceInside = 0,
    Delete = 1
}

public interface ISprite
{
    /// <summary>
    /// Whether the sprite has been initialized
    /// </summary>
    public bool IsInitialized { get; }

    /// <summary>
    /// Mass of this sprite in kg
    /// </summary>
    public float Mass { get; set; }

    /// <summary>
    /// Position of this sprite
    /// </summary>
    public Vector2 Position { get; set; }

    /// <summary>
    /// Velocity of this sprite
    /// </summary>
    public Vector2 Velocity { get; set; }

    /// <summary>
    /// Acceleration of this sprite
    /// </summary>
    public Vector2 Acceleration { get; set; }

    /// <summary>
    /// Angle of this sprite in radians, counterclockwise from +X axis
    /// </summary>
    public float Angle  { get; set; }

    /// <summary>
    /// Angular velocity of this sprite
    /// </summary>
    public float AngularVelocity  { get; set; }

    /// <summary>
    /// Angular acceleration of this sprite
    /// </summary>
    public float AngularAcceleration  { get; set; }

    /// <summary>
    /// Drag formula
    /// </summary>
    public Vector2 Drag { get; }

    /// <summary>
    /// Angular drag formula
    /// </summary>
    public float AngularDrag { get; }

    /// <summary>
    /// Whether this sprite can take damage
    /// </summary>
    public bool CanBeDamaged { get; set; }

    /// <summary>
    /// Hitbox of this sprite
    /// </summary>
    public IShape Hitbox { get; }

    /// <summary>
    /// Behavior of sprite when touching the world border
    /// </summary>
    public WorldBorderBehavior WorldBorderBehavior { get; set; }

    /// <summary>
    /// Whether this object can be collided with
    /// </summary>
    public bool AllowCollisions { get; set; }

    /// <summary>
    /// Whether external forces have any effect on this object
    /// </summary>
    public bool AllowExternalForces { get; set; }

    /// <summary>
    /// Team this sprite is aligned with
    /// </summary>
    public Team Team { get; set; }

    /// <summary>
    /// Max health of this sprite
    /// </summary>
    public int MaxHealth { get; set; }

    /// <summary>
    /// Health of this sprite
    /// </summary>
    public int Health { get; set; }

    /// <summary>
    /// Health percentage from 0-100
    /// </summary>
    public float HealthPercentage { get; }

    /// <summary>
    /// Whether the health is zero
    /// </summary>
    public bool Dead { get; }

    /// <summary>
    /// Triggered when health decreases from damage
    /// </summary>
    public event EventHandler<EventArgs> DamagedEvent;

    /// <summary>
    /// Triggered when Health drops to 0
    /// </summary>
    public event EventHandler<EventArgs> DeathEvent;

    /// <summary>
    /// List of properties to be saved
    /// </summary>
    static string[] SavedProperties;

    /// <summary>
    /// Set internal resources reference to resources.
    /// </summary>
    /// <param name="resources"></param>
    public void Initialize(Resources resources);

    /// <summary>
    /// Increase health to full
    /// </summary>
    public void Heal();

    /// <summary>
    /// Increase health by amount.
    /// </summary>
    /// <param name="amount">Amount to increase health by.</param>
    public void Heal(int amount);

    /// <summary>
    /// Decrease health to 0, and trigger a death event.
    /// </summary>
    public void Kill();


    /// <summary>
    /// Decrease health by amount and invoke a damage event. If health drops to 0, invoke a death event.
    /// </summary>
    /// <param name="amount"></param>
    /// <param name="timestamp"></param>
    /// <param name="ignoreInvincible"></param>
    public void Damage(int amount, TimeSpan timestamp, bool ignoreInvincible = false);

    /// <summary>
    /// Sets max health to a value. Without <paramref name="fullHeal"/>, increases/drops Health by the change in MaxHealth. Doesn't allow health to drop below 0.
    /// </summary>
    /// <param name="amount">Amount to set max health to</param>
    /// <param name="fullHeal">Fully heal after setting</param>
    public void SetMaxHealth(int amount, bool fullHeal = false);

    /// <summary>
    /// Points this sprite at a position
    /// </summary>
    /// <param name="position">Position to point at</param>
    public void PointAt(Vector2 position);

    /// <summary>
    /// Sets the velocity to be along the forward/backward axis
    /// </summary>
    public void ForceVelocityForwardBackward();

    /// <summary>
    /// Gets the first possible position to aim at
    /// </summary>
    /// <param name="sourcePos">Source position</param>
    /// <param name="bulletSpeed">Speed of the projectile</param>
    /// <param name="intersectionPoint">Will be set to the intersection point on success, or Vector2.NaN on fail</param>
    /// <returns>A boolean representing whether we can hit the target</returns>
    public bool GetTargetLeadPosition(Vector2 sourcePos, float bulletSpeed, out Vector2 intersectionPoint, float linearEpsilon = 1e-9f);

    /// <summary>
    /// Updates this sprite
    /// </summary>
    /// <param name="gt">The GameTime</param>
    public void Update(GameTime gt);

    /// <summary>
    /// Draws this sprite
    /// </summary>
    /// <param name="gt">The GameTime</param>
    /// <param name="sb">The SpriteBatch to draw using</param>
    public void Draw(GameTime gt, SpriteBatch sb);

    /// <summary>
    /// Draws this sprite's health bar
    /// </summary>
    /// <param name="gt">The GameTime</param>
    /// <param name="sb">The SpriteBatch to draw using</param>
    public void DrawHealthBar(GameTime gt, SpriteBatch sb);
}
