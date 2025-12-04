using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Reposatory.GenericRepo
{
    public interface IGenericRepo<IEntity> where IEntity : class
    {
        List<IEntity> GetAll();
        IEntity? GetById(string id);
        void Delete(IEntity entity);
        void Update(IEntity entity);
        void Add(IEntity entity);
        void SaveChanges();
    }
}
