using KStore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using PagedList.Mvc;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Net;
using System.Threading.Tasks;

namespace KStore.Controllers
{
    public class GioHangController : Controller
    {
        private dbKStoreEntities db = new dbKStoreEntities();
        // GET: Cart
        public List<GioHang> LayGioHang()
        {
            List<GioHang> lstGioHang = Session["GioHang"] as List<GioHang>;
            if (lstGioHang == null)
            {
                lstGioHang = new List<GioHang>();
                Session["GioHang"] = lstGioHang;
            }
            return lstGioHang;
        }

        public ActionResult ThemGioHangChiTiet(int ms, string url, FormCollection f)
        {
            List<GioHang> lstCart = LayGioHang();
            int selectedSize = int.Parse(f["txtSize"].ToString()); 

            GioHang sp = lstCart.Find(n => n.iSanPham == ms && n.iSize == selectedSize);

            if (sp == null)
            {
                sp = new GioHang(ms);
                sp.iSize = selectedSize;
                lstCart.Add(sp);
            }
            else
            {
                sp.iSoLuong += int.Parse(f["txtSoLuong"].ToString());
            }
            return Redirect(url);
        }
        public ActionResult ThemGioHang(int ms, string url)
        {
            List<GioHang> listGioHang = LayGioHang();
            GioHang sp = listGioHang.Find(n => n.iSanPham == ms);
            if (sp == null)
            {
                sp = new GioHang(ms);
                listGioHang.Add(sp);
            }
            else
            {
                sp.iSoLuong++;
            }
            return Redirect(url);
        }

        private int TongSoLuong()
        {
            int iSumQuantity = 0;
            List<GioHang> lstCart = Session["GioHang"] as List<GioHang>;
            if (lstCart != null)
            {
                iSumQuantity = lstCart.Sum(n => n.iSoLuong);
            }
            return iSumQuantity;
        }

        private double TongTien()
        {
            double dSumPrice = 0;
            List<GioHang> lstCart = Session["GioHang"] as List<GioHang>;
            if (lstCart != null)
            {
                dSumPrice = lstCart.Sum(n => n.ThanhTien);
            }
            return dSumPrice;
        }
        private double TongTienShip()
        {
            double dSumPrice = 0;
            List<GioHang> lstCart = Session["GioHang"] as List<GioHang>;
            if (lstCart != null)
            {
                dSumPrice = lstCart.Sum(n => n.ThanhTienShip);
            }
            return dSumPrice;
        }
        public ActionResult GioHang()
        {
            List<GioHang> lstCart = LayGioHang();
            if (lstCart.Count == 0)
            {
                return RedirectToAction("Index", "Home");
            }
            
            // Tạo dictionary để lưu số lượng tồn kho cho mỗi sản phẩm + size
            Dictionary<string, int> stockQuantities = new Dictionary<string, int>();
            foreach (var item in lstCart)
            {
                string key = item.iSanPham + "_" + item.iSize;
                
                // Query trực tiếp từ Product_Size giống như admin panel
                // Sử dụng FirstOrDefault để lấy record đầu tiên khớp với điều kiện
                var productSize = db.Product_Size
                    .FirstOrDefault(ps => ps.idProduct == item.iSanPham && ps.idSize == item.iSize);
                
                int stockQty = 0;
                if (productSize != null)
                {
                    stockQty = productSize.quantity;
                }
                
                stockQuantities[key] = stockQty;
            }
            ViewBag.StockQuantities = stockQuantities;
            
            double tongTien = TongTien();
            double tongTienShip = TongTienShip();
            
            // Load available vouchers
            LoadAvailableVouchers(lstCart, tongTien);
            
            // Get applied voucher from session
            var appliedVoucher = Session["AppliedVoucher"] as Voucher;
            double discountAmount = 0;
            
            if (appliedVoucher != null)
            {
                // Re-validate applied voucher
                var validationResult = ValidateVoucher(appliedVoucher, lstCart, tongTien);
                if (validationResult.IsValid)
                {
                    discountAmount = CalculateDiscount(appliedVoucher, tongTien);
                    ViewBag.AppliedVoucherCode = appliedVoucher.codeVoucher;
                    ViewBag.AppliedVoucherName = appliedVoucher.nameVoucher;
                }
                else
                {
                    // Remove invalid voucher from session
                    Session["AppliedVoucher"] = null;
                    TempData["VoucherMessage"] = validationResult.Message;
                    TempData["VoucherSuccess"] = false;
                }
            }
            
            ViewBag.TongTien = tongTien;
            ViewBag.TongTienShip = tongTienShip;
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.DiscountAmount = discountAmount;
            
            return View(lstCart);
        }
        public ActionResult GioHangPartial()
        {
            ViewBag.TongTienShip = TongTienShip();
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            return PartialView();
        }

        public ActionResult XoaSanPham(int iMaSanPham, int? iSize)
        {
            List<GioHang> lstCart = LayGioHang();
            GioHang sp = lstCart.FirstOrDefault(n => n.iSanPham == iMaSanPham && n.iSize == iSize);
            if (sp != null)
            {
                lstCart.Remove(sp);
                if (lstCart.Count == 0)
                {
                    return RedirectToAction("Index", "Home");

                }
            }
            return RedirectToAction("GioHang");
        }
        public ActionResult CapNhatGioHang(int iMaSanPham,int iSize, FormCollection f)
        {
            List<GioHang> lstCart = LayGioHang();
            GioHang sp = lstCart.FirstOrDefault(n => n.iSanPham == iMaSanPham && n.iSize == iSize);
            if (sp != null)
            {
                int soLuongMua = int.Parse(f["txtSoLuong"].ToString());
                // Lấy số lượng tồn kho từ database
                var productSize = db.Product_Size.Where(ps => ps.idProduct == iMaSanPham && ps.idSize == iSize).FirstOrDefault();
                int soLuongTonKho = productSize != null ? productSize.quantity : 0;
                
                // Kiểm tra và chặn nếu số lượng mua vượt quá tồn kho
                if (soLuongTonKho > 0 && soLuongMua > soLuongTonKho)
                {
                    TempData["Error"] = "Không đủ số lượng sản phẩm tồn kho !";
                    return RedirectToAction("GioHang");
                }
                
                sp.iSoLuong = soLuongMua;
            }
            return RedirectToAction("GioHang");
        }
        public ActionResult XoaToanBoSanPham()
        {
            List<GioHang> lstCart = LayGioHang();
            lstCart.Clear();
            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public ActionResult Order()
        {
            if (Session["Customer"] == null || Session["Customer"].ToString() == "")
            {
                return RedirectToAction("Login", "Account");
            }
            if (Session["GioHang"] == null)
            {
                return RedirectToAction("Index", "Home");
            }
            List<GioHang> lstCart = LayGioHang();
            ViewBag.TongTien = TongTien();
            ViewBag.TongTienShip = lstCart != null && lstCart.Count > 0 ? lstCart.Sum(n => n.ThanhTienShip) : 0;
            ViewBag.TongSoLuong = TongSoLuong();
            return View(lstCart);
        }

        [HttpPost]
        public ActionResult Order(FormCollection f)
        {
            
            var checkpayy = f["CheckPay"];
            Order order = new Order();
            Customer customer = (Customer)Session["Customer"];
            List<GioHang> lstCart = LayGioHang();
            if (Session["Customer"] == null || Session["Customer"].ToString() == "")
            {
                return RedirectToAction("Login", "Account");
            }
            else if (string.IsNullOrEmpty(checkpayy))
            {
                ViewBag.ThongBao = "Vui lòng chọn phương thức thanh toán";
                ViewBag.TongTienShip = TongTienShip();
                ViewBag.TongSoLuong = TongSoLuong();
                ViewBag.TongTien = TongTien();
                return View(lstCart);
            }
            else
            {
                order.codeOrder = "HĐ" + DateTime.Now.ToString("yyyyMMddHHmmss");
                order.idCustomer = customer.idCustomer;
                order.orderDate = DateTime.Now;
                order.checkPay = checkpayy;
                order.deliveryStatus = "Chờ xác nhận";
                db.Orders.Add(order);
                db.SaveChanges();
                
                foreach (var item in lstCart)
                {
                    OrderDetail orderdetail = new OrderDetail();
                    orderdetail.idOrder = order.idOrder;
                    orderdetail.idProduct_Size = item.iSanPham;
                    orderdetail.quantity = item.iSoLuong;
                    orderdetail.idSize = item.iSize;
                    orderdetail.price = (decimal)item.dDonGia;
                    orderdetail.TotalPrice = (decimal)(item.iSoLuong * (decimal)item.dDonGia) + 40000;
                    db.OrderDetails.Add(orderdetail);
                }
                db.SaveChanges();
                Session["GioHang"] = null;
            }            
            return RedirectToAction("OrderConfirm", "GioHang");

        }

        public ActionResult OrderConfirm()
        {
            return View();
        }
        public ActionResult TinhTrangGiaoHang(int? id, int? page)
        {
            ViewBag.Orderid = id;

            int iSizePage = 5;
            int iPageNumber = (page ?? 1);
            var order = db.Orders.Where(o => o.idCustomer == id).OrderByDescending(o => o.orderDate).ToList();
            return View(order.ToPagedList(iPageNumber, iSizePage));
        }

        public ActionResult ThongTinDonHang(int? id)
        {
            var orderdetail = db.OrderDetails.Where(o => o.idOrder == id);
            return PartialView(orderdetail);
        }
        
        public ActionResult ErrorThongTinHang()
        {
            return View();
        }
        [HttpPost]
        public JsonResult HuyDonHang(int? id, string cancelReason = "")
        {
            // Đảm bảo encoding UTF-8 cho JSON response - SET NGAY ĐẦU METHOD
            // Điều này đảm bảo response luôn là JSON, ngay cả khi có exception
            try
            {
                Response.ContentType = "application/json; charset=utf-8";
                Response.ContentEncoding = System.Text.Encoding.UTF8;
            }
            catch
            {
                // Nếu không set được ContentType, vẫn tiếp tục
            }

            try
            {
                // Validate input
                if (id == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy đơn hàng." }, JsonRequestBehavior.AllowGet);
                }

                Order order = db.Orders.Find(id);
                if (order == null)
                {
                    return Json(new { success = false, message = "Đơn hàng không tồn tại." }, JsonRequestBehavior.AllowGet);
                }

                // Check if already cancelled
                if (order.deliveryStatus != null && order.deliveryStatus.StartsWith("Đơn hàng đã hủy"))
                {
                    return Json(new { success = false, message = "Đơn hàng này đã được hủy trước đó." }, JsonRequestBehavior.AllowGet);
                }

                // Update order status
                if (!string.IsNullOrWhiteSpace(cancelReason))
                {
                    order.deliveryStatus = "Đơn hàng đã hủy - " + cancelReason.Trim();
                }
                else
                {
                    order.deliveryStatus = "Đơn hàng đã hủy";
                }
                
                order.deliveryDate = DateTime.Now;
                
                // Save with separate try-catch
                try
                {
                    db.Entry(order).State = EntityState.Modified;
                    db.SaveChanges();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
                {
                    var errorMessages = dbEx.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => x.ErrorMessage);
                    var fullErrorMessage = string.Join("; ", errorMessages);
                    System.Diagnostics.Debug.WriteLine("Validation errors: " + fullErrorMessage);
                    return Json(new { success = false, message = "Lỗi validation: " + fullErrorMessage }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception saveEx)
                {
                    System.Diagnostics.Debug.WriteLine("Save error: " + saveEx.Message);
                    System.Diagnostics.Debug.WriteLine("Save Stack Trace: " + saveEx.StackTrace);
                    if (saveEx.InnerException != null)
                    {
                        System.Diagnostics.Debug.WriteLine("Save Inner Exception: " + saveEx.InnerException.Message);
                    }
                    return Json(new { success = false, message = "Lỗi khi lưu dữ liệu. Vui lòng thử lại." }, JsonRequestBehavior.AllowGet);
                }

                // Success - trả về JSON với success = true
                return Json(new { success = true, message = "Đơn hàng của bạn đã được hủy" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Log lỗi để debug
                System.Diagnostics.Debug.WriteLine("Error in HuyDonHang: " + ex.Message);
                System.Diagnostics.Debug.WriteLine("Stack Trace: " + ex.StackTrace);
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine("Inner Exception: " + ex.InnerException.Message);
                }
                
                // Đảm bảo luôn trả về JSON, không bao giờ trả về HTML error page
                return Json(new { success = false, message = "Đã xảy ra lỗi khi hủy đơn hàng. Vui lòng thử lại." }, JsonRequestBehavior.AllowGet);
            }
        }

        // Voucher helper methods
        private void LoadAvailableVouchers(List<GioHang> lstCart, double tongTien)
        {
            var now = DateTime.Now;
            var availableVouchers = db.Vouchers
                .Where(v => v.isActive && v.startDate <= now && v.endDate >= now)
                .ToList();

            var voucherList = new List<VoucherDisplayInfo>();
            foreach (var voucher in availableVouchers)
            {
                var validationResult = ValidateVoucher(voucher, lstCart, tongTien);
                voucherList.Add(new VoucherDisplayInfo
                {
                    Voucher = voucher,
                    IsApplicable = validationResult.IsValid,
                    Reason = validationResult.Message
                });
            }

            ViewBag.AvailableVouchers = voucherList;
        }

        private VoucherValidationResult ValidateVoucher(Voucher voucher, List<GioHang> lstCart, double tongTien)
        {
            var result = new VoucherValidationResult { IsValid = true };

            // Check if voucher is active
            if (!voucher.isActive)
            {
                result.IsValid = false;
                result.Message = "Mã giảm giá này không còn hoạt động.";
                return result;
            }

            // Check date range
            var now = DateTime.Now;
            if (now < voucher.startDate || now > voucher.endDate)
            {
                result.IsValid = false;
                result.Message = "Mã giảm giá này đã hết hạn hoặc chưa có hiệu lực.";
                return result;
            }

            // Check usage limit
            if (voucher.usageLimit.HasValue && voucher.usedCount >= voucher.usageLimit.Value)
            {
                result.IsValid = false;
                result.Message = "Mã giảm giá này đã hết lượt sử dụng.";
                return result;
            }

            // Check minimum order amount
            if (voucher.minOrderAmount.HasValue && tongTien < (double)voucher.minOrderAmount.Value)
            {
                result.IsValid = false;
                result.Message = string.Format("Đơn hàng phải có giá trị tối thiểu {0:#,0} VNĐ để áp dụng mã này.", voucher.minOrderAmount.Value);
                return result;
            }

            // Check product applicability
            if (!voucher.applyToAllProducts)
            {
                var cartProductIds = lstCart.Select(c => c.iSanPham).ToList();
                var voucherProductIds = voucher.Products.Select(p => p.idProduct).ToList();
                var hasApplicableProduct = cartProductIds.Any(id => voucherProductIds.Contains(id));

                if (!hasApplicableProduct)
                {
                    result.IsValid = false;
                    result.Message = "Mã giảm giá này không áp dụng cho sản phẩm trong giỏ hàng của bạn.";
                    return result;
                }
            }

            return result;
        }

        private double CalculateDiscount(Voucher voucher, double tongTien)
        {
            double discount = 0;

            if (voucher.discountType == "Percentage")
            {
                discount = tongTien * (double)voucher.discountValue / 100;
                if (voucher.maxDiscountAmount.HasValue && discount > (double)voucher.maxDiscountAmount.Value)
                {
                    discount = (double)voucher.maxDiscountAmount.Value;
                }
            }
            else
            {
                discount = (double)voucher.discountValue;
                if (discount > tongTien)
                {
                    discount = tongTien;
                }
            }

            return discount;
        }

        // Voucher actions
        [HttpPost]
        public ActionResult ApplyVoucherByCode(string voucherCode)
        {
            if (string.IsNullOrWhiteSpace(voucherCode))
            {
                TempData["VoucherMessage"] = "Vui lòng nhập mã giảm giá.";
                TempData["VoucherSuccess"] = false;
                return RedirectToAction("GioHang");
            }

            List<GioHang> lstCart = LayGioHang();
            if (lstCart.Count == 0)
            {
                return RedirectToAction("Index", "Home");
            }

            double tongTien = TongTien();
            var voucher = db.Vouchers.FirstOrDefault(v => v.codeVoucher.ToUpper() == voucherCode.ToUpper().Trim());

            if (voucher == null)
            {
                TempData["VoucherMessage"] = "Mã giảm giá không tồn tại.";
                TempData["VoucherSuccess"] = false;
                return RedirectToAction("GioHang");
            }

            var validationResult = ValidateVoucher(voucher, lstCart, tongTien);
            if (!validationResult.IsValid)
            {
                TempData["VoucherMessage"] = validationResult.Message;
                TempData["VoucherSuccess"] = false;
                return RedirectToAction("GioHang");
            }

            // Apply voucher
            Session["AppliedVoucher"] = voucher;
            TempData["VoucherMessage"] = "Áp dụng mã giảm giá thành công!";
            TempData["VoucherSuccess"] = true;

            return RedirectToAction("GioHang");
        }

        [HttpPost]
        public JsonResult ApplyVoucher(string voucherCode)
        {
            if (string.IsNullOrWhiteSpace(voucherCode))
            {
                return Json(new { success = false, message = "Vui lòng nhập mã giảm giá." }, JsonRequestBehavior.AllowGet);
            }

            List<GioHang> lstCart = LayGioHang();
            if (lstCart.Count == 0)
            {
                return Json(new { success = false, message = "Giỏ hàng trống." }, JsonRequestBehavior.AllowGet);
            }

            double tongTien = TongTien();
            var voucher = db.Vouchers.FirstOrDefault(v => v.codeVoucher.ToUpper() == voucherCode.ToUpper().Trim());

            if (voucher == null)
            {
                return Json(new { success = false, message = "Mã giảm giá không tồn tại." }, JsonRequestBehavior.AllowGet);
            }

            var validationResult = ValidateVoucher(voucher, lstCart, tongTien);
            if (!validationResult.IsValid)
            {
                return Json(new { success = false, message = validationResult.Message }, JsonRequestBehavior.AllowGet);
            }

            // Apply voucher
            Session["AppliedVoucher"] = voucher;
            return Json(new { success = true, message = "Áp dụng mã giảm giá thành công!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult RemoveVoucher()
        {
            Session["AppliedVoucher"] = null;
            return Json(new { success = true, message = "Đã gỡ mã giảm giá." }, JsonRequestBehavior.AllowGet);
        }

        // Helper class for voucher validation
        private class VoucherValidationResult
        {
            public bool IsValid { get; set; }
            public string Message { get; set; }
        }

        // Helper class for voucher display info
        public class VoucherDisplayInfo
        {
            public Voucher Voucher { get; set; }
            public bool IsApplicable { get; set; }
            public string Reason { get; set; }
        }

    }
}