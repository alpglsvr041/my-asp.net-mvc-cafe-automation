using Microsoft.AspNetCore.Mvc;
using _241103050_alparslan_gülsever.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace _241103050_alparslan_gülsever.Controllers
{
    public class AdminController : Controller
    {
        private readonly KafeOtomasyonuContext _context;
        public AdminController(KafeOtomasyonuContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Rol") == "Admin";
        }

        public IActionResult Masalar()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var masalar = _context.Masalars.ToList();
            return View(masalar);
        }

        [HttpGet]
        public IActionResult MasaEkle()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public IActionResult MasaEkle(string masaAdi)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            if (!string.IsNullOrWhiteSpace(masaAdi))
            {
                _context.Masalars.Add(new Masalar { MasaAdi = masaAdi });
                _context.SaveChanges();
                return RedirectToAction("Masalar");
            }
            ViewBag.Hata = "Masa adı boş olamaz.";
            return View();
        }

        public IActionResult MasaSil(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var masa = _context.Masalars.Find(id);
            if (masa != null)
            {
                _context.Masalars.Remove(masa);
                _context.SaveChanges();
            }
            return RedirectToAction("Masalar");
        }

        [HttpGet]
        public IActionResult MasaGuncelle(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var masa = _context.Masalars.Find(id);
            if (masa == null) return RedirectToAction("Masalar");
            return View(masa);
        }

        [HttpPost]
        public IActionResult MasaGuncelle(int id, string masaAdi)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var masa = _context.Masalars.Find(id);
            if (masa != null && !string.IsNullOrWhiteSpace(masaAdi))
            {
                masa.MasaAdi = masaAdi;
                _context.SaveChanges();
                return RedirectToAction("Masalar");
            }
            ViewBag.Hata = "Masa adı boş olamaz.";
            return View(masa);
        }

        public IActionResult Menuler()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var menuler = _context.Menulers.ToList();
            return View(menuler);
        }

        [HttpGet]
        public IActionResult MenuEkle()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public IActionResult MenuEkle(string urunAdi, decimal fiyat)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            if (!string.IsNullOrWhiteSpace(urunAdi) && fiyat > 0)
            {
                _context.Menulers.Add(new Menuler { UrunAdi = urunAdi, Fiyat = fiyat });
                _context.SaveChanges();
                return RedirectToAction("Menuler");
            }
            ViewBag.Hata = "Ürün adı boş olamaz ve fiyat sıfırdan büyük olmalı.";
            return View();
        }

        public IActionResult MenuSil(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var menu = _context.Menulers.Find(id);
            if (menu != null)
            {
                _context.Menulers.Remove(menu);
                _context.SaveChanges();
            }
            return RedirectToAction("Menuler");
        }

        [HttpGet]
        public IActionResult MenuGuncelle(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var menu = _context.Menulers.Find(id);
            if (menu == null) return RedirectToAction("Menuler");
            return View(menu);
        }

        [HttpPost]
        public IActionResult MenuGuncelle(int id, string urunAdi, decimal fiyat)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var menu = _context.Menulers.Find(id);
            if (menu != null && !string.IsNullOrWhiteSpace(urunAdi) && fiyat > 0)
            {
                menu.UrunAdi = urunAdi;
                menu.Fiyat = fiyat;
                _context.SaveChanges();
                return RedirectToAction("Menuler");
            }
            ViewBag.Hata = "Ürün adı boş olamaz ve fiyat sıfırdan büyük olmalı.";
            return View(menu);
        }

        public IActionResult Hesaplar()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var hesaplar = _context.Hesaplars
                .Select(h => new HesapViewModel
                {
                    Id = h.Id,
                    MasaAdi = h.Masa != null ? h.Masa.MasaAdi : "",
                    ToplamTutar = h.ToplamTutar
                }).ToList();
            return View(hesaplar);
        }

        [HttpGet]
        public IActionResult HesapEkle()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            ViewBag.Masalar = _context.Masalars.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult HesapEkle(int masaId, decimal toplamTutar)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            if (masaId > 0 && toplamTutar > 0)
            {
                _context.Hesaplars.Add(new Hesaplar { MasaId = masaId, ToplamTutar = toplamTutar });
                _context.SaveChanges();
                return RedirectToAction("Hesaplar");
            }
            ViewBag.Hata = "Masa ve tutar seçmelisiniz.";
            ViewBag.Masalar = _context.Masalars.ToList();
            return View();
        }

        public IActionResult HesapSil(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var hesap = _context.Hesaplars.Find(id);
            if (hesap != null)
            {
                _context.Hesaplars.Remove(hesap);
                _context.SaveChanges();
            }
            return RedirectToAction("Hesaplar");
        }

        [HttpGet]
        public IActionResult HesapGuncelle(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var hesap = _context.Hesaplars.Find(id);
            if (hesap == null) return RedirectToAction("Hesaplar");
            ViewBag.Masalar = _context.Masalars.ToList();
            return View(hesap);
        }

        [HttpPost]
        public IActionResult HesapGuncelle(int id, int masaId, decimal toplamTutar)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var hesap = _context.Hesaplars.Find(id);
            if (hesap != null && masaId > 0 && toplamTutar > 0)
            {
                hesap.MasaId = masaId;
                hesap.ToplamTutar = toplamTutar;
                _context.SaveChanges();
                return RedirectToAction("Hesaplar");
            }
            ViewBag.Hata = "Masa ve tutar seçmelisiniz.";
            ViewBag.Masalar = _context.Masalars.ToList();
            return View(hesap);
        }
    }

    public class HesapViewModel
    {
        public int Id { get; set; }
        public string MasaAdi { get; set; }
        public decimal? ToplamTutar { get; set; }
    }
} 