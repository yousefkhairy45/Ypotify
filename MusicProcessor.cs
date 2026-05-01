using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Ypotify
{
    public class MusicProcessor
    {
        //string filePath = Path.Combine(Application.StartupPath, "Music Data", "YJK", "Terrified.mp3");
      
        public AudioFileReader audioFile;
        public WaveOutEvent outputDevice = new WaveOutEvent();
        public event EventHandler<OnVolumeChagedArgs> OnVolumeChaged;

        public void Play(string filePath)
        {
            if (outputDevice.PlaybackState == PlaybackState.Stopped)
            {
                audioFile = new AudioFileReader(filePath);
                outputDevice.Init(audioFile);
                outputDevice.Play();
            }
            else if (outputDevice.PlaybackState == PlaybackState.Paused)
            {

                outputDevice.Play();
            }
      }
        public void Pause()
        {
            outputDevice.Pause();
        }
        public void VolumeUp()
        {
            if ((outputDevice.Volume < .85f))
            {
                outputDevice.Volume += .15f;
                OnVolumeChaged?.Invoke(this, new OnVolumeChagedArgs(outputDevice.Volume));
            }
            else
            {
                outputDevice.Volume =1f;
                OnVolumeChaged?.Invoke(this, new OnVolumeChagedArgs(outputDevice.Volume));
            }
              
        }
        public void VolumeDown()
        {
            if ((outputDevice.Volume > .15f))
            {

                outputDevice.Volume -= .15f;
                OnVolumeChaged?.Invoke(this, new OnVolumeChagedArgs(outputDevice.Volume));
            }
            else
            {
                outputDevice.Volume = 0f;
                OnVolumeChaged?.Invoke(this, new OnVolumeChagedArgs(outputDevice.Volume));
            }


        }
        public void SetVolume(float value)
        {
            outputDevice.Volume = value;
        }
    }
    public class OnVolumeChagedArgs : EventArgs
    {
       public float VolumeValue { get; set; }
       public OnVolumeChagedArgs(float VolumeValue)
        {
           this.VolumeValue = VolumeValue;
        }

    }
}
