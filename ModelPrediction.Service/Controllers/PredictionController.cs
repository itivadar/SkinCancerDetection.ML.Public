using MachineLearningPrediction.API.Application.Commands;
using MachineLearningPrediction.Service.Events;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MachineLearningPrediction.Service.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class PredictionController : Controller
	{

		private readonly IMediator _mediator;

		public PredictionController(IMediator mediator)
		{
			_mediator = mediator;
		}

		// GET: api/<PredictionController>
		[HttpGet]
		public JsonResult Get(string filePath)
		{
			var result = _mediator.Send(new PredictionRequest(filePath));

			return Json(result.Result);
		}

        [Route("/accuracy")]
        [HttpGet]
		public async Task<string>  GetAccuracy()
        {
			var response = await _mediator.Send(new AccuracyStatsRequest());

			return response.Accuracy;
        }
	}
}
