
using System;
using System.Linq;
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

    protected Dictionary<int, Dictionary<int, TileableStructure>> _tiledStructures = [];

    protected HashSet<TileableStructure> _destroyQueue = [];

    public TileableStructureManager(Resources resources)
    {
        _resources = resources;
    }

    public void Clear()
    {
        _destroyQueue.Clear();
        _tiledStructures.Clear();
    }

    public bool Add(TileableStructure structure)
    {
        if (DoesExist(structure.WorldTileIndex)) return false;

        // Add to cache dict
        bool columnExists = _tiledStructures.TryGetValue(structure.WorldTileIndex.Item1, out Dictionary<int, TileableStructure> columnDict);
        if (columnExists) columnDict[structure.WorldTileIndex.Item2] = structure;
        else _tiledStructures[structure.WorldTileIndex.Item1] = new() {{structure.WorldTileIndex.Item2, structure}};

        _resources.SpritePool.Add(structure);
        UpdateTileAndNeighbors(structure.WorldTileIndex);
        structure.DeathEvent += Handle_StructureDeathEvent;
        return true;
    }

    public bool Remove(TileableStructure structure)
    {
        structure.DeathEvent -= Handle_StructureDeathEvent;

        // Remove from cache dict
        bool columnExists = _tiledStructures.TryGetValue(structure.WorldTileIndex.Item1, out Dictionary<int, TileableStructure> columnDict);
        if (columnExists) return columnDict.Remove(structure.WorldTileIndex.Item2);
        return false;
    }

    public static Direction Opposite(Direction d) => d switch
    {
        Direction.Left => Direction.Right,
        Direction.Right => Direction.Left,
        Direction.Down => Direction.Up,
        Direction.Up => Direction.Down,
        _ => Direction.Up
    };

    public static (int, int) IndexInDirection((int, int) start, Direction direction)
    {
        return direction switch
        {
            Direction.Left =>  (start.Item1 - 1, start.Item2),
            Direction.Right => (start.Item1 + 1, start.Item2),
            Direction.Down =>  (start.Item1, start.Item2 + 1),
            Direction.Up =>    (start.Item1, start.Item2 - 1),
            _ => start
        };
    }

    public Dictionary<Direction, (int, int)> GetNeighborIndices((int, int) index)
    {
        return new() {
            {Direction.Left,  IndexInDirection(index, Direction.Left) },
            {Direction.Right, IndexInDirection(index, Direction.Right)},
            {Direction.Down,  IndexInDirection(index, Direction.Down) },
            {Direction.Up,    IndexInDirection(index, Direction.Up)   }
        };
    }

    public HashSet<(int, int)> GetAllConnectedStructureIndices(TileableStructure start)
    {
        Queue<TileableStructure> edgeStructures = [];
        HashSet<(int, int)> connectedIndices = [];

        edgeStructures.Enqueue(start);
        while (edgeStructures.Count > 0)
        {
            TileableStructure edge = edgeStructures.Dequeue();
            if (connectedIndices.Contains(edge.WorldTileIndex)) continue;
            foreach (TileableStructure neighbor in GetNeighborStructures(edge.WorldTileIndex).Values)
            {
                if (connectedIndices.Contains(neighbor.WorldTileIndex)) continue;
                edgeStructures.Enqueue(neighbor);
            }
            connectedIndices.Add(edge.WorldTileIndex);
        }

        return connectedIndices;
    }

    public HashSet<TileableStructure> GetAllConnectedStructures(TileableStructure start)
    {
        return [.. GetAllConnectedStructureIndices(start).Select(index => GetStructureIfExists(index))];
    }

    public bool DoesExist((int, int) tileIndex)
    {
        bool columnExists = _tiledStructures.TryGetValue(tileIndex.Item1, out Dictionary<int, TileableStructure> columnDict);
        if (columnExists) return columnDict.ContainsKey(tileIndex.Item2);
        return false;
    }

    public TileableStructure GetStructureIfExists((int, int) tileIndex)
    {
        bool columnExists = _tiledStructures.TryGetValue(tileIndex.Item1, out Dictionary<int, TileableStructure> columnDict);
        if (columnExists)
        {
            bool rowExists = columnDict.TryGetValue(tileIndex.Item2, out TileableStructure structure);
            return rowExists ? structure : null;
        }
        return null;
    }

    public IEnumerable<Direction> GetNeighborDirections((int, int) tileIndex)
    {
        HashSet<Direction> directions = [];
        foreach ((Direction direction, (int, int) neighbor) in GetNeighborIndices(tileIndex))
        {
            if (DoesExist(neighbor)) directions.Add(direction);
        }
        return directions;
    }

    public Dictionary<Direction, TileableStructure> GetNeighborStructures((int, int) tileIndex)
    {
        Dictionary<Direction, TileableStructure> neighborStructures = [];
        foreach ((Direction direction, (int, int) neighbor) in GetNeighborIndices(tileIndex))
        {
            TileableStructure neighborStructure = GetStructureIfExists(neighbor);
            if (neighborStructure is not null) neighborStructures.Add(direction, neighborStructure);
        }
        return neighborStructures;
    }

    public void UpdateTileAndNeighbors((int, int) tileIndex, bool removingThisTile = false)
    {
        TileableStructure structure = GetStructureIfExists(tileIndex);
        bool exists = structure is not null && !removingThisTile;
        Dictionary<Direction, TileableStructure> neighborSprites = GetNeighborStructures(tileIndex);
        if (exists) foreach (Direction d in Enum.GetValues<Direction>()) structure.NeighborDirections[d] = false;
        foreach ((Direction direction, TileableStructure neighborSprite) in neighborSprites)
        {
            if (exists) structure?.NeighborDirections[direction] = true;
            neighborSprite?.NeighborDirections[Opposite(direction)] = exists;
            neighborSprite?.UpdateTileInfo();
        }
        structure?.UpdateTileInfo();
    }

    public int NumCores()
    {
        int count = 0;
        foreach((int col, Dictionary<int, TileableStructure> columnDict) in _tiledStructures)
        {
            foreach((int row, TileableStructure structure) in columnDict)
            {
                if (structure is BaseCore) count++;
            }
        }
        return count;
    }

    public void Handle_StructureDeathEvent(object sender, EventArgs e)
    {
        if (sender is TileableStructure structure)
        {
            UpdateTileAndNeighbors(structure.WorldTileIndex, true);
            Remove(structure);

            if (!_destroyQueue.Contains(structure))
            {
                List<HashSet<TileableStructure>> connected = [];
                foreach (TileableStructure neighbor in GetNeighborStructures(structure.WorldTileIndex).Values) connected.Add(GetAllConnectedStructures(neighbor));
                foreach (HashSet<TileableStructure> section in connected)
                {
                    if (section.Any(s => s is BaseCore)) continue;
                    foreach (TileableStructure sectionStructure in section)
                    {
                        _destroyQueue.Add(sectionStructure);
                    }
                }
                foreach (TileableStructure toDestroy in _destroyQueue)
                {
                    toDestroy.Kill();
                    Remove(toDestroy);
                    _destroyQueue.Remove(toDestroy);
                }
            }
        }
    }
}
