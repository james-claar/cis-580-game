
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

    public override IShape Hitbox => new Circle(new Vector2(TileableStructureManager.TileSize*WorldTileIndex.Item1, TileableStructureManager.TileSize*WorldTileIndex.Item2), 0.5f*TileableStructureManager.TileSize);

    public Dictionary<Direction, bool> NeighborDirections = new()
    {
        {Direction.Left,  false},
        {Direction.Right, false},
        {Direction.Down,  false},
        {Direction.Up,    false}
    };

    public int NumNeighbors => (NeighborDirections[Direction.Right] ? 1 : 0) + (NeighborDirections[Direction.Up] ? 1 : 0) + (NeighborDirections[Direction.Left] ? 1 : 0) + (NeighborDirections[Direction.Down] ? 1 : 0);

    public virtual void UpdateTileInfo()
    {
        
    }
}
