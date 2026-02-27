using System.Linq.Expressions;
using NET_Ecommerce.Domain.Abstractions.Entities;

namespace NET_Ecommerce.Application.Common.Interfaces
{
	public interface IRepositoryQueryBase<T, K> where T : EntityBase<K>
	{
		IQueryable<T> FindAll(bool trackChanges = false);
		IQueryable<T> FindAll(bool trackChanges = false, params Expression<Func<T, object>>[] includeProperties);
		IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression, bool trackChanges = false);
		IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression, bool trackChanges = false,
			params Expression<Func<T, object>>[] includeProperties);
		Task<T?> GetByIdAsync(K id);
		Task<T?> GetByIdAsync(K id, params Expression<Func<T, object>>[] includeProperties);
	}
}
