using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLNhanVien
{
    
    public partial class List_View : Form
    {
            DataTable dt = new DataTable();
        public List_View()
        {
            InitializeComponent();

            dt.Columns.Add("MSNV");
            dt.Columns.Add("TenNV");
            dt.Columns.Add("Luong"); // changed from "LuongCB" to "Luong"

            dt.Rows.Add("NV01", "Nguyen Van A", "5000000");
            dt.Rows.Add("NV02", "Tran Thi B", "5200000");
            dt.Rows.Add("NV03", "Le Van C", "4800000");
            dt.Rows.Add("NV04", "Pham Thi D", "5500000");
            dt.Rows.Add("NV05", "Hoang Van E", "6000000");
            dt.Rows.Add("NV06", "Nguyen Thi F", "5300000");
            dt.Rows.Add("NV07", "Tran Van G", "4700000");
            dt.Rows.Add("NV08", "Vo Thi H", "5100000");
            dt.Rows.Add("NV09", "Bui Van I", "5800000");
            dt.Rows.Add("NV10", "Dang Thi K", "6200000");

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = dt;
        }
      
        private void NhanVien_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Pass a double for the third parameter (constructor expects double)
            NhanVien f = new NhanVien("", "", 0.0);
            f.ShowDialog();

            if (f.IsOK)
            {
                dt.Rows.Add(f.MSNV, f.TenNV, f.Luong);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            int index = dataGridView1.CurrentRow.Index;

            string ms = dt.Rows[index]["MSNV"].ToString();
            string ten = dt.Rows[index]["TenNV"].ToString();
            double luong = double.Parse(dt.Rows[index]["Luong"].ToString()); // use "Luong"

            NhanVien f = new NhanVien(ms, ten, luong);
            f.ShowDialog();

            if (f.IsOK)
            {
                dt.Rows[index]["MSNV"] = f.MSNV;
                dt.Rows[index]["TenNV"] = f.TenNV;
                dt.Rows[index]["Luong"] = f.Luong;  // use "Luong"
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            int index = dataGridView1.CurrentRow.Index;
            dt.Rows.RemoveAt(index);
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
