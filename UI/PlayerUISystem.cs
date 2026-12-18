using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace MyMusicPlayer.UI
{
    [Autoload(Side = ModSide.Client)]
    public class PlayerUISystem : ModSystem
    {
        private UserInterface _myInterface;
        private PlayerPanelUI _playerPanelUI;

        public override void Load()
        {
            if (!Main.dedServ)
            {
                _myInterface = new UserInterface();
                _playerPanelUI = new PlayerPanelUI();
                _playerPanelUI.Activate();
                _myInterface.SetState(_playerPanelUI);
            }
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (Main.gameMenu)
            {
                _playerPanelUI?.PauseAudio();
                return;
            }

            _myInterface?.Update(gameTime);
            _playerPanelUI?.UpdateAudio(gameTime);
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));
            if (mouseTextIndex != -1)
            {
                layers.Insert(mouseTextIndex, new LegacyGameInterfaceLayer(
                    "MyMusicPlayer: PlayerPanelUI",
                    delegate
                    {
                        if (!Main.gameMenu)
                            _myInterface?.Draw(Main.spriteBatch, new GameTime());
                        return true;
                    },
                    InterfaceScaleType.UI));
            }
        }

        public override void OnWorldUnload()
        {
            // Пауза вместо Stop: позиция сохраняется
            _playerPanelUI?.PauseAudio();
        }

        public override void Unload()
        {
            // При выгрузке мода освобождаем ресурсы
            _playerPanelUI?.DisposeAudio();
        }
    }
}