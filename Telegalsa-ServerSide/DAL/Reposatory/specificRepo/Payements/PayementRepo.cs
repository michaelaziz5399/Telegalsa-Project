using DAL.Data.Context;
using DAL.Data.Models;
using DAL.Reposatory.GenericRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Reposatory.specificRepo.Payements
{
    public class PayementRepo: GenericRepo<Payement> , IPayementRepo
    {
        private readonly ApplicationDbContext db;

        public PayementRepo(ApplicationDbContext _db) : base(_db)
        {
            db = _db;
        }
    }
}
