namespace TP
{
    partial class Front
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
            label1 = new Label();
            Claim = new Button();
            addItem = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Emoji", 32.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 192, 0);
            label1.Location = new Point(121, 46);
            label1.Name = "label1";
            label1.Size = new Size(569, 57);
            label1.TabIndex = 0;
            label1.Text = "Welcome to Lost and Found!";
            // 
            // Claim
            // 
            Claim.BackColor = Color.FromArgb(0, 192, 0);
            Claim.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            Claim.Location = new Point(310, 213);
            Claim.Name = "Claim";
            Claim.Size = new Size(157, 33);
            Claim.TabIndex = 2;
            Claim.Text = "Claim Item";
            Claim.UseVisualStyleBackColor = false;
            Claim.Click += Claim_Click;
            // 
            // addItem
            // 
            addItem.BackColor = Color.FromArgb(0, 192, 0);
            addItem.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            addItem.Location = new Point(310, 163);
            addItem.Name = "addItem";
            addItem.Size = new Size(157, 35);
            addItem.TabIndex = 3;
            addItem.Text = "Add Item";
            addItem.UseVisualStyleBackColor = false;
            addItem.Click += addItem_Click;
            // 
            // Front
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(800, 450);
            Controls.Add(addItem);
            Controls.Add(Claim);
            Controls.Add(label1);
            ForeColor = SystemColors.ControlText;
            Name = "Front";
            Text = "Loss & Found System";
            Load += Front_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button Claim;
        private Button addItem;
    }
}