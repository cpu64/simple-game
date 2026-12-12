using System.Numerics;
using Raylib_cs;

public class RenderSprite : RenderEntity
{
    private readonly AssetId AssetId;
    private readonly Vector2 size;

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

        Raylib.DrawTexturePro(
            texture,
            new Rectangle(0, 0, texture.Width, texture.Height),
            new Rectangle(position.X * GameConstants.PixelsPerUnit, position.Y * GameConstants.PixelsPerUnit, texture.Width, texture.Height),
            Vector2.Zero,
            0,
            Color.White
        );
    }
}
