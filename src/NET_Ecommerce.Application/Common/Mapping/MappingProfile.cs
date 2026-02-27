using System.Drawing;
using System.Reflection;
using AutoMapper;

namespace NET_Ecommerce.Application.Common.Mapping
{
	public class MappingProfile : Profile
	{
		public MappingProfile()
		{
			ApplyMappingsFromAssembly(assembly: GetType().Assembly);
		}

		private void ApplyMappingsFromAssembly(Assembly assembly)
		{
			var mappFromType = typeof(IMapFrom<>);

			const string mappingMethodName = nameof(IMapFrom<object>.Mapping);

			bool HasInterface(Type t) => t.IsGenericType && t.GetGenericTypeDefinition() == mappFromType;

			// Tìm các class có gắn thẻ IMapFrom
			var types = assembly.GetExportedTypes()
				.Where(t => t.GetInterfaces().Any(HasInterface)).ToList();

			var argments = new Type[] { typeof(Profile) };
			foreach (var type in types)
			{
				// Tạo đối tượng tạm thời để gọi hàm
				var instance = Activator.CreateInstance(type);
				// Ưu tiên tìm hàm Mapping viết riêng trong Class đó
				var methodInfo = type.GetMethod(mappingMethodName);

				if (methodInfo != null)
				{
					methodInfo.Invoke(instance, new object[] { this });
				}
				else
				{
					// Nếu không viết riêng, tìm hàm Mapping mặc định trong Interfac
					var interfaces = type.GetInterfaces().Where(HasInterface).ToList();
					if (interfaces.Count == 0) continue;

					foreach (var @interface in interfaces)
					{
						var mappingMethodInfo = @interface.GetMethod(mappingMethodName);
						mappingMethodInfo?.Invoke(instance, new object[] { this });
					}
				}
			}
		}
	}
}
