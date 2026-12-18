using System;
using System.Collections.Generic;
using System.IO;
using NAudio.Wave;
using Terraria;
using Microsoft.Xna.Framework;

namespace MyMusicPlayer.UI
{
    public class AudioPlayer
    {
        private readonly List<string> _playlist = new List<string>();
        private int _currentIndex = -1;

        private AudioFileReader _reader;
        private WaveOutEvent _waveOut;

        private float _volume = 0.8f;
        private bool _stoppedByUser;

        public bool LoopPlaylist { get; set; } = true;
        public bool AutoPlayNext { get; set; } = true;

        public bool IsPlaying => _waveOut != null && _waveOut.PlaybackState == PlaybackState.Playing;
        public bool IsPaused => _waveOut != null && _waveOut.PlaybackState == PlaybackState.Paused;
        public bool HasTrack => _reader != null;
        public bool HasPlaylist => _playlist.Count > 0;

        public string CurrentTrackName =>
            _currentIndex >= 0 && _currentIndex < _playlist.Count
                ? Path.GetFileNameWithoutExtension(_playlist[_currentIndex])
                : "No track";

        public float Progress
        {
            get
            {
                if (_reader == null || _reader.TotalTime.TotalSeconds <= 0)
                    return 0f;

                return MathHelper.Clamp(
                    (float)(_reader.CurrentTime.TotalSeconds / _reader.TotalTime.TotalSeconds),
                    0f, 1f);
            }
        }

        public float Volume
        {
            get => _volume;
            set
            {
                _volume = MathHelper.Clamp(value, 0f, 1f);
                if (_reader != null)
                    _reader.Volume = _volume;
            }
        }

        public bool LoadFolder(string folderPath)
        {
            Dispose();
            _playlist.Clear();
            _currentIndex = -1;

            if (!Directory.Exists(folderPath))
            {
                Main.NewText($"Папка не найдена: {folderPath}", Color.Red);
                return false;
            }

            string[] supported = { ".wav", ".mp3", ".ogg", ".flac", ".m4a" };
            var files = new List<string>();
            foreach (string file in Directory.GetFiles(folderPath))
            {
                if (Array.Exists(supported, ext =>
                    ext.Equals(Path.GetExtension(file), StringComparison.OrdinalIgnoreCase)))
                {
                    files.Add(file);
                }
            }

            if (files.Count == 0)
            {
                Main.NewText($"В папке нет поддерживаемых аудиофайлов: {folderPath}", Color.Red);
                return false;
            }

            files.Sort();
            _playlist.AddRange(files);

            // Пробуем загрузить первый играбельный файл
            for (int i = 0; i < _playlist.Count; i++)
            {
                if (LoadTrack(i))
                    return true;
            }

            Main.NewText("Не удалось загрузить ни один файл из папки.", Color.Red);
            return false;
        }

        public bool LoadTrack(int index)
        {
            if (index < 0 || index >= _playlist.Count)
                return false;

            Dispose();

            try
            {
                _reader = new AudioFileReader(_playlist[index]);
                _reader.Volume = _volume;

                _waveOut = new WaveOutEvent();
                _waveOut.Init(_reader);

                _currentIndex = index;
                _stoppedByUser = false;
                return true;
            }
            catch (Exception ex)
            {
                Main.NewText($"Ошибка загрузки {Path.GetFileName(_playlist[index])}: {ex.Message}", Color.Red);
                Dispose();
                return false;
            }
        }

        public void Update(GameTime gameTime)
        {
            if (_stoppedByUser || _waveOut == null || _reader == null)
                return;

            // Трек закончился естественным образом
            bool reachedEnd =
                _waveOut.PlaybackState == PlaybackState.Stopped &&
                _reader.TotalTime.TotalSeconds > 0 &&
                _reader.CurrentTime >= _reader.TotalTime - TimeSpan.FromMilliseconds(300);

            if (reachedEnd && AutoPlayNext && _playlist.Count > 1)
            {
                int next = _currentIndex + 1;
                if (next >= _playlist.Count)
                    next = LoopPlaylist ? 0 : _playlist.Count - 1;

                if (next != _currentIndex && LoadTrack(next))
                {
                    Play();
                }
            }
        }

        public void Play()
        {
            if (_waveOut == null)
            {
                if (_playlist.Count > 0 && _currentIndex < 0)
                    LoadTrack(0);
                else
                    return;
            }

            _stoppedByUser = false;

            if (_waveOut.PlaybackState == PlaybackState.Paused)
            {
                _waveOut.Play();
            }
            else if (_waveOut.PlaybackState == PlaybackState.Stopped)
            {
                _reader.CurrentTime = TimeSpan.Zero;
                _waveOut.Play();
            }
        }

        public void Pause()
        {
            if (_waveOut != null && _waveOut.PlaybackState == PlaybackState.Playing)
                _waveOut.Pause();
        }

        public void Stop()
        {
            if (_waveOut != null)
            {
                _stoppedByUser = true;
                _waveOut.Stop();
                if (_reader != null)
                    _reader.CurrentTime = TimeSpan.Zero;
            }
        }

        public void Seek(float progress)
        {
            if (_reader == null) return;

            progress = MathHelper.Clamp(progress, 0f, 1f);
            _reader.CurrentTime = TimeSpan.FromSeconds(_reader.TotalTime.TotalSeconds * progress);
        }

        public void PlayNext()
        {
            if (_playlist.Count == 0) return;

            int next = _currentIndex + 1;
            if (next >= _playlist.Count)
                next = LoopPlaylist ? 0 : _playlist.Count - 1;

            if (LoadTrack(next))
                Play();
        }

        public void PlayPrevious()
        {
            if (_playlist.Count == 0) return;

            int prev = _currentIndex - 1;
            if (prev < 0)
                prev = LoopPlaylist ? _playlist.Count - 1 : 0;

            if (LoadTrack(prev))
                Play();
        }

        public void Dispose()
        {
            if (_waveOut != null)
            {
                _waveOut.Stop();
                _waveOut.Dispose();
                _waveOut = null;
            }

            if (_reader != null)
            {
                _reader.Dispose();
                _reader = null;
            }

            _stoppedByUser = false;
        }

        public void TogglePlayPause()
        {
            if (IsPlaying)
                Pause();
            else
                Play();
        }
    }
}