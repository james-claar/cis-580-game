
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cis_580_game;

public abstract class Sprite : ISprite
{
    protected Resources _resources;

    protected bool _isInitialized;
    /// <summary>
    /// Whether this sprite has been initialized
    /// </summary>
    public bool IsInitialized => _isInitialized;

    /// <summary>
    /// Hitbox of this sprite
    /// </summary>
    public abstract IShape Hitbox {get;}

    /// <summary>
    /// The sprite's world border behavior
    /// </summary>
    public virtual WorldBorderBehavior WorldBorderBehavior {get; set;} = WorldBorderBehavior.ForceInside;

    /// <summary>
    /// Mass in kg
    /// </summary>
    public virtual float Mass {get; set;} = 1f;

    /// <summary>
    /// Position of this sprite
    /// </summary>
    public virtual Vector2 Position {get; set;} = Vector2.NaN;

    /// <summary>
    /// Velocity of this sprite
    /// </summary>
    public virtual Vector2 Velocity {get; set;} = Vector2.Zero;

    /// <summary>
    /// Acceleration of this sprite
    /// </summary>
    public virtual Vector2 Acceleration {get; set;} = Vector2.Zero;

    /// <summary>
    /// Angle of this sprite in radians, counterclockwise from +X axis
    /// </summary>
    public virtual float Angle {get; set;} = 0f;

    /// <summary>
    /// Angular velocity of this sprite
    /// </summary>
    public virtual float AngularVelocity {get; set;} = 0f;

    /// <summary>
    /// Angular acceleration of this sprite
    /// </summary>
    public virtual float AngularAcceleration {get; set;} = 0f;

    /// <summary>
    /// Drag formula
    /// </summary>
    public virtual Vector2 Drag => 0.0008f*(Velocity.AbsPos*Velocity) + 0.5f*Velocity;

    /// <summary>
    /// Angular drag formula
    /// </summary>
    public virtual float AngularDrag => 0.5f*(Math.Abs(AngularVelocity)*AngularVelocity) + 1f*AngularVelocity;

    /// <summary>
    /// Whether this sprite can take damage
    /// </summary>
    public virtual bool CanBeDamaged {get; set;} = false;

    /// <summary>
    /// Whether this sprite can be collided with
    /// </summary>
    public virtual bool AllowCollisions {get; set;} = true;

    /// <summary>
    /// Whether this sprite can be moved by external forces
    /// </summary>
    public virtual bool AllowExternalForces {get; set;} = true;

    /// <summary>
    /// Which team this sprite is aligned with
    /// </summary>
    public Team Team;

    /// <summary>
    /// Max health of this sprite
    /// </summary>
    public virtual int MaxHealth {get; set;} = 100;

    /// <summary>
    /// Health of this sprite
    /// </summary>
    public virtual int Health {get; set;} = 100;

    /// <summary>
    /// Health percentage from 0-100
    /// </summary>
    public float HealthPercentage => Math.Clamp(100f * (float)Health / (float)MaxHealth, 0f, 100f);

    /// <summary>
    /// Whether the health is zero
    /// </summary>
    public bool Dead => Health <= 0;

    /// <summary>
    /// Last timestamp this sprite took damage
    /// </summary>
    public TimeSpan LastDamagedTimestamp = TimeSpan.Zero;

    /// <summary>
    /// Triggered when taking damage through the Damage() function
    /// </summary>
    public event EventHandler<EventArgs> DamagedEvent;

    /// <summary>
    /// Triggered when Health drops to 0 from taking damage
    /// </summary>
    public event EventHandler<EventArgs> DeathEvent;

    public Sprite()
    {
        
    }

    public Sprite(Resources resources)
    {
        Initialize(resources);
    }

    /// <summary>
    /// Increase health to max.
    /// </summary>
    public virtual void Heal()
    {
        Health = MaxHealth;
    }

    /// <summary>
    /// Increase health by amount.
    /// </summary>
    /// <param name="amount">Amount to increase health by.</param>
    public virtual void Heal(int amount)
    {
        amount = MathHelper.Max(0, amount);
        Health = MathHelper.Clamp(Health + amount, 1, MaxHealth);
    }

    /// <summary>
    /// Drop health to 0 and trigger a death event
    /// </summary>
    public virtual void Kill()
    {
        Damage(Health, TimeSpan.Zero, ignoreInvincible: true);
    }

    /// <summary>
    /// Decrease health by amount and invoke a damage event. If health drops to 0, invoke a death event.
    /// </summary>
    /// <param name="amount"></param>
    /// <param name="timestamp"></param>
    /// <param name="ignoreInvincible"></param>
    public virtual void Damage(int amount, TimeSpan timestamp, bool ignoreInvincible = false)
    {
        if (Dead) return;
        if (!CanBeDamaged && !ignoreInvincible) return;
        LastDamagedTimestamp = timestamp;

        amount = MathHelper.Max(0, amount);
        Health = MathHelper.Clamp(Health - amount, 0, MaxHealth);

        DamagedEvent?.Invoke(this, EventArgs.Empty);
        if (Dead) DeathEvent?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Sets max health to a value. Without <paramref name="fullHeal"/>, increases/drops Health by the change in MaxHealth. Doesn't allow health to drop below 0.
    /// </summary>
    /// <param name="amount">Amount to set max health to</param>
    /// <param name="fullHeal">Fully heal after setting</param>
    public virtual void SetMaxHealth(int amount, bool fullHeal = false)
    {
        amount = MathHelper.Max(1, amount);
        int change = amount - MaxHealth;
        MaxHealth = MathHelper.Max(1, amount);
        Health = MathHelper.Clamp(Health + change, 1, MaxHealth);
        if (fullHeal) Heal();
    }

    /// <summary>
    /// Points this sprite at a position
    /// </summary>
    /// <param name="position">Position to point at</param>
    public void PointAt(Vector2 position)
    {
        Angle = Position.AnglePointingAt(position);
    }

    /// <summary>
    /// Sets the velocity to be along the forward/backward axis
    /// </summary>
    public void ForceVelocityForwardBackward()
    {
        Velocity = Velocity.GetRotatedOntoLine(Angle);
    }

    /// <summary>
    /// Gets the first possible position to aim at
    /// </summary>
    /// <param name="sourcePos">Source position</param>
    /// <param name="bulletSpeed">Speed of the projectile</param>
    /// <param name="intersectionPoint">Will be set to the intersection point on success, or Vector2.NaN on fail</param>
    /// <returns>A boolean representing whether we can hit the target</returns>
    public bool GetTargetLeadPosition(Vector2 sourcePos, float bulletSpeed, out Vector2 intersectionPoint, float linearEpsilon = 1e-9f)
    {
        // https://gamedev.stackexchange.com/a/25292
        Vector2 sourceToTarget = Position - sourcePos;

        float a = Velocity.LengthSquared() - bulletSpeed*bulletSpeed;
        float b = 2f * Vector2.Dot(Velocity, sourceToTarget);
        float c = sourceToTarget.LengthSquared();

        float t = 0f;
        if (MathF.Abs(a) > linearEpsilon)
        {
            // Need to solve quadratic equation for t
            float det = (b*b) - 4*a*c;
            if (det < 0)
            {
                intersectionPoint = Vector2.NaN;
                return false;
            }
            float p = -b / (2f * a);
            float q = (float)MathF.Sqrt(det) / (2f * a);
            float t1 = p - q;
            float t2 = p + q;
            if ((t2 < 0 || t1 < t2) && t1 >= 0)
            {
                t = t1;
            }
            else if (t2 >= 0)
            {
                t = t2;
            }
            else
            {
                intersectionPoint = Vector2.NaN;
                return false;
            }
        }
        else
        {
            // Need to solve approximately linear equation for t
            if (MathF.Abs(b) < linearEpsilon)
            {
                intersectionPoint = Vector2.NaN;
                return false;
            }
            t = -c/b;
        }
        intersectionPoint = Position + Velocity*t;
        return true;
    }

    public virtual void Initialize(Resources resources)
    {
        _resources = resources;
        Heal();
        _isInitialized = true;
    }

    public virtual void Update(GameTime gt)
    {
        if (!_isInitialized) return;

        float dt = (float)gt.ElapsedGameTime.TotalSeconds;
        Position += Velocity * dt;
        Velocity += (Acceleration - Drag) * dt;
        Angle += AngularVelocity * dt;
        AngularVelocity += (AngularAcceleration - AngularDrag) * dt;
    }

    public virtual void Draw(GameTime gt, SpriteBatch sb)
    {
        if (!_isInitialized) return;
    }

    public virtual void DrawHealthBar(GameTime gt, SpriteBatch sb)
    {
        if (!_isInitialized) return;

        if (Health >= MaxHealth || Health <= 0) return;

        float verticalOffset = _resources.Camera.Zoom * 150f;
        float width = _resources.Camera.Zoom * 300f * MaxHealth/50f;
        float height = _resources.Camera.Zoom * 50f;
        float border = _resources.Camera.Zoom * 3f;

        Vector2 virtualScreenPosition = _resources.Camera.GetVirtualPos(Position) - verticalOffset*Vector2.UnitY;

        RectangleF borderRect = new(
            virtualScreenPosition.X - 0.5f*width - border,
            virtualScreenPosition.Y - 0.5f*height - border,
            width + 2f*border,
            height + 2f*border
        );
        RectangleF barRect = new(
            virtualScreenPosition.X - 0.5f*width,
            virtualScreenPosition.Y - 0.5f*height,
            width * 0.01f * HealthPercentage,
            height
        );
        Color borderColor = Color.LightGray;
        Color barColor = Color.Green;

        sb.Draw(_resources.BlankTexture, borderRect, null, borderColor, 0f, Vector2.Zero, SpriteEffects.None, Layers.GuiObjectsBackground);
        sb.Draw(_resources.BlankTexture, barRect   , null, barColor,    0f, Vector2.Zero, SpriteEffects.None, Layers.GuiObjectsForeground);
    }

    bool ISprite.IsInitialized => _isInitialized;
    Vector2 ISprite.Position { get => Position; set => Position = value; }
    Vector2 ISprite.Velocity { get => Velocity; set => Velocity = value; }
    Vector2 ISprite.Acceleration { get => Acceleration; set => Acceleration = value; }
    float ISprite.Angle { get => Angle; set => Angle = value; }
    float ISprite.AngularVelocity { get => AngularVelocity; set => AngularVelocity = value; }
    float ISprite.AngularAcceleration { get => AngularAcceleration; set => AngularAcceleration = value; }
    bool ISprite.CanBeDamaged { get => CanBeDamaged; set => CanBeDamaged = value; }
    Team ISprite.Team { get => Team; set => Team = value; }
}
