using System;
using System.Numerics;
using Raylib_cs;

public class RenderSprite : RenderEntity
{
    private readonly AssetId AssetId;
    private readonly Vector2 size;

    // 1 = right, -1 = left.
    public int FacingDirection { get; set; } = 1;

    public RenderSprite(Vector2 previousPosition, Vector2 currentPosition, Vector2 size, AssetId assetId)
        : base(previousPosition, currentPosition)
    {
        this.size = size;
        this.AssetId = assetId;
    }

    public override void Render(float alpha, SpriteFlyweight sprites)
    {
        Vector2 position = Vector2.Lerp(PreviousPosition, CurrentPosition, alpha);

        Texture2D texture = sprites.Get(AssetId).GetTexture();

        // Flip horizontally when facing left.
        float sourceWidth = texture.Width * FacingDirection;

        Raylib.DrawTexturePro(
            texture,
            new Rectangle(FacingDirection == 1 ? 0 : texture.Width, 0, sourceWidth, texture.Height),
            new Rectangle(position.X * GameConstants.PixelsPerUnit, position.Y * GameConstants.PixelsPerUnit, texture.Width, texture.Height),
            new Vector2(texture.Width / 2f, texture.Height / 2f),
            0,
            Color.White
        );
    }
}
