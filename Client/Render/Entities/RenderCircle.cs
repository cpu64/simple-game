using System;
using System.Numerics;
using Raylib_cs;

public class RenderCircle : RenderEntity
{
    private readonly float radius;
    private readonly Color color;

    public RenderCircle(Vector2 previousPosition, Vector2 currentPosition, float radius, Color color)
        : base(previousPosition, currentPosition)
    {
        this.radius = radius;
        this.color = color;
    }

    public override void Render(float alpha, SpriteFlyweight sprites)
    {
        if (radius <= 0)
            return;

        Vector2 position = InterpolatedPosition(alpha) * GameConstants.PixelsPerUnit;

        Raylib.DrawCircle((int)Math.Round(position.X), (int)Math.Round(position.Y), radius * 20, color);
    }
}
