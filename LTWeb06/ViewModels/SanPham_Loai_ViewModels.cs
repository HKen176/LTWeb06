using LTWeb06.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LTWeb06.Models;

namespace LTWeb06.ViewModels
{
    public class SanPham_Loai_ViewModels
    {
        public List<SanPham> sanPhams {  get; set; }
        public List<Loai> loais { get; set; }
    }
}