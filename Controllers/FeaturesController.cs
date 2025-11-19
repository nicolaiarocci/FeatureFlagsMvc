using Microsoft.AspNetCore.Mvc;
using Microsoft.FeatureManagement.Mvc;

namespace FeatureFlagsMvc.Controllers;

public class FeaturesController : Controller
{
    [FeatureGate("AlfaFeature")]
    public IActionResult AlfaFeature()
    {
        return View();
    }

    [FeatureGate("BetaFeature")]
    public IActionResult BetaFeature()
    {
        return View();
    }

    [FeatureGate("GammaFeature")]
    public IActionResult GammaFeature()
    {
        return View();
    }

    public IActionResult Index()
    {
        return View();
    }
}
