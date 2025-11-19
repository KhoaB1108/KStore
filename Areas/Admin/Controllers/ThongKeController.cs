using KStore.App_Start;
using KStore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace KStore.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class ThongKeController : Controller
    {
        private dbKStoreEntities db = new dbKStoreEntities();

        // GET: Admin/ThongKe
        public ActionResult Index(DateTime? fromDate, DateTime? toDate)
        {
            // Đảm bảo response encoding là UTF-8
            Response.ContentType = "text/html; charset=utf-8";
            Response.ContentEncoding = Encoding.UTF8;
            Response.Charset = "utf-8";

            // Nếu không chọn ngày, mặc định lấy tháng hiện tại
            if (!fromDate.HasValue)
            {
                fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            }
            if (!toDate.HasValue)
            {
                toDate = DateTime.Now;
            }

            // Ensure fromDate <= toDate
            if (fromDate > toDate)
            {
                TempData["ErrorMessage"] = "Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc";
                toDate = fromDate.Value.AddMonths(1).AddDays(-1);
            }

            // Filter orders with deliveryStatus = "Giao hàng thành công" and orderDate in range
            var fromDateFilter = fromDate.Value.Date;
            var toDateFilter = toDate.Value.Date.AddDays(1).AddSeconds(-1);

            var orders = db.Orders
                .Where(o => o.deliveryStatus == "Giao hàng thành công"
                    && o.orderDate >= fromDateFilter
                    && o.orderDate <= toDateFilter)
                .ToList();

            // Tổng doanh thu (tính từ OrderDetails.TotalPrice)
            decimal totalRevenue = 0;
            int totalOrders = orders.Count;
            int totalProducts = 0;

            foreach (var order in orders)
            {
                var orderDetails = db.OrderDetails.Where(od => od.idOrder == order.idOrder).ToList();
                foreach (var detail in orderDetails)
                {
                    totalRevenue += detail.TotalPrice;
                    totalProducts += detail.quantity;
                }
            }

            ViewBag.FromDate = fromDate.Value.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate.Value.ToString("yyyy-MM-dd");
            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalProducts = totalProducts;

            return View();
        }

        // GET: Admin/ThongKe/GetChartData
        public JsonResult GetChartData(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                // Đảm bảo response encoding là UTF-8 cho JSON
                Response.ContentType = "application/json; charset=utf-8";
                Response.ContentEncoding = Encoding.UTF8;
                Response.Charset = "utf-8";

                // Set default dates if not provided
                if (!fromDate.HasValue)
                {
                    fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                }
                if (!toDate.HasValue)
                {
                    toDate = DateTime.Now;
                }

                // Filter orders with deliveryStatus = "Giao hàng thành công"
                var fromDateFilter = fromDate.Value.Date;
                var toDateFilter = toDate.Value.Date.AddDays(1).AddSeconds(-1);

                var orders = db.Orders
                    .Where(o => o.deliveryStatus == "Giao hàng thành công"
                        && o.orderDate >= fromDateFilter
                        && o.orderDate <= toDateFilter)
                    .ToList();

                // Dữ liệu biểu đồ - Group by orderDate và tính tổng doanh thu theo ngày
                var dailyRevenue = new Dictionary<string, decimal>();
                var currentDate = fromDateFilter;
                var endDate = toDate.Value.Date;

                // Initialize all dates in range with 0
                while (currentDate <= endDate)
                {
                    dailyRevenue[currentDate.ToString("yyyy-MM-dd")] = 0;
                    currentDate = currentDate.AddDays(1);
                }

                // Calculate revenue for each order
                foreach (var order in orders)
                {
                    var orderDate = order.orderDate.Date;
                    var dateKey = orderDate.ToString("yyyy-MM-dd");

                    var orderDetails = db.OrderDetails.Where(od => od.idOrder == order.idOrder).ToList();
                    decimal orderRevenue = 0;
                    foreach (var detail in orderDetails)
                    {
                        orderRevenue += detail.TotalPrice;
                    }

                    if (dailyRevenue.ContainsKey(dateKey))
                    {
                        dailyRevenue[dateKey] += orderRevenue;
                    }
                    else
                    {
                        dailyRevenue[dateKey] = orderRevenue;
                    }
                }

                // Convert to arrays for Chart.js
                var labels = dailyRevenue.Keys.OrderBy(k => k).ToList();
                var data = labels.Select(key => dailyRevenue[key]).ToList();

                return Json(new
                {
                    success = true,
                    labels = labels,
                    data = data
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}

