using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalesApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            // Tạo đối tượng form frmStaff
          //  frmStaff2 frm = new frmStaff2();
            frmQLNV frm = new frmQLNV();
            // Ẩn form hiện tại (MainForm)
            this.Hide();

            // Hiển thị frmStaff
            frm.ShowDialog();

            // Khi frmStaff đóng, hiển thị lại MainForm
            this.Show();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }

}
