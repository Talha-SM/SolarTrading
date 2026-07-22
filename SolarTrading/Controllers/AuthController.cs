using Microsoft.AspNetCore.Mvc;
using SolarTrading.DTOs;
using SolarTrading.Interfaces;

public class AuthController : Controller
{
    private readonly IAuthRepo _repo;

    public AuthController(IAuthRepo repo)
    {
        _repo = repo;
    }

    [HttpPost]
    public IActionResult Login(string Email, string Password)
    {
        var user = _repo.Login(Email, Password);

        if (user == null)
            return Json(new { success = false, message = "Invalid credentials" });

        HttpContext.Session.SetInt32("UserId", user.UserId);
        HttpContext.Session.SetString("UserName", user.FullName);

        return Json(new { success = true });
    }

    [HttpPost]
    public IActionResult Signup(UserDTO dto)
    {
        var result = _repo.Signup(dto);

        return Json(new
        {
            success = result,
            message = result ? "Signup successful" : "Email already exists"
        });
    }

    [HttpGet]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home"); // Login page
    }

}
