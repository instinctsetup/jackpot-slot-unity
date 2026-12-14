using System.Collections.Generic;
using UnityEngine;

namespace JackpotSlot.Presentation
{
    /// <summary>
    /// Loads the art that ships in Assets/Resources/Art and caches it. Sprites are
    /// created from the textures at runtime, so the game does not depend on any
    /// import settings surviving a project upgrade.
    /// </summary>
    public static class ArtLibrary
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        /// <summary>Loads a whole sprite by its Resources path, without the extension.</summary>
        public static Sprite Load(string resourcePath)
        {
            if (Cache.TryGetValue(resourcePath, out Sprite cached))
            {
                return cached;
            }

            Sprite sprite = Resources.Load<Sprite>(resourcePath);
            if (sprite == null)
            {
                Texture2D texture = Resources.Load<Texture2D>(resourcePath);
                if (texture != null)
                {
                    sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                }
            }

            if (sprite == null)
            {
                Debug.LogError("ArtLibrary: no sprite found at Resources/" + resourcePath);
            }

            Cache[resourcePath] = sprite;
            return sprite;
        }

        /// <summary>
        /// Cuts a rectangle out of a sprite sheet. The rectangle is given in the same
        /// coordinates as the source file: origin at the top-left corner, in pixels.
        /// </summary>
        public static Sprite Slice(string resourcePath, float left, float top, float width, float height)
        {
            string key = resourcePath + "#" + left + "," + top + "," + width + "," + height;
            if (Cache.TryGetValue(key, out Sprite cached))
            {
                return cached;
            }

            Sprite sheet = Load(resourcePath);
            if (sheet == null)
            {
                return null;
            }

            Texture2D texture = sheet.texture;
            float bottom = texture.height - top - height;
            Sprite sliced = Sprite.Create(texture, new Rect(left, bottom, width, height), new Vector2(0.5f, 0.5f));
            Cache[key] = sliced;
            return sliced;
        }
    }
}
