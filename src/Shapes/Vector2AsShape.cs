
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;

namespace cis_580_game;

public struct Vector2AsShape : IShape
{
    public float X;

    public float Y;

    public readonly Vector2 Center => this;

    public readonly RectangleF AABB => new(X, Y, 0f, 0f);

    public static implicit operator Vector2AsShape(Vector2 v) => new() {X = v.X, Y = v.Y};
    public static implicit operator Vector2(Vector2AsShape v) => new() {X = v.X, Y = v.Y};
}
