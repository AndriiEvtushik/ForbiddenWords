namespace ForbiddenWords
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtWords;
        private System.Windows.Forms.Button btnLoadWords;
        private System.Windows.Forms.TextBox txtOutputFolder;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnResume;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.ProgressBar progressBarFiles;
        private System.Windows.Forms.ProgressBar progressBarCurrent;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.Label lblProgress;


        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            
            txtWords = new System.Windows.Forms.TextBox();
            btnLoadWords = new System.Windows.Forms.Button();
            txtOutputFolder = new System.Windows.Forms.TextBox();
            btnBrowse = new System.Windows.Forms.Button();
            btnStart = new System.Windows.Forms.Button();
            btnPause = new System.Windows.Forms.Button();
            btnResume = new System.Windows.Forms.Button();
            btnStop = new System.Windows.Forms.Button();
            progressBarFiles = new System.Windows.Forms.ProgressBar();
            progressBarCurrent = new System.Windows.Forms.ProgressBar();
            lstLog = new System.Windows.Forms.ListBox();
            dgvResults = new System.Windows.Forms.DataGridView();
            lblProgress = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(dgvResults)).BeginInit();
            SuspendLayout();

            txtWords.Multiline = true;
            txtWords.Location = new System.Drawing.Point(12, 12);
            txtWords.Size = new System.Drawing.Size(300, 80);

            btnLoadWords.Text = "Load Words";
            btnLoadWords.Location = new System.Drawing.Point(320, 12);
            btnLoadWords.Click += btnLoadWords_Click;

            txtOutputFolder.Location = new System.Drawing.Point(12, 100);
            txtOutputFolder.Size = new System.Drawing.Size(300, 23);

            btnBrowse.Text = "Browse";
            btnBrowse.Location = new System.Drawing.Point(320, 100);
            btnBrowse.Click += btnBrowse_Click;

            btnStart.Text = "Start";
            btnStart.Location = new System.Drawing.Point(12, 130);
            btnStart.Click += btnStart_Click;

            btnPause.Text = "Pause";
            btnPause.Location = new System.Drawing.Point(90, 130);
            btnPause.Click += btnPause_Click;

            btnResume.Text = "Resume";
            btnResume.Location = new System.Drawing.Point(170, 130);
            btnResume.Click += btnResume_Click;

            btnStop.Text = "Stop";
            btnStop.Location = new System.Drawing.Point(260, 130);
            btnStop.Click += btnStop_Click;

            progressBarFiles.Location = new System.Drawing.Point(12, 170);
            progressBarFiles.Size = new System.Drawing.Size(400, 20);

            progressBarCurrent.Location = new System.Drawing.Point(12, 200);
            progressBarCurrent.Size = new System.Drawing.Size(400, 20);

            lblProgress.Location = new System.Drawing.Point(12, 225);
            lblProgress.Text = "Processed: 0";

            dgvResults.Location = new System.Drawing.Point(12, 250);
            dgvResults.Size = new System.Drawing.Size(400, 150);
            dgvResults.Columns.Add("colPath", "File Path");
            dgvResults.Columns.Add("colSize", "Size");
            dgvResults.Columns.Add("colRepl", "Replacements");

            lstLog.Location = new System.Drawing.Point(12, 410);
            lstLog.Size = new System.Drawing.Size(400, 100);

            ClientSize = new System.Drawing.Size(430, 530);
            Controls.Add(txtWords);
            Controls.Add(btnLoadWords);
            Controls.Add(txtOutputFolder);
            Controls.Add(btnBrowse);
            Controls.Add(btnStart);
            Controls.Add(btnPause);
            Controls.Add(btnResume);
            Controls.Add(btnStop);
            Controls.Add(progressBarFiles);
            Controls.Add(progressBarCurrent);
            Controls.Add(lblProgress);
            Controls.Add(dgvResults);
            Controls.Add(lstLog);

            Text = "Forbidden Words Scanner";
            ((System.ComponentModel.ISupportInitialize)(dgvResults)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
