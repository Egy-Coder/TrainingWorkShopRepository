using LMS.BLL.Service;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LMS.Portal.Controllers
{
    public class BorrowTransactionController : Controller
    {
        private readonly IBookService _bookService;

        public BorrowTransactionController(IBookService bookService)
        {
            _bookService = bookService;
        }

        public IActionResult Index()
        {
            return View();
        }


        // Ajax Call
        [HttpPost]
        public async Task<JsonResult> AjaxCall_GetBooksByCategory(int catId)
        {
            var result = await _bookService.GetBooksByCategoryId(catId);
            return Json(result);
        }
    }
}
