
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System;

namespace cis_580_game;

public enum StructureType
{
    BaseCoreTutorial = 0,
    SoloTurret = 1,
    WalledSoloTurret = 2,
    StarTurrets = 3,
    WalledAimbotTurret = 4
}

public enum StructureTransform
{
    None = 0,
    CCW_90 = 1,
    CW_180 = 2,
    CW_90 = 3,
    FlipH_None = 4,
    FlipH_CCW_90 = 5,
    FlipH_CW_180 = 6,
    FlipH_CW_90 = 7
}

public class StructureGenerator
{
    public static readonly int WallMaxHealth = 30;

    public static readonly int TurretMaxHealth = 60;

    public static readonly int BaseCoreMaxHealth = 100;

    private Resources _resources;

    public StructureGenerator(Resources resources)
    {
        _resources = resources;
    }

    protected static (int, int) TransformRelative((int, int) index, StructureTransform transform)
    {
        return transform switch
        {
            StructureTransform.None         => index,
            StructureTransform.CCW_90       => (-index.Item2, index.Item1),
            StructureTransform.CW_180       => (-index.Item1, -index.Item2),
            StructureTransform.CW_90        => (index.Item2, -index.Item1),
            StructureTransform.FlipH_None   => (-index.Item1, index.Item2),
            StructureTransform.FlipH_CCW_90 => (-index.Item2, -index.Item1),
            StructureTransform.FlipH_CW_180 => (index.Item1, -index.Item2),
            StructureTransform.FlipH_CW_90  => (index.Item2, index.Item1),
            _ => index
        };
    }

    public void Generate((int, int) tileOrigin, StructureType type, Team team, StructureTransform transform = StructureTransform.None)
    {
        List<Wall> walls = [];
        List<Turret> turrets = [];
        List<BaseCore> baseCores = [];
        switch (type)
        {
            case StructureType.BaseCoreTutorial:
                foreach ((int, int) index in new (int, int)[] {(0,-2),(0,-1),(0,1),(0,2),(-2,0),(-1,0),(1,0),(2,0)})
                {
                    (int, int) transformedIndex = TransformRelative(index, transform);
                    walls.Add(new()
                    {
                        WorldTileIndex = (transformedIndex.Item1 + tileOrigin.Item1, transformedIndex.Item2 + tileOrigin.Item2),
                        CanBeDamaged = true,
                        Team = team,
                        MaxHealth = WallMaxHealth
                    });
                }
                foreach ((int, int) index in new (int, int)[] {(0,0)})
                {
                    (int, int) transformedIndex = TransformRelative(index, transform);
                    baseCores.Add(new()
                    {
                        WorldTileIndex = (transformedIndex.Item1 + tileOrigin.Item1, transformedIndex.Item2 + tileOrigin.Item2),
                        CanBeDamaged = true,
                        Team = team,
                        MaxHealth = BaseCoreMaxHealth
                    });
                }
                break;
            case StructureType.SoloTurret:
                foreach ((int, int) index in new (int, int)[] {(1,0)})
                {
                    (int, int) transformedIndex = TransformRelative(index, transform);
                    walls.Add(new()
                    {
                        WorldTileIndex = (transformedIndex.Item1 + tileOrigin.Item1, transformedIndex.Item2 + tileOrigin.Item2),
                        CanBeDamaged = true,
                        Team = team,
                        MaxHealth = WallMaxHealth
                    });
                }
                foreach ((int, int) index in new (int, int)[] {(2,0)})
                {
                    (int, int) transformedIndex = TransformRelative(index, transform);
                    turrets.Add(new()
                    {
                        WorldTileIndex = (transformedIndex.Item1 + tileOrigin.Item1, transformedIndex.Item2 + tileOrigin.Item2),
                        CanBeDamaged = true,
                        Team = team,
                        MaxHealth = TurretMaxHealth
                    });
                }
                foreach ((int, int) index in new (int, int)[] {(0,0)})
                {
                    (int, int) transformedIndex = TransformRelative(index, transform);
                    baseCores.Add(new()
                    {
                        WorldTileIndex = (transformedIndex.Item1 + tileOrigin.Item1, transformedIndex.Item2 + tileOrigin.Item2),
                        CanBeDamaged = true,
                        Team = team,
                        MaxHealth = BaseCoreMaxHealth
                    });
                }
                break;
            case StructureType.WalledSoloTurret:
                foreach ((int, int) index in new (int, int)[] {(-1,0),(-1,1),(0,1),(1,1),(2,1),(2,0),(2,-1),(1,-1),(0,-1),(-1,-1)})
                {
                    (int, int) transformedIndex = TransformRelative(index, transform);
                    walls.Add(new()
                    {
                        WorldTileIndex = (transformedIndex.Item1 + tileOrigin.Item1, transformedIndex.Item2 + tileOrigin.Item2),
                        CanBeDamaged = true,
                        Team = team,
                        MaxHealth = WallMaxHealth
                    });
                }
                foreach ((int, int) index in new (int, int)[] {(1,0)})
                {
                    (int, int) transformedIndex = TransformRelative(index, transform);
                    turrets.Add(new()
                    {
                        WorldTileIndex = (transformedIndex.Item1 + tileOrigin.Item1, transformedIndex.Item2 + tileOrigin.Item2),
                        CanBeDamaged = true,
                        Team = team,
                        MaxHealth = TurretMaxHealth
                    });
                }
                foreach ((int, int) index in new (int, int)[] {(0,0)})
                {
                    (int, int) transformedIndex = TransformRelative(index, transform);
                    baseCores.Add(new()
                    {
                        WorldTileIndex = (transformedIndex.Item1 + tileOrigin.Item1, transformedIndex.Item2 + tileOrigin.Item2),
                        CanBeDamaged = true,
                        Team = team,
                        MaxHealth = BaseCoreMaxHealth
                    });
                }
                break;
            case StructureType.StarTurrets:
                foreach ((int, int) index in new (int, int)[] {})
                {
                    (int, int) transformedIndex = TransformRelative(index, transform);
                    walls.Add(new()
                    {
                        WorldTileIndex = (transformedIndex.Item1 + tileOrigin.Item1, transformedIndex.Item2 + tileOrigin.Item2),
                        CanBeDamaged = true,
                        Team = team,
                        MaxHealth = WallMaxHealth
                    });
                }
                foreach ((int, int) index in new (int, int)[] {(-1,0),(1,0),(0,-1),(0,1)})
                {
                    (int, int) transformedIndex = TransformRelative(index, transform);
                    turrets.Add(new()
                    {
                        WorldTileIndex = (transformedIndex.Item1 + tileOrigin.Item1, transformedIndex.Item2 + tileOrigin.Item2),
                        CanBeDamaged = true,
                        Team = team,
                        MaxHealth = TurretMaxHealth
                    });
                }
                foreach ((int, int) index in new (int, int)[] {(0,0)})
                {
                    (int, int) transformedIndex = TransformRelative(index, transform);
                    baseCores.Add(new()
                    {
                        WorldTileIndex = (transformedIndex.Item1 + tileOrigin.Item1, transformedIndex.Item2 + tileOrigin.Item2),
                        CanBeDamaged = true,
                        Team = team,
                        MaxHealth = BaseCoreMaxHealth
                    });
                }
                break;
            case StructureType.WalledAimbotTurret:
                foreach ((int, int) index in new (int, int)[] {(-1,0),(-1,1),(0,1),(1,1),(2,1),(2,0),(2,-1),(1,-1),(0,-1),(-1,-1)})
                {
                    (int, int) transformedIndex = TransformRelative(index, transform);
                    walls.Add(new()
                    {
                        WorldTileIndex = (transformedIndex.Item1 + tileOrigin.Item1, transformedIndex.Item2 + tileOrigin.Item2),
                        CanBeDamaged = true,
                        Team = team,
                        MaxHealth = WallMaxHealth
                    });
                }
                foreach ((int, int) index in new (int, int)[] {(1,0)})
                {
                    (int, int) transformedIndex = TransformRelative(index, transform);
                    turrets.Add(new()
                    {
                        WorldTileIndex = (transformedIndex.Item1 + tileOrigin.Item1, transformedIndex.Item2 + tileOrigin.Item2),
                        CanBeDamaged = true,
                        Team = team,
                        MaxHealth = TurretMaxHealth,
                        AimBot = true
                    });
                }
                foreach ((int, int) index in new (int, int)[] {(0,0)})
                {
                    (int, int) transformedIndex = TransformRelative(index, transform);
                    baseCores.Add(new()
                    {
                        WorldTileIndex = (transformedIndex.Item1 + tileOrigin.Item1, transformedIndex.Item2 + tileOrigin.Item2),
                        CanBeDamaged = true,
                        Team = team,
                        MaxHealth = BaseCoreMaxHealth
                    });
                }
                break;

        }
        foreach (Wall wall in walls)
        {
            wall.Initialize(_resources);
            _resources.TileableStructureManager.Add(wall);
        }
        foreach (Turret turret in turrets)
        {
            turret.Initialize(_resources);
            _resources.TileableStructureManager.Add(turret);
        }
        foreach (BaseCore baseCore in baseCores)
        {
            baseCore.Initialize(_resources);
            _resources.TileableStructureManager.Add(baseCore);
        }
    }

    public void GenerateEnemies(int seed = 0, int numStructures = 20, float minSpacing = 10f)
    {
        Random random = new(seed);
        int count = 0;
        int ring = 0;
        while (count < numStructures)
        {
            int structuresRemaning = numStructures - count;
            float distanceFromOrigin = (1f+ring)*minSpacing;
            foreach (Vector2 floatOrigin in random.NextSpacedRing(distanceFromOrigin, minSpacing, MathHelper.Clamp(structuresRemaning, 1, (int)MathF.Ceiling(1.3f*ring))))
            {
                (int, int) origin = ((int)MathF.Round(floatOrigin.X), (int)MathF.Round(floatOrigin.Y));
                StructureType type = (StructureType)random.Next(MathHelper.Clamp(ring-2,0,4), Math.Min(ring+1, 4+1));
                StructureTransform transform = random.PickFromEnum<StructureTransform>();
                Generate(origin, type, Team.Enemy, transform);
                count++;
            }
            ring++;
        }
    }
}

