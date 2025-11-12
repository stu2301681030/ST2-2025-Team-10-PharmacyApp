using Microsoft.AspNetCore.Mvc;
using PharmacyApp.Repositories;
using PharmacyApp.Services;
using System.Linq;
using System.Threading.Tasks;

namespace PharmacyApp.Controllers
{
    public class ReportsController : Controller
    {
        private readonly IUnitOfWork _uow;
        private readonly ILocalLanguageModelService _llm;

        public ReportsController(IUnitOfWork uow, ILocalLanguageModelService llm)
        {
            _uow = uow;
            _llm = llm;
        }

        public async Task<IActionResult> Index()
        {
            var meds = await _uow.Medicines.GetAllAsync();
            return View(meds);
        }

        public async Task<IActionResult> Summary()
        {
            var meds = (await _uow.Medicines.GetAllAsync()).ToList();
            var prompt = "Напиши кратко резюме на наличностите и препоръки на база следните медикаменти:\n";
            foreach (var m in meds) prompt += $"- {m.Name} : {m.Stock} бр., цена {m.Price} \n";

            var answer = await _llm.AskAsync(prompt);
            ViewBag.Summary = answer;
            return View();
        }
    }
}
