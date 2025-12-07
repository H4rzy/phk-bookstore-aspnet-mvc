using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DA_LTW.Models;

namespace DA_LTW.Controllers
{
    public class ProductsController : Controller
    {
        private BookstoreContext db = new BookstoreContext();

        // GET: Products
        public ActionResult Index(int? categoryId, int? brandId, string sortBy = "newest", bool? onSale = null, decimal? minPrice = null, decimal? maxPrice = null, int page = 1, int pageSize = 20)
        {
            // Get all active products with category
            var productsQuery = db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Where(p => p.IsActive);

            // Filter by category if specified
            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.ProductCategoryId == categoryId.Value);
            }

            // Filter by brand if specified
            if (brandId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.BrandID == brandId.Value);
            }

            // Filter by on sale if specified
            if (onSale == true)
            {
                productsQuery = productsQuery.Where(p => p.DiscountPercent.HasValue && p.DiscountPercent > 0);
            }

            // Filter by price range
            if (minPrice.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.Price >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.Price <= maxPrice.Value);
            }

            // Sorting
            switch (sortBy)
            {
                case "price-asc":
                    productsQuery = productsQuery.OrderBy(p => p.Price);
                    break;
                case "price-desc":
                    productsQuery = productsQuery.OrderByDescending(p => p.Price);
                    break;
                case "name":
                    productsQuery = productsQuery.OrderBy(p => p.Name);
                    break;
                case "discount":
                    productsQuery = productsQuery.OrderByDescending(p => p.DiscountPercent ?? 0);
                    break;
                default: // newest
                    productsQuery = productsQuery.OrderByDescending(p => p.CreatedDate);
                    break;
            }

            // Pagination
            var totalProducts = productsQuery.Count();
            var totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
            var products = productsQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Get all categories and brands for filter dropdowns
            ViewBag.Categories = db.ProductCategories.OrderBy(c => c.Name).ToList();
            ViewBag.Brands = db.ProductBrands.Where(b => b.IsActive).OrderBy(b => b.Name).ToList();
            ViewBag.CurrentCategory = categoryId;
            ViewBag.CurrentBrand = brandId;
            ViewBag.CurrentSort = sortBy;
            ViewBag.OnSale = onSale;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalProducts = totalProducts;
            ViewBag.PageSize = pageSize;

            return View(products);
        }

        // GET: Products/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Product product = db.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.ProductID == id);

            if (product == null)
            {
                return HttpNotFound();
            }

            // Get related products from same category
            var relatedProducts = db.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && 
                           p.ProductCategoryId == product.ProductCategoryId && 
                           p.ProductID != product.ProductID)
                .OrderByDescending(p => p.CreatedDate)
                .Take(5)
                .ToList();

            ViewBag.RelatedProducts = relatedProducts;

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
