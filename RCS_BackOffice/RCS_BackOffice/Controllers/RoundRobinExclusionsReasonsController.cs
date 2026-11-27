using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using RCS_BackOffice.Helpers;
using RCS_BackOffice.Models.IRCAMDBModels;

namespace RCS_BackOffice.Controllers
{
    public class RoundRobinExclusionsReasonsController : Controller
    {
        private IRCAMEntities _db;
        private LeaveReasonHelpers _leaveReasonHelpers;

        public RoundRobinExclusionsReasonsController(){
            _db = new IRCAMEntities();
            _leaveReasonHelpers = new LeaveReasonHelpers(_db);
        }
        // GET: RoundRobinExclusionsReasons
        public ActionResult Index()
        {
            return View(_leaveReasonHelpers.GetLeaveReasons());
        }

        // GET: RoundRobinExclusionsReasons/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: RoundRobinExclusionsReasons/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ReasonId,Description,DateCreated,IsActive,IsDeleted")] tb_RoundRobinExclusionsReasons tb_RoundRobinExclusionsReasons)
        {

            if (!string.IsNullOrEmpty(tb_RoundRobinExclusionsReasons.Description))
            {
                _leaveReasonHelpers.CreateLeaveReason(tb_RoundRobinExclusionsReasons.Description);
                return RedirectToAction("Index");
            }
            else {
                return View(tb_RoundRobinExclusionsReasons);
            }    
        }

        // GET: RoundRobinExclusionsReasons/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tb_RoundRobinExclusionsReasons tb_RoundRobinExclusionsReasons = _leaveReasonHelpers.GetLeaveReason(id.Value);
            if (tb_RoundRobinExclusionsReasons == null)
            {
                return HttpNotFound();
            }
            return View(tb_RoundRobinExclusionsReasons);
        }

        // POST: RoundRobinExclusionsReasons/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ReasonId,Description,DateCreated,IsActive,IsDeleted")] tb_RoundRobinExclusionsReasons tb_RoundRobinExclusionsReasons)
        {
            if (ModelState.IsValid)
            {
                _leaveReasonHelpers.EditLeaveReason(tb_RoundRobinExclusionsReasons);
                return RedirectToAction("Index");
            }
            return View(tb_RoundRobinExclusionsReasons);
        }

        // GET: RoundRobinExclusionsReasons/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tb_RoundRobinExclusionsReasons tb_RoundRobinExclusionsReasons = _leaveReasonHelpers.GetLeaveReason(id.Value);
            if (tb_RoundRobinExclusionsReasons == null)
            {
                return HttpNotFound();
            }
            return View(tb_RoundRobinExclusionsReasons);
        }

        // POST: RoundRobinExclusionsReasons/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            _leaveReasonHelpers.DeleteLeaveReason(id);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
