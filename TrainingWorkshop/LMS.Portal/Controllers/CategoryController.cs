using LMS.BLL.Models;
using LMS.BLL.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using System.Threading.Tasks;

namespace LMS.Portal.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IBookCategoryService _bookCategoryService;

        public CategoryController(IBookCategoryService bookCategoryService) // Injection
        {
           _bookCategoryService = bookCategoryService;
        }


        public async Task<IActionResult> Index()
        {
            var data = await _bookCategoryService.GetAllCategories();
            return View(data);
        }


        public async Task<IActionResult> Details(int id)
        {
            var data = await _bookCategoryService.GetCategoryBy(id);
            return View(data);
        }

      
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryDTO model)
        {
            // Check On Validation
            if (ModelState.IsValid)
            {
                await _bookCategoryService.CreateCategory(model);
                return RedirectToAction("Index");
            }
            //ModelState.Clear();
            return View(model);
        }



        public async Task<IActionResult> Update(int id)
        {
            var data = await _bookCategoryService.GetCategoryBy(id);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(CategoryDTO model)
        {

            if(ModelState.IsValid)
            {
                await _bookCategoryService.UpdateCategory(model);
                return RedirectToAction("Index");
            }
            return View(model);

        }



        public async Task<IActionResult> Delete(int id)
        {
            var data = await _bookCategoryService.GetCategoryBy(id);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(CategoryDTO model)
        {
            await _bookCategoryService.DeleteCategory(model);
            return RedirectToAction("Index");
        }


        public IActionResult Test()
        {
            return View();
        }




    }
}
