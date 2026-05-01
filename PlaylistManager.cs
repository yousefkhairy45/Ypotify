using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ypotify
{
    public class PlaylistManager
    {
        public BindingList<Track> ShufflePlayList {  get; set; }
        public BindingList<Track> DefaultPlaylist { get; set; }
        

        string folderPath = Path.Combine(Application.StartupPath, "Music Data","YJK");

        public PlaylistManager()
        {
            DefaultPlaylist = LoadFolder();
        }

        public BindingList<Track> LoadFolder()
        {
            return new BindingList<Track>(
                     Directory.GetFiles(folderPath, "*.mp3")
                        .Select(path => 
                        {
                                            using (var reader = new AudioFileReader(path))
                                            {
                                                 return new Track
                                                  {
                                                  Title = Path.GetFileNameWithoutExtension(path),
                                                  Path = path,
                                                  Duration = reader.TotalTime.ToString(@"mm\:ss"),
                                                  TotalSeconds = (int)reader.TotalTime.TotalSeconds
                                                  };
                                            }
                        }).ToList()
                        );
        }
        
    }
}
