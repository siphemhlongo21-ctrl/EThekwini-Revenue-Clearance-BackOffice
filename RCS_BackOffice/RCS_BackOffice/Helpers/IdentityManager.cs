using RCS_BackOffice.Models.IRCAMDBModels;

namespace RCS_BackOffice.Helpers
{
    internal class IdentityManager
    {
        private IRCAMEntities _context;

        public IdentityManager(IRCAMEntities context)
        {
            _context = context;
        }
    }
}