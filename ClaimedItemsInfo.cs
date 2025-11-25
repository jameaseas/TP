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
    public partial class ClaimedItemsInfo : Form
    {
        LostFoundQuery lfq = new LostFoundQuery(); 
        public ClaimedItemsInfo()
        {
            InitializeComponent();
            dgvClaimedItemsInfo.DataSource = lfq.bindingSource;
        }

        private void ClaimedItemsInfo_Load(object sender, EventArgs e)
        {
            RefreshLostItemsGrid();
            SetupDataGridViewColumns();
        }
        private void SetupDataGridViewColumns()
        {
            dgvClaimedItemsInfo.Columns.Clear();
            dgvClaimedItemsInfo.AutoGenerateColumns = false;

            dgvClaimedItemsInfo.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "LostID",
                HeaderText = "ID",
                Width = 40,
                Visible = true
            });
            dgvClaimedItemsInfo.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "ItemName",
                HeaderText = "Item Name",
                Width = 70
            });
            dgvClaimedItemsInfo.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Description",
                HeaderText = "Description",
                Width = 260
            });
            dgvClaimedItemsInfo.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "DateFound",
                HeaderText = "Date Found",
                Width = 70
            });
            dgvClaimedItemsInfo.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "LocationFound",
                HeaderText = "Location",
                Width = 160
            });
            dgvClaimedItemsInfo.Columns.Add(new DataGridViewTextBoxColumn()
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
            lfq.DisplayLostItems();   
        }
    }
}
