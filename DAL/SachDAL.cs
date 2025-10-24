using System.Collections.Generic;
using System.Linq;
using DAL.Models;

namespace DAL
{
    public class SachDAL
    {
        QLyThuVien db = new QLyThuVien();

        // Lấy toàn bộ danh sách sách
        public List<Sach> GetAllSach()
        {
            return db.Saches.ToList();
        }

        // Lấy toàn bộ loại sách
        public List<LoaiSach> GetAllLoaiSach()
        {
            return db.LoaiSaches.ToList();
        }

        // Thêm sách mới
        public void Add(Sach s)
        {
            db.Saches.Add(s);
            db.SaveChanges();
        }

        // Cập nhật thông tin sách
        public void Update(Sach s)
        {
            var existing = db.Saches.FirstOrDefault(x => x.MaSach == s.MaSach);
            if (existing != null)
            {
                existing.TenSach = s.TenSach;
                existing.NamXB = s.NamXB;
                existing.MaLoai = s.MaLoai;
                db.SaveChanges();
            }
        }

        // Xóa sách
        public void Delete(string maSach)
        {
            var s = db.Saches.FirstOrDefault(x => x.MaSach == maSach);
            if (s != null)
            {
                db.Saches.Remove(s);
                db.SaveChanges();
            }
        }

        // Kiểm tra mã sách tồn tại
        public bool Exists(string maSach)
        {
            return db.Saches.Any(x => x.MaSach == maSach);
        }
        public List<object> GetSachForReport()
        {
            // KHÔNG cần dùng 'using' ở đây vì 'db' đã là một trường (field)
            // Nếu bạn muốn dùng 'using', hãy tạo 'new QLyThuVien()' bên trong hàm.
            // Tùy theo phong cách coding của bạn, tôi giữ nguyên trường 'db' ở đây.

            var result = db.Saches
                // Sắp xếp giảm dần theo Năm XB theo yêu cầu
                .OrderByDescending(s => s.NamXB)
                .Select(s => new
                {
                    s.NamXB,
                    s.MaSach,
                    s.TenSach,
                    // Lấy MaLoai (hoặc TenLoai nếu bạn muốn hiển thị TenLoai)
                    s.MaLoai
                })
                .ToList<object>(); // Trả về List<object> để khớp với ReportDataSource
            return result;
        }
    }
}
