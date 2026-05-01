namespace Ypotify
{
    partial class PlayerScreen
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PlayerScreen));
            this.QueqeList = new System.Windows.Forms.ListBox();
            this.PlayerPanel = new System.Windows.Forms.Panel();
            this.lbCurrent = new System.Windows.Forms.Label();
            this.lbEnd = new System.Windows.Forms.Label();
            this.tbSongTrackBar = new Guna.UI2.WinForms.Guna2TrackBar();
            this.lbSongName = new System.Windows.Forms.Label();
            this.tbVolumeTrackBar = new Guna.UI2.WinForms.Guna2TrackBar();
            this.lbYourPlayList = new System.Windows.Forms.Label();
            this.timerPlayback = new System.Windows.Forms.Timer(this.components);
            this.AlbumCover = new Bunifu.UI.WinForms.BunifuPictureBox();
            this.btnVolumeDown = new Bunifu.UI.WinForms.BunifuImageButton();
            this.btnVolumeUp = new Bunifu.UI.WinForms.BunifuImageButton();
            this.btnPlay_pause = new Bunifu.UI.WinForms.BunifuImageButton();
            this.btnPrevious = new Bunifu.UI.WinForms.BunifuImageButton();
            this.btnNext = new Bunifu.UI.WinForms.BunifuImageButton();
            this.PlayerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AlbumCover)).BeginInit();
            this.SuspendLayout();
            // 
            // QueqeList
            // 
            this.QueqeList.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.QueqeList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(27)))));
            this.QueqeList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.QueqeList.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.QueqeList.FormattingEnabled = true;
            this.QueqeList.ItemHeight = 40;
            this.QueqeList.Location = new System.Drawing.Point(885, 110);
            this.QueqeList.Margin = new System.Windows.Forms.Padding(0);
            this.QueqeList.Name = "QueqeList";
            this.QueqeList.Size = new System.Drawing.Size(395, 440);
            this.QueqeList.TabIndex = 3;
            this.QueqeList.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.QueqeList_DrawItem);
            this.QueqeList.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.QueqeList_MouseDoubleClick);
            // 
            // PlayerPanel
            // 
            this.PlayerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.PlayerPanel.Controls.Add(this.lbCurrent);
            this.PlayerPanel.Controls.Add(this.lbEnd);
            this.PlayerPanel.Controls.Add(this.tbSongTrackBar);
            this.PlayerPanel.Controls.Add(this.btnVolumeDown);
            this.PlayerPanel.Controls.Add(this.btnVolumeUp);
            this.PlayerPanel.Controls.Add(this.lbSongName);
            this.PlayerPanel.Controls.Add(this.btnPlay_pause);
            this.PlayerPanel.Controls.Add(this.btnPrevious);
            this.PlayerPanel.Controls.Add(this.tbVolumeTrackBar);
            this.PlayerPanel.Controls.Add(this.btnNext);
            this.PlayerPanel.Location = new System.Drawing.Point(1, 550);
            this.PlayerPanel.Margin = new System.Windows.Forms.Padding(0);
            this.PlayerPanel.Name = "PlayerPanel";
            this.PlayerPanel.Size = new System.Drawing.Size(1279, 134);
            this.PlayerPanel.TabIndex = 2;
            // 
            // lbCurrent
            // 
            this.lbCurrent.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCurrent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(179)))), ((int)(((byte)(179)))));
            this.lbCurrent.Location = new System.Drawing.Point(336, 22);
            this.lbCurrent.Name = "lbCurrent";
            this.lbCurrent.Size = new System.Drawing.Size(68, 30);
            this.lbCurrent.TabIndex = 16;
            this.lbCurrent.Text = "0:00";
            this.lbCurrent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbEnd
            // 
            this.lbEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbEnd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(179)))), ((int)(((byte)(179)))));
            this.lbEnd.Location = new System.Drawing.Point(830, 22);
            this.lbEnd.Name = "lbEnd";
            this.lbEnd.Size = new System.Drawing.Size(68, 30);
            this.lbEnd.TabIndex = 14;
            this.lbEnd.Text = "0:00";
            this.lbEnd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbSongTrackBar
            // 
            this.tbSongTrackBar.Enabled = false;
            this.tbSongTrackBar.FillColor = System.Drawing.Color.DimGray;
            this.tbSongTrackBar.HoverState.Parent = this.tbSongTrackBar;
            this.tbSongTrackBar.HoverState.ThumbColor = System.Drawing.Color.Gold;
            this.tbSongTrackBar.Location = new System.Drawing.Point(410, 22);
            this.tbSongTrackBar.Name = "tbSongTrackBar";
            this.tbSongTrackBar.Size = new System.Drawing.Size(414, 30);
            this.tbSongTrackBar.TabIndex = 13;
            this.tbSongTrackBar.ThumbColor = System.Drawing.Color.White;
            this.tbSongTrackBar.Value = 0;
            this.tbSongTrackBar.Scroll += new System.Windows.Forms.ScrollEventHandler(this.tbSongTrackBar_Scroll);
            // 
            // lbSongName
            // 
            this.lbSongName.Font = new System.Drawing.Font("Segoe MDL2 Assets", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSongName.ForeColor = System.Drawing.Color.White;
            this.lbSongName.Location = new System.Drawing.Point(18, 9);
            this.lbSongName.Name = "lbSongName";
            this.lbSongName.Size = new System.Drawing.Size(280, 49);
            this.lbSongName.TabIndex = 9;
            this.lbSongName.Text = "Song Name";
            // 
            // tbVolumeTrackBar
            // 
            this.tbVolumeTrackBar.FillColor = System.Drawing.Color.LightGray;
            this.tbVolumeTrackBar.HoverState.Parent = this.tbVolumeTrackBar;
            this.tbVolumeTrackBar.LargeChange = 2;
            this.tbVolumeTrackBar.Location = new System.Drawing.Point(1012, 58);
            this.tbVolumeTrackBar.Name = "tbVolumeTrackBar";
            this.tbVolumeTrackBar.Size = new System.Drawing.Size(199, 30);
            this.tbVolumeTrackBar.TabIndex = 4;
            this.tbVolumeTrackBar.ThumbColor = System.Drawing.Color.Gold;
            this.tbVolumeTrackBar.Value = 60;
            this.tbVolumeTrackBar.Scroll += new System.Windows.Forms.ScrollEventHandler(this.tbVolumeTrackBar_Scroll);
            // 
            // lbYourPlayList
            // 
            this.lbYourPlayList.Font = new System.Drawing.Font("Simplified Arabic", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lbYourPlayList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(249)))), ((int)(((byte)(246)))));
            this.lbYourPlayList.Location = new System.Drawing.Point(885, 39);
            this.lbYourPlayList.Margin = new System.Windows.Forms.Padding(0);
            this.lbYourPlayList.Name = "lbYourPlayList";
            this.lbYourPlayList.Size = new System.Drawing.Size(280, 60);
            this.lbYourPlayList.TabIndex = 10;
            this.lbYourPlayList.Text = "YourPlayList";
            this.lbYourPlayList.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timerPlayback
            // 
            this.timerPlayback.Interval = 1000;
            this.timerPlayback.Tick += new System.EventHandler(this.timerPlayback_Tick);
            // 
            // AlbumCover
            // 
            this.AlbumCover.AllowFocused = false;
            this.AlbumCover.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.AlbumCover.AutoSizeHeight = true;
            this.AlbumCover.BorderRadius = 0;
            this.AlbumCover.Image = global::Ypotify.Properties.Resources.Default_Album_Cover;
            this.AlbumCover.IsCircle = false;
            this.AlbumCover.Location = new System.Drawing.Point(26, 131);
            this.AlbumCover.Name = "AlbumCover";
            this.AlbumCover.Size = new System.Drawing.Size(319, 319);
            this.AlbumCover.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.AlbumCover.TabIndex = 11;
            this.AlbumCover.TabStop = false;
            this.AlbumCover.Type = Bunifu.UI.WinForms.BunifuPictureBox.Types.Square;
            // 
            // btnVolumeDown
            // 
            this.btnVolumeDown.ActiveImage = null;
            this.btnVolumeDown.AllowAnimations = true;
            this.btnVolumeDown.AllowBuffering = false;
            this.btnVolumeDown.AllowToggling = false;
            this.btnVolumeDown.AllowZooming = true;
            this.btnVolumeDown.AllowZoomingOnFocus = false;
            this.btnVolumeDown.BackColor = System.Drawing.Color.Transparent;
            this.btnVolumeDown.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnVolumeDown.ErrorImage = ((System.Drawing.Image)(resources.GetObject("btnVolumeDown.ErrorImage")));
            this.btnVolumeDown.FadeWhenInactive = false;
            this.btnVolumeDown.Flip = Bunifu.UI.WinForms.BunifuImageButton.FlipOrientation.Normal;
            this.btnVolumeDown.Image = global::Ypotify.Properties.Resources.volume;
            this.btnVolumeDown.ImageActive = null;
            this.btnVolumeDown.ImageLocation = null;
            this.btnVolumeDown.ImageMargin = 0;
            this.btnVolumeDown.ImageSize = new System.Drawing.Size(29, 29);
            this.btnVolumeDown.ImageZoomSize = new System.Drawing.Size(30, 30);
            this.btnVolumeDown.InitialImage = ((System.Drawing.Image)(resources.GetObject("btnVolumeDown.InitialImage")));
            this.btnVolumeDown.Location = new System.Drawing.Point(976, 58);
            this.btnVolumeDown.Name = "btnVolumeDown";
            this.btnVolumeDown.Rotation = 0;
            this.btnVolumeDown.ShowActiveImage = true;
            this.btnVolumeDown.ShowCursorChanges = true;
            this.btnVolumeDown.ShowImageBorders = true;
            this.btnVolumeDown.ShowSizeMarkers = false;
            this.btnVolumeDown.Size = new System.Drawing.Size(30, 30);
            this.btnVolumeDown.TabIndex = 12;
            this.btnVolumeDown.ToolTipText = "";
            this.btnVolumeDown.WaitOnLoad = false;
            this.btnVolumeDown.Zoom = 0;
            this.btnVolumeDown.ZoomSpeed = 10;
            this.btnVolumeDown.Click += new System.EventHandler(this.btnVolumeDown_Click);
            // 
            // btnVolumeUp
            // 
            this.btnVolumeUp.ActiveImage = null;
            this.btnVolumeUp.AllowAnimations = true;
            this.btnVolumeUp.AllowBuffering = false;
            this.btnVolumeUp.AllowToggling = false;
            this.btnVolumeUp.AllowZooming = true;
            this.btnVolumeUp.AllowZoomingOnFocus = false;
            this.btnVolumeUp.AutoValidate = System.Windows.Forms.AutoValidate.Disable;
            this.btnVolumeUp.BackColor = System.Drawing.Color.Transparent;
            this.btnVolumeUp.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnVolumeUp.ErrorImage = ((System.Drawing.Image)(resources.GetObject("btnVolumeUp.ErrorImage")));
            this.btnVolumeUp.FadeWhenInactive = false;
            this.btnVolumeUp.Flip = Bunifu.UI.WinForms.BunifuImageButton.FlipOrientation.Normal;
            this.btnVolumeUp.Image = global::Ypotify.Properties.Resources.volume_Up;
            this.btnVolumeUp.ImageActive = null;
            this.btnVolumeUp.ImageLocation = null;
            this.btnVolumeUp.ImageMargin = 0;
            this.btnVolumeUp.ImageSize = new System.Drawing.Size(29, 29);
            this.btnVolumeUp.ImageZoomSize = new System.Drawing.Size(30, 30);
            this.btnVolumeUp.InitialImage = ((System.Drawing.Image)(resources.GetObject("btnVolumeUp.InitialImage")));
            this.btnVolumeUp.Location = new System.Drawing.Point(1236, 58);
            this.btnVolumeUp.Name = "btnVolumeUp";
            this.btnVolumeUp.Rotation = 0;
            this.btnVolumeUp.ShowActiveImage = true;
            this.btnVolumeUp.ShowCursorChanges = true;
            this.btnVolumeUp.ShowImageBorders = true;
            this.btnVolumeUp.ShowSizeMarkers = false;
            this.btnVolumeUp.Size = new System.Drawing.Size(30, 30);
            this.btnVolumeUp.TabIndex = 11;
            this.btnVolumeUp.ToolTipText = "";
            this.btnVolumeUp.WaitOnLoad = false;
            this.btnVolumeUp.Zoom = 0;
            this.btnVolumeUp.ZoomSpeed = 10;
            this.btnVolumeUp.Click += new System.EventHandler(this.btnVolumeUp_Click);
            // 
            // btnPlay_pause
            // 
            this.btnPlay_pause.ActiveImage = null;
            this.btnPlay_pause.AllowAnimations = true;
            this.btnPlay_pause.AllowBuffering = false;
            this.btnPlay_pause.AllowToggling = false;
            this.btnPlay_pause.AllowZooming = true;
            this.btnPlay_pause.AllowZoomingOnFocus = false;
            this.btnPlay_pause.BackColor = System.Drawing.Color.Transparent;
            this.btnPlay_pause.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnPlay_pause.ErrorImage = ((System.Drawing.Image)(resources.GetObject("btnPlay_pause.ErrorImage")));
            this.btnPlay_pause.FadeWhenInactive = false;
            this.btnPlay_pause.Flip = Bunifu.UI.WinForms.BunifuImageButton.FlipOrientation.Normal;
            this.btnPlay_pause.Image = global::Ypotify.Properties.Resources.play;
            this.btnPlay_pause.ImageActive = null;
            this.btnPlay_pause.ImageLocation = null;
            this.btnPlay_pause.ImageMargin = 0;
            this.btnPlay_pause.ImageSize = new System.Drawing.Size(52, 49);
            this.btnPlay_pause.ImageZoomSize = new System.Drawing.Size(53, 50);
            this.btnPlay_pause.InitialImage = ((System.Drawing.Image)(resources.GetObject("btnPlay_pause.InitialImage")));
            this.btnPlay_pause.Location = new System.Drawing.Point(602, 58);
            this.btnPlay_pause.Name = "btnPlay_pause";
            this.btnPlay_pause.Rotation = 0;
            this.btnPlay_pause.ShowActiveImage = true;
            this.btnPlay_pause.ShowCursorChanges = true;
            this.btnPlay_pause.ShowImageBorders = false;
            this.btnPlay_pause.ShowSizeMarkers = false;
            this.btnPlay_pause.Size = new System.Drawing.Size(53, 50);
            this.btnPlay_pause.TabIndex = 6;
            this.btnPlay_pause.ToolTipText = "Play";
            this.btnPlay_pause.WaitOnLoad = false;
            this.btnPlay_pause.Zoom = 0;
            this.btnPlay_pause.ZoomSpeed = 10;
            this.btnPlay_pause.Click += new System.EventHandler(this.btnPlay_pause_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.ActiveImage = null;
            this.btnPrevious.AllowAnimations = true;
            this.btnPrevious.AllowBuffering = false;
            this.btnPrevious.AllowToggling = false;
            this.btnPrevious.AllowZooming = true;
            this.btnPrevious.AllowZoomingOnFocus = false;
            this.btnPrevious.BackColor = System.Drawing.Color.Transparent;
            this.btnPrevious.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnPrevious.ErrorImage = ((System.Drawing.Image)(resources.GetObject("btnPrevious.ErrorImage")));
            this.btnPrevious.FadeWhenInactive = false;
            this.btnPrevious.Flip = Bunifu.UI.WinForms.BunifuImageButton.FlipOrientation.Normal;
            this.btnPrevious.Image = global::Ypotify.Properties.Resources.back;
            this.btnPrevious.ImageActive = null;
            this.btnPrevious.ImageLocation = null;
            this.btnPrevious.ImageMargin = 0;
            this.btnPrevious.ImageSize = new System.Drawing.Size(36, 32);
            this.btnPrevious.ImageZoomSize = new System.Drawing.Size(37, 33);
            this.btnPrevious.InitialImage = ((System.Drawing.Image)(resources.GetObject("btnPrevious.InitialImage")));
            this.btnPrevious.Location = new System.Drawing.Point(559, 68);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Rotation = 0;
            this.btnPrevious.ShowActiveImage = true;
            this.btnPrevious.ShowCursorChanges = true;
            this.btnPrevious.ShowImageBorders = true;
            this.btnPrevious.ShowSizeMarkers = false;
            this.btnPrevious.Size = new System.Drawing.Size(37, 33);
            this.btnPrevious.TabIndex = 5;
            this.btnPrevious.ToolTipText = "";
            this.btnPrevious.WaitOnLoad = false;
            this.btnPrevious.Zoom = 0;
            this.btnPrevious.ZoomSpeed = 10;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnNext
            // 
            this.btnNext.ActiveImage = null;
            this.btnNext.AllowAnimations = true;
            this.btnNext.AllowBuffering = false;
            this.btnNext.AllowToggling = false;
            this.btnNext.AllowZooming = true;
            this.btnNext.AllowZoomingOnFocus = false;
            this.btnNext.BackColor = System.Drawing.Color.Transparent;
            this.btnNext.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnNext.ErrorImage = ((System.Drawing.Image)(resources.GetObject("btnNext.ErrorImage")));
            this.btnNext.FadeWhenInactive = false;
            this.btnNext.Flip = Bunifu.UI.WinForms.BunifuImageButton.FlipOrientation.Normal;
            this.btnNext.Image = global::Ypotify.Properties.Resources.next;
            this.btnNext.ImageActive = null;
            this.btnNext.ImageLocation = null;
            this.btnNext.ImageMargin = 0;
            this.btnNext.ImageSize = new System.Drawing.Size(36, 32);
            this.btnNext.ImageZoomSize = new System.Drawing.Size(37, 33);
            this.btnNext.InitialImage = ((System.Drawing.Image)(resources.GetObject("btnNext.InitialImage")));
            this.btnNext.Location = new System.Drawing.Point(661, 68);
            this.btnNext.Name = "btnNext";
            this.btnNext.Rotation = 0;
            this.btnNext.ShowActiveImage = true;
            this.btnNext.ShowCursorChanges = true;
            this.btnNext.ShowImageBorders = true;
            this.btnNext.ShowSizeMarkers = false;
            this.btnNext.Size = new System.Drawing.Size(37, 33);
            this.btnNext.TabIndex = 3;
            this.btnNext.ToolTipText = "";
            this.btnNext.WaitOnLoad = false;
            this.btnNext.Zoom = 0;
            this.btnNext.ZoomSpeed = 10;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // PlayerScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.Controls.Add(this.AlbumCover);
            this.Controls.Add(this.lbYourPlayList);
            this.Controls.Add(this.PlayerPanel);
            this.Controls.Add(this.QueqeList);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "PlayerScreen";
            this.Size = new System.Drawing.Size(1282, 686);
            this.PlayerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.AlbumCover)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox QueqeList;
        private System.Windows.Forms.Panel PlayerPanel;
        private Guna.UI2.WinForms.Guna2TrackBar tbVolumeTrackBar;
        private System.Windows.Forms.Label lbSongName;
        private System.Windows.Forms.Label lbEnd;
        private Guna.UI2.WinForms.Guna2TrackBar tbSongTrackBar;
        private System.Windows.Forms.Label lbCurrent;
        private Bunifu.UI.WinForms.BunifuImageButton btnVolumeDown;
        private Bunifu.UI.WinForms.BunifuImageButton btnVolumeUp;
        private Bunifu.UI.WinForms.BunifuImageButton btnPlay_pause;
        private Bunifu.UI.WinForms.BunifuImageButton btnPrevious;
        private Bunifu.UI.WinForms.BunifuImageButton btnNext;
        private System.Windows.Forms.Label lbYourPlayList;
        private System.Windows.Forms.Timer timerPlayback;
        private Bunifu.UI.WinForms.BunifuPictureBox AlbumCover;
    }
}
