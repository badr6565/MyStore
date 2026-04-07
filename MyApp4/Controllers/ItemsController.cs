using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyApp4.Data;
using MyApp4.Dtos;
using MyApp4.Models;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp4.Controllers
{
    public class ItemsController : Controller
    {
        private readonly MyApp4Context _context;
        public ItemsController(MyApp4Context context ) {

            _context = context;
        }


        public async Task<IActionResult> Index(int? CategoryId, string? ToPrice, int Page = 1)
        {
        
            var categories = await _context.Categories.ToListAsync();

            
            var query = _context.Items
                .Include(i => i.Category).Include(i=>i.Attachments)
                .AsQueryable();

            
            if (CategoryId.HasValue && CategoryId.Value > 0)
            {
                query = query.Where(i => i.CategoryId == CategoryId.Value);
            }
            if (ToPrice == "Cheapest") { CategoryId = 0; }
            query = ToPrice == "Cheapest"
                ? query.OrderBy(i => i.Price)
                : query.OrderBy(i => i.Id);

            int pageSize = 3;
            int initialItems = 9;
            int itemsToShow = initialItems + ((Page - 1) * pageSize);


            var items = await query
                .Select(i => new ItemListVm
                {
                    Name = i.Name,
                    Price = i.Price,
                    CategoryName = i.Category.Name,
                    UrlImage = i.Attachments.FirstOrDefault().UrlImage
                })
                .Take(itemsToShow)
                .ToListAsync();

            
            ViewBag.CurrentPage = Page;
            ViewBag.SelectedCategoryId = CategoryId;
            ViewBag.Categories = categories;
            ViewBag.Pricing = ToPrice;

            return View(items);
        }
        [HttpGet]
        [Authorize(Roles ="Admin")]
        public IActionResult Create()
        {
            ViewBag.CategoryList = new SelectList(_context.Categories,"Id","Name");

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create( ItemCreateVm vm ,List<IFormFile> Images)
        {
            var item = new Item
                {
                
                Name=vm.Name,
                Price=vm.Price,
                CategoryId=vm.CategoryId
                
                };

            if (ModelState.IsValid) {
                foreach (var image in Images) {
                    if (image.Length > 0) {

                        var fileName = Path.GetFileName(image.FileName);
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/items",fileName);


                        if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/items")))
                            Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/items"));
                      
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await image.CopyToAsync(stream);
                        }

                        var attachment = new Attachment
                        {
                            UrlImage = "/images/items/" + fileName,
                            item=item
                        };

                        item.Attachments.Add(attachment);
                    }


                }

                 _context.Items.Add(item);
                await _context.SaveChangesAsync();

                TempData["secussesMasaage"] = "Item Created secssuflly";

                return RedirectToAction(nameof(Index));
            
            }

           

            ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", item.CategoryId);

            return View(item);

        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.Items.FirstOrDefaultAsync(x => x.Id == id);
            ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name");

            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id,  Item item)
        {
            if (ModelState.IsValid)
            {
                _context.Update(item);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", item.CategoryId);

            return View(item);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Items.FirstOrDefaultAsync(x => x.Id == id);
            return View(item);

        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item != null)
            {
                _context.Items.Remove(item);
                await _context.SaveChangesAsync();


            }
            return RedirectToAction("Index");

        }


    }

}

