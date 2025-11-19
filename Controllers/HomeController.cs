using KStore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using PagedList.Mvc;
using System.Web.UI;
using System.Security.Cryptography;
using System.Text;
using System.IO;
using Newtonsoft.Json;

namespace KStore.Controllers
{
    public class HomeController : Controller
    {
        private dbKStoreEntities db = new dbKStoreEntities();
        
        // Load Event Popup Configuration từ JSON file
        private dynamic LoadEventPopupConfig()
        {
            try
            {
                string configPath = Server.MapPath("~/Content/event-popup-config.json");
                if (System.IO.File.Exists(configPath))
                {
                    string jsonContent = System.IO.File.ReadAllText(configPath);
                    return JsonConvert.DeserializeObject(jsonContent);
                }
            }
            catch (Exception ex)
            {
                // Log error nếu cần
                System.Diagnostics.Debug.WriteLine("Error loading event popup config: " + ex.Message);
            }
            
            // Trả về cấu hình mặc định nếu không đọc được file
            return new
            {
                IsEnabled = true,
                Title = "Winter Sale",
                Description = "Chương trình khuyến mãi đặc biệt mùa đông với nhiều ưu đãi hấp dẫn",
                ImageUrl = "~/Content/assets/img/events/winter-sale-banner.jpg",
                ButtonText = "Xem ngay",
                ButtonUrl = Url.Action("LayTatCaSanPham", "Home")
            };
        }
        
        public ActionResult Index()
        {
            // Load và truyền cấu hình popup vào ViewBag
            ViewBag.EventPopupConfig = LoadEventPopupConfig();
            
            // Load sản phẩm mới để truyền vào view
            try
            {
                var lissanpham = db.Products
                    .Where(p => p.stock == true)
                    .OrderByDescending(p => p.updateDay)
                    .Take(8)
                    .ToList();
                ViewBag.SanPhamMoi = lissanpham;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading SanPhamMoi in Index: " + ex.Message);
                ViewBag.SanPhamMoi = new List<Product>();
            }
            
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }
        public ActionResult AoSoMiPartial()
        {
            var listProduct = db.Products.Where(p => p.stock == true && p.ProductCategory.codeProductCategory == "DMSP2223PT").Take(3);
            return PartialView(listProduct.ToList());
        }
        public ActionResult BoSuuTapPartial()
        {
            var listProduct = db.ProductCategories.ToList();
            return PartialView(listProduct);
        }
        public ActionResult QuanTayPartial()
        {
            var listProduct = db.Products.Where(p => p.stock == true && p.ProductCategory.codeProductCategory == "DMSP2423PT").Take(3);
            return PartialView(listProduct.ToList());
        }
        public ActionResult ListSanPhamTheoCat(int? id, int? page)
        {
            ViewBag.idCat = id;
            int pageSize = 9;
            int pageNumber = (page ?? 1);
            var listProduct = db.Products.Where(p => p.idProductCategory == id && p.stock == true).OrderBy(p => p.idProduct).Take(12).ToList();
            ViewBag.TongSanPham = listProduct.Count;
            return View(listProduct.ToPagedList(pageNumber, pageSize));
        }

        public ActionResult ChiTietDonHang(int id)
        {
            var listProduct = from b in db.Products
                              where b.idProduct == id
                              select b;
            
            // Lưu sản phẩm vào danh sách đã xem gần đây
            AddToRecentlyViewed(id);
    
            return View(listProduct.Single());
        }

        // Helper method: Thêm sản phẩm vào danh sách đã xem gần đây
        private void AddToRecentlyViewed(int productId)
        {
            List<int> recentlyViewed = Session["RecentlyViewed"] as List<int>;
            if (recentlyViewed == null)
            {
                recentlyViewed = new List<int>();
            }

            // Nếu sản phẩm đã có trong danh sách, xóa nó đi
            recentlyViewed.Remove(productId);
            
            // Thêm sản phẩm mới vào đầu danh sách
            recentlyViewed.Insert(0, productId);
            
            // Giới hạn tối đa 10 sản phẩm
            if (recentlyViewed.Count > 10)
            {
                recentlyViewed = recentlyViewed.Take(10).ToList();
            }
            
            Session["RecentlyViewed"] = recentlyViewed;
        }

        // Partial view: Hiển thị sản phẩm đã xem gần đây trên trang chủ
        [ChildActionOnly]
        public ActionResult RecentlyViewedPartial()
        {
            List<int> recentlyViewedIds = Session["RecentlyViewed"] as List<int>;
            List<Product> recentlyViewedProducts = new List<Product>();

            if (recentlyViewedIds != null && recentlyViewedIds.Any())
            {
                // Lấy tối đa 8 sản phẩm gần nhất
                var productIds = recentlyViewedIds.Take(8).ToList();
                recentlyViewedProducts = db.Products
                    .Where(p => productIds.Contains(p.idProduct) && p.stock == true)
                    .ToList()
                    .OrderBy(p => productIds.IndexOf(p.idProduct))
                    .ToList();
            }

            return PartialView(recentlyViewedProducts);
        }

        // Trang đầy đủ: Hiển thị tất cả sản phẩm đã xem
        public ActionResult RecentlyViewed()
        {
            List<int> recentlyViewedIds = Session["RecentlyViewed"] as List<int>;
            List<Product> recentlyViewedProducts = new List<Product>();

            if (recentlyViewedIds != null && recentlyViewedIds.Any())
            {
                // Lấy tối đa 10 sản phẩm
                var productIds = recentlyViewedIds.Take(10).ToList();
                recentlyViewedProducts = db.Products
                    .Where(p => productIds.Contains(p.idProduct) && p.stock == true)
                    .ToList()
                    .OrderBy(p => productIds.IndexOf(p.idProduct))
                    .ToList();
            }

            ViewBag.Count = recentlyViewedProducts.Count;
            return View(recentlyViewedProducts);
        }

        public ActionResult SizeTheoSanPham(int? id)
        {
            var listProduct = db.Product_Size.Where(s => s.idProduct == id);
            return PartialView(listProduct);
        }
        public ActionResult HuongDanChonSize()
        {
            return View();
        }
        [ChildActionOnly]
        [HttpGet]
        public PartialViewResult SanPhamMoi()
        {
            try
            {
                var lissanpham = db.Products
                    .Where(p => p.stock == true)
                    .OrderByDescending(p => p.updateDay)
                    .Take(8)
                    .ToList();
                
                return PartialView("SanPhamMoi", lissanpham);
            }
            catch (Exception ex)
            {
                // Log error nếu cần
                System.Diagnostics.Debug.WriteLine("Error in SanPhamMoi: " + ex.Message);
                // Trả về danh sách rỗng thay vì throw exception
                return PartialView("SanPhamMoi", new List<Product>());
            }
        }

        public ActionResult DatHangPartial(int id)
        {
            var products = db.Products.Where(o => o.idProduct == id);
            return PartialView("DatHangPartial", products);
        }

        [ChildActionOnly]
        public ActionResult FullSanPham( int? page)
        {
            var fullsanpham = db.Products.ToList();
            int pageSize = 8;
            int pageNumber = (page ?? 1);
            return PartialView(fullsanpham.ToPagedList(pageNumber, pageSize));
        }
  
        public ActionResult LayTatCaSanPham(string searchString, int? page)
        {
            var fullsanpham = db.Products.ToList().OrderBy(p => p.idProduct);
            if (!String.IsNullOrEmpty(searchString))
                fullsanpham = fullsanpham.Where(b => b.nameProduct.Contains(searchString)).OrderByDescending(a => a.updateDay);
            ViewBag.Keyword = searchString;
            int pageSize = 9;
            int pageNumber = (page ?? 1);
            return View(fullsanpham.ToPagedList(pageNumber, pageSize));
        }

    }
}