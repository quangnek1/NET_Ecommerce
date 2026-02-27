using NET_Ecommerce.Domain.Abstractions.Entities;

namespace NET_Ecommerce.Application.Common.Interfaces
{
	public interface IRepositoryBaseAsync<T, K> : IRepositoryQueryBase<T, K> where T : EntityBase<K>
	{
		Task<K> Create(T entity);
		Task<IList<K>> CreateList(IEnumerable<T> entities);
		void Update(T entity);
		void UpdateList(IEnumerable<T> entities);
		void Delete(T entity);
		void DeleteList(IEnumerable<T> entities);
	}
}
