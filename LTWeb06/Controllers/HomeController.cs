using LTWeb06.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTWeb06.Models;
using LTWeb06.ViewModels;


namespace LTWeb06.Controllers
{ 
    public class HomeController : Controller
    {
        DuLieu csdl = new DuLieu();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Table()
        {
            return View();
        }
        public ActionResult Register()
        {
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }
        public ActionResult Detail()
        {
            return View();
        }
        public ActionResult HienThiDachSachSanPham(int maLoai)
        {
            SanPham_Loai_ViewModels sanPham_Loai_ViewModel = new SanPham_Loai_ViewModels();
            List<SanPham> sanpham = maLoai != 1 ? csdl.LocDanhSachSanPhamTheoLoai_WithProcedure(maLoai) : csdl.dsSP;
            List<Loai> loai = csdl.dsLoai;
            sanPham_Loai_ViewModel.sanPhams = sanpham;
            sanPham_Loai_ViewModel.loais = loai;
            return View(sanPham_Loai_ViewModel);
        }
        [HttpGet]
        public ActionResult ChiTietSanPham(int maSanPham)
        {
            SanPham sanpham = csdl.ChiTietSanPham(maSanPham);
            return View(sanpham);
        }
    }
}