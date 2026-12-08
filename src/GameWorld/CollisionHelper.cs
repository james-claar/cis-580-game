// Modified from CollisionExercise in CIS 580

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace cis_580_game;

public struct AABBEdge : IComparable
{
    public bool Leading;
    public float Location;
    public int BoxIndex;

    public override bool Equals(object o) => o is AABBEdge other && Location == other.Location && other.Leading == Leading;
    public int CompareTo(object o)
    {
        if (o is AABBEdge other)
        {
            if (Location < other.Location) return -1;
            else if (Location == other.Location)
            {
                if (Leading == other.Leading) return 0;
                return Leading ? -1 : 1;
            }
            return 1;
        }
        else return -1;
    }
    public override int GetHashCode() => Leading.GetHashCode() + Location.GetHashCode() + BoxIndex.GetHashCode();
}

public static class CollisionHelper
{
    private static bool GetUValues(Vector2 start1, Vector2 dir1, Vector2 start2, Vector2 dir2, out float u1, out float u2)
    {
        // https://gamedev.stackexchange.com/a/172154
        float ud = Vector2.Cross(dir1, dir2);

        // Segments are parallel
        if (ud == 0f)
        {
            u1 = float.NaN;
            u2 = float.NaN;
            return false;
        }

        Vector2 startsDiff = start2 - start1;

        u1 = Vector2.Cross(dir2, startsDiff) / ud;
        u2 = Vector2.Cross(dir1, startsDiff) / ud;

        return true;
    }

    public static bool Collides(Circle c1, Circle c2, float epsilon = 0f)
    {
        float combinedRadius = c1.Radius + c2.Radius + epsilon;
        return combinedRadius*combinedRadius >= (c1.Center - c2.Center).LengthSquared();
    }

    public static bool Collides(RectangleF r1, RectangleF r2, float epsilon)
    {
        return !(r1.Right + epsilon < r2.Left || r1.Left - epsilon > r2.Right ||
                    r1.Top - epsilon > r2.Bottom || r1.Bottom + epsilon < r2.Top);
    }

    public static bool Collides(Vector2 v1, Vector2 v2, float epsilon = 1f)
    {
        return Vector2.DistanceSquared(v1, v2) <= epsilon*epsilon;
    }

    public static bool Collides(Line l1, Line l2, float epsilon = 0f)
    {
        return l1.DoesIntersect(l2);
    }

    public static bool Collides(LineSegment s1, LineSegment s2, float epsilon = 0f)
    {
        throw new NotImplementedException();
    }

    public static bool DoesIntersect(Ray b1, Ray b2, float epsilon = 0f)
    {
        throw new NotImplementedException();
    }

    public static bool Collides(Circle c, RectangleF r, float epsilon = 0f)
    {
        Vector2 nearestPosition = new(
            MathHelper.Clamp(c.Center.X, r.Left, r.Right),
            MathHelper.Clamp(c.Center.Y, r.Top, r.Bottom)
        );
        return c.Contains(nearestPosition, epsilon);
    }
    public static bool Collides(RectangleF r, Circle c, float epsilon = 0f) => Collides(c, r, epsilon);

    public static bool Collides(Circle c, Vector2 v, float epsilon = 1f)
    {
        return c.Contains(v, epsilon);
    }
    public static bool Collides(Vector2 v, Circle c, float epsilon = 1f) => Collides(c, v, epsilon);

    public static bool Collides(RectangleF r, Vector2 v, float epsilon = 1f)
    {
        return r.Contains(v, epsilon);
    }
    public static bool Collides(Vector2 v, RectangleF r, float epsilon = 1f) => Collides(r, v, epsilon);

    public static bool Collides(Circle c, Line l, float epsilon = 0f)
    {
        return c.Contains(l.ClosestPointTo(c.Center), epsilon);
    }
    public static bool Collides(Line l, Circle c, float epsilon = 0f) => Collides(c, l, epsilon);

    public static bool Collides(RectangleF r, Line l, float epsilon = 0f)
    {
        return r.Segments.Any(s => Collides(l, s, epsilon));
    }
    public static bool Collides(Line l, RectangleF r, float epsilon = 0f) => Collides(r, l, epsilon);

    public static bool Collides(Vector2 v, Line l, float epsilon = 1f)
    {
        return Collides(v, l.ClosestPointTo(v), epsilon);
    }
    public static bool Collides(Line l, Vector2 v, float epsilon = 1f) => Collides(v, l, epsilon);

    public static bool Collides(Circle c, LineSegment s, float epsilon = 0f)
    {
        return c.Contains(s.ClosestPointTo(c.Center), epsilon);
    }
    public static bool Collides(LineSegment s, Circle c, float epsilon = 0f) => Collides(c, s, epsilon);

    public static bool Collides(RectangleF r, LineSegment s, float epsilon = 0f)
    {
        RectangleF segmentAABB = s.AABB;
        if (!Collides(segmentAABB, r, epsilon)) return false;
        if (r.Contains(segmentAABB, epsilon)) return true;
        return r.Segments.Any(s2 => Collides(s, s2, epsilon));
    }
    public static bool Collides(LineSegment s, RectangleF r, float epsilon = 0f) => Collides(r, s, epsilon);

    public static bool Collides(Vector2 v, LineSegment s, float epsilon = 1f)
    {
        return Collides(v, s.ClosestPointTo(v), epsilon);
    }
    public static bool Collides(LineSegment s, Vector2 v, float epsilon = 1f) => Collides(v, s, epsilon);

    public static bool Collides(Line l, LineSegment s, float epsilon = 0f)
    {
        float scaled_epsilon = epsilon * l.DistanceFormulaMultiplier;
        float d1 = l.GeneralFormula(s.Start);
        float d2 = l.GeneralFormula(s.End);
        return d1 >= -scaled_epsilon && d2 <= scaled_epsilon || d2 >= -scaled_epsilon && d1 <= scaled_epsilon;
    }
    public static bool Collides(LineSegment s, Line l, float epsilon = 0f) => Collides(l, s, epsilon);

    public static bool Collides(Circle c, Ray b, float epsilon = 0f)
    {
        return c.Contains(b.ClosestPointTo(c.Center), epsilon);
    }
    public static bool Collides(Ray b, Circle c, float epsilon = 0f) => Collides(c, b, epsilon);

    public static bool Collides(RectangleF r, Ray b, float epsilon = 0f)
    {
        throw new NotImplementedException();
    }
    public static bool Collides(Ray b, RectangleF r, float epsilon = 0f) => Collides(r, b, epsilon);

    public static bool Collides(Vector2 v, Ray b, float epsilon = 1f)
    {
        throw new NotImplementedException();
    }
    public static bool Collides(Ray b, Vector2 v, float epsilon = 1f) => Collides(v, b, epsilon);

    public static bool Collides(Line l, Ray b, float epsilon = 0f)
    {
        throw new NotImplementedException();
    }
    public static bool Collides(Ray b, Line l, float epsilon = 0f) => Collides(l, b, epsilon);

    public static bool Collides(LineSegment s, Ray b, float epsilon = 0f)
    {
        throw new NotImplementedException();
    }
    public static bool Collides(Ray b, LineSegment s, float epsilon = 0f) => Collides(s, b, epsilon);

    public static bool Collides(IShape shape1, IShape shape2)
    {
        switch(shape1)
        {
            case Circle c1:
                switch(shape2)
                {
                    case Circle c2:
                        return Collides(c1, c2);
                    case RectangleF r2:
                        return Collides(c1, r2);
                    case Vector2AsShape v2:
                        return Collides(c1, v2);
                }
                break;
            case RectangleF r1:
                switch(shape2)
                {
                    case Circle c2:
                        return Collides(r1, c2);
                    case RectangleF r2:
                        return Collides(r1, r2);
                    case Vector2AsShape v2:
                        return Collides(r1, v2);
                }
                break;
            case Vector2AsShape v1:
                switch(shape2)
                {
                    case Circle c2:
                        return Collides(v1, c2);
                    case RectangleF r2:
                        return Collides(v1, r2);
                    case Vector2AsShape v2:
                        return Collides(v1, v2);
                }
                break;
        }
        throw new NotImplementedException();
    }

    /// <summary>
    /// Quickly checks a list of AABB's and returns a list of pairs of indices that need a more thorough check.
    /// Used to narrow down the search space for large numbers of collisions. Any indices not returned will
    /// definitely not collide. Results will not contain duplicate collisions, and are in no particular order.
    /// </summary>
    /// <returns>A list of pairs of indices, where the AABB's collided.</returns>
    public static IEnumerable<(int, int)> FastAABBPreCheck(List<RectangleF> AABBs)
    {
        List<AABBEdge> verticalEdges = [];
        List<AABBEdge> horizontalEdges = [];
        for (int i = 0; i < AABBs.Count; i++)
        {
            verticalEdges.Add(new() {Leading = true, Location = AABBs[i].Left, BoxIndex = i});
            verticalEdges.Add(new() {Leading = false, Location = AABBs[i].Right, BoxIndex = i});
            horizontalEdges.Add(new() {Leading = true, Location = AABBs[i].Top, BoxIndex = i});
            horizontalEdges.Add(new() {Leading = false, Location = AABBs[i].Bottom, BoxIndex = i});
        }
        verticalEdges.Sort();
        horizontalEdges.Sort();

        HashSet<(int, int)> potentialVerticalCollisions = [];
        List<int> activeEdges = [];
        for (int i = 0; i < verticalEdges.Count; i++)
        {
            if (verticalEdges[i].Leading) activeEdges.Add(i);

            for (int j = 0; j < activeEdges.Count; j++)
            {
                int boxIndex1 = verticalEdges[i].BoxIndex;
                int boxIndex2 = verticalEdges[activeEdges[j]].BoxIndex;
                (int, int) potentialCollision = (Math.Min(boxIndex1, boxIndex2), Math.Max(boxIndex1, boxIndex2));
                if (boxIndex1 != boxIndex2) potentialVerticalCollisions.Add(potentialCollision);
            }

            if (!verticalEdges[i].Leading) activeEdges.Remove(i);
        }
        activeEdges.Clear();
        HashSet<(int, int)> result = [];
        for (int i = 0; i < horizontalEdges.Count; i++)
        {
            if (horizontalEdges[i].Leading) activeEdges.Add(i);

            for (int j = 0; j < activeEdges.Count; j++)
            {
                int boxIndex1 = horizontalEdges[i].BoxIndex;
                int boxIndex2 = horizontalEdges[activeEdges[j]].BoxIndex;
                (int, int) potentialCollision = (Math.Min(boxIndex1, boxIndex2), Math.Max(boxIndex1, boxIndex2));
                if (boxIndex1 != boxIndex2 && potentialVerticalCollisions.Contains(potentialCollision)) result.Add(potentialCollision);
            }

            if (!horizontalEdges[i].Leading) activeEdges.Remove(i);
        }
        return result;
    }
}
