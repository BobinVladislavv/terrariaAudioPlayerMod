using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.UI;

namespace MyMusicPlayer.UI
{
    public class UIProgressBar : UIElement
    {
        private float _progress;
        private bool _dragging;

        public Color TrackColor = new Color(25, 30, 60) * 0.9f;
        public Color FillColor = new Color(80, 180, 255);
        public Color BorderColor = Color.Gray;
        public float InnerPadding = 3f;

        public event Action<float> OnSeek;

        public float Progress
        {
            get => _progress;
            set => _progress = MathHelper.Clamp(value, 0f, 1f);
        }

        public bool IsDragging => _dragging;
        public UIProgressBar(float width = 260f, float height = 20f)
        {
            Width.Set(width, 0f);
            Height.Set(height, 0f);
        }

        public override void LeftMouseDown(UIMouseEvent evt)
        {
            base.LeftMouseDown(evt);
            _dragging = true;
            SeekFromMouseX(evt.MousePosition.X);
        }

        public override void LeftMouseUp(UIMouseEvent evt)
        {
            base.LeftMouseUp(evt);
            _dragging = false;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (_dragging && Main.mouseLeft && UserInterface.ActiveInstance != null)
                SeekFromMouseX(UserInterface.ActiveInstance.MousePosition.X);
            else if (_dragging && !Main.mouseLeft)
                _dragging = false;
        }

        private void SeekFromMouseX(float mouseX)
        {
            CalculatedStyle dims = GetDimensions();
            float innerX = dims.X + InnerPadding;
            float innerWidth = dims.Width - InnerPadding * 2f;
            if (innerWidth <= 0f) return;

            float p = MathHelper.Clamp((mouseX - innerX) / innerWidth, 0f, 1f);
            Progress = p;
            OnSeek?.Invoke(p);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle dims = GetDimensions();
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            Rectangle outer = new Rectangle((int)dims.X, (int)dims.Y, (int)dims.Width, (int)dims.Height);
            spriteBatch.Draw(pixel, outer, BorderColor);

            Rectangle inner = new Rectangle(outer.X + 2, outer.Y + 2, outer.Width - 4, outer.Height - 4);
            spriteBatch.Draw(pixel, inner, TrackColor);

            int fillWidth = (int)((inner.Width - InnerPadding * 2) * _progress);
            if (fillWidth > 0)
            {
                Rectangle fill = new Rectangle(
                    inner.X + (int)InnerPadding,
                    inner.Y + (int)InnerPadding,
                    fillWidth,
                    inner.Height - (int)InnerPadding * 2
                );
                spriteBatch.Draw(pixel, fill, FillColor);
            }
        }
    }
}