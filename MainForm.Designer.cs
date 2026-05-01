namespace Ypotify
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.MainPanel = new System.Windows.Forms.Panel();
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.HeaderPanel = new Bunifu.UI.WinForms.BunifuPanel();
            this.lbTitle = new System.Windows.Forms.Label();
            this.mnimBox = new Guna.UI2.WinForms.Guna2ControlBox();
            this.CloseBox = new Guna.UI2.WinForms.Guna2ControlBox();
            this.HeaderPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // MainPanel
            // 
            this.MainPanel.Location = new System.Drawing.Point(-2, 35);
            this.MainPanel.Margin = new System.Windows.Forms.Padding(0);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(1282, 686);
            this.MainPanel.TabIndex = 3;
            // 
            // guna2DragControl1
            // 
            this.guna2DragControl1.TargetControl = this.HeaderPanel;
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.HeaderPanel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("HeaderPanel.BackgroundImage")));
            this.HeaderPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.HeaderPanel.BorderColor = System.Drawing.Color.Transparent;
            this.HeaderPanel.BorderRadius = 0;
            this.HeaderPanel.BorderThickness = 0;
            this.HeaderPanel.Controls.Add(this.lbTitle);
            this.HeaderPanel.Controls.Add(this.mnimBox);
            this.HeaderPanel.Controls.Add(this.CloseBox);
            this.HeaderPanel.Location = new System.Drawing.Point(-2, -1);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.ShowBorders = true;
            this.HeaderPanel.Size = new System.Drawing.Size(1282, 45);
            this.HeaderPanel.TabIndex = 2;
            // 
            // lbTitle
            // 
            this.lbTitle.AutoSize = true;
            this.lbTitle.BackColor = System.Drawing.Color.Transparent;
            this.lbTitle.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTitle.ForeColor = System.Drawing.Color.Gold;
            this.lbTitle.Location = new System.Drawing.Point(14, 5);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(91, 31);
            this.lbTitle.TabIndex = 5;
            this.lbTitle.Text = "Ypotify";
            // 
            // mnimBox
            // 
            this.mnimBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.mnimBox.BackColor = System.Drawing.Color.Transparent;
            this.mnimBox.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            this.mnimBox.FillColor = System.Drawing.Color.Transparent;
            this.mnimBox.HoverState.Parent = this.mnimBox;
            this.mnimBox.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.mnimBox.Location = new System.Drawing.Point(1160, 0);
            this.mnimBox.Margin = new System.Windows.Forms.Padding(0);
            this.mnimBox.Name = "mnimBox";
            this.mnimBox.ShadowDecoration.Parent = this.mnimBox;
            this.mnimBox.Size = new System.Drawing.Size(61, 40);
            this.mnimBox.TabIndex = 4;
            this.mnimBox.UseTransparentBackground = true;
            // 
            // CloseBox
            // 
            this.CloseBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CloseBox.Animated = true;
            this.CloseBox.BackColor = System.Drawing.Color.Transparent;
            this.CloseBox.FillColor = System.Drawing.Color.Transparent;
            this.CloseBox.HoverState.Parent = this.CloseBox;
            this.CloseBox.IconColor = System.Drawing.Color.Red;
            this.CloseBox.Location = new System.Drawing.Point(1221, 0);
            this.CloseBox.Margin = new System.Windows.Forms.Padding(0);
            this.CloseBox.Name = "CloseBox";
            this.CloseBox.ShadowDecoration.Parent = this.CloseBox;
            this.CloseBox.Size = new System.Drawing.Size(61, 40);
            this.CloseBox.TabIndex = 3;
            this.CloseBox.UseTransparentBackground = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.HeaderPanel);
            this.Controls.Add(this.MainPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "Form1";
            this.HeaderPanel.ResumeLayout(false);
            this.HeaderPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Bunifu.UI.WinForms.BunifuPanel HeaderPanel;
        private Guna.UI2.WinForms.Guna2ControlBox mnimBox;
        private Guna.UI2.WinForms.Guna2ControlBox CloseBox;
        private System.Windows.Forms.Label lbTitle;
        private System.Windows.Forms.Panel MainPanel;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;
    }
}

