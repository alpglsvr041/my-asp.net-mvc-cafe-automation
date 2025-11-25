using Microsoft.AspNetCore.Mvc;
using _241103050_alparslan_gülsever.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace _241103050_alparslan_gülsever.Controllers
{
    public class AccountController : Controller
    {
        private readonly KafeOtomasyonuContext _context;
        public AccountController(KafeOtomasyonuContext context)
        {
            _context = context;
        }

        // Şifre hash fonksiyonu
        private string HashPassword(string password)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string kullaniciAdi, string sifre)
        {
            string hashliSifre = HashPassword(sifre);
            var kullanici = _context.Set<Kullanicilar>()
                .FirstOrDefault(x => x.KullaniciAdi == kullaniciAdi && x.Sifre == hashliSifre);

            if (kullanici != null)
            {
                HttpContext.Session.SetString("KullaniciAdi", kullanici.KullaniciAdi);
                HttpContext.Session.SetString("Rol", kullanici.Rol);
                return RedirectToAction("Profile");
            }
            else
            {
                ViewBag.Hata = "Kullanıcı adı veya şifre hatalı!";
                return View();
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string kullaniciAdi, string sifre, string rol)
        {
            var mevcut = _context.Set<Kullanicilar>().FirstOrDefault(x => x.KullaniciAdi == kullaniciAdi);
            if (mevcut != null)
            {
                ViewBag.Hata = "Bu kullanıcı adı zaten alınmış!";
                return View();
            }
            var yeniKullanici = new Kullanicilar
            {
                KullaniciAdi = kullaniciAdi,
                Sifre = HashPassword(sifre),
                Rol = rol
            };
            _context.Set<Kullanicilar>().Add(yeniKullanici);
            _context.SaveChanges();
            // Kayıt sonrası otomatik giriş
            HttpContext.Session.SetString("KullaniciAdi", yeniKullanici.KullaniciAdi);
            HttpContext.Session.SetString("Rol", yeniKullanici.Rol);
            return RedirectToAction("Profile");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Profile()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciAdi")))
                return RedirectToAction("Login");
            ViewBag.KullaniciAdi = HttpContext.Session.GetString("KullaniciAdi");
            ViewBag.Rol = HttpContext.Session.GetString("Rol");
            return View();
        }

        public IActionResult AdminPanel()
        {
            if (HttpContext.Session.GetString("Rol") != "Admin")
                return RedirectToAction("Login");
            return View();
        }
    }
} 