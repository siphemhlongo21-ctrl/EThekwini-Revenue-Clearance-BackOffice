using RCS_BackOffice.Models.IRCAMDBModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace RCS_BackOffice.Helpers
{
    public class LeaveReasonHelpers
    {
        private IRCAMEntities _db;

        public LeaveReasonHelpers()
        {
            _db = new IRCAMEntities();
        } 
        public LeaveReasonHelpers(IRCAMEntities db)
        {
            _db = db;
        }
        public List<tb_RoundRobinExclusionsReasons> GetLeaveReasons()
        {
            return _db.tb_RoundRobinExclusionsReasons.ToList();
        }
        public void CreateLeaveReason(string reason)
        {
            _db.tb_RoundRobinExclusionsReasons.Add(new tb_RoundRobinExclusionsReasons
            {
                DateCreated = DateTime.Now,
                Description = reason,
                IsDeleted = false,
                IsActive = true
            });
            _db.SaveChanges();
        }
        public void DeleteLeaveReason(int leaveId)
        {
            tb_RoundRobinExclusionsReasons leaveReason = GetLeaveReason(leaveId);
            leaveReason.IsDeleted = true;
            leaveReason.IsActive = false;
            _db.Entry(leaveReason).State = EntityState.Modified;
            _db.SaveChanges();
        }
        public void EditLeaveReason(tb_RoundRobinExclusionsReasons tb_RoundRobinExclusionsReasons)
        {
            tb_RoundRobinExclusionsReasons leaveReason = GetLeaveReason(tb_RoundRobinExclusionsReasons.ReasonId);
            leaveReason.IsDeleted = false;
            leaveReason.IsActive = true;
            leaveReason.Description = tb_RoundRobinExclusionsReasons.Description;
            _db.Entry(leaveReason).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public tb_RoundRobinExclusionsReasons GetLeaveReason(int leaveId)
        {
            return _db.tb_RoundRobinExclusionsReasons.FirstOrDefault(x => x.ReasonId == leaveId);
        }
    }
}