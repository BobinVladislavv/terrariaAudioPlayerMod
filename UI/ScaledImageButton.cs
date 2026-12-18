using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace MyMusicPlayer.UI
{
    public class ScaledImageButton : UIElement
    {
        private readonly Asset<Texture2D> _texture;
        private bool _hovering;

        public ScaledImageButton(Asset<Texture2D> texture)
        {
            _texture = texture;
        }

        public override void MouseOver(UIMouseEvent evt)
        {
            base.MouseOver(evt);
            _hovering = true;
        }

        public override void MouseOut(UIMouseEvent evt)
        {
            base.MouseOut(evt);
            _hovering = false;
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle dims = GetDimensions();
            Texture2D tex = _texture.Value;

            // Считаем масштаб, чтобы текстура вписалась в размеры элемента
            float scale = System.Math.Min(dims.Width / tex.Width, dims.Height / tex.Height);
            Vector2 drawSize = new Vector2(tex.Width * scale, tex.Height * scale);
            Vector2 pos = new Vector2(dims.X, dims.Y) + (new Vector2(dims.Width, dims.Height) - drawSize) / 2f;

            Color color = _hovering ? Color.White : Color.White * 0.85f;
            spriteBatch.Draw(tex, pos, null, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }
    }
}