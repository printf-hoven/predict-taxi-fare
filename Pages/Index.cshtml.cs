using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.ML;
using MyProject.ML;

namespace MyProject.Pages;

public class IndexModel(PredictionEnginePool<ModelInput, ModelOutput> _predictionEnginePool) : PageModel
{
  [BindProperty]
  public ModelInput ModelInput { get; set; } = new();

  public string EstimatedFare { get; set; } = string.Empty;

  public void OnPost()
  {
    Single Score = _predictionEnginePool.GetPredictionEngine().Predict(ModelInput).Score;

    EstimatedFare = $"Estimated fare is {Score:0.00}";
  }

}
