
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cis_580_game;

public class Wall : TileableStructure
{
    public Tilemap Tilemap;

    public Rectangle SourceTileBounds = new(0, 0, TileableStructureManager.TileSize, TileableStructureManager.TileSize);

    public float SourceTileAngle = 0f;

    public float TextureSizeMultiplier = TileableStructureManager.TileSize / 128f;

    public int UpgradeLevel = 1;

    public bool IsTower = false;

    public Wall()
    {

    }

    public override void UpdateTileInfo()
    {
        int tileX = 0;
        int tileY = IsTower ? (UpgradeLevel == 2 ? 2 : 0) : 4;
        switch(NumNeighbors)
        {
            case 0:
                tileX = 0;
                SourceTileAngle = 0f;
                break;
            case 1:
                tileX = 1;
                if (NeighborDirections[Direction.Right]) SourceTileAngle = 0f;
                else if (NeighborDirections[Direction.Up]) SourceTileAngle = -MathHelper.PiOver2;
                else if (NeighborDirections[Direction.Left]) SourceTileAngle = -MathHelper.Pi;
                else if (NeighborDirections[Direction.Down]) SourceTileAngle = -MathHelper.ThreePiOver2;
                break;
            case 2:
                bool straightHorz = NeighborDirections[Direction.Left] && NeighborDirections[Direction.Right];
                bool straightVert = NeighborDirections[Direction.Down] && NeighborDirections[Direction.Up];
                bool straight = straightHorz || straightVert;
                if (straight)
                {
                    tileX = 2;
                    SourceTileAngle = straightHorz ? 0f : MathHelper.PiOver2;
                }
                else
                {
                    tileX = 3;
                    if (NeighborDirections[Direction.Left] && NeighborDirections[Direction.Down]) SourceTileAngle = 0f;
                    else if (NeighborDirections[Direction.Down] && NeighborDirections[Direction.Right]) SourceTileAngle = -MathHelper.PiOver2;
                    else if (NeighborDirections[Direction.Right] && NeighborDirections[Direction.Up]) SourceTileAngle = -MathHelper.Pi;
                    else if (NeighborDirections[Direction.Up] && NeighborDirections[Direction.Left]) SourceTileAngle = -MathHelper.ThreePiOver2;
                }
                break;
            case 3:
                tileX = 4;
                if (!NeighborDirections[Direction.Up]) SourceTileAngle = 0f;
                else if (!NeighborDirections[Direction.Left]) SourceTileAngle = -MathHelper.PiOver2;
                else if (!NeighborDirections[Direction.Down]) SourceTileAngle = -MathHelper.Pi;
                else if (!NeighborDirections[Direction.Right]) SourceTileAngle = -MathHelper.ThreePiOver2;
                break;
            case 4:
                tileX = 5;
                SourceTileAngle = 0f;
                break;
            default:
                tileX = 0;
                SourceTileAngle = 0f;
                break;
        }
        SourceTileBounds = Tilemap[tileX, tileY];
    }

    public override void Initialize(Resources resources)
    {
        base.Initialize(resources);

        Tilemap = Team == Team.Enemy ? _resources.EnemyWallsTilemap : _resources.PlayerWallsTilemap;
        Position = new Vector2(TileableStructureManager.TileSize*WorldTileIndex.Item1, TileableStructureManager.TileSize*WorldTileIndex.Item2);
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

        sb.Draw(Tilemap.Texture, Position, SourceTileBounds, Color.White, SourceTileAngle, Tilemap.TileOrigin, TextureSizeMultiplier*Vector2.One, SpriteEffects.None, Layers.GameplayStructures);
        if (whiteFlashOpacity > 0f) sb.Draw(_resources.GetWhiteTexture(Tilemap.Texture), Position, SourceTileBounds, Color.White * whiteFlashOpacity, SourceTileAngle, Tilemap.TileOrigin, TextureSizeMultiplier*Vector2.One, SpriteEffects.None, Layers.GameplayStructures);
    }
}
