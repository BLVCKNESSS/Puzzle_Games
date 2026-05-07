namespace Puzzle_Games
{
    partial class frmPuzzleGames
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPuzzleGames));
            this.gbPuzzleBox = new System.Windows.Forms.GroupBox();
            this.pb9 = new System.Windows.Forms.PictureBox();
            this.pb8 = new System.Windows.Forms.PictureBox();
            this.pb7 = new System.Windows.Forms.PictureBox();
            this.pb6 = new System.Windows.Forms.PictureBox();
            this.pb5 = new System.Windows.Forms.PictureBox();
            this.pb4 = new System.Windows.Forms.PictureBox();
            this.pb3 = new System.Windows.Forms.PictureBox();
            this.pb2 = new System.Windows.Forms.PictureBox();
            this.pb1 = new System.Windows.Forms.PictureBox();
            this.lblmovesMade = new System.Windows.Forms.Label();
            this.gbOriginal = new System.Windows.Forms.GroupBox();
            this.lblTimeElapsed = new System.Windows.Forms.Label();
            this.btnShuffle = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.tmrTimeElapse = new System.Windows.Forms.Timer(this.components);
            this.gbPuzzleBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb1)).BeginInit();
            this.SuspendLayout();
            // 
            // gbPuzzleBox
            // 
            this.gbPuzzleBox.Controls.Add(this.pb9);
            this.gbPuzzleBox.Controls.Add(this.pb8);
            this.gbPuzzleBox.Controls.Add(this.pb7);
            this.gbPuzzleBox.Controls.Add(this.pb6);
            this.gbPuzzleBox.Controls.Add(this.pb5);
            this.gbPuzzleBox.Controls.Add(this.pb4);
            this.gbPuzzleBox.Controls.Add(this.pb3);
            this.gbPuzzleBox.Controls.Add(this.pb2);
            this.gbPuzzleBox.Controls.Add(this.pb1);
            this.gbPuzzleBox.Location = new System.Drawing.Point(35, 34);
            this.gbPuzzleBox.Name = "gbPuzzleBox";
            this.gbPuzzleBox.Size = new System.Drawing.Size(427, 433);
            this.gbPuzzleBox.TabIndex = 0;
            this.gbPuzzleBox.TabStop = false;
            this.gbPuzzleBox.Text = "Puzzle Box";
            // 
            // pb9
            // 
            this.pb9.Location = new System.Drawing.Point(273, 281);
            this.pb9.Name = "pb9";
            this.pb9.Size = new System.Drawing.Size(122, 123);
            this.pb9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb9.TabIndex = 9;
            this.pb9.TabStop = false;
            this.pb9.Click += new System.EventHandler(this.SwicthPictureBox);
            // 
            // pb8
            // 
            this.pb8.Location = new System.Drawing.Point(145, 281);
            this.pb8.Name = "pb8";
            this.pb8.Size = new System.Drawing.Size(122, 123);
            this.pb8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb8.TabIndex = 8;
            this.pb8.TabStop = false;
            this.pb8.Click += new System.EventHandler(this.SwicthPictureBox);
            // 
            // pb7
            // 
            this.pb7.Location = new System.Drawing.Point(17, 281);
            this.pb7.Name = "pb7";
            this.pb7.Size = new System.Drawing.Size(122, 123);
            this.pb7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb7.TabIndex = 7;
            this.pb7.TabStop = false;
            this.pb7.Click += new System.EventHandler(this.SwicthPictureBox);
            // 
            // pb6
            // 
            this.pb6.Location = new System.Drawing.Point(273, 152);
            this.pb6.Name = "pb6";
            this.pb6.Size = new System.Drawing.Size(122, 123);
            this.pb6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb6.TabIndex = 6;
            this.pb6.TabStop = false;
            this.pb6.Click += new System.EventHandler(this.SwicthPictureBox);
            // 
            // pb5
            // 
            this.pb5.Location = new System.Drawing.Point(146, 152);
            this.pb5.Name = "pb5";
            this.pb5.Size = new System.Drawing.Size(122, 123);
            this.pb5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb5.TabIndex = 5;
            this.pb5.TabStop = false;
            this.pb5.Click += new System.EventHandler(this.SwicthPictureBox);
            // 
            // pb4
            // 
            this.pb4.Location = new System.Drawing.Point(17, 152);
            this.pb4.Name = "pb4";
            this.pb4.Size = new System.Drawing.Size(122, 123);
            this.pb4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb4.TabIndex = 4;
            this.pb4.TabStop = false;
            this.pb4.Click += new System.EventHandler(this.SwicthPictureBox);
            // 
            // pb3
            // 
            this.pb3.Location = new System.Drawing.Point(273, 23);
            this.pb3.Name = "pb3";
            this.pb3.Size = new System.Drawing.Size(122, 123);
            this.pb3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb3.TabIndex = 3;
            this.pb3.TabStop = false;
            this.pb3.Click += new System.EventHandler(this.SwicthPictureBox);
            // 
            // pb2
            // 
            this.pb2.Location = new System.Drawing.Point(145, 23);
            this.pb2.Name = "pb2";
            this.pb2.Size = new System.Drawing.Size(122, 123);
            this.pb2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb2.TabIndex = 2;
            this.pb2.TabStop = false;
            this.pb2.Click += new System.EventHandler(this.SwicthPictureBox);
            // 
            // pb1
            // 
            this.pb1.Location = new System.Drawing.Point(17, 23);
            this.pb1.Name = "pb1";
            this.pb1.Size = new System.Drawing.Size(122, 123);
            this.pb1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb1.TabIndex = 1;
            this.pb1.TabStop = false;
            this.pb1.Click += new System.EventHandler(this.SwicthPictureBox);
            // 
            // lblmovesMade
            // 
            this.lblmovesMade.AutoSize = true;
            this.lblmovesMade.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmovesMade.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.lblmovesMade.Location = new System.Drawing.Point(48, 470);
            this.lblmovesMade.Name = "lblmovesMade";
            this.lblmovesMade.Size = new System.Drawing.Size(142, 24);
            this.lblmovesMade.TabIndex = 1;
            this.lblmovesMade.Text = "Moves made :";
            // 
            // gbOriginal
            // 
            this.gbOriginal.BackgroundImage = global::Puzzle_Games.Properties.Resources.original;
            this.gbOriginal.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.gbOriginal.Location = new System.Drawing.Point(532, 27);
            this.gbOriginal.Name = "gbOriginal";
            this.gbOriginal.Size = new System.Drawing.Size(315, 282);
            this.gbOriginal.TabIndex = 2;
            this.gbOriginal.TabStop = false;
            this.gbOriginal.Text = "Original";
            // 
            // lblTimeElapsed
            // 
            this.lblTimeElapsed.AutoSize = true;
            this.lblTimeElapsed.Font = new System.Drawing.Font("Impact", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeElapsed.Location = new System.Drawing.Point(527, 297);
            this.lblTimeElapsed.Name = "lblTimeElapsed";
            this.lblTimeElapsed.Size = new System.Drawing.Size(332, 98);
            this.lblTimeElapsed.TabIndex = 4;
            this.lblTimeElapsed.Text = "00:00:00";
            //this.lblTimeElapsed.Click += new System.EventHandler(this.lblTimeElapsed_Click);
            // 
            // btnShuffle
            // 
            this.btnShuffle.Location = new System.Drawing.Point(532, 415);
            this.btnShuffle.Name = "btnShuffle";
            this.btnShuffle.Size = new System.Drawing.Size(86, 42);
            this.btnShuffle.TabIndex = 5;
            this.btnShuffle.Text = "Shuffle";
            this.btnShuffle.UseVisualStyleBackColor = true;
            this.btnShuffle.Click += new System.EventHandler(this.btnShuffle_Click);
            // 
            // btnPause
            // 
            this.btnPause.Location = new System.Drawing.Point(651, 415);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(86, 42);
            this.btnPause.TabIndex = 6;
            this.btnPause.Text = "Pause";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.PauseOrResume);
            // 
            // btnQuit
            // 
            this.btnQuit.Location = new System.Drawing.Point(773, 415);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(86, 42);
            this.btnQuit.TabIndex = 7;
            this.btnQuit.Text = "Quit";
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // tmrTimeElapse
            // 
            this.tmrTimeElapse.Enabled = true;
            this.tmrTimeElapse.Interval = 1000;
            this.tmrTimeElapse.Tick += new System.EventHandler(this.UpdateTimeElpased);
            // 
            // frmPuzzleGames
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(899, 592);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.btnShuffle);
            this.Controls.Add(this.lblTimeElapsed);
            this.Controls.Add(this.gbOriginal);
            this.Controls.Add(this.lblmovesMade);
            this.Controls.Add(this.gbPuzzleBox);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmPuzzleGames";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Picture Puzzle_Games";
            this.Load += new System.EventHandler(this.frmPuzzleGames_Load);
            this.gbPuzzleBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pb9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbPuzzleBox;
        private System.Windows.Forms.PictureBox pb5;
        private System.Windows.Forms.PictureBox pb4;
        private System.Windows.Forms.PictureBox pb3;
        private System.Windows.Forms.PictureBox pb2;
        private System.Windows.Forms.PictureBox pb1;
        private System.Windows.Forms.PictureBox pb9;
        private System.Windows.Forms.PictureBox pb8;
        private System.Windows.Forms.PictureBox pb7;
        private System.Windows.Forms.PictureBox pb6;
        private System.Windows.Forms.Label lblmovesMade;
        private System.Windows.Forms.GroupBox gbOriginal;
        private System.Windows.Forms.Label lblTimeElapsed;
        private System.Windows.Forms.Button btnShuffle;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Timer tmrTimeElapse;
    }
}

