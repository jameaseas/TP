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
    public partial class ViewPhotos : Form
    {
        private byte[] _photoData;
        public ViewPhotos(byte[] photoData)
        {
            InitializeComponent();
            _photoData = photoData;
        }

        private void ViewPhotos_Load(object sender, EventArgs e)
        {
            using (MemoryStream ms = new MemoryStream(_photoData))
            {
                pictureBox.Image = Image.FromStream(ms);
            }      
        }
    }
}
