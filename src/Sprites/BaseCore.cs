
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cis_580_game;

public class BaseCore : Wall
{
    public static readonly float GearRotationsPerSecond = 2;

    public float GearTextureSizeMultiplier = 0.6f * TileableStructureManager.TileSize / 43f;

    protected Vector2 _gearTileOrigin = new(0.5f*43f, 0.5f*43f);

    // public override bool CanBeDamaged => NumNeighbors < 4;

    public BaseCore()
    {

    }

    public override void Initialize(Resources resources)
    {
        base.Initialize(resources);

        IsTower = true;
        UpgradeLevel = 2;
    }

    public override void Update(GameTime gt)
    {
        if (!_isInitialized) return;

        base.Update(gt);
    }

    public override void Draw(GameTime gt, SpriteBatch sb)
    {
        if (!_isInitialized) return;

        float secondsSinceLastDamaged = MathF.Max(0f, (float)(gt.TotalGameTime - LastDamagedTimestamp).TotalSeconds);
        float flashLengthSeconds = 0.15f;
        float whiteFlashOpacity = MathHelper.Clamp((flashLengthSeconds - secondsSinceLastDamaged)/flashLengthSeconds, 0f, 1f);

        float gearAngle = GearRotationsPerSecond * MathHelper.TwoPi * (float)gt.TotalGameTime.TotalSeconds;

        sb.Draw(Tilemap.Texture, Position, SourceTileBounds, Color.White, SourceTileAngle, Tilemap.TileOrigin, TextureSizeMultiplier*Vector2.One, SpriteEffects.None, Layers.GameplayStructures);
        if (whiteFlashOpacity > 0f) sb.Draw(_resources.GetWhiteTexture(Tilemap.Texture), Position, SourceTileBounds, Color.White * whiteFlashOpacity, SourceTileAngle, Tilemap.TileOrigin, TextureSizeMultiplier*Vector2.One, SpriteEffects.None, Layers.GameplayStructures);
        sb.Draw(_resources.GearTile, Position, null, Color.White, gearAngle, _gearTileOrigin, GearTextureSizeMultiplier*Vector2.One, SpriteEffects.None, Layers.GameplayStructures);
        if (whiteFlashOpacity > 0f) sb.Draw(_resources.GetWhiteTexture(_resources.GearTile), Position, null, Color.White * whiteFlashOpacity, gearAngle, _gearTileOrigin, GearTextureSizeMultiplier*Vector2.One, SpriteEffects.None, Layers.GameplayStructures);
    }
}
