
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using System.Linq;


namespace cis_580_game;

public enum Direction
{
    Left = 0,
    Right = 1,
    Down = 2,
    Up = 3
}

public abstract class TileableStructure : Sprite
{
    public (int, int) WorldTileIndex;

    protected Circle _hitbox = new(Vector2.NaN, 0.5f*TileableStructureManager.TileSize);

    public override IShape Hitbox => _hitbox;

    public override void Initialize(Resources resources)
    {
        base.Initialize(resources);
    }

    public Dictionary<Direction, bool> NeighborDirections = new()
    {
        {Direction.Left,  false},
        {Direction.Right, false},
        {Direction.Down,  false},
        {Direction.Up,    false}
    };

    public int NumNeighbors => (NeighborDirections[Direction.Right] ? 1 : 0) + (NeighborDirections[Direction.Up] ? 1 : 0) + (NeighborDirections[Direction.Left] ? 1 : 0) + (NeighborDirections[Direction.Down] ? 1 : 0);

    public override void Update(GameTime gt)
    {
        base.Update(gt);

        _hitbox.Center = Position;
    }

    public virtual void UpdateTileInfo()
    {
        
    }
}
