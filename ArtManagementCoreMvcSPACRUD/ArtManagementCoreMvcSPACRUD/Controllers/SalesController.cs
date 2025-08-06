using ArtManagementCoreMvcSPACRUD.Models.ViewModel;
using ArtManagementCoreMvcSPACRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ArtManagementCoreMvcSPACRUD.Controllers
{
    public class SalesController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _web;

        public SalesController(AppDbContext db, IWebHostEnvironment web)
        {
            _db = db;
            _web = web;
        }

        public IActionResult Index()
        {
            var sale = _db.Sales.Include(s => s.SaleDetailes).Include(s => s.CustomerType).ToList();
            return View(sale);
        }
        public IActionResult Delete(int id)
        {
            var sales = _db.Sales.Find(id);
            if (sales != null)
            {
                _db.Sales.Remove(sales);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult CreatePartial()
        {
            SaleViewModel sale = new SaleViewModel();
            sale.CustomerTypes = _db.CustomerTypes.ToList();
            sale.SaleDetailes.Add(new SaleDetaile() { SaleDetaileId = 1 });
            return PartialView("_createSalePartial", sale);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateSale(SaleViewModel vObj)
        {
            if (!ModelState.IsValid)
            {
                vObj.CustomerTypes = _db.CustomerTypes.ToList();
                return View();
            }
            Sale sale = new Sale()
            {
                
                CustomerName = vObj.CustomerName,
                Ispaid = vObj.Ispaid,
                InvoiceDate = vObj.InvoiceDate,
                InvoiceNo = vObj.InvoiceNo,
                SaleDetailes = vObj.SaleDetailes,
                CustomerTypeId = vObj.CustomerTypeId
            };
            if (vObj.ProFilefile != null)
            {
                string fileName = GetFileName(vObj.ProFilefile);
                sale.ImageUrl = fileName;
            }
            else
            {
                sale.ImageUrl = "noimage.jpg"; 
            }
            _db.Sales.Add(sale);
            try
            {
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {

                vObj.CustomerTypes = _db.CustomerTypes.ToList();
                return View();
            }
            

            
        }





        private string GetFileName(IFormFile proFilefile)
        {
            string uFileName = "";
            if (proFilefile != null)
            {
                uFileName = Guid.NewGuid().ToString() + "_" + proFilefile.FileName;
                //uFileName = Guid.NewGuid().ToString() + Path.GetExtension(proFilefile.FileName);
                string uploadFolder = Path.Combine(_web.WebRootPath, "images");
                string filePath = Path.Combine(uploadFolder, uFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    proFilefile.CopyToAsync(fileStream);
                }
            }
            return uFileName;
        }

        [HttpGet]
        public IActionResult EditPartial(int id)
        {
            var sale = _db.Sales.Include(s => s.SaleDetailes).Include(s=>s.CustomerType).FirstOrDefault(c => c.SaleId == id);
            if (sale == null)
            { 
            return NotFound();
            }


            var vObj = new SaleViewModel
            {
                SaleId = sale.SaleId,
                CustomerName = sale.CustomerName,
                Ispaid = sale.Ispaid,
                InvoiceDate = sale.InvoiceDate,
                InvoiceNo = sale.InvoiceNo,
                ImageUrl = sale.ImageUrl,
                CustomerTypeId = sale.CustomerTypeId,
                SaleDetailes = sale.SaleDetailes.ToList(),
                CustomerTypes = _db.CustomerTypes.ToList()
            };
            return PartialView("_editSalePartial", vObj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSale(SaleViewModel vObj, string OldImageUrl)
        {
            if (!ModelState.IsValid)
            {
                vObj.CustomerTypes = _db.CustomerTypes.ToList();
                return View();
            }

            Sale obj=await _db.Sales.Include(s=>s.SaleDetailes).Include(s=>s.CustomerType).FirstOrDefaultAsync(c => c.SaleId == vObj.SaleId);
           
            { 
                obj.SaleId = vObj.SaleId;
                obj.CustomerName = vObj.CustomerName;
                obj.Ispaid = vObj.Ispaid;
                obj.InvoiceDate = vObj.InvoiceDate;
                obj.InvoiceNo = vObj.InvoiceNo;
                obj.CustomerTypeId = vObj.CustomerTypeId;

            }
            if (vObj.ProFilefile != null)
            {
                string fileName = GetFileName(vObj.ProFilefile);
                obj.ImageUrl = fileName;
            }
            else
            {
                obj.ImageUrl = OldImageUrl; // Keep the old image if no new file is uploaded
            }
            var existingSaleDetails = _db.SaleDetailes.Where(c=>c.SaleId == vObj.SaleId).ToList();
            if (existingSaleDetails != null)
            {
                _db.SaleDetailes.RemoveRange(existingSaleDetails);
            }

            if (vObj.SaleDetailes != null && vObj.SaleDetailes.Count > 0)
            {
                foreach (var item in vObj.SaleDetailes)
                {
                    item.SaleId = obj.SaleId; 
                    item.ArtName = item.ArtName;
                    item.Qauntity = item.Qauntity;
                    _db.SaleDetailes.Add(item);
                }
            }
            _db.Entry(obj).State = EntityState.Modified;
            try
            {
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                vObj.CustomerTypes = _db.CustomerTypes.ToList();
                return View();
            }

        }
    }
}
