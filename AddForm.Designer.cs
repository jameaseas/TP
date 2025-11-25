namespace TP
{
    partial class AddForm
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
            txtItemName = new TextBox();
            txtDescription = new TextBox();
            txtLocation = new TextBox();
            dtpDateFound = new DateTimePicker();
            btnAdd = new Button();
            lblItemName = new Label();
            lblDescription = new Label();
            lblLocation = new Label();
            lblDateFound = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            btnPhoto = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtItemName
            // 
            txtItemName.BackColor = SystemColors.ButtonHighlight;
            txtItemName.Location = new Point(113, 283);
            txtItemName.Name = "txtItemName";
            txtItemName.PlaceholderText = "Item Name...";
            txtItemName.Size = new Size(200, 23);
            txtItemName.TabIndex = 14;
            // 
            // txtDescription
            // 
            txtDescription.BackColor = SystemColors.ButtonHighlight;
            txtDescription.Location = new Point(113, 313);
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Description...";
            txtDescription.Size = new Size(200, 23);
            txtDescription.TabIndex = 15;
            // 
            // txtLocation
            // 
            txtLocation.BackColor = SystemColors.ButtonHighlight;
            txtLocation.Location = new Point(113, 343);
            txtLocation.Name = "txtLocation";
            txtLocation.PlaceholderText = "Location...";
            txtLocation.Size = new Size(200, 23);
            txtLocation.TabIndex = 16;
            // 
            // dtpDateFound
            // 
            dtpDateFound.CalendarForeColor = Color.FromArgb(0, 192, 0);
            dtpDateFound.CalendarMonthBackground = Color.FromArgb(0, 192, 0);
            dtpDateFound.CalendarTitleBackColor = Color.FromArgb(0, 192, 0);
            dtpDateFound.CalendarTitleForeColor = Color.FromArgb(0, 192, 0);
            dtpDateFound.CalendarTrailingForeColor = Color.FromArgb(0, 192, 0);
            dtpDateFound.Location = new Point(113, 373);
            dtpDateFound.Name = "dtpDateFound";
            dtpDateFound.Size = new Size(200, 23);
            dtpDateFound.TabIndex = 17;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(0, 192, 0);
            btnAdd.Location = new Point(170, 402);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 25);
            btnAdd.TabIndex = 18;
            btnAdd.Text = "Add Item";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // lblItemName
            // 
            lblItemName.BackColor = Color.Transparent;
            lblItemName.ForeColor = Color.FromArgb(0, 192, 0);
            lblItemName.Location = new Point(25, 286);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new Size(80, 20);
            lblItemName.TabIndex = 19;
            lblItemName.Text = "Item Name:";
            // 
            // lblDescription
            // 
            lblDescription.BackColor = Color.Transparent;
            lblDescription.ForeColor = Color.FromArgb(0, 192, 0);
            lblDescription.Location = new Point(25, 316);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(100, 23);
            lblDescription.TabIndex = 20;
            lblDescription.Text = "Description:";
            // 
            // lblLocation
            // 
            lblLocation.BackColor = Color.Transparent;
            lblLocation.ForeColor = Color.FromArgb(0, 192, 0);
            lblLocation.Location = new Point(25, 346);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(100, 23);
            lblLocation.TabIndex = 21;
            lblLocation.Text = "Location:";
            // 
            // lblDateFound
            // 
            lblDateFound.BackColor = Color.Transparent;
            lblDateFound.ForeColor = Color.FromArgb(0, 192, 0);
            lblDateFound.Location = new Point(25, 376);
            lblDateFound.Name = "lblDateFound";
            lblDateFound.Size = new Size(100, 23);
            lblDateFound.TabIndex = 22;
            lblDateFound.Text = "Date Found:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 192, 0);
            label2.Location = new Point(22, 9);
            label2.Name = "label2";
            label2.Size = new Size(103, 25);
            label2.TabIndex = 24;
            label2.Text = "Loss Items";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ControlDark;
            pictureBox1.Location = new Point(159, 37);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(454, 222);
            pictureBox1.TabIndex = 25;
            pictureBox1.TabStop = false;
            // 
            // btnPhoto
            // 
            btnPhoto.BackColor = Color.FromArgb(0, 192, 0);
            btnPhoto.Location = new Point(42, 37);
            btnPhoto.Name = "btnPhoto";
            btnPhoto.Size = new Size(95, 25);
            btnPhoto.TabIndex = 26;
            btnPhoto.Text = "Add Photo";
            btnPhoto.UseVisualStyleBackColor = false;
            btnPhoto.Click += btnPhoto_Click;
            // 
            // AddForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(642, 450);
            Controls.Add(btnPhoto);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(txtItemName);
            Controls.Add(txtDescription);
            Controls.Add(txtLocation);
            Controls.Add(dtpDateFound);
            Controls.Add(btnAdd);
            Controls.Add(lblItemName);
            Controls.Add(lblDescription);
            Controls.Add(lblLocation);
            Controls.Add(lblDateFound);
            Name = "AddForm";
            Text = "LossNFoundAdd";
            Load += Add_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtItemName;
        private TextBox txtDescription;
        private TextBox txtLocation;
        private DateTimePicker dtpDateFound;
        private Button btnAdd;
        private Label lblItemName;
        private Label lblDescription;
        private Label lblLocation;
        private Label lblDateFound;
        private Label label2;
        private PictureBox pictureBox1;
        private Button btnPhoto;
    }
}