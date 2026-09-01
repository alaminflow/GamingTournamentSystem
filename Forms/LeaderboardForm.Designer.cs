namespace GamingTournamentSystem.Forms
{
    partial class LeaderboardForm
    {
        private System.ComponentModel.IContainer components = null;

        // =========================================================
        // Dispose
        // =========================================================
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        // =========================================================
        // InitializeComponent
        // =========================================================
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlMain = new Panel();
            dgvLeaderboard = new DataGridView();
            colRank = new DataGridViewTextBoxColumn();
            colTeamName = new DataGridViewTextBoxColumn();
            colPlayed = new DataGridViewTextBoxColumn();
            colWins = new DataGridViewTextBoxColumn();
            colLosses = new DataGridViewTextBoxColumn();
            colDraws = new DataGridViewTextBoxColumn();
            colPoints = new DataGridViewTextBoxColumn();
            lblTeamCount = new Label();
            btnBack = new Button();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1143, 120);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(108, 117, 125);
            lblSubtitle.Location = new Point(32, 73);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(337, 21);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View tournament team rankings and standings.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblTitle.Location = new Point(29, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(278, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📈 Leaderboard";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(244, 246, 249);
            pnlMain.Controls.Add(dgvLeaderboard);
            pnlMain.Controls.Add(lblTeamCount);
            pnlMain.Controls.Add(btnBack);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 120);
            pnlMain.Margin = new Padding(3, 4, 3, 4);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(29, 33, 29, 33);
            pnlMain.Size = new Size(1143, 747);
            pnlMain.TabIndex = 1;
            // 
            // dgvLeaderboard
            // 
            dgvLeaderboard.AllowUserToAddRows = false;
            dgvLeaderboard.AllowUserToDeleteRows = false;
            dgvLeaderboard.AllowUserToResizeRows = false;
            dgvLeaderboard.BackgroundColor = Color.White;
            dgvLeaderboard.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLeaderboard.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvLeaderboard.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvLeaderboard.ColumnHeadersHeight = 45;
            dgvLeaderboard.Columns.AddRange(new DataGridViewColumn[] { colRank, colTeamName, colPlayed, colWins, colLosses, colDraws, colPoints });
            dgvLeaderboard.EnableHeadersVisualStyles = false;
            dgvLeaderboard.GridColor = Color.LightGray;
            dgvLeaderboard.Location = new Point(32, 20);
            dgvLeaderboard.Margin = new Padding(3, 4, 3, 4);
            dgvLeaderboard.MultiSelect = false;
            dgvLeaderboard.Name = "dgvLeaderboard";
            dgvLeaderboard.ReadOnly = true;
            dgvLeaderboard.RowHeadersVisible = false;
            dgvLeaderboard.RowHeadersWidth = 51;
            dgvLeaderboard.RowTemplate.Height = 38;
            dgvLeaderboard.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLeaderboard.Size = new Size(1086, 520);
            dgvLeaderboard.TabIndex = 0;
            // 
            // colRank
            // 
            colRank.HeaderText = "Rank";
            colRank.MinimumWidth = 6;
            colRank.Name = "colRank";
            colRank.ReadOnly = true;
            colRank.Width = 80;
            // 
            // colTeamName
            // 
            colTeamName.HeaderText = "Team";
            colTeamName.MinimumWidth = 6;
            colTeamName.Name = "colTeamName";
            colTeamName.ReadOnly = true;
            colTeamName.Width = 280;
            // 
            // colPlayed
            // 
            colPlayed.HeaderText = "Played";
            colPlayed.MinimumWidth = 6;
            colPlayed.Name = "colPlayed";
            colPlayed.ReadOnly = true;
            // 
            // colWins
            // 
            colWins.HeaderText = "Win";
            colWins.MinimumWidth = 6;
            colWins.Name = "colWins";
            colWins.ReadOnly = true;
            // 
            // colLosses
            // 
            colLosses.HeaderText = "Loss";
            colLosses.MinimumWidth = 6;
            colLosses.Name = "colLosses";
            colLosses.ReadOnly = true;
            // 
            // colDraws
            // 
            colDraws.HeaderText = "Draw";
            colDraws.MinimumWidth = 6;
            colDraws.Name = "colDraws";
            colDraws.ReadOnly = true;
            // 
            // colPoints
            // 
            colPoints.HeaderText = "Pts";
            colPoints.MinimumWidth = 6;
            colPoints.Name = "colPoints";
            colPoints.ReadOnly = true;
            colPoints.Width = 120;
            // 
            // lblTeamCount
            // 
            lblTeamCount.AutoSize = true;
            lblTeamCount.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTeamCount.ForeColor = Color.FromArgb(108, 117, 125);
            lblTeamCount.Location = new Point(29, 580);
            lblTeamCount.Name = "lblTeamCount";
            lblTeamCount.Size = new Size(111, 21);
            lblTeamCount.TabIndex = 1;
            lblTeamCount.Text = "Total Teams: 0";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.White;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderColor = Color.LightGray;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(33, 37, 41);
            btnBack.Location = new Point(29, 633);
            btnBack.Margin = new Padding(3, 4, 3, 4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(137, 56);
            btnBack.TabIndex = 2;
            btnBack.Text = "←  Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // LeaderboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 867);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1026, 784);
            Name = "LeaderboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Leaderboard - Gaming Tournament Management System";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).EndInit();
            ResumeLayout(false);
        }

        // =========================================================
        // Fields
        // =========================================================

        private System.Windows.Forms.Panel pnlHeader;

        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.Panel pnlMain;

        private System.Windows.Forms.DataGridView dgvLeaderboard;

        private System.Windows.Forms.DataGridViewTextBoxColumn colRank;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTeamName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlayed;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWins;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLosses;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDraws;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPoints;

        private System.Windows.Forms.Label lblTeamCount;

        private System.Windows.Forms.Button btnBack;
    }
}