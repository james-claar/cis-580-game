
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cis_580_game;

public interface IShape
{
    Vector2 Center {get;}

    RectangleF AABB {get;}
}
