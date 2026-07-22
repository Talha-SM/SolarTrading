using Microsoft.AspNetCore.Mvc;

public class AccountController : Controller
{
    public IActionResult Profile()
    {
        if (!HttpContext.Session.Keys.Contains("UserId"))
            return RedirectToAction("Index", "Home");

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Auth"); // Login page
    }

}
