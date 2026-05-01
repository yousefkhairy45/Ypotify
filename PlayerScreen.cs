using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Ypotify
{
    public partial class PlayerScreen : UserControl
    {
        private MusicProcessor Music_Processor {  get; set; }
        private PlaylistManager Playlist_Manager { get; set; }
        string filePath;
        bool isChangingTrack= false;

        Track CurrentTrack = new Track();
        public PlayerScreen(MusicProcessor musicProcessor, PlaylistManager playlistManager)
        {
            InitializeComponent();
            Music_Processor = musicProcessor;
            Playlist_Manager = playlistManager;


            QueqeList.DataSource = Playlist_Manager.DefaultPlaylist;
            QueqeList.SelectedIndex = -1;
            Music_Processor.OnVolumeChaged += Music_Processor_OnVolumeChaged;
            Music_Processor.outputDevice.PlaybackStopped += OutputDevice_PlaybackStopped;

            Music_Processor.outputDevice.Volume = tbVolumeTrackBar.Value/100f;
        }

        private void OutputDevice_PlaybackStopped(object sender, StoppedEventArgs e)
        {
            if (isChangingTrack) return;
            if (Music_Processor.audioFile != null &&
         Music_Processor.audioFile.CurrentTime >= Music_Processor.audioFile.TotalTime.Subtract(TimeSpan.FromMilliseconds(500)))
            {
                
                this.Invoke(new Action(() => {
                    btnNext.PerformClick();
                }));
            }
        }

        private void Music_Processor_OnVolumeChaged(object sender, OnVolumeChagedArgs e)
        {
            tbVolumeTrackBar.Value = (int)(e.VolumeValue * 100);
        }
        private void tbVolumeTrackBar_Scroll(object sender, ScrollEventArgs e)
        {
            Music_Processor.SetVolume(tbVolumeTrackBar.Value / 100f);
        }

        private void btnVolumeUp_Click(object sender, EventArgs e)
        {
            Music_Processor.VolumeUp();
        }

        private void btnVolumeDown_Click(object sender, EventArgs e)
        {
            Music_Processor.VolumeDown();
        }

        private void QueqeList_DrawItem(object sender, DrawItemEventArgs e)
        {

            if (e.Index < 0) return;

            Color backgroundColor = Color.FromArgb(20, 20, 20);
            Color selectedColor = Color.FromArgb(255, 205, 5);
            Color textColor = Color.White;
            Color selectedTextColor = Color.Black;

            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                e.Graphics.FillRectangle(new SolidBrush(selectedColor), e.Bounds);
                textColor = selectedTextColor;
            }
            else
            {
                e.Graphics.FillRectangle(new SolidBrush(backgroundColor), e.Bounds);
            }

            string songName = QueqeList.Items[e.Index].ToString();
            Font songFont = new Font("Segoe UI", 10, FontStyle.Regular);
            Rectangle textBounds = new Rectangle(e.Bounds.X + 15, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height);

            TextRenderer.DrawText(e.Graphics, songName, songFont, textBounds, textColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

            e.Graphics.DrawLine(new Pen(Color.FromArgb(40, 40, 40)), e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

        }

        private void tbSongTrackBar_Scroll(object sender, ScrollEventArgs e)
        {
            if (Music_Processor.audioFile != null)
            {
                Music_Processor.audioFile.CurrentTime = TimeSpan.FromSeconds(tbSongTrackBar.Value);
                lbCurrent.Text = Music_Processor.audioFile.CurrentTime.ToString(@"mm\:ss");
            }
               
        }

        private void timerPlayback_Tick(object sender, EventArgs e)
        {
            int currentSeconds = (int)Music_Processor.audioFile.CurrentTime.TotalSeconds;

            if (currentSeconds <= tbSongTrackBar.Maximum)
            {
                tbSongTrackBar.Value = currentSeconds;
            }
            lbCurrent.Text = Music_Processor.audioFile.CurrentTime.ToString(@"mm\:ss");
        }
        private void btnPlay_pause_Click(object sender, EventArgs e)
        {
            if (QueqeList.SelectedIndex > -1)
            {
                if (Music_Processor.outputDevice.PlaybackState == PlaybackState.Playing)
                {
                    Music_Processor.Pause();
                    timerPlayback.Stop();
                    btnPlay_pause.Image = Properties.Resources.play;

                }
                else
                {

                    Music_Processor.Play(filePath);
                    timerPlayback.Start();
                    btnPlay_pause.Image = Properties.Resources.pause;
                }
            }
            else
            {
               
                PlayByIndex(0);
                timerPlayback.Start();
                btnPlay_pause.Image = Properties.Resources.pause;
            }

            
        }
        private void PlayByIndex(int index)
        {
            
            QueqeList.SelectedIndex = index;
            var track = Playlist_Manager.DefaultPlaylist[index];
            isChangingTrack = true;
            filePath = track.Path;
            Music_Processor.outputDevice.Stop();
            Music_Processor.Play(filePath);
            Display_Track_Info(filePath);

            btnPlay_pause.Image = Properties.Resources.pause;
            timerPlayback.Start();
            isChangingTrack = false;
        }

        


        private void QueqeList_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (QueqeList.SelectedItem == null) return;
            else
            {
               
                PlayByIndex(QueqeList.SelectedIndex);
                
                Display_Track_Info(filePath);

            }
        }
        private void Display_Track_Info(string filePath)
        {
            lbSongName.Text = QueqeList.SelectedItem.ToString();
            tbSongTrackBar.Enabled = true;
            CurrentTrack = Playlist_Manager.DefaultPlaylist.First(s => s.Title == lbSongName.Text);
            lbEnd.Text = CurrentTrack.Duration;
            tbSongTrackBar.Maximum = CurrentTrack.TotalSeconds;
            AlbumCover.Image = GetAlbumArt(filePath);
        }




        private void btnNext_Click(object sender, EventArgs e)
        {
            int nextIndex = QueqeList.SelectedIndex + 1;

            if (nextIndex >= Playlist_Manager.DefaultPlaylist.Count)
                nextIndex = 0;
          
            PlayByIndex(nextIndex);


        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            int prevIndex = QueqeList.SelectedIndex - 1;

            if (prevIndex < 0)
                prevIndex = Playlist_Manager.DefaultPlaylist.Count - 1;
         
            PlayByIndex(prevIndex);

        }
        public Image GetAlbumArt(string filePath)
        {
            try
            {
                var file = TagLib.File.Create(filePath);

                if (file.Tag.Pictures.Length > 0)
                {
                    var bin = file.Tag.Pictures[0].Data.Data;
                    using (MemoryStream ms = new MemoryStream(bin))
                    {
                        return Image.FromStream(ms);
                    }
                }
            }
            catch
            {

                return Properties.Resources.Default_Album_Cover;
            }

            return Properties.Resources.Default_Album_Cover;
        }
    }
}
