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
    public partial class NhanVien : Form
    {
        public string MSNV { get; set; }
        public string TenNV { get; set; }
        public string Luong { get; set; }
        public bool IsOK = false;
        public NhanVien(string ms)
        {
            InitializeComponent();;

        }

        public NhanVien(string ms, string ten, double luong) 
        {
            InitializeComponent();

            txtMSNV.Text = ms;
            txtTenNV.Text = ten;
            txtLuong.Text = luong.ToString();
        }

        // Add this constructor overload inside the NhanVien class
        public NhanVien(string ms, string ten, string luong)
        {
            InitializeComponent();
            txtMSNV.Text = ms;
            txtTenNV.Text = ten;
            txtLuong.Text = luong;
        }

        private void List_View_Load(object sender, EventArgs e)
        {

        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            MSNV = txtMSNV.Text.Trim();
            TenNV = txtTenNV.Text.Trim();
            Luong = txtLuong.Text.Trim();

            IsOK = true;
            this.Close();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
