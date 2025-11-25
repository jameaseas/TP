namespace TP
{
    partial class ClaimedItemsInfo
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
            dgvClaimedItemsInfo = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvClaimedItemsInfo).BeginInit();
            SuspendLayout();
            // 
            // dgvClaimedItemsInfo
            // 
            dgvClaimedItemsInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClaimedItemsInfo.Location = new Point(48, 24);
            dgvClaimedItemsInfo.Name = "dgvClaimedItemsInfo";
            dgvClaimedItemsInfo.Size = new Size(692, 344);
            dgvClaimedItemsInfo.TabIndex = 0;
            // 
            // ClaimedItemsInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvClaimedItemsInfo);
            Name = "ClaimedItemsInfo";
            Text = "ClaimedItemsInfo";
            Load += ClaimedItemsInfo_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClaimedItemsInfo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvClaimedItemsInfo;
    }
}