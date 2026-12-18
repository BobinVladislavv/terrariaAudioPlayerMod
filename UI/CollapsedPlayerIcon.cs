using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.UI;

namespace MyMusicPlayer.UI
{
    public class CollapsedPlayerIcon : UIElement
    {
        private readonly Asset<Texture2D> _texture;
        private readonly Func<bool> _isPlaying;
        private readonly Action _onSingleClick;
        private readonly Action _onDoubleClick;

        private float _animTime;
        private Vector2 _dragOffset;
        private bool _dragging;
        private bool _dragMoved;

        private long _lastClickTime;
        private bool _pendingSingleClick;

        private const long DoubleClickDelayMs = 400;

        public CollapsedPlayerIcon(
            Asset<Texture2D> texture,
            Func<bool> isPlaying,
            Action onSingleClick,
            Action onDoubleClick)
        {
            _texture = texture;
            _isPlaying = isPlaying;
            _onSingleClick = onSingleClick;
            _onDoubleClick = onDoubleClick;
        }

        public override void LeftMouseDown(UIMouseEvent evt)
        {
            base.LeftMouseDown(evt);

            var dims = GetDimensions();
            _dragOffset = new Vector2(evt.MousePosition.X - dims.X, evt.MousePosition.Y - dims.Y);
            _dragging = true;
            _dragMoved = false;
        }

        public override void LeftMouseUp(UIMouseEvent evt)
        {
            base.LeftMouseUp(evt);

            if (_dragging && !_dragMoved)
                HandleClick();

            _dragging = false;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            _animTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Блокируем использование предмета, когда курсор над иконкой
            CalculatedStyle dims = GetDimensions();
            if (Main.mouseX >= dims.X && Main.mouseX <= dims.X + dims.Width &&
                Main.mouseY >= dims.Y && Main.mouseY <= dims.Y + dims.Height)
            {
                Main.player[Main.myPlayer].mouseInterface = true;
            }

            // Обработка отложенного одиночного клика
            if (_pendingSingleClick && Environment.TickCount64 - _lastClickTime > DoubleClickDelayMs)
            {
                _pendingSingleClick = false;
                _onSingleClick?.Invoke();
            }

            // Перетаскивание иконки
            if (_dragging)
            {
                if (Main.mouseLeft && UserInterface.ActiveInstance != null)
                {
                    Vector2 mouse = UserInterface.ActiveInstance.MousePosition;
                    float newLeft = mouse.X - _dragOffset.X;
                    float newTop = mouse.Y - _dragOffset.Y;

                    if (Math.Abs(newLeft - Left.Pixels) > 4f || Math.Abs(newTop - Top.Pixels) > 4f)
                        _dragMoved = true;

                    float screenWidth = Parent != null ? Parent.GetInnerDimensions().Width : Main.screenWidth;
                    float screenHeight = Parent != null ? Parent.GetInnerDimensions().Height : Main.screenHeight;
                    float maxLeft = MathHelper.Max(0f, screenWidth - Width.Pixels);
                    float maxTop = MathHelper.Max(0f, screenHeight - Height.Pixels);

                    Left.Set(MathHelper.Clamp(newLeft, 0f, maxLeft), 0f);
                    Top.Set(MathHelper.Clamp(newTop, 0f, maxTop), 0f);
                    Recalculate();
                }
                else
                {
                    _dragging = false;
                }
            }
        }

        private void HandleClick()
        {
            long now = Environment.TickCount64;

            if (_pendingSingleClick && now - _lastClickTime <= DoubleClickDelayMs)
            {
                // Двойной клик
                _pendingSingleClick = false;
                _lastClickTime = 0;
                _onDoubleClick?.Invoke();
            }
            else
            {
                // Возможный первый клик из двойного
                _lastClickTime = now;
                _pendingSingleClick = true;
            }
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle dims = GetDimensions();
            Texture2D tex = _texture.Value;
            bool playing = _isPlaying != null && _isPlaying();

            float scale = Math.Min(dims.Width / tex.Width, dims.Height / tex.Height);

            float pulse = 1f;
            Color color = Color.White * 0.85f;

            if (playing)
            {
                // Анимация: пульсация размера и яркости
                pulse = 1f + 0.08f * (float)Math.Sin(_animTime * 6f);
                color = Color.Lerp(Color.White, Color.Cyan, 0.3f + 0.2f * (float)Math.Sin(_animTime * 6f));
            }

            float drawScale = scale * pulse;
            Vector2 drawSize = new Vector2(tex.Width * drawScale, tex.Height * drawScale);
            Vector2 pos = new Vector2(dims.X, dims.Y) + (new Vector2(dims.Width, dims.Height) - drawSize) / 2f;

            spriteBatch.Draw(tex, pos, null, color, 0f, Vector2.Zero, drawScale, SpriteEffects.None, 0f);
        }
    }
}