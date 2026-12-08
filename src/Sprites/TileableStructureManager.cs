
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace cis_580_game;

public class TileableStructureManager
{
    private Resources _resources;

    /// <summary>
    /// Width and height of a tile
    /// </summary>
    public static readonly int TileSize = 500;

    // private Dictionary<int, Dictionary<int, ISprite>> _tiledStructures; // TODO: Use this

    public TileableStructureManager(Resources resources)
    {
        _resources = resources;
    }

    public bool Add(TileableStructure structure)
    {
        if (GetSpriteIfExists(structure.WorldTileIndex) is not null) return false;

        _resources.SpritePool.Add(structure);
        UpdateTileAndNeighbors(structure.WorldTileIndex);
        structure.DeathEvent += Handle_StructureDeathEvent;
        return true;
    }

    public static Direction Opposite(Direction d) => d switch
    {
        Direction.Left => Direction.Right,
        Direction.Right => Direction.Left,
        Direction.Down => Direction.Up,
        Direction.Up => Direction.Down,
        _ => Direction.Up
    };

    public Dictionary<Direction, (int, int)> GetNeighborIndices((int, int) index)
    {
        return new() {
            {Direction.Left,  (index.Item1 - 1, index.Item2)},
            {Direction.Right, (index.Item1 + 1, index.Item2)},
            {Direction.Down,  (index.Item1, index.Item2 + 1)},
            {Direction.Up,    (index.Item1, index.Item2 - 1)}
        };
    }

    public ISprite GetSpriteIfExists((int, int) tileIndex)
    {
        foreach (ISprite sprite in _resources.SpritePool.AllSprites)
        {
            if (sprite is TileableStructure structure)
            {
                if (structure.WorldTileIndex == tileIndex) return structure;
            }
        }
        return null;
    }

    public IEnumerable<Direction> GetNeighborDirections((int, int) tileIndex)
    {
        HashSet<Direction> directions = [];
        Dictionary<Direction, (int, int)> neighbors = GetNeighborIndices(tileIndex);
        foreach (ISprite sprite in _resources.SpritePool.AllSprites)
        {
            if (sprite is TileableStructure structure)
            {
                foreach ((Direction direction, (int, int) neighborIndex) in neighbors)
                {
                    if (structure.WorldTileIndex == neighborIndex) directions.Add(direction);
                }
            }
        }
        return directions;
    }

    public Dictionary<Direction, TileableStructure> GetNeighborSprites((int, int) tileIndex)
    {
        Dictionary<Direction, TileableStructure> neighborSprites = [];
        Dictionary<Direction, (int, int)> neighbors = GetNeighborIndices(tileIndex);
        foreach (ISprite sprite in _resources.SpritePool.AllSprites)
        {
            if (sprite is TileableStructure structure)
            {
                foreach ((Direction direction, (int, int) neighborIndex) in neighbors)
                {
                    if (structure.WorldTileIndex == neighborIndex) neighborSprites.Add(direction, structure);
                }
            }
        }
        return neighborSprites;
    }

    public void UpdateTileAndNeighbors((int, int) tileIndex, bool removingThisTile = false)
    {
        ISprite sprite = GetSpriteIfExists(tileIndex);
        bool exists = sprite is not null && !removingThisTile;
        TileableStructure structure = exists ? (TileableStructure)sprite : null;
        Dictionary<Direction, TileableStructure> neighborSprites = GetNeighborSprites(tileIndex);
        if (exists) foreach (Direction d in Enum.GetValues<Direction>()) structure.NeighborDirections[d] = false;
        foreach ((Direction direction, TileableStructure neighborSprite) in neighborSprites)
        {
            if (exists) structure?.NeighborDirections[direction] = true;
            neighborSprite?.NeighborDirections[Opposite(direction)] = exists;
            neighborSprite?.UpdateTileInfo();
        }
        structure?.UpdateTileInfo();
    }

    public void Handle_StructureDeathEvent(object sender, EventArgs e)
    {
        if (sender is TileableStructure structure)
        {
            UpdateTileAndNeighbors(structure.WorldTileIndex, true);
        }
    }
}
