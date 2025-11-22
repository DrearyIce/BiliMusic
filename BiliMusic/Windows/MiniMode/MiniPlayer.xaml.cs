using BiliMusic.Controls;
using BiliMusic.Models;
using BiliMusic.Models.MiniMode;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BiliMusic.Windows.MiniMode
{
    /// <summary>
    /// MiniPlayer.xaml 的交互逻辑
    /// </summary>
    public partial class MiniPlayer : Window
    {
        PlayingView parentView;
        public MiniPlayer(PlayingView _parentview)
        {
            InitializeComponent();

            parentView = _parentview;
            LocationChanged += MiniPlayer_LocationChanged;
            PlayBtn.Click += PlayBtn_Click;
            PusBtn.Click += PusBtn_Click;
            Loaded += MiniPlayer_Loaded;
        }

        Models.MiniMode.AudioCapture audioCapture = new Models.MiniMode.AudioCapture();

        //int dT = 0; double prebarval = 0;
        private void MiniPlayer_Loaded(object sender, RoutedEventArgs e)
        {
            audioCapture.init();
            Thread auCapThread = new Thread(() =>
            {
                while (true)
                {
                    Thread.Sleep(20);
                    if (parentView.inminiMode)
                    {
                        double s = audioCapture.GetAu();
                        Dispatcher.Invoke(() =>
                        {
                            if (s >= 0) 
                            {
                                BgFill.Opacity = s * 0.8;
                                parc.ParticlesCount = (int)((parc.ParticlesCount + (s * 20))/1.1);
                                parc.MaxSize = 5 + s * 10;
                                parc.MinSpeed = 2 + s * 50;
                                parc.MaxSpeed = 2 + s * 55;
                                if (parc.MinSpeed < 5)
                                { parc.MinSpeed = 5; parc.MaxSpeed = 6; }
                                //Debug.WriteLine(s);
                            }
                        });
                    }
                }
            });
            auCapThread.Start();
        }

        private void PusBtn_Click(object sender, RoutedEventArgs e)
        {
            parentView.Media.Pause();
            parentView.ChangePlayButtonStyle(PlayState.Paused);
        }

        private void PlayBtn_Click(object sender, RoutedEventArgs e)
        {
            parentView.Media.Play();
            parentView.ChangePlayButtonStyle(PlayState.Playing);
        }

        private void MiniPlayer_LocationChanged(object? sender, EventArgs e)
        {
            Top = 0;
        }

        public void RefreshMusicInfo(Song song)
        {
            Title.Text = song.Title;
            BgFill.Source = BitmapFrame.Create(new Uri(song.Pic + "@100w_50h_1c"));

            try
            {
                var webcli = new System.Net.WebClient();
                Bitmap bmp = new Bitmap(webcli.OpenRead(song.Pic + "@1w_1h_1c"));
                System.Drawing.Color c = bmp.GetPixel(0, 0);
                if (c.GetBrightness() <= 0.25)
                {
                    c = System.Drawing.Color.FromArgb(c.R * 2, c.G * 2, c.B * 2);
                    Debug.WriteLine("BR, - new");
                }
                Debug.WriteLine("Color :" + c.R + " " + c.G + " " + c.B);
                parc.ParticlesBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(c.A, c.R, c.G, c.B));
            }
            catch { parc.ParticlesBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 0, 0)); }
        }

        public void RefreshPlayState(PlayState playState)
        {
            PlayBtn.IsEnabled = true;
            if (playState == PlayState.Playing)
            {
                PlayBtn.Visibility = Visibility.Collapsed;
                PusBtn.Visibility = Visibility.Visible;
            }
            else if (playState == PlayState.Paused)
            {
                PlayBtn.Visibility = Visibility.Visible;
                PusBtn.Visibility = Visibility.Collapsed;
            }
            else
            {
                PlayBtn.Visibility = Visibility.Visible;
                PlayBtn.IsEnabled = false;
                PusBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void Border_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                this.DragMove();
        }
    }

}
