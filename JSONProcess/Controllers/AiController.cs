using Microsoft.AspNetCore.Mvc;
using JSONProcess.Services;

namespace JSONProcess.Controllers
{
    public class AiController : Controller
    {
        private readonly AiService _aiService = new AiService();

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public async Task<IActionResult> Index(string userQuestion)
        {
            if (string.IsNullOrWhiteSpace(userQuestion)) return View();

            // Load your dynamic JSON file
            string path = Path.Combine(Directory.GetCurrentDirectory(), "data.json");
            string jsonContent = System.IO.File.ReadAllText(path);

            // Send to GptOss_120b
            string aiResult = await _aiService.GetAiAnswer_GptOss_120b(jsonContent, userQuestion);

            ViewBag.Question = userQuestion;
            ViewBag.Result = aiResult;

            return View();
        }

    }
}