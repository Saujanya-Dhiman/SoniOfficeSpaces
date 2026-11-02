
using Microsoft.AspNetCore.Mvc;

using SoniOfficeSpaces.Application.Interfaces;

namespace SoniOfficeSpaces.Web.Controllers;

public class HomeController : Controller
{
    private readonly IPropertyRepository _propertyRepository;

    public HomeController(IPropertyRepository propertyRepository)
    {
        _propertyRepository = propertyRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        var properties = await _propertyRepository.GetAllAsync(
            cancellationToken);

        return View(properties);
    }

    [HttpGet]
    public IActionResult RouteCheck()
    {
        return Content("HomeController route is working!");
    }

    [HttpGet]
    public IActionResult DatabaseCheck()
    {
        return Content(
            "DatabaseCheck now needs a repository or dedicated database health check.");
    }
}
