using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using KStore.Models;
using PagedList;
using System.Linq.Dynamic;
using System.Linq.Expressions;
using KStore.App_Start;

namespace KStore.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class VouchersController : Controller
    {
        private dbKStoreEntities db = new dbKStoreEntities();

        // GET: Admin/Vouchers
        public ActionResult Index()
        {
            var vouchers = db.Set<Voucher>().OrderByDescending(v => v.createdDate).ToList();
            return View(vouchers);
        }

        // GET: Admin/Vouchers/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Voucher voucher = db.Set<Voucher>().Find(id);
            if (voucher == null)
            {
                return HttpNotFound();
            }
            return View(voucher);
        }

        // GET: Admin/Vouchers/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/Vouchers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Voucher voucher)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra codeVoucher không trùng
                if (db.Set<Voucher>().Any(v => v.codeVoucher == voucher.codeVoucher))
                {
                    ViewBag.ThongBao = "Mã voucher này đã tồn tại, vui lòng nhập mã khác";
                    return View(voucher);
                }

                // Kiểm tra endDate phải sau startDate
                if (voucher.endDate <= voucher.startDate)
                {
                    ViewBag.ThongBao = "Ngày kết thúc phải sau ngày bắt đầu";
                    return View(voucher);
                }

                // Set createdDate tự động
                voucher.createdDate = DateTime.Now;
                voucher.usedCount = 0;

                db.Set<Voucher>().Add(voucher);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(voucher);
        }

        // GET: Admin/Vouchers/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Voucher voucher = db.Set<Voucher>().Find(id);
            if (voucher == null)
            {
                return HttpNotFound();
            }
            return View(voucher);
        }

        // POST: Admin/Vouchers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Voucher voucher)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra codeVoucher không trùng (trừ chính nó)
                if (db.Set<Voucher>().Any(v => v.codeVoucher == voucher.codeVoucher && v.idVoucher != voucher.idVoucher))
                {
                    ViewBag.ThongBao = "Mã voucher này đã tồn tại, vui lòng nhập mã khác";
                    return View(voucher);
                }

                // Kiểm tra endDate phải sau startDate
                if (voucher.endDate <= voucher.startDate)
                {
                    ViewBag.ThongBao = "Ngày kết thúc phải sau ngày bắt đầu";
                    return View(voucher);
                }

                db.Entry(voucher).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(voucher);
        }

        // GET: Admin/Vouchers/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Voucher voucher = db.Set<Voucher>().Find(id);
            if (voucher == null)
            {
                return HttpNotFound();
            }
            return View(voucher);
        }

        // POST: Admin/Vouchers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Voucher voucher = db.Set<Voucher>().Find(id);
            
            // Kiểm tra ràng buộc - nếu có VoucherUsages liên quan thì không cho xóa
            if (db.Set<VoucherUsage>().Any(vu => vu.idVoucher == voucher.idVoucher))
            {
                ViewBag.ThongBao = "Không thể xóa voucher này vì đã có lịch sử sử dụng voucher này";
                return View("Delete", voucher);
            }

            // Kiểm tra nếu voucher đã được sử dụng (usedCount > 0)
            if (voucher.usedCount > 0)
            {
                ViewBag.ThongBao = "Không thể xóa voucher này vì đã có " + voucher.usedCount + " lần sử dụng";
                return View("Delete", voucher);
            }

            db.Set<Voucher>().Remove(voucher);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
