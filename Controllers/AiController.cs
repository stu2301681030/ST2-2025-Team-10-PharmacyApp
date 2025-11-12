using Microsoft.AspNetCore.Mvc;
using PharmacyApp.Data;
using System.Linq;
using System.Threading.Tasks;

namespace PharmacyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] AiQuestionModel input)
        {
            if (string.IsNullOrWhiteSpace(input?.Question))
                return BadRequest(new { response = "Моля, въведи въпрос." });

            string question = input.Question.ToLower().Trim();

       
            var allMeds = _context.Medicines.ToList();
            var exactMatch = allMeds.FirstOrDefault(m =>
                question.Contains(m.Name.ToLower()));

            if (exactMatch != null)
            {
                string response =
                    $"💊 <b>{exactMatch.Name}</b><br>" +
                    $"{exactMatch.Description}<br><br>" +
                    $"💰 Цена: {exactMatch.Price:F2} лв<br>" +
                    $"📦 Наличност: {exactMatch.Stock} бр.";
                return Ok(new { response });
            }

         
            if (question.Contains("настинка") || question.Contains("температура"))
            {
                var med = allMeds.FirstOrDefault(m =>
                    m.Name.ToLower().Contains("парацетамол") ||
                    m.Description.ToLower().Contains("температура") ||
                    m.Description.ToLower().Contains("настинка"));

                if (med != null)
                {
                    string response =
                        $"🤒 При настинка или температура може да използваш <b>{med.Name}</b> ({med.Price:F2} лв). " +
                        $"{med.Description}";
                    return Ok(new { response });
                }
            }

            if (question.Contains("болка") || question.Contains("главоболие"))
            {
                var med = allMeds.FirstOrDefault(m =>
                    m.Name.ToLower().Contains("ибупрофен") ||
                    m.Description.ToLower().Contains("болка"));

                if (med != null)
                {
                    string response =
                        $"💊 За болка препоръчвам <b>{med.Name}</b> ({med.Price:F2} лв). {med.Description}";
                    return Ok(new { response });
                }
            }

            if (question.Contains("захар") || question.Contains("диабет"))
            {
                var med = allMeds.FirstOrDefault(m =>
                    m.Name.ToLower().Contains("диабет"));

                if (med != null)
                {
                    string response =
                        $"🩸 За контрол на кръвната захар можеш да използваш <b>{med.Name}</b> ({med.Price:F2} лв). " +
                        $"{med.Description}";
                    return Ok(new { response });
                }
            }

            return Ok(new { response = "🤖 Не съм сигурен. Опитай да попиташ за конкретно лекарство или симптом (напр. 'имам температура', 'болка в главата', 'диабет')." });
        }
    }

    public class AiQuestionModel
    {
        public string Question { get; set; }
    }
}
