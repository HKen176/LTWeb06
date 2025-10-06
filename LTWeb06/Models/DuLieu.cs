using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace LTWeb06.Models
{
    public class DuLieu
    {
        static string connStr = ConfigurationManager.ConnectionStrings["ShopConnection"].ConnectionString;
        SqlConnection conn = new SqlConnection(connStr);
        public List<SanPham> dsSP = new List<SanPham>();
        public List<Loai> dsLoai = new List<Loai>();
        public DuLieu() 
        {
            ThietLap_DanhSachSanPham();
            ThietLap_LoaiSanPham();
        }
        public void ThietLap_DanhSachSanPham()
        {
            SqlDataAdapter da =  new SqlDataAdapter("SELECT * FROM tbl_SanPham", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                Console.WriteLine(dr["TenSP"]);

                var sp = new SanPham();
                sp.MaSanPham = Convert.ToInt32(dr["MaSanPham"]);
                sp.TenSanPham = dr["TenSanPham"].ToString();
                sp.Gia = Convert.ToDecimal(dr["Gia"]);
                sp.Hinh = dr["Hinh"].ToString();
                dsSP.Add(sp);
            }
        }
        public void ThietLap_LoaiSanPham()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tbl_Loai", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                var sp = new Loai();
                sp.MaLoai = Convert.ToInt32(dr["MaLoai"]);
                sp.TenLoai = dr["TenLoai"].ToString();

                dsLoai.Add(sp);
            }
        }
        public List<SanPham> LoadSanPhamTheoMaLoai(int maLoai)
        {
            List<SanPham> sanPhams = new List<SanPham>();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tbl_SanPham WHERE MaLoai = "+ maLoai, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                var sp = new SanPham();
                sp.MaSanPham = Convert.ToInt32(dr["MaSanPham"]);
                sp.TenSanPham = dr["TenSanPham"].ToString();
                sp.Gia = Convert.ToDecimal(dr["Gia"]);
                sp.Hinh = dr["Hinh"].ToString();

                sanPhams.Add(sp);
            }
            return sanPhams;
        }
        public SanPham ChiTietSanPham(int maSP)
        {
            SanPham sanPham = new SanPham();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tbl_SanPham WHERE MaSanPham = " + maSP, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            sanPham.MaSanPham = Convert.ToInt32(dt.Rows[0]["MaSanPham"]);
            sanPham.TenSanPham = dt.Rows[0]["TenSanPham"].ToString();
            return sanPham;
        }
        public List<Loai> LocDanhSachSanPhamTheoLoai_WithProcedure()
        {
            List<Loai> LoaiSP = new List<Loai>();
            string sqlScript = "[Pro_LocDanhSachSanPhamTheoLoai]";
            SqlCommand command = new SqlCommand(sqlScript, conn);

            command.CommandType = CommandType.StoredProcedure;
            try
            {
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var sp = new Loai();
                        sp.MaLoai = Convert.ToInt32(reader["MaLoai"]);
                        sp.TenLoai = reader["TenLoai"].ToString();
                        LoaiSP.Add(sp);
                    }    
                } 
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return LoaiSP;

        }

    }
}