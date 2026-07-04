using Microsoft.AspNetCore.Mvc;
using JQueryCFproject.Models; // AppDbContext ve Modellerinin bulunduğu namespace

namespace JQueryCFproject.Controllers
{
    public class DisposalController : Controller
    {
        private readonly AppDbContext _context;

        public DisposalController(AppDbContext context)
        {
            _context = context;
        }

        // custom.js dosyasının tetiklediği ana sayfa (Views/Disposal/Index.cshtml)
        public IActionResult Index()
        {
            return View();
        }

        // custom.js içindeki ShowDisposalData() fonksiyonunun çağırdığı liste metodu
        [HttpGet]
        public JsonResult DisposalList()
        {
            var data = _context.DisposalLogs.ToList();
            return new JsonResult(data);
        }

        // custom.js içindeki AddDisposal() fonksiyonunun çağırdığı ekleme metodu
        [HttpPost]
        public JsonResult AddDisposal(DisposalLog disposalLog)
        {
            var log = new DisposalLog()
            {
                MemberName = disposalLog.MemberName,
                WasteType = disposalLog.WasteType,
                Weight = disposalLog.Weight,
                CenterName = disposalLog.CenterName,
                DisposalDate = DateTime.Now // Kayıt zamanını otomatik o an olarak set ediyoruz
            };

            _context.DisposalLogs.Add(log);
            _context.SaveChanges();
            return new JsonResult("data Saved");
        }

        // Düzenleme butonuna basıldığında ilgili kaydın verilerini modal içerisine dolduran metot
        [HttpGet]
        public JsonResult Edit(int id)
        {
            var data = _context.DisposalLogs.Where(m => m.Id == id).SingleOrDefault();
            return new JsonResult(data);
        }

        // Modal içerisindeki "Update Log" butonuna basıldığında çalışan güncelleme metodu
        [HttpPost]
        public JsonResult Update(DisposalLog disposalLog)
        {
            _context.DisposalLogs.Update(disposalLog);
            _context.SaveChanges();
            return new JsonResult("Record updated");
        }

        // Silme butonuna basıldığında tetiklenen silme metodu
        [HttpPost] // Güvenlik açısından Post olması daha sağlıklıdır, JS tarafıyla uyumludur
        public JsonResult Delete(int id)
        {
            var data = _context.DisposalLogs.Where(m => m.Id == id).SingleOrDefault();
            if (data != null)
            {
                _context.DisposalLogs.Remove(data);
                _context.SaveChanges();
                return new JsonResult("data deleted");
            }
            return new JsonResult("Record not found");
        }
    }
}