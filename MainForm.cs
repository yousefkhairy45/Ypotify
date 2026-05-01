using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ypotify
{
    public partial class MainForm : Form
    {
        MusicProcessor musicProcessor = new MusicProcessor();
        PlaylistManager playlistManager = new PlaylistManager();
        PlayerScreen playerScreen;
        public MainForm()
        {
            InitializeComponent();
            playerScreen = new PlayerScreen(musicProcessor, playlistManager);
            playerScreen.Dock = DockStyle.Fill;
            MainPanel.Controls.Add(playerScreen);


        }
    }
}
