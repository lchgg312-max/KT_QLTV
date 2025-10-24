using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using BUS;
using DAL.Models;

namespace GUI
{
    public partial class QuanLySach : Form
    {
        SachBUS sachBUS = new SachBUS();

        public QuanLySach()
        {
            InitializeComponent();
        }

        // ====== Load danh sách sách vào DataGridView ======
        private void LoadDgvSach(List<Sach> sachList = null)
        {
            if (sachList == null)
                sachList = sachBUS.GetAll();

            var data = from s in sachList
                       join ls in sachBUS.GetLoaiSach() on s.MaLoai equals ls.MaLoai
                       select new
                       {
                           s.MaSach,
                           s.TenSach,
                           s.NamXB,
                           TenLoai = ls.TenLoai,
                           s.MaLoai
                       };

            dgvSach.DataSource = data.ToList();

            dgvSach.Columns["MaSach"].HeaderText = "Mã Sách";
            dgvSach.Columns["TenSach"].HeaderText = "Tên Sách";
            dgvSach.Columns["NamXB"].HeaderText = "Năm XB";
            dgvSach.Columns["TenLoai"].HeaderText = "Thể loại";
            dgvSach.Columns["MaLoai"].Visible = false;
        }

        // ====== Làm trống các ô nhập ======
        private void ResetFormControls()
        {
            txtMaSach.Text = "";
            txtTenSach.Text = "";
            txtNamXB.Text = "";
            cboTheLoai.SelectedIndex = -1;
            txtMaSach.ReadOnly = false;
            txtMaSach.Focus();
        }

        // ====== Khi form load ======
        private void frmQuanLySach_Load(object sender, EventArgs e)
        {
            cboTheLoai.DataSource = sachBUS.GetLoaiSach();
            cboTheLoai.DisplayMember = "TenLoai";
            cboTheLoai.ValueMember = "MaLoai";
            cboTheLoai.SelectedIndex = -1;

            LoadDgvSach();
            ResetFormControls();
        }

        // ====== Khi click chọn dòng trong DataGridView ======
        private void dgvSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvSach.Rows.Count)
            {
                DataGridViewRow row = dgvSach.Rows[e.RowIndex];
                txtMaSach.Text = row.Cells["MaSach"].Value.ToString();
                txtTenSach.Text = row.Cells["TenSach"].Value.ToString();
                txtNamXB.Text = row.Cells["NamXB"].Value.ToString();
                cboTheLoai.SelectedValue = row.Cells["MaLoai"].Value;
                txtMaSach.ReadOnly = false;
            }
        }

        // ====== Nút THÊM ======
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSach.Text) ||
                string.IsNullOrEmpty(txtTenSach.Text) ||
                string.IsNullOrEmpty(txtNamXB.Text) ||
                cboTheLoai.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtNamXB.Text, out int namXB))
            {
                MessageBox.Show("Năm XB phải là số nguyên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtMaSach.Text.Trim().Length != 6)
            {
                MessageBox.Show("Mã sách phải có 6 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Sach newSach = new Sach
            {
                MaSach = txtMaSach.Text.Trim(),
                TenSach = txtTenSach.Text.Trim(),
                NamXB = namXB,
                MaLoai = (int)cboTheLoai.SelectedValue
            };

            if (sachBUS.IsExist(newSach.MaSach))
            {
                MessageBox.Show("Mã sách đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            sachBUS.Add(newSach);
            MessageBox.Show("Thêm sách thành công!", "Thông báo");
            LoadDgvSach();
            ResetFormControls();
        }

        // ====== Nút SỬA ======
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSach.Text))
            {
                MessageBox.Show("Vui lòng chọn sách để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtNamXB.Text, out int namXB))
            {
                MessageBox.Show("Năm XB phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Sach sach = new Sach
            {
                MaSach = txtMaSach.Text.Trim(),
                TenSach = txtTenSach.Text.Trim(),
                NamXB = namXB,
                MaLoai = (int)cboTheLoai.SelectedValue
            };

            sachBUS.Update(sach);
            MessageBox.Show("Cập nhật thành công!", "Thông báo");
            LoadDgvSach();
            ResetFormControls();
        }

        // ====== Nút XOÁ ======
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maSach = txtMaSach.Text.Trim();
            if (string.IsNullOrEmpty(maSach))
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialog = MessageBox.Show(
                "Bạn có chắc muốn xóa sách này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (dialog == DialogResult.Yes)
            {
                sachBUS.Delete(maSach);
                MessageBox.Show("Xóa thành công!", "Thông báo");
                LoadDgvSach();
                ResetFormControls();
            }
        }

        // ====== TÌM KIẾM ======
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            var allSach = sachBUS.GetAll();

            if (string.IsNullOrEmpty(keyword))
            {
                LoadDgvSach(allSach);
                return;
            }

            var result = allSach
                .Where(s => s.MaSach.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                         || s.TenSach.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            LoadDgvSach(result);
        }

        // ====== Menu Thống kê ======
        private void thốngKêSáchTheoNămToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                ThongKe f = new ThongKe();
                f.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể hiển thị báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====== Sự kiện trống cho combobox (tránh lỗi CS1061) ======
        private void cboTheLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Không cần xử lý gì
        }

        private void textBoxTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = textBoxTimKiem.Text.Trim();
            var allSach = sachBUS.GetAll();

            if (string.IsNullOrEmpty(keyword))
            {
                // Nếu ô tìm kiếm rỗng => Hiển thị toàn bộ
                LoadDgvSach(allSach);
                return;
            }

            // Lọc theo Mã, Tên hoặc Năm XB có chứa chuỗi nhập (không phân biệt hoa thường)
            var result = allSach
                .Where(s =>
                    s.MaSach.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    s.TenSach.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    s.NamXB.ToString().IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            LoadDgvSach(result);
        }

    }
}
