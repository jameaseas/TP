using System;
using System.Windows.Forms;

namespace TP
{
    partial class ClaimForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvLostItems;
        private TextBox txtSearch;
        private Button btnSearch;
        private TextBox txtClaimant;
        private Button btnClaim;
        private Label lblSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            dgvLostItems = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            txtClaimant = new TextBox();
            btnClaim = new Button();
            lblSearch = new Label();
            label1 = new Label();
            button1 = new Button();
            label2 = new Label();
            btnViewPhoto = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLostItems).BeginInit();
            SuspendLayout();
            // 
            // dgvLostItems
            // 
            dgvLostItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvLostItems.DefaultCellStyle = dataGridViewCellStyle1;
            dgvLostItems.Location = new Point(21, 31);
            dgvLostItems.Name = "dgvLostItems";
            dgvLostItems.RowHeadersWidth = 51;
            dgvLostItems.RowTemplate.Height = 24;
            dgvLostItems.Size = new Size(594, 240);
            dgvLostItems.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = SystemColors.ButtonHighlight;
            txtSearch.Location = new Point(81, 301);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Item Name..";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 6;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(0, 192, 0);
            btnSearch.Location = new Point(287, 298);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 28);
            btnSearch.TabIndex = 7;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtClaimant
            // 
            txtClaimant.BackColor = SystemColors.ButtonHighlight;
            txtClaimant.Location = new Point(81, 344);
            txtClaimant.Name = "txtClaimant";
            txtClaimant.PlaceholderText = "Claimant Name...";
            txtClaimant.Size = new Size(200, 23);
            txtClaimant.TabIndex = 8;
            // 
            // btnClaim
            // 
            btnClaim.BackColor = Color.FromArgb(0, 192, 0);
            btnClaim.Location = new Point(287, 344);
            btnClaim.Name = "btnClaim";
            btnClaim.Size = new Size(75, 28);
            btnClaim.TabIndex = 9;
            btnClaim.Text = "Claim Item";
            btnClaim.UseVisualStyleBackColor = false;
            // 
            // lblSearch
            // 
            lblSearch.BackColor = Color.Transparent;
            lblSearch.ForeColor = Color.FromArgb(0, 192, 0);
            lblSearch.Location = new Point(33, 304);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(100, 23);
            lblSearch.TabIndex = 14;
            lblSearch.Text = "Search:";
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.FromArgb(0, 192, 0);
            label1.Location = new Point(21, 347);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 16;
            label1.Text = "Claimant:";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 192, 0);
            button1.Location = new Point(455, 344);
            button1.Name = "button1";
            button1.Size = new Size(111, 30);
            button1.TabIndex = 17;
            button1.Text = "Claimed Record";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 192, 0);
            label2.Location = new Point(21, 3);
            label2.Name = "label2";
            label2.Size = new Size(102, 25);
            label2.TabIndex = 18;
            label2.Text = "Lost Items";
            // 
            // btnViewPhoto
            // 
            btnViewPhoto.BackColor = Color.FromArgb(0, 192, 0);
            btnViewPhoto.Location = new Point(464, 297);
            btnViewPhoto.Name = "btnViewPhoto";
            btnViewPhoto.Size = new Size(93, 30);
            btnViewPhoto.TabIndex = 19;
            btnViewPhoto.Text = "View Photo";
            btnViewPhoto.UseVisualStyleBackColor = false;
            btnViewPhoto.Click += btnViewPhoto_Click;
            // 
            // ClaimForm
            // 
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(644, 412);
            Controls.Add(btnViewPhoto);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(dgvLostItems);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(txtClaimant);
            Controls.Add(btnClaim);
            Controls.Add(lblSearch);
            Controls.Add(label1);
            Name = "ClaimForm";
            Text = "LostNFoundClaim";
            Load += ClaimForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLostItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private Button button1;
        private Label label2;
        private Button btnViewPhoto;
    }
}