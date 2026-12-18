using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;
using Microsoft.Xna.Framework;
using Terraria.GameContent.UI.Elements;

namespace MyMusicPlayer.UI
{
    public class DraggablePanel : UIPanel
    {
        private Vector2 _dragOffset;
        private bool _dragging;

        public override void LeftMouseDown(UIMouseEvent evt)
        {
            if (evt.Target != this)
                return;

            base.LeftMouseDown(evt);

            HAlign = 0f;
            VAlign = 0f;
            Recalculate();

            var dims = GetDimensions();

            _dragOffset = new Vector2(
                evt.MousePosition.X - dims.X,
                evt.MousePosition.Y - dims.Y);
            _dragging = true;
        }

        public override void LeftMouseUp(UIMouseEvent evt)
        {
            base.LeftMouseUp(evt);
            _dragging = false;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            // Проверяем, находится ли курсор над панелью
            CalculatedStyle dims = GetDimensions();
            if (Main.mouseX >= dims.X && Main.mouseX <= dims.X + dims.Width &&
                Main.mouseY >= dims.Y && Main.mouseY <= dims.Y + dims.Height)
            {
                // Блокируем использование предмета, пока курсор над панелью
                Main.player[Main.myPlayer].mouseInterface = true;
            }

            if (_dragging && UserInterface.ActiveInstance != null)
            {
                Vector2 mouse = UserInterface.ActiveInstance.MousePosition;

                float screenWidth = Parent != null ? Parent.GetInnerDimensions().Width : Main.screenWidth;
                float screenHeight = Parent != null ? Parent.GetInnerDimensions().Height : Main.screenHeight;

                float maxLeft = MathHelper.Max(0f, screenWidth - Width.Pixels);
                float maxTop = MathHelper.Max(0f, screenHeight - Height.Pixels);

                Left.Set(MathHelper.Clamp(mouse.X - _dragOffset.X, 0f, maxLeft), 0f);
                Top.Set(MathHelper.Clamp(mouse.Y - _dragOffset.Y, 0f, maxTop), 0f);

                HAlign = 0f;
                VAlign = 0f;

                Recalculate();
            }
        }
    }
}
