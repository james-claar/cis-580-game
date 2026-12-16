
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace cis_580_game;

public static class RandomExtensions
{
    extension(Random random)
    {
        /// <summary>
        /// Returns a random floating-point number that is greater than or equal to <paramref name="min"/>, and less than <paramref name="max"/>.
        /// </summary>
        /// <param name="min">The minimum end of the range</param>
        /// <param name="max">The maximum end of the range</param>
        /// <returns>A single-precision floating-point number between <paramref name="min"/> and <paramref name="max"/></returns>
        public float NextSingle(float min, float max)
        {
            return min + random.NextSingle() * (max - min);
        }

        /// <summary>
        /// Returns a random float in the range [0, 2pi)
        /// </summary>
        /// <returns>A single-precision floating-point number in the range [0, 2pi)</returns>
        public float NextAngle()
        {
            return random.NextSingle(0, MathHelper.TwoPi);
        }

        /// <summary>
        /// Returns a unit vector pointing in a random direction.
        /// </summary>
        /// <returns>A unit vector in any direction</returns>
        public Vector2 NextDirection()
        {
            return random.NextDirection(0, MathHelper.TwoPi);
        }

        /// <summary>
        /// Returns a unit vector pointing in a random direction between two right-handed angles.
        /// <summary>
        /// </summary>
        /// <param name="minAngle">Minimum angle</param>
        /// <param name="maxAngle">Maximum angle</param>
        /// <returns>A unit vector pointing between the two angles</returns>
        public Vector2 NextDirection(float minAngle, float maxAngle)
        {
            return Vector2.Unit(random.NextSingle(minAngle, maxAngle));
        }

        /// <summary>
        /// Gets a ring of points with a minimum linear spacing between points
        /// </summary>
        /// <param name="radius">Ring radius</param>
        /// <param name="minLinearSpacing">Minimum linear space between points</param>
        /// <param name="maxPoints">Maximum number of points to generate</param>
        /// <returns></returns>
        public IEnumerable<Vector2> NextSpacedRing(float radius, float minLinearSpacing, int maxPoints = int.MaxValue)
        {
            float minAngle = 0.5f*MathF.Asin(0.5f*minLinearSpacing/radius);
            int numPoints = Math.Min((int)MathF.Floor(MathHelper.TwoPi / (2f*minAngle)), maxPoints);
            float remainingAngle = MathHelper.TwoPi - (float)numPoints * minAngle;
            List<float> angles = [];
            for (int i = 0; i < numPoints; i++) angles.Add(random.NextSingle(0, remainingAngle));
            angles.Sort();
            float initialAngle = random.NextAngle();
            for (int i = 0; i < numPoints; i++) angles[i] += initialAngle + i*minAngle;
            return angles.Select(a => Vector2.FromPolar(radius, a));
        }

        /// <summary>
        /// Returns a position inside the bounds, with uniform distribution
        /// </summary>
        /// <param name="bounds">Bounds the position must fall in</param>
        /// <returns>A position inside the bounds</returns>
        public Vector2 NextPosition(RectangleF bounds)
        {
            return new(
                random.NextSingle(bounds.Left, bounds.Right),
                random.NextSingle(bounds.Top, bounds.Bottom)
            );
        }

        /// <summary>
        /// Returns a position inside the bounds, with uniform distribution
        /// </summary>
        /// <param name="bounds">Bounds the position must fall in</param>
        /// <returns>A position inside the bounds</returns>
        public Vector2 NextPosition(Circle bounds)
        {
            RectangleF rectangularBounds = new(
                bounds.Center.X - bounds.Radius,
                bounds.Center.Y - bounds.Radius,
                bounds.Diameter,
                bounds.Diameter
            );

            Vector2 result;
            do
            {
                result = random.NextPosition(rectangularBounds);
            } while (!bounds.Contains(result));
            return result;
        }

        /// <summary>
        /// Generates a random number between 0.0 and 1.0, and returns true if the number is smaller than <paramref name="probability"/>.
        /// </summary>
        /// <param name="probability">Probability between 0.0 and 1.0</param>
        /// <returns>A boolean representing whether the chance occured.</returns>
        public bool Chance(float probability)
        {
            return random.NextSingle() < probability;
        }

        /// <summary>
        /// Picks a random value from an enum, weighted equally.
        /// </summary>
        /// <typeparam name="T">Enum type to use</typeparam>
        /// <returns>A random value from the enum.</returns>
        public T PickFromEnum<T>() where T : struct, Enum
        {
            T[] values = Enum.GetValues<T>();
            return values[random.Next(values.Length)];
        }
    }
}
