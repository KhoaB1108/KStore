using KStore.Models;
using System;
using System.Web.Mvc;

namespace KStore.Controllers
{
    public class ChatbotController : Controller
    {
        private dbKStoreEntities db = new dbKStoreEntities();

        [HttpPost]
        public JsonResult Chat(string message)
        {
            try
            {
                // Đảm bảo encoding UTF-8
                Response.ContentType = "application/json; charset=utf-8";
                Response.ContentEncoding = System.Text.Encoding.UTF8;

                if (string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, response = "Xin chào! Tôi có thể giúp gì cho bạn?" }, JsonRequestBehavior.AllowGet);
                }

                string lowerMessage = message.ToLower().Trim();
                string response = "";

                // Xử lý các quick reply options - ưu tiên exact match trước
                if (lowerMessage == "địa chỉ" || lowerMessage.Contains("địa chỉ"))
                {
                    response = "Shop hiện tại có địa chỉ tại 300/26,đường Phạm Ngọc Thạch, thành phố Hồ Chí Minh";
                }
                else if (lowerMessage == "cách tra cứu mã vận đơn" || lowerMessage.Contains("cách tra cứu mã vận đơn") || lowerMessage.Contains("mã vận đơn") || lowerMessage.Contains("tra cứu"))
                {
                    response = "Khi anh/chị đặt hàng xong trong phần tình trạng giao hàng sẽ có ghi rõ mã vận đơn ạ";
                }
                else if (lowerMessage == "tôi có thể tìm mã giảm giá ở đâu" || lowerMessage.Contains("tìm mã giảm giá") || lowerMessage.Contains("mã giảm giá") || lowerMessage.Contains("voucher") || lowerMessage.Contains("mã khuyến mãi"))
                {
                    response = "Vào sản phẩm anh/chị cần mua và thêm mã giảm giá nếu có ạ";
                }
                else
                {
                    response = "Xin lỗi, tôi chưa hiểu câu hỏi của bạn. Bạn có thể chọn một trong các tùy chọn bên dưới hoặc hỏi về:\n• Địa chỉ shop\n• Cách tra cứu mã vận đơn\n• Tìm mã giảm giá";
                }

                return Json(new { success = true, response = response }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, response = "Xin lỗi, có lỗi xảy ra. Vui lòng thử lại sau." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
