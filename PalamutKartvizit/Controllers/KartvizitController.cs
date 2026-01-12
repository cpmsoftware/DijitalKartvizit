using Microsoft.AspNetCore.Mvc;
using PalamutKartvizit.Models;
using PalamutKartvizit.Services;

namespace PalamutKartvizit.Controllers
{
    public class KartvizitController : Controller
    {
        IKartvizitService _kartvizit;
        public KartvizitController(IKartvizitService kartvizit)
        {
            _kartvizit = kartvizit;
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}
        [HttpGet("Kartvizit/Index/{id?}")]
        [HttpGet("Kartvizit/{id?}")]
        public async Task<IActionResult> Index(Guid? id)
        {
            if ( id.Value == Guid.Empty)
            {
                return NotFound("ID Boş.Lütfen ID belirtiniz.");
            }

            try
            {
                var model = await _kartvizit.GetKartvizit(id.Value);
                if (model == null)
                {
                    return View();
                }

                return View(model);
            }
            catch (Exception ex)
            {
                return Content("Veritabanı bağlantı hatası: " + ex.Message);
            }
        }
        //[HttpGet("Kartvizit/Index/{id?}")]
        //public async Task<IActionResult> Index(Guid id)
        //{
        //    if (id == Guid.Empty) return NotFound("ID Boş.Lütfen ID belirtiniz.");

        //    try
        //    {
        //        var model = await _kartvizit.GetKartvizit(id);
        //        if (model == null) return NotFound("Veritabanında bu kayıt yok.");
        //        return View(model);
        //    }
        //    catch (Exception ex)
        //    { 
        //        return Content("Hata oluştu: " + ex.Message);
        //    }
        //}
        //public async Task<IActionResult> Index()
        //{
        //    var model = await _kartvizit.GetKartvizit();
        //    return View(model);
        //}
        // URL: /Kartvizit/Index/83679803-E3F7...
        // public async Task<IActionResult> Index(Guid id)
        //public async Task<IActionResult> Index([FromRoute] Guid id)
        //{
        //    if (id == Guid.Empty)
        //    {
        //        return NotFound("ID belirtilmedi. Lütfen ID belirtiniz.");
        //    }

        //    var model = await _kartvizit.GetKartvizit(id);

        //    if (model == null)
        //    {
        //        return NotFound("Bu ID'ye ait bir kartvizit bulunamadı.");
        //    }

        //    return View(model);
        //}
    }
}
