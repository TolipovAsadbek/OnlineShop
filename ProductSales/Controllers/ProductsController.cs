using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductSales.Data.Model;
using ProductSales.Data.Repositories;
using ProductSales.ViewModels;
using System.Security.Claims;

namespace ProductSales.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly IWebHostEnvironment _webHost;

        public ProductsController(IProductRepository productRepository, IWebHostEnvironment webHost)
        {
            _productRepository = productRepository;
            _webHost = webHost;
        }

        public IActionResult Index()
        {
            var viewModel = _productRepository.GetAll();
            return View(viewModel);
        }

        public IActionResult Details(int id)
        {
            Product model = _productRepository.Get(id);
            return View(model);
        }

        [Authorize(Roles = "Seller")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [Authorize(Roles = "Seller")]
        [HttpPost]
        public IActionResult Create(ProductCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string uniqueFileName = ProcessUploadedFile(model);

            Product newProduct = new Product
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                PhotoFilePath = uniqueFileName,
                SellerId = GetUserId()  
            };

            newProduct = _productRepository.Create(newProduct);
            return RedirectToAction("Details", new { id = newProduct.Id });
        }

        [Authorize(Roles = "Seller")]
        public IActionResult MyProducts()
        {
            int sellerId = GetUserId();
            var products = _productRepository.GetBySellerId(sellerId);
            return View(products);
        }

        [Authorize(Roles = "Seller")]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _productRepository.Get(id);

            if (product.SellerId != GetUserId())
                return Forbid();

            var viewModel = new ProductEditViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ExistingPhotoFilePath = product.PhotoFilePath
            };

            return View(viewModel);
        }

        [Authorize(Roles = "Seller")]
        [HttpPost]
        public IActionResult Edit(ProductEditViewModel product)
        {
            if (!ModelState.IsValid)
                return View(product);

            Product existingProduct = _productRepository.Get(product.Id);

            if (existingProduct.SellerId != GetUserId())
                return Forbid();

            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;

            if (product.Photo != null)
            {
                if (product.ExistingPhotoFilePath != null)
                {
                    string filePath = Path.Combine(_webHost.WebRootPath, "images", product.ExistingPhotoFilePath);
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }
                existingProduct.PhotoFilePath = ProcessUploadedFile(product);
            }

            _productRepository.Update(existingProduct);
            return RedirectToAction("MyProducts");
        }

        [Authorize(Roles = "Seller")]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var product = _productRepository.Get(id);

            if (product.SellerId != GetUserId())
                return Forbid();

            _productRepository.Delete(id);
            return RedirectToAction("MyProducts");
        }

        private string ProcessUploadedFile(ProductCreateViewModel product)
        {
            string uniqueFileName = string.Empty;
            if (product.Photo != null)
            {
                string uploadFolder = Path.Combine(_webHost.WebRootPath, "images");
                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                uniqueFileName = Guid.NewGuid().ToString() + "_" + product.Photo.FileName;
                string imageFilePath = Path.Combine(uploadFolder, uniqueFileName);
                using (var fileStream = new FileStream(imageFilePath, FileMode.Create))
                {
                    product.Photo.CopyTo(fileStream);
                }
            }
            return uniqueFileName;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }
    }
}