using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboSanPham.Items.Add("Serum Vitamin C");
            cboSanPham.Items.Add("Kem Dưỡng Ẩm");
            cboSanPham.Items.Add("Toner Trà Xanh");
            cboSanPham.SelectedIndex = 0; // Chọn sẵn dòng đầu tiên
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            // optional: handle selection changes
        }

        private void numSoSao_ValueChanged(object sender, EventArgs e)
        {

            // optional: handle value change
        }
        private void txtNhanXet_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            AddReview();
        }

        private void dgvDanhGia_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // optional: handle cell clicks
        }

        // Centralized method to add a review row
        private void AddReview()
        {
            // 1. Lấy dữ liệu người dùng đã nhập/chọn
            string tenSP = cboSanPham.Text;
            int sao = (int)numSoSao.Value;
            string binhLuan = txtNhanXet.Text;
            string ngayHT = DateTime.Now.ToString("dd/MM/yyyy");

            // Tạo chuỗi hiển thị ngôi sao (ví dụ: 5 ⭐)
            string hienThiSao = "";
            for (int i = 0; i < sao; i++) { hienThiSao += "⭐"; }

            // 2. Kiểm tra nếu chưa nhập nhận xét thì báo lỗi
            if (string.IsNullOrEmpty(binhLuan))
            {
                MessageBox.Show("Vui lòng nhập nhận xét trước khi thêm!");
                return;
            }

            // 3. Thêm một dòng mới vào bảng DataGridView
            dgvDanhGia.Rows.Add(tenSP, hienThiSao, binhLuan, ngayHT);

            // 4. Làm sạch ô nhập sau khi thêm xong
            txtNhanXet.Clear();
        }
    }
    }

    

