using Microsoft.EntityFrameworkCore.Migrations;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDBContext _dbContext;
        internal DbSet<T> _dbSet;

        public Repository(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext; //pristupanje bazi unutar repo
            this._dbSet = _dbContext.Set<T>(); 
            //repo koristi DbSet kako bi pristupio kolekciji entiteta tipa T u bazi i
            //izvršavao operacije nad njima
        }

        //includeProp - "ArtPeriod, Artist, CoverType"
        public IEnumerable<T> GetAll(Expression<Func<T, bool>>? filter = null, string? includeProperties = null)
        {
            IQueryable<T> query = _dbSet;
            if (filter != null)
            {
                query = query.Where(filter);
            }
            if (includeProperties != null)
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }
            return query.ToList();
        }
        //public List<T> GetAll2(Expression<Func<T, bool>>? filter = null, string? includeProperties = null)
        //{
        //    List<T> query = _dbSet.ToList();
           

        //    return query.ToList<T>(); // Eksplicitna konverzija u List<T>
        //}


        public T GetById(object id)
        {
            return _dbSet.Find(id);
        }

        public T GetFirstOrDefault(Expression<Func<T, bool>> filter, string? includeProperties = null, bool tracked = true)
        {
            IQueryable<T> query;

            if (tracked)
            {
                query = _dbSet;
            }
            else
            {
                query = _dbSet.AsNoTracking();
            }

            query = query.Where(filter);
            if (includeProperties != null)
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }
            return query.FirstOrDefault();
        }

        public void Create(T entity)
        {
            _dbSet.Add(entity);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public void DeleteRange(IEnumerable<T> entity)
        {
            _dbSet.RemoveRange(entity);
        }
    }
}
