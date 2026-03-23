using AspNetCrudInMemory.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspNetCrudInMemory.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductRepository _repository;

        public ProductController(ProductRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            return View(_repository.GetAll());
        }

        [HttpGet]
        public IActionResult Create()
        {
            //Dropdown ile kategoriler gösteceğiz.
            ViewBag.Categories=_repository.GetCategories();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            _repository.Add(product);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            _repository.Delete(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _repository.GetById(id);
            if (product==null)
            {
                return NotFound();
            }
            ViewBag.Categories = _repository.GetCategories();
            return View(product);
        }
        [HttpPost]
        public IActionResult Edit(Product product)
        {
            _repository.Update(product);
            return RedirectToAction("Index");
        }
    }
}
