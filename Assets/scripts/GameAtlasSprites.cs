using UnityEngine;

public static class GameAtlasSprites
{
    private static Sprite gameOverSprite;
    private static Sprite retrySprite;
    private static Sprite flashSprite;

    public static Sprite GameOver
    {
        get
        {
            if (gameOverSprite == null)
            {
                gameOverSprite = LoadSprite("Sprites/gameover", 204f);
            }

            return gameOverSprite;
        }
    }

    public static Sprite Retry
    {
        get
        {
            if (retrySprite == null)
            {
                retrySprite = LoadSprite("Sprites/retry_btn", 104f);
            }

            return retrySprite;
        }
    }

    public static Sprite Flash
    {
        get
        {
            if (flashSprite == null)
            {
                flashSprite = LoadSprite("Sprites/flash_black", 32f);
            }

            return flashSprite;
        }
    }

    private static Sprite LoadSprite(string path, float pixelsPerUnit)
    {
        Sprite[] sprites = Resources.LoadAll<Sprite>(path);
        if (sprites != null && sprites.Length > 0)
        {
            return sprites[0];
        }

        Texture2D texture = Resources.Load<Texture2D>(path);
        if (texture == null)
        {
            return null;
        }

        return Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f),
            pixelsPerUnit
        );
    }
}
