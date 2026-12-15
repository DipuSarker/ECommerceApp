using ECommerceApp.DataAccessLayer.Data;
using ECommerceApp.PresentationLayer.Modules.Categories.Interfaces;

//using ECommerceApp.DataAccessLayer.Domain.Entities;
using ECommerceApp.PresentationLayer.Modules.Categories.ViewModels;
using Microsoft.AspNetCore.Mvc;
//using ECommerceApp.DataAccessLayer.Domain.Entities;

namespace ECommerceApp.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryViewModelProvider _categoryViewModelProvider;

        public CategoryController(ICategoryViewModelProvider categoryViewModelProvider)
        {
            _categoryViewModelProvider = categoryViewModelProvider;
        }

        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryCreateViewModel category)
        {


            if (!ModelState.IsValid)
            {
                return View();
            }



            var result = await _categoryViewModelProvider.CreateCateAsync(category);
            if (!result.Success)
            {
                //ViewBag.ErrorMsg = result.ErrorMessage;
                category.ErrorMessage = result.ErrorMessage;
            }

            return View();
        }


    }
}
