using Microsoft.AspNetCore.Mvc;
using TurkishApp.Web.Models;
using TurkishApp.Web.Services;

namespace TurkishApp.Web.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")] // URL şöye olacak: /api/grammar
    public class GrammarController : ControllerBase
    {
        private readonly TurkishGrammarEngine _engine;

        // Constructor ile motoru içeri alıyoruz
        public GrammarController(TurkishGrammarEngine engine)
        {
            _engine = engine;
        }

        [HttpGet("build")]
        public IActionResult Build(string pronoun, string adjective, SentenceMod mod)
        {
            var result = _engine.BuildSentence(pronoun, adjective, mod);
            return Ok(new { sentence = result });
        }
    }
}