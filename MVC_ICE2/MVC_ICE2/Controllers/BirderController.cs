using Microsoft.AspNetCore.Mvc;
using MVC_ICE2.Models;

namespace MVC_ICE2.Controllers
{
    public class BirderController : Controller
    {
        private readonly Services.TableStorageService _tableStorageService;
        public BirderController(Services.TableStorageService tableStorageService)
        {
            _tableStorageService = tableStorageService;
        }
        public async Task<IActionResult> Index()
        {
            var birders = await _tableStorageService.GetAllBirdersAsync();
            return View(birders);
        }
        public async Task<IActionResult> Delete(string partitionKey, string rowKey)
        {
            await _tableStorageService.DeleteBirderAsync(partitionKey, rowKey);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> AddBirder(Birder birder)
        {
            birder.PartitionKey = birder.Birder_Name;
            birder.RowKey = Guid.NewGuid().ToString(); // Fixed the syntax error by adding parentheses after Guid.NewGuid

            await _tableStorageService.AddBirderAsync(birder);
            return RedirectToAction("Index");
        }
    }
}
