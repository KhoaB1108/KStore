using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.IO;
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
    public class ProductsController : Controller
    {
        private dbKStoreEntities db = new dbKStoreEntities();

        // GET: Admin/Products
        public ActionResult Index(int product = 0)
        {
           
            var products = db.Products.Include(p => p.ProductCategory);
            if (product != 0)   
                products = products.Where(c => c.idProductCategory == product);
            ViewBag.product = new SelectList(db.ProductCategories, "idProductCategory", "nameProductCategory");
            return View(products.ToList());
        }

        // GET: Admin/Products/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // GET: Admin/Products/Create
        public ActionResult Create()
        {
            ViewBag.idProductCategory = new SelectList(db.ProductCategories, "idProductCategory", "nameProductCategory");
            return View();
        }

        // POST: Admin/Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Product product, HttpPostedFileBase[] ProductImages, FormCollection collection)
        {
            if (ModelState.IsValid)
            {
                int nextId = GetNextId();
                product.idProduct = nextId;
                product.codeProduct = "SP" + nextId.ToString("2023PT");
                if (db.Products.SingleOrDefault(p => p.nameProduct == product.nameProduct) != null)
                {
                    ViewBag.ThongBao = "Sản phẩm này đã tồn tại, Vui lòng nhập sản phẩm khác";
                }
                else if (ProductImages != null && ProductImages.Length > 0 && ProductImages[0] != null && ProductImages[0].ContentLength > 0)
                {
                    List<string> imageNames = new List<string>();
                    string imagesFolder = Server.MapPath("~/Areas/Admin/Images/Product_Images");
                    
                    for (int i = 0; i < ProductImages.Length; i++)
                    {
                        var file = ProductImages[i];
                        if (file != null && file.ContentLength > 0 && file.ContentType.StartsWith("image/"))
                        {
                            string _Head = Path.GetFileNameWithoutExtension(file.FileName);
                            string _Tail = Path.GetExtension(file.FileName);
                            string fullLink = nextId + "_" + (i + 1) + "-" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + _Tail;
                            string _path = Path.Combine(imagesFolder, fullLink);
                            file.SaveAs(_path);
                            imageNames.Add(fullLink);
                        }
                    }
                    
                    if (imageNames.Count > 0)
                    {
                        product.thumb = string.Join(",", imageNames);
                        db.Products.Add(product);
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Vui lòng chọn ít nhất một tệp ảnh hợp lệ.");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Vui lòng chọn ít nhất một tệp ảnh.");
                }

            }
            ViewBag.idProductCategory = new SelectList(db.ProductCategories, "idProductCategory", "nameProductCategory", product.idProductCategory);
            return View(product);
        }
        private int GetNextId()
        {
            // Tìm giá trị id tiếp theo trong bảng
            int? maxId = db.Products.Max(t => (int?)t.idProduct);

            if (maxId.HasValue)
            {
                return maxId.Value + 1;
            }
            {
                return 1;
            }
        }
        // GET: Admin/Products/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            ViewBag.idProductCategory = new SelectList(db.ProductCategories, "idProductCategory", "nameProductCategory", product.idProductCategory);
            return View(product);
        }

        // POST: Admin/Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit([Bind(Include = "idProduct,codeProduct,nameProduct,describe,stock,price,idProductCategory,updateDay")] Product product, HttpPostedFileBase[] ProductImages, FormCollection form)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    List<string> imageNames = new List<string>();
                    string imagesFolder = Server.MapPath("~/Areas/Admin/Images/Product_Images");
                    string oldImages = form["oldimage"] ?? "";
                    bool hasNewImages = ProductImages != null && ProductImages.Length > 0 && ProductImages.Any(f => f != null && f.ContentLength > 0);
                    
                    // Get remaining images from form (images that were not deleted in UI)
                    string remainingImages = form["remainingImages"];
                    if (!string.IsNullOrEmpty(remainingImages))
                    {
                        var remainingList = remainingImages.Split(',').Where(img => !string.IsNullOrWhiteSpace(img)).Select(img => img.Trim()).ToList();
                        imageNames.AddRange(remainingList);
                    }
                    // If remainingImages is empty but oldImages exists, it means user deleted all existing images in UI
                    // In this case, we don't add oldImages - they will be replaced by new images or deleted
                    
                    // Handle new uploaded images - ALWAYS add them if they exist
                    if (hasNewImages)
                    {
                        int startIndex = imageNames.Count > 0 ? imageNames.Count + 1 : 1;
                        for (int i = 0; i < ProductImages.Length; i++)
                        {
                            var file = ProductImages[i];
                            if (file != null && file.ContentLength > 0 && file.ContentType.StartsWith("image/"))
                            {
                                string _Head = Path.GetFileNameWithoutExtension(file.FileName);
                                string _Tail = Path.GetExtension(file.FileName);
                                string fullLink = product.idProduct + "_" + (startIndex + i) + "-" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + _Tail;
                                string _path = Path.Combine(imagesFolder, fullLink);
                                file.SaveAs(_path);
                                imageNames.Add(fullLink);
                            }
                        }
                    }
                    
                    // Only fallback to oldImages if NO new images AND NO remaining images AND oldImages exists
                    // This ensures new images are never lost and old images are preserved if nothing changed
                    if (imageNames.Count == 0 && !hasNewImages && !string.IsNullOrEmpty(oldImages))
                    {
                        var oldImageList = oldImages.Split(',').Where(img => !string.IsNullOrWhiteSpace(img)).Select(img => img.Trim()).ToList();
                        imageNames.AddRange(oldImageList);
                    }
                    
                    // IMPORTANT: If remainingImages was empty but we have oldImages and new images,
                    // it could mean: 1) User deleted all old images in UI, OR 2) remainingImages wasn't sent properly
                    // To be safe and prevent data loss, if we have new images and oldImages but remainingImages is empty,
                    // we assume it's a JavaScript issue and keep the old images (user can explicitly delete them if needed)
                    if (hasNewImages && string.IsNullOrEmpty(remainingImages) && !string.IsNullOrEmpty(oldImages))
                    {
                        // Add old images to the list (they weren't explicitly deleted, just remainingImages wasn't set)
                        var oldImageList = oldImages.Split(',').Where(img => !string.IsNullOrWhiteSpace(img)).Select(img => img.Trim()).ToList();
                        // Insert old images at the beginning (before new images) to maintain order
                        imageNames.InsertRange(0, oldImageList);
                    }
                    
                    // Delete old images that were removed (in oldImages but not in final imageNames)
                    if (!string.IsNullOrEmpty(oldImages))
                    {
                        var oldImageList = oldImages.Split(',').Where(img => !string.IsNullOrWhiteSpace(img)).Select(img => img.Trim()).ToList();
                        var imagesToDelete = oldImageList.Except(imageNames).ToList();
                        
                        foreach (var imageToDelete in imagesToDelete)
                        {
                            string deletePath = Path.Combine(imagesFolder, imageToDelete);
                            if (System.IO.File.Exists(deletePath))
                            {
                                try
                                {
                                    System.IO.File.Delete(deletePath);
                                }
                                catch
                                {
                                    // Log error if needed, but continue
                                }
                            }
                        }
                    }
                    
                    // Update product thumb with all images (comma-separated)
                    if (imageNames.Count > 0)
                    {
                        product.thumb = string.Join(",", imageNames);
                    }
                    else
                    {
                        // If no images left at all, show error
                        ModelState.AddModelError("", "Sản phẩm phải có ít nhất một ảnh.");
                        ViewBag.idProductCategory = new SelectList(db.ProductCategories, "idProductCategory", "nameProductCategory", product.idProductCategory);
                        return View(product);
                    }
                    
                    db.Entry(product).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");

                }
                catch (Exception ex)
                {
                    ViewBag.Message = "không thành công!! " + ex.Message;
                }
                return RedirectToAction("Index");
            }
            ViewBag.idProductCategory = new SelectList(db.ProductCategories, "idProductCategory", "nameProductCategory", product.idProductCategory);
            return View(product);
        }

        // GET: Admin/Products/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id, Product product)
        {
            product = db.Products.Find(id);
            if (db.Product_Size.SingleOrDefault(pz => pz.idProduct == product.idProduct) != null)
            {
                ViewBag.ThongBao = "Không thể xóa vì Danh sách Size theo sản phẩm đang tồn tại sản phẩm này, vui lòng kiểm tra lại dữ liệu !!!";
            }
            else
            {
                db.Products.Remove(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(product);     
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
