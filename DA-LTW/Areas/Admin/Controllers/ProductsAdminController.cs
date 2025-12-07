using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using DA_LTW.Models;

namespace DA_LTW.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductsAdminController : Controller
    {
        private BookstoreContext db = new BookstoreContext();

        // GET: Admin/ProductsAdmin
        public ActionResult Index(string searchString, int? categoryId, int? brandId)
        {
            var products = db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p => p.Name.Contains(searchString));
                ViewBag.SearchString = searchString;
            }

            // Filter by category
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                products = products.Where(p => p.ProductCategoryId == categoryId.Value);
                ViewBag.CategoryId = categoryId.Value;
            }

            // Filter by brand
            if (brandId.HasValue && brandId.Value > 0)
            {
                products = products.Where(p => p.BrandID == brandId.Value);
                ViewBag.BrandId = brandId.Value;
            }

            // Dropdowns
            ViewBag.Categories = new SelectList(db.ProductCategories.OrderBy(c => c.Name), "ProductCategoryId", "Name");
            ViewBag.Brands = new SelectList(db.ProductBrands.Where(b => b.IsActive).OrderBy(b => b.Name), "BrandID", "Name");

            return View(products.OrderBy(p => p.Name).ToList());
        }

        // GET: Admin/ProductsAdmin/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Product product = db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefault(p => p.ProductID == id);

            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }

        // GET: Admin/ProductsAdmin/Create
        public ActionResult Create()
        {
            ViewBag.ProductCategoryId = new SelectList(db.ProductCategories.OrderBy(c => c.Name), "ProductCategoryId", "Name");
            ViewBag.BrandID = new SelectList(db.ProductBrands.Where(b => b.IsActive).OrderBy(b => b.Name), "BrandID", "Name");
            
            // Set default values
            var product = new Product
            {
                CreatedDate = DateTime.Now,
                IsActive = true
            };
            
            return View(product);
        }

        // POST: Admin/ProductsAdmin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ProductID,Name,ProductCategoryId,Price,Image,Description,Stock,BrandID,IsActive,DiscountPercent")] Product product)
        {
            if (ModelState.IsValid)
            {
                product.CreatedDate = DateTime.Now;
                db.Products.Add(product);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Đã thêm sản phẩm thành công!";
                return RedirectToAction("Index");
            }

            ViewBag.ProductCategoryId = new SelectList(db.ProductCategories.OrderBy(c => c.Name), "ProductCategoryId", "Name", product.ProductCategoryId);
            ViewBag.BrandID = new SelectList(db.ProductBrands.Where(b => b.IsActive).OrderBy(b => b.Name), "BrandID", "Name", product.BrandID);
            return View(product);
        }

        // GET: Admin/ProductsAdmin/Edit/5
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

            ViewBag.ProductCategoryId = new SelectList(db.ProductCategories.OrderBy(c => c.Name), "ProductCategoryId", "Name", product.ProductCategoryId);
            ViewBag.BrandID = new SelectList(db.ProductBrands.Where(b => b.IsActive).OrderBy(b => b.Name), "BrandID", "Name", product.BrandID);
            return View(product);
        }

        // POST: Admin/ProductsAdmin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProductID,Name,ProductCategoryId,Price,Image,Description,Stock,BrandID,CreatedDate,IsActive,DiscountPercent")] Product product)
        {
            if (ModelState.IsValid)
            {
                db.Entry(product).State = EntityState.Modified;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Đã cập nhật sản phẩm thành công!";
                return RedirectToAction("Index");
            }

            ViewBag.ProductCategoryId = new SelectList(db.ProductCategories.OrderBy(c => c.Name), "ProductCategoryId", "Name", product.ProductCategoryId);
            ViewBag.BrandID = new SelectList(db.ProductBrands.Where(b => b.IsActive).OrderBy(b => b.Name), "BrandID", "Name", product.BrandID);
            return View(product);
        }

        // GET: Admin/ProductsAdmin/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Product product = db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefault(p => p.ProductID == id);

            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }

        // POST: Admin/ProductsAdmin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Product product = db.Products.Find(id);
            db.Products.Remove(product);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Đã xóa sản phẩm thành công!";
            return RedirectToAction("Index");
        }

        // POST: Admin/ProductsAdmin/AddCategory
        [HttpPost]
        public JsonResult AddCategory(string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    return Json(new { success = false, message = "Tên danh mục không được để trống" });
                }

                // Check if category already exists
                var existingCategory = db.ProductCategories.FirstOrDefault(c => c.Name.ToLower() == name.ToLower());
                if (existingCategory != null)
                {
                    return Json(new { success = false, message = "Danh mục này đã tồn tại" });
                }

                var category = new ProductCategory
                {
                    Name = name
                };

                db.ProductCategories.Add(category);
                db.SaveChanges();

                return Json(new { success = true, id = category.ProductCategoryId, name = category.Name });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // POST: Admin/ProductsAdmin/AddBrand
        [HttpPost]
        public JsonResult AddBrand(string name, string image)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    return Json(new { success = false, message = "Tên thương hiệu không được để trống" });
                }

                // Check if brand already exists
                var existingBrand = db.ProductBrands.FirstOrDefault(b => b.Name.ToLower() == name.ToLower());
                if (existingBrand != null)
                {
                    return Json(new { success = false, message = "Thương hiệu này đã tồn tại" });
                }

                var brand = new ProductBrand
                {
                    Name = name,
                    Image = string.IsNullOrWhiteSpace(image) ? null : image,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };

                db.ProductBrands.Add(brand);
                db.SaveChanges();

                return Json(new { success = true, id = brand.BrandID, name = brand.Name });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // GET: Admin/ProductsAdmin/GetCategories
        [HttpGet]
        public JsonResult GetCategories()
        {
            var categories = db.ProductCategories
                .OrderBy(c => c.Name)
                .Select(c => new { c.ProductCategoryId, c.Name })
                .ToList();
            return Json(categories, JsonRequestBehavior.AllowGet);
        }

        // GET: Admin/ProductsAdmin/GetBrands
        [HttpGet]
        public JsonResult GetBrands()
        {
            var brands = db.ProductBrands
                .OrderBy(b => b.Name)
                .Select(b => new { b.BrandID, b.Name, b.Image, b.IsActive })
                .ToList();
            return Json(brands, JsonRequestBehavior.AllowGet);
        }

        // POST: Admin/ProductsAdmin/UpdateCategory
        [HttpPost]
        public JsonResult UpdateCategory(int id, string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    return Json(new { success = false, message = "Tên loại sản phẩm không được để trống" });
                }

                var category = db.ProductCategories.Find(id);
                if (category == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy loại sản phẩm" });
                }

                // Check for duplicate name (excluding current category)
                var existingCategory = db.ProductCategories
                    .FirstOrDefault(c => c.Name.ToLower() == name.ToLower() && c.ProductCategoryId != id);
                if (existingCategory != null)
                {
                    return Json(new { success = false, message = "Tên loại sản phẩm đã tồn tại" });
                }

                category.Name = name;
                db.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // POST: Admin/ProductsAdmin/UpdateBrand
        [HttpPost]
        public JsonResult UpdateBrand(int id, string name, string image, bool isActive)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    return Json(new { success = false, message = "Tên thương hiệu không được để trống" });
                }

                var brand = db.ProductBrands.Find(id);
                if (brand == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy thương hiệu" });
                }

                // Check for duplicate name (excluding current brand)
                var existingBrand = db.ProductBrands
                    .FirstOrDefault(b => b.Name.ToLower() == name.ToLower() && b.BrandID != id);
                if (existingBrand != null)
                {
                    return Json(new { success = false, message = "Tên thương hiệu đã tồn tại" });
                }

                brand.Name = name;
                brand.Image = string.IsNullOrWhiteSpace(image) ? null : image;
                brand.IsActive = isActive;
                db.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // POST: Admin/ProductsAdmin/DeleteCategory
        [HttpPost]
        public JsonResult DeleteCategory(int id)
        {
            try
            {
                var category = db.ProductCategories.Find(id);
                if (category == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy loại sản phẩm" });
                }

                // Check if category is being used
                if (category.Products != null && category.Products.Any())
                {
                    return Json(new { success = false, message = "Không thể xóa loại sản phẩm đang được sử dụng" });
                }

                db.ProductCategories.Remove(category);
                db.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // POST: Admin/ProductsAdmin/DeleteBrand
        [HttpPost]
        public JsonResult DeleteBrand(int id)
        {
            try
            {
                var brand = db.ProductBrands.Find(id);
                if (brand == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy thương hiệu" });
                }

                // Check if brand is being used
                if (brand.Products != null && brand.Products.Any())
                {
                    return Json(new { success = false, message = "Không thể xóa thương hiệu đang được sử dụng" });
                }

                db.ProductBrands.Remove(brand);
                db.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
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
