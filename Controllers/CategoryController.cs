using ECommerceApp.BusinessLayer.Exceptions;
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

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryViewModelProvider.GetAllAsync();
            return View(categories);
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
                return View(category);
            }

            try
            {
                //throw new Exception();
                await _categoryViewModelProvider.AddAsync(category);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidUserInputException ex)
            {
                ModelState.AddModelError(nameof(CategoryCreateViewModel.Name), ex.Message);
                return View(category);
            }

            //catch (Exception ex)
            //{
            //    return RedirectToAction(nameof(Index));
            //}

        }


        public async Task<IActionResult> Edit(int id)
        {
            var editData = await _categoryViewModelProvider.GetByIDAsync(id);

            if (editData == null)
            {
                //return View("Error");
                //return NotFound();
                return Unauthorized();
            }

            return View(editData);
        }


    }
}
