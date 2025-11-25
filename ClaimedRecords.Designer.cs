namespace TP
{
    partial class ClaimedRecords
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            dgvClaimed = new DataGridView();
            label2 = new Label();
            btnViewPhoto = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvClaimed).BeginInit();
            SuspendLayout();
            // 
            // dgvClaimed
            // 
            dgvClaimed.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvClaimed.DefaultCellStyle = dataGridViewCellStyle1;
            dgvClaimed.Location = new Point(26, 37);
            dgvClaimed.Name = "dgvClaimed";
            dgvClaimed.Size = new Size(470, 247);
            dgvClaimed.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 192, 0);
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(159, 25);
            label2.TabIndex = 19;
            label2.Text = "Claimed Records";
            // 
            // btnViewPhoto
            // 
            btnViewPhoto.BackColor = Color.FromArgb(0, 192, 0);
            btnViewPhoto.Location = new Point(222, 300);
            btnViewPhoto.Name = "btnViewPhoto";
            btnViewPhoto.Size = new Size(88, 33);
            btnViewPhoto.TabIndex = 20;
            btnViewPhoto.Text = "View Info's";
            btnViewPhoto.UseVisualStyleBackColor = false;
            btnViewPhoto.Click += btnViewPhoto_Click;
            // 
            // ClaimedRecords
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(529, 355);
            Controls.Add(btnViewPhoto);
            Controls.Add(label2);
            Controls.Add(dgvClaimed);
            Name = "ClaimedRecords";
            Text = "Claimed Records";
            Load += Claimed_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClaimed).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvClaimed;
        private Label label2;
        private Button btnViewPhoto;
    }
}