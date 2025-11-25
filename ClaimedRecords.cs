using System;
using System.Windows.Forms;

namespace TP
{
    public partial class ClaimedRecords : Form
    {
        LostFoundQuery lfq = new LostFoundQuery();

        public ClaimedRecords()
        {
            InitializeComponent();
            dgvClaimed.DataSource = lfq.bindingSource;
        }

        private void Claimed_Load(object sender, EventArgs e)
        {
            SetupDataGridViewColumns();
            RefreshLostItemsGrid();
        }

        private void RefreshLostItemsGrid()
        {
            if (!lfq.DisplayClaimedItems())
            {
                MessageBox.Show("Database Error");
            }
        }

        private void SetupDataGridViewColumns()
        {
            dgvClaimed.Columns.Clear();
            dgvClaimed.AutoGenerateColumns = false;

            dgvClaimed.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "ClaimID",
                HeaderText = "Claim ID",
                Width = 70
            });

            dgvClaimed.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "LostID",
                HeaderText = "Lost Item ID",
                Width = 90
            });

            dgvClaimed.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "ClaimantName",
                HeaderText = "Claimed By",
                Width = 150
            });

            dgvClaimed.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "ClaimDate",
                HeaderText = "Claim Date",
                Width = 120
            });
        }

        private void btnViewPhoto_Click(object sender, EventArgs e)
        {
            ClaimedItemsInfo cie = new ClaimedItemsInfo();
            cie.Show();
        }
    }
}
