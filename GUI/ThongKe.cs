using BUS;
using DAL.Models;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace GUI
{
    public partial class ThongKe : Form
    {
        SachBUS sachBUS = new SachBUS();

        public ThongKe()
        {
            InitializeComponent();
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            try
            {
                // 1️⃣ Lấy danh sách sách và thể loại
                var sachList = sachBUS.GetAll();
                var loaiList = sachBUS.GetLoaiSach();

                // 2️⃣ Join dữ liệu để có cả Tên Loại
                var reportData = from s in sachList
                                 join l in loaiList on s.MaLoai equals l.MaLoai
                                 orderby s.NamXB descending
                                 select new
                                 {
                                     NamXB = s.NamXB,
                                     MaSach = s.MaSach,
                                     TenSach = s.TenSach,
                                     TenLoai = l.TenLoai
                                 };

                // 3️⃣ Tạo nguồn dữ liệu cho ReportViewer
                ReportDataSource rds = new ReportDataSource("DataSet1", reportData.ToList());

                // 4️⃣ Gán file RDLC — đảm bảo bạn đã thêm file "rptThongKeSach.rdlc" vào dự án (Build Action = Embedded Resource)
                reportViewer1.LocalReport.ReportEmbeddedResource = "GUI.rptThongKeSach.rdlc";

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(rds);

                // 5️⃣ Hiển thị báo cáo
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {
            // Không cần xử lý
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
