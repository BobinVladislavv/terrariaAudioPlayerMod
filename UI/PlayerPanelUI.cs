using System;
using System.Windows.Forms; // для FolderBrowserDialog
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.ModLoader.UI;
using Microsoft.Xna.Framework;
using Terraria.GameContent.UI.Elements;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace MyMusicPlayer.UI
{
    public class PlayerPanelUI : UIState
    {
        private DraggablePanel panel;
        private AudioPlayer _audioPlayer = new AudioPlayer();
        private UIText _trackLabel;
        private string _lastTrackName = "";
        private CollapsedPlayerIcon collapsedIcon;
        private bool _isCollapsed;

        public UIProgressBar ProgressBar { get; private set; }

        // Папка по умолчанию (можно оставить или убрать)
        private const string DefaultAudioFolderPath = @"D:\games\mus\wav";

        public override void OnInitialize()
        {
            panel = createPanel(new Color(63, 82, 151) * 0.8f, Color.Gold, 320f, 180f);
            Append(panel);

            _trackLabel = new UIText("Music Player");
            _trackLabel.HAlign = 0.5f;
            _trackLabel.Top.Set(8f, 0f);
            panel.Append(_trackLabel);

            // Прогресс-бар уменьшен, чтобы справа поместилась кнопка папки
            ProgressBar = new UIProgressBar(210f, 20f);
            ProgressBar.Left.Set(40f, 0f);
            ProgressBar.Top.Set(40f, 0f);
            ProgressBar.OnSeek += progress => _audioPlayer.Seek(progress);
            panel.Append(ProgressBar);

            // Кнопка выбора папки (справа от прогресс-бара)
            Asset<Texture2D> folderTexture = ModContent.Request<Texture2D>("MyMusicPlayer/Assets/UI/folder", AssetRequestMode.ImmediateLoad);
            var folderButton = createIconButton(260f, 35f, folderTexture, 30f);
            folderButton.OnLeftClick += (evt, element) => OpenFolderDialog();

            // Текстуры основных кнопок и стрелок
            Asset<Texture2D> playTexture = ModContent.Request<Texture2D>("MyMusicPlayer/Assets/UI/play", AssetRequestMode.ImmediateLoad);
            Asset<Texture2D> pauseTexture = ModContent.Request<Texture2D>("MyMusicPlayer/Assets/UI/pause", AssetRequestMode.ImmediateLoad);
            Asset<Texture2D> stopTexture = ModContent.Request<Texture2D>("MyMusicPlayer/Assets/UI/stop", AssetRequestMode.ImmediateLoad);
            Asset<Texture2D> leftTexture = ModContent.Request<Texture2D>("MyMusicPlayer/Assets/UI/left", AssetRequestMode.ImmediateLoad);
            Asset<Texture2D> rightTexture = ModContent.Request<Texture2D>("MyMusicPlayer/Assets/UI/right", AssetRequestMode.ImmediateLoad);
            Asset<Texture2D> plusTexture = ModContent.Request<Texture2D>("MyMusicPlayer/Assets/UI/plus", AssetRequestMode.ImmediateLoad);
            Asset<Texture2D> minusTexture = ModContent.Request<Texture2D>("MyMusicPlayer/Assets/UI/minus", AssetRequestMode.ImmediateLoad);
            // Иконка свёрнутой панели
            Asset<Texture2D> iconTexture = ModContent.Request<Texture2D>("MyMusicPlayer/Assets/icon/headphones", AssetRequestMode.ImmediateLoad);
            collapsedIcon = new CollapsedPlayerIcon(
                iconTexture,
                () => _audioPlayer.IsPlaying,
                () =>
                {
                    if (!_audioPlayer.HasTrack && !_audioPlayer.HasPlaylist)
                        _audioPlayer.LoadFolder(DefaultAudioFolderPath);

                    _audioPlayer.TogglePlayPause();
                },
                Expand
            );
            collapsedIcon.Width.Set(48f, 0f);
            collapsedIcon.Height.Set(48f, 0f);

            // Кнопка сворачивания (X) в правом верхнем углу панели
            var closeButton = new UIPanel();
            closeButton.Width.Set(24f, 0f);
            closeButton.Height.Set(24f, 0f);
            closeButton.Left.Set(320f - 28f, 0f);
            closeButton.Top.Set(6f, 0f);
            closeButton.SetPadding(0f);
            closeButton.BackgroundColor = new Color(120, 40, 40) * 0.9f;
            closeButton.BorderColor = Color.Gold;

            var closeText = new UIText("X");
            closeText.HAlign = 0.5f;
            closeText.VAlign = 0.5f;
            closeButton.Append(closeText);

            closeButton.OnLeftClick += (evt, el) => Collapse();
            panel.Append(closeButton);
            float buttonSize = 40f;
            float containerSize = buttonSize + 8f; // 48f
            float gap = 10f;
            float volButtonSize = 16f;

            // 5 кнопок: Left, Play, Pause, Stop, Right
            // Общая ширина = 5*48 + 4*10 = 280, startX = (300-280)/2 = 10
            float startX = 10f;
            float startY = 80f;

            var leftButton = createIconButton(startX, startY, leftTexture, buttonSize);
            var startButton = createIconButton(startX + (containerSize + gap), startY, playTexture, buttonSize);
            var pauseButton = createIconButton(startX + (containerSize + gap) * 2f, startY, pauseTexture, buttonSize);
            var stopButton = createIconButton(startX + (containerSize + gap) * 3f, startY, stopTexture, buttonSize);
            var rightButton = createIconButton(startX + (containerSize + gap) * 4f, startY, rightTexture, buttonSize);
            var plusButton = createIconButton(12f, 28f, plusTexture, volButtonSize);
            var minusButton = createIconButton(12f, 52f, minusTexture, volButtonSize);

            // Обработчики
            startButton.OnLeftClick += (evt, element) =>
            {
                if (!_audioPlayer.HasPlaylist)
                    _audioPlayer.LoadFolder(DefaultAudioFolderPath);
                _audioPlayer.Play();
            };

            pauseButton.OnLeftClick += (evt, element) => _audioPlayer.Pause();

            stopButton.OnLeftClick += (evt, element) =>
            {
                _audioPlayer.Stop();
                ProgressBar.Progress = 0f;
            };

            leftButton.OnLeftClick += (evt, element) =>
            {
                if (_audioPlayer.Progress > 0.01f)
                    _audioPlayer.Seek(0f);          // перемотка в начало
                else
                    _audioPlayer.PlayPrevious();    // предыдущий трек
            };

            rightButton.OnLeftClick += (evt, element) => _audioPlayer.PlayNext();

            plusButton.OnLeftClick += (evt, element) =>
            {
                _audioPlayer.Volume += 0.1f;
                Main.NewText($"Громкость: {(int)System.Math.Round(_audioPlayer.Volume * 100)}%", Color.LightBlue);
            };

            minusButton.OnLeftClick += (evt, element) =>
            {
                _audioPlayer.Volume -= 0.1f;
                Main.NewText($"Громкость: {(int)System.Math.Round(_audioPlayer.Volume * 100)}%", Color.LightBlue);
            };
        }

        private void OpenFolderDialog()
        {
            // NFD_PickFolder возвращает результат в out-параметре
            var result = nativefiledialog.NFD_PickFolder(null, out string selectedPath);

            if (result == nativefiledialog.nfdresult_t.NFD_OKAY && !string.IsNullOrEmpty(selectedPath))
            {
                if (_audioPlayer.LoadFolder(selectedPath))
                {
                    _audioPlayer.Play();
                    Main.NewText($"Загружена папка: {selectedPath}", Color.LightGreen);
                }
            }
        }

        public override void ScrollWheel(UIScrollWheelEvent evt)
        {
            base.ScrollWheel(evt);

            if (panel != null && panel.IsMouseHovering)
            {
                if (evt.ScrollWheelValue > 0)
                    _audioPlayer.PlayPrevious();
                else if (evt.ScrollWheelValue < 0)
                    _audioPlayer.PlayNext();
            }
        }

        public void UpdateAudio(GameTime gameTime)
        {
            _audioPlayer.Update(gameTime);

            if (ProgressBar != null && !ProgressBar.IsDragging)
                ProgressBar.Progress = _audioPlayer.Progress;

            if (_trackLabel != null)
            {
                string name = _audioPlayer.CurrentTrackName;
                if (name != _lastTrackName)
                {
                    _lastTrackName = name;
                    _trackLabel.SetText(Truncate(name, 24));
                }
            }
        }

        private static string Truncate(string s, int max)
        {
            if (string.IsNullOrEmpty(s) || s.Length <= max)
                return s;
            return s.Substring(0, max - 3) + "...";
        }

        public void PauseAudio() => _audioPlayer.Pause();

        public void StopAudio()
        {
            _audioPlayer.Stop();
            if (ProgressBar != null)
                ProgressBar.Progress = 0f;
        }

        public void DisposeAudio()
        {
            _audioPlayer.Dispose();
            if (ProgressBar != null)
                ProgressBar.Progress = 0f;
        }

        private DraggablePanel createPanel(Color backgroundColor, Color borderColor, float width = 300f, float height = 180f)
        {
            var newPanel = new DraggablePanel();
            newPanel.Width.Set(width, 0f);
            newPanel.Height.Set(height, 0f);

            float maxLeft = MathHelper.Max(0f, Main.screenWidth - width - 600f);
            newPanel.Top.Set(100f, 0f);
            newPanel.Left.Set(maxLeft, 0f);

            newPanel.BackgroundColor = backgroundColor;
            newPanel.BorderColor = borderColor;
            return newPanel;
        }

        private ScaledImageButton createIconButton(float left, float top, Asset<Texture2D> buttonTexture, float size = 40f)
        {
            var container = new UIPanel();
            container.Width.Set(size + 8f, 0f);
            container.Height.Set(size + 8f, 0f);
            container.Left.Set(left, 0f);
            container.Top.Set(top, 0f);
            container.BackgroundColor = new Color(30, 40, 80) * 0.9f;
            container.BorderColor = Color.Gold;
            container.SetPadding(0f);

            var button = new ScaledImageButton(buttonTexture);
            button.Width.Set(size, 0f);
            button.Height.Set(size, 0f);
            button.Left.Set(4f, 0f);
            button.Top.Set(4f, 0f);

            container.Append(button);
            panel.Append(container);
            return button;
        }

        private void Collapse()
        {
            if (_isCollapsed) return;
            _isCollapsed = true;

            var dims = panel.GetDimensions();
            float screenWidth = Parent != null ? Parent.GetInnerDimensions().Width : Main.screenWidth;
            float screenHeight = Parent != null ? Parent.GetInnerDimensions().Height : Main.screenHeight;

            float left = MathHelper.Clamp(dims.X, 0f, MathHelper.Max(0f, screenWidth - collapsedIcon.Width.Pixels));
            float top = MathHelper.Clamp(dims.Y, 0f, MathHelper.Max(0f, screenHeight - collapsedIcon.Height.Pixels));

            panel.Remove();

            collapsedIcon.Left.Set(left, 0f);
            collapsedIcon.Top.Set(top, 0f);
            collapsedIcon.Recalculate();
            Append(collapsedIcon);
        }

        private void Expand()
        {
            if (!_isCollapsed) return;
            _isCollapsed = false;

            var dims = collapsedIcon.GetDimensions();
            float screenWidth = Parent != null ? Parent.GetInnerDimensions().Width : Main.screenWidth;
            float screenHeight = Parent != null ? Parent.GetInnerDimensions().Height : Main.screenHeight;

            float left = MathHelper.Clamp(dims.X, 0f, MathHelper.Max(0f, screenWidth - panel.Width.Pixels));
            float top = MathHelper.Clamp(dims.Y, 0f, MathHelper.Max(0f, screenHeight - panel.Height.Pixels));

            collapsedIcon.Remove();

            panel.HAlign = 0f;
            panel.VAlign = 0f;
            panel.Left.Set(left, 0f);
            panel.Top.Set(top, 0f);
            panel.Recalculate();
            Append(panel);
        }
    }
}