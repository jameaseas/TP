using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TP
{
    public partial class AddForm : Form
    {
        private byte[] photoData;
        LostFoundQuery lfq = new LostFoundQuery();
        public AddForm()
        {
            InitializeComponent();
        }

        private void Add_Load(object sender, EventArgs e)
        {
            RefreshLostItemsGrid();
            btnAdd.Click += new EventHandler(btnAdd_Click);
        }

        private void RefreshLostItemsGrid()
        {
            if (lfq.DisplayLostItems())
            {
                lfq.bindingSource.Filter = "Status = 'Unclaimed'";
            }
            else
            {
                MessageBox.Show("Database Error");
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtItemName.Text) ||
                    string.IsNullOrWhiteSpace(txtDescription.Text) ||
                    string.IsNullOrWhiteSpace(txtLocation.Text) ||
                    pictureBox1.Image == null)
                {
                    MessageBox.Show("Please fill in all item details and upload a photo.");
                    return;
                }

                byte[] photoData;
                using (MemoryStream ms = new MemoryStream())
                {
                    pictureBox1.Image.Save(ms, pictureBox1.Image.RawFormat);
                    photoData = ms.ToArray();
                }

                lfq.AddLostItem(
                    txtItemName.Text,
                    txtDescription.Text,
                    dtpDateFound.Value,
                    txtLocation.Text,
                    photoData
                );

                RefreshLostItemsGrid();
                txtItemName.Clear();
                txtDescription.Clear();
                txtLocation.Clear();
                btnPhoto.Image = null;
                dtpDateFound.Value = DateTime.Now;

                MessageBox.Show("Item added successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while adding the item: " + ex.Message);
            }
        }


        private void btnPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(ofd.FileName);
                    photoData = File.ReadAllBytes(ofd.FileName);
                }
            }
        }
    }
}