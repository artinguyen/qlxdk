using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLXDK.Models;
using QLXDK.Models.Views;
using PagedList;

namespace QLXDK.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private qlxdkContext _db = new qlxdkContext();
        public ActionResult Index(int? page)
        {
            int pageSize = 10;

            int pageNumber = (page ?? 1);
            ViewBag.CurrentPage = pageNumber;
            var data = (from s in _db.Orders
                        join d in _db.Customers on s.CustomerId equals d.ID
                        join e in _db.Users on s.UserId equals e.ID
                        join f in _db.Sizes on s.SizeId equals f.ID
                        join g in _db.PortOfLoadings on s.PortOfLoadingId equals g.ID
                        join h in _db.TempLocations on s.TempLocationId equals h.ID
                        join c in _db.UnloadingLocations on s.UnloadingLocationId equals c.ID
                        select new OrderListVM
                        {
                            ID = s.ID,
                            LsgNum = s.LsgNum,
                            OrderDate = s.OrderDate,
                            CustomerName = d.FullName,
                            UserName = e.FullName,
                            ContainerMooc = s.ContainerMooc,
                            Container = s.Container,
                            Size = f.Name,
                            XN = s.XN,
                            PlateNum = s.PlateNum,
                            PortOfLoadingName = g.Name,
                            TempLocationName = h.Name,
                            UnloadingLocationName = c.Name
                        })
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
            var customers = _db.Customers.ToList();
            ViewBag.CustomerList = new SelectList(customers, "ID", "FullName");
            var users = _db.Users.ToList();
            ViewBag.UserList = new SelectList(users, "ID", "FullName");
            var bookings = _db.Bookings.ToList();
            ViewBag.BookingList = new SelectList(bookings, "ID", "BookingNo");
            // Fetch Depots
            var pl = _db.PortOfLoadings.ToList();
            ViewBag.plList = new SelectList(pl, "ID", "Name");
            var ulLocations = _db.UnloadingLocations.ToList();
            ViewBag.UlLocationList = new SelectList(ulLocations, "ID", "Name");
            var tempLocations = _db.TempLocations.ToList();
            ViewBag.TempLocationList = new SelectList(tempLocations, "ID", "Name");
            var sizes = _db.Sizes.ToList();
            ViewBag.sizeList = new SelectList(sizes, "ID", "Name");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Models.Views.OrderVM model)
        {

            try
            {

                var newItem = new Models.Entities.Order
                {
                    BookingId = model.BookingId,
                    LsgNum = model.LsgNum,
                    OrderDate = model.OrderDate,
                    CustomerId = model.CustomerId,
                    PlateNum = model.PlateNum,
                    UserId = model.UserId,
                    ContainerMooc = model.ContainerMooc,
                    Container = model.Container,
                    XN = model.XN,
                    SizeId = model.SizeId,
                    PortOfLoadingId = model.PortOfLoadingId,
                    TempLocationId = model.TempLocationId,
                    UnloadingLocationId = model.UnloadingLocationId,
                    DriverFee = model.DriverFee ?? 0,
                    PurchaseFee = model.PurchaseFee,
                    SellingFee = model.SellingFee,
                    CustomerFee = model.CustomerFee,
                    Commission = model.Commission,
                    UnloadingFee = model.UnloadingFee,
                    UnloadingInvoiceNo = model.UnloadingInvoiceNo,
                    LoadingFee = model.LoadingFee,
                    LoadingInvoiceNo = model.LoadingInvoiceNo,
                    InspectionFee = model.InspectionFee,
                    InspectionInvoiceNo = model.InspectionInvoiceNo,
                    AdditionalFee = model.AdditionalFee,
                    AdditionalInvoiceNo = model.AdditionalInvoiceNo,
                    ContainerCharge = model.ContainerCharge,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _db.Orders.Add(newItem);
                _db.SaveChanges();

                TempData["Message"] = "Thêm thành công!";
                return RedirectToAction("Create");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Có lỗi xảy ra: " + ex.Message);
            }

            return View(model);
        }


        public ActionResult Edit(int id)
        {
            try
            {

                var order = _db.Orders.Find(id);
       
                var customers = _db.Customers.ToList();
                ViewBag.CustomerList = new SelectList(customers, "ID", "FullName", order.CustomerId);
                var users = _db.Users.ToList();
                ViewBag.UserList = new SelectList(users, "ID", "FullName", order.UserId);
                var bookings = _db.Bookings.ToList();
                ViewBag.BookingList = new SelectList(bookings, "ID", "BookingNo", order.BookingId);
                // Fetch Depots
                var pl = _db.PortOfLoadings.ToList();
                ViewBag.plList = new SelectList(pl, "ID", "Name");
                var ulLocations = _db.UnloadingLocations.ToList();
                ViewBag.UlLocationList = new SelectList(ulLocations, "ID", "Name", order.UnloadingLocationId);
                var tempLocations = _db.TempLocations.ToList();
                ViewBag.TempLocationList = new SelectList(tempLocations, "ID", "Name", order.TempLocationId);
                var sizes = _db.Sizes.ToList();
                ViewBag.sizeList = new SelectList(sizes, "ID", "Name", order.SizeId);

                var model = new Models.Views.OrderVM
                {
                    ID = order.ID,
                    BookingId = order.BookingId,
                    LsgNum = order.LsgNum,
                    OrderDate = order.OrderDate,
                    CustomerId = order.CustomerId,
                    PlateNum = order.PlateNum,
                    UserId = order.UserId,
                    ContainerMooc = order.ContainerMooc,
                    Container = order.Container,
                    XN = order.XN,
                    SizeId = order.SizeId,
                    PortOfLoadingId = order.PortOfLoadingId,
                    TempLocationId = order.TempLocationId,
                    UnloadingLocationId = order.UnloadingLocationId,
                    DriverFee = order.DriverFee,
                    PurchaseFee = order.PurchaseFee,
                    SellingFee = order.SellingFee,
                    CustomerFee = order.CustomerFee,
                    Commission = order.Commission,
                    UnloadingFee = order.UnloadingFee,
                    UnloadingInvoiceNo = order.UnloadingInvoiceNo,
                    LoadingFee = order.LoadingFee,
                    LoadingInvoiceNo = order.LoadingInvoiceNo,
                    InspectionFee = order.InspectionFee,
                    InspectionInvoiceNo = order.InspectionInvoiceNo,
                    AdditionalFee = order.AdditionalFee,
                    AdditionalInvoiceNo = order.AdditionalInvoiceNo,
                    ContainerCharge = order.ContainerCharge,
                };

                return View(model);
            }
            catch (Exception e)
            {
                return View();
            }
        }

        public ActionResult Detail(int id)
        {
            try
            {
                var data = (from s in _db.Bookings
                            join d in _db.Depots on s.DepotId equals d.ID
                            join c in _db.PortOfLoadings on s.PortOfLoadingId equals c.ID
                            where s.ID == id
                            select new BookingListVm
                            {
                                ID = s.ID,
                                BookingNo = s.BookingNo,
                                Vessel = s.Vessel,
                                DepotName = d.Name,
                                PortName = c.Name,
                                SailingDate = s.SailingDate,
                                ClosingDate = s.ClosingDate,
                                SlClosingTime = s.SlClosingTime,
                                VgmClosingDate = s.VgmClosingDate,
                                VgmClosingTime = s.VgmClosingTime,
                                Quantity = s.Quantity,
                                ReturnAt = s.ReturnAt,
                                PickupAt = s.PickupAt,
                                Remark = s.Remark
                            }).FirstOrDefault();

                return PartialView("_Detail", data);
            }
            catch (Exception e)
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult Edit(int ID, Models.Views.OrderVM model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var order = _db.Orders.SingleOrDefault(p => p.ID == ID);
                if (order == null) return HttpNotFound();

                order.BookingId = model.BookingId;
                order.LsgNum = model.LsgNum;
                order.OrderDate = model.OrderDate;
                order.CustomerId = model.CustomerId;
                order.PlateNum = model.PlateNum;
                order.UserId = model.UserId;
                order.ContainerMooc = model.ContainerMooc;
                order.Container = model.Container;
                order.XN = model.XN;
                order.SizeId = model.SizeId;
                order.PortOfLoadingId = model.PortOfLoadingId;
                order.TempLocationId = model.TempLocationId;
                order.UnloadingLocationId = model.UnloadingLocationId;

                order.DriverFee = model.DriverFee;
                order.PurchaseFee = model.PurchaseFee;
                order.SellingFee = model.SellingFee;
                order.CustomerFee = model.CustomerFee;
                order.Commission = model.Commission;
                order.UnloadingFee = model.UnloadingFee;
                order.UnloadingInvoiceNo = model.UnloadingInvoiceNo;
                order.LoadingFee = model.LoadingFee;
                order.LoadingInvoiceNo = model.LoadingInvoiceNo;
                order.InspectionFee = model.InspectionFee;
                order.InspectionInvoiceNo = model.InspectionInvoiceNo;
                order.AdditionalFee = model.AdditionalFee;
                order.AdditionalInvoiceNo = model.AdditionalInvoiceNo;
                order.ContainerCharge = model.ContainerCharge;


                _db.SaveChanges();
                TempData["Message"] = "Cập nhật thành công!";
                return RedirectToAction("Edit", new { ID = order.ID });
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Search(string q, int? page)
        {

            int pageSize = 10;

            int pageNumber = (page ?? 1);
            ViewBag.CurrentPage = pageNumber;
            var data = (from s in _db.Orders
                        join d in _db.Customers on s.CustomerId equals d.ID
                        join e in _db.Users on s.UserId equals e.ID
                        join f in _db.Sizes on s.SizeId equals f.ID
                        join g in _db.PortOfLoadings on s.PortOfLoadingId equals g.ID
                        join h in _db.TempLocations on s.TempLocationId equals h.ID
                        join c in _db.UnloadingLocations on s.UnloadingLocationId equals c.ID
                        where string.IsNullOrEmpty(q) || s.Container.Contains(q)
                        select new OrderListVM
                        {
                            ID = s.ID,
                            LsgNum = s.LsgNum,
                            OrderDate = s.OrderDate,
                            CustomerName = d.FullName,
                            UserName = e.FullName,
                            ContainerMooc = s.ContainerMooc,
                            Container = s.Container,
                            Size = f.Name,
                            XN = s.XN,
                            PlateNum = s.PlateNum,
                            PortOfLoadingName = g.Name,
                            TempLocationName = h.Name,
                            UnloadingLocationName = c.Name
                        })
           .OrderByDescending(u => u.ID)
           .ToPagedList(pageNumber, pageSize);
            
            return PartialView("_Search", data);
        }

        public ActionResult Delete(int id)
        {
            try
            {
                // TODO: Add delete logic here
                var item = _db.Orders.Find(id);
                _db.Orders.Remove(item);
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
