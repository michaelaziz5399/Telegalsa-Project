using DAL.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Reposatory.GenericRepo
{
    public class GenericRepo<IEntity> :IGenericRepo<IEntity> where IEntity : class
    {
        private readonly ApplicationDbContext db;

        public GenericRepo(ApplicationDbContext _db)
        {
            db = _db;
        }

        public List<IEntity> GetAll()
        {
            return db.Set<IEntity>().ToList();
        }
        public IEntity? GetById(string id)
        {
            return db.Set<IEntity>().Find(id);
        }
        public virtual void Add(IEntity entity)
        {
            db.Set<IEntity>().Add(entity);
        }
        public void Update(IEntity entity) { }
        public void Delete(IEntity entity)
        {
            db.Set<IEntity>().Remove(entity);
        }
        public void SaveChanges()
        {
            db.SaveChanges();
        }
    }
}
