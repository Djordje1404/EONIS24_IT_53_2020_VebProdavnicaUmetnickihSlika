using System.Linq.Expressions;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository
{
    public interface IRepository<T> where T : class
    {
        //T - Category
        T GetById(object id);
        T GetFirstOrDefault(Expression<Func<T, bool>> filter, string? includeProperties = null, bool tracked = true);
        IEnumerable<T> GetAll(Expression<Func<T, bool>>? filter = null, string? includeProperties = null);
        //List<T> GetAll2(Expression<Func<T, bool>>? filter = null, string? includeProperties = null);

        void Create(T entity);
        void Delete(T entity);
        //void Delete(Guid id);
        void DeleteRange(IEnumerable<T> entity);
    }
}
