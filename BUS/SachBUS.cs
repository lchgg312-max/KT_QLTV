using System.Collections.Generic;
using DAL;
using DAL.Models;

namespace BUS
{
    public class SachBUS
    {
        SachDAL dal = new SachDAL();

        public List<Sach> GetAll() => dal.GetAllSach();

        public List<LoaiSach> GetLoaiSach() => dal.GetAllLoaiSach();

        public bool Add(Sach s)
        {
            if (dal.Exists(s.MaSach))
                return false; // Đã tồn tại => không thêm
            dal.Add(s);
            return true;
        }

        public void Update(Sach s)
        {
            dal.Update(s);
        }

        public bool Delete(string maSach)
        {
            if (!dal.Exists(maSach))
                return false; // Không tồn tại => không xóa
            dal.Delete(maSach);
            return true;
        }
        public List<object> GetReportData()
        {
            return dal.GetSachForReport();
        }
        public bool IsExist(string maSach)
        {
            // Dùng hàm Exists của DAL để kiểm tra
            return dal.Exists(maSach);
        }
    }
}
