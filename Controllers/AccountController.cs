using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DersMatik.Data;
using DersMatik.Models;

namespace DersMatik.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Login()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == "Admin")
                return RedirectToAction("Index", "Admin");
            if (role == "ÖğretimElemanı")
                return RedirectToAction("Index", "Ogretim");
                
            if (role == "Öğrenci")
                return RedirectToAction("Index", "Ogrenci");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string eposta, string sifre)
        {
            var kullanici = await _db.Kullanicilar
                .FirstOrDefaultAsync(k => k.Eposta == eposta && k.Aktif);

            if (kullanici != null && BCrypt.Net.BCrypt.Verify(sifre, kullanici.SifreHash))
            {
                HttpContext.Session.SetString("UserId", kullanici.Id.ToString());
                HttpContext.Session.SetString("UserName", kullanici.AdSoyad);
                HttpContext.Session.SetString("UserRole", kullanici.Rol.ToString());

                if (kullanici.Rol == KullaniciRol.Admin)
                {
                    return RedirectToAction("Index", "Admin");
                }
                else if (kullanici.Rol == KullaniciRol.ÖğretimElemanı)
                {
                    return RedirectToAction("Index", "Ogretim");
                }
                else if (kullanici.Rol == KullaniciRol.Öğrenci)
                {
                    return RedirectToAction("Index", "Ogrenci");
                }
            }

            ModelState.AddModelError("", "E-posta veya şifre hatalı.");
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
