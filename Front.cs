using System;
using System.Windows.Forms;

namespace TP
{
    public partial class Front : Form
    {
        public Front()
        {
            InitializeComponent();
        }

        private void addItem_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            addForm.Show();
        }

        private void Claim_Click(object sender, EventArgs e)
        {
            ClaimForm claimForm = new ClaimForm();
            claimForm.Show();
        }

        private void Front_Load(object sender, EventArgs e)
        {

        }
    }
}