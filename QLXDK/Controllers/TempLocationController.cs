using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLXDK.Models;
using PagedList;

namespace QLXDK.Controllers
{
    [Authorize]
    public class TempLocationController : Controller
    {
        private qlxdkContext _db = new qlxdkContext();
        public ActionResult Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = (page ?? 1);
            ViewBag.CurrentPage = pageNumber;

            var data = _db.TempLocations
                 .OrderByDescending(u => u.ID)
                 .ToPagedList(pageNumber, pageSize);

            return View(data);
        }

        public ActionResult Details(int id)
        {
            return View();
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Models.Entities.TempLocation model)
        {
            if (ModelState.IsValid)
            {
                try
                {

                    var newItem = new Models.Entities.TempLocation
                    {
                        Name = model.Name,
                        Address = model.Address,
                    };

                    _db.TempLocations.Add(newItem);
                    _db.SaveChanges();

                    TempData["Message"] = "Thêm thành công!";
                    return RedirectToAction("Create");
                    //}
                }
                catch (Exception ex)
                {
                   
                    ModelState.AddModelError("", "Có lỗi xảy ra: " + ex.Message);
                }
            }

            return View(model);
        }

        public ActionResult Edit(int id)
        {
            try
            {
                var item = _db.TempLocations.Find(id);

                var model = new Models.Entities.TempLocation
                {
                    ID = item.ID,
                    Name = item.Name,
                    Address = item.Address
                };

                return View(model);
            }
            catch
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult Edit(int ID, Models.Entities.TempLocation model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var item = _db.TempLocations.SingleOrDefault(p => p.ID == ID);
                if (item == null) return HttpNotFound();

                item.Name = model.Name;
                item.Address = model.Address;

                _db.SaveChanges();
                TempData["Message"] = "Cập nhật thành công!";
                return RedirectToAction("Edit", new { ID = item.ID });
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int id)
        {
            try
            {
                // TODO: Add delete logic here
                var item = _db.TempLocations.Find(id);
                _db.TempLocations.Remove(item);
                _db.SaveChanges();
                TempData["Message"] = "Xoá thành công!";
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }

        }
    }
}
