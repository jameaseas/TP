using System;
using System.Data;
using System.Security.Claims;
using System.Windows.Forms;

namespace TP
{
    public partial class ClaimForm : Form
    {
        LostFoundQuery lfq = new LostFoundQuery();

        public ClaimForm()
        {
            InitializeComponent();
            dgvLostItems.DataSource = lfq.bindingSource;
        }

        private void ClaimForm_Load(object sender, EventArgs e)
        {
            RefreshLostItemsGrid();
            SetupDataGridViewColumns();
            btnClaim.Click += new EventHandler(BtnClaim_Click);
        }

        private void SetupDataGridViewColumns()
        {
            dgvLostItems.Columns.Clear();
            dgvLostItems.AutoGenerateColumns = false;

            dgvLostItems.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "LostID",
                HeaderText = "ID",
                Width = 40,
                Visible = true
            });
            dgvLostItems.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "ItemName",
                HeaderText = "Item Name",
                Width = 70
            });
            dgvLostItems.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Description",
                HeaderText = "Description",
                Width = 260
            });
            dgvLostItems.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "DateFound",
                HeaderText = "Date Found",
                Width = 70
            });
            dgvLostItems.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "LocationFound",
                HeaderText = "Location",
                Width = 160
            });
            dgvLostItems.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Status",
                HeaderText = "Status",
                Name = "Status",
                Width = 70,
                ReadOnly = true
            });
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

        private void DgvLostItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                dgvLostItems.Rows[e.RowIndex].Selected = true;
        }

        private void BtnClaim_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClaimant.Text))
            {
                MessageBox.Show("Please enter your name before claiming an item.");
                return;
            }

            if (dgvLostItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to claim.");
                return;
            }

            DataGridViewRow row = dgvLostItems.SelectedRows[0];
            int lostId = Convert.ToInt32(row.Cells[0].Value);
            string status = row.Cells["Status"].Value?.ToString() ?? "";

            if (status.Equals("Claimed", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("This item has already been claimed.");
                return;
            }

            try
            {
                bool success = lfq.ClaimLostItem(
                    lostId,
                    txtClaimant.Text,
                    DateTime.Now
                );

                if (success)
                {
                    RefreshLostItemsGrid();
                    MessageBox.Show("Item claimed successfully!");
                }
                else
                {
                    MessageBox.Show("Claim failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error claiming item: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                RefreshLostItemsGrid();
                return;
            }

            BindingSource bs = (BindingSource)dgvLostItems.DataSource;

            bs.Filter = $"ItemName LIKE '%{keyword}%' OR " +
                        $"Description LIKE '%{keyword}%' OR " +
                        $"LocationFound LIKE '%{keyword}%'";

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ClaimedRecords cl = new ClaimedRecords();
            cl.Show();
        }

        private void btnViewPhoto_Click(object sender, EventArgs e)
        {
            if (dgvLostItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item first.");
                return;
            }

            DataGridViewRow row = dgvLostItems.SelectedRows[0];
            int lostId = Convert.ToInt32(row.Cells[0].Value);

            byte[] photo = lfq.GetPhotoByLostID(lostId);

            if (photo == null || photo.Length == 0)
            {
                MessageBox.Show("This item has no photo.");
                return;
            }

            ViewPhotos vp = new ViewPhotos(photo);
            vp.Show();
        }
    }
}