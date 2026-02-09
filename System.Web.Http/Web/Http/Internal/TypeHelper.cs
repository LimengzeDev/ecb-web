using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http.Controllers;

namespace System.Web.Http.Internal
{
	// Token: 0x0200008F RID: 143
	internal static class TypeHelper
	{
		// Token: 0x06000305 RID: 773 RVA: 0x0000C704 File Offset: 0x0000A904
		internal static Type GetTaskInnerTypeOrNull(Type type)
		{
			if (type.IsGenericType && !type.IsGenericTypeDefinition)
			{
				Type genericTypeDefinition = type.GetGenericTypeDefinition();
				if (TypeHelper.TaskGenericType == genericTypeDefinition)
				{
					return type.GetGenericArguments()[0];
				}
			}
			return null;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000C764 File Offset: 0x0000A964
		internal static Type ExtractGenericInterface(Type queryType, Type interfaceType)
		{
			Func<Type, bool> func = (Type t) => t.IsGenericType && t.GetGenericTypeDefinition() == interfaceType;
			if (!func(queryType))
			{
				return queryType.GetInterfaces().FirstOrDefault(func);
			}
			return queryType;
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000C7A4 File Offset: 0x0000A9A4
		internal static Type[] GetTypeArgumentsIfMatch(Type closedType, Type matchingOpenType)
		{
			if (!closedType.IsGenericType)
			{
				return null;
			}
			Type genericTypeDefinition = closedType.GetGenericTypeDefinition();
			if (!(matchingOpenType == genericTypeDefinition))
			{
				return null;
			}
			return closedType.GetGenericArguments();
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000C7D3 File Offset: 0x0000A9D3
		internal static bool IsCompatibleObject(Type type, object value)
		{
			return (value == null && TypeHelper.TypeAllowsNullValue(type)) || type.IsInstanceOfType(value);
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000C7E9 File Offset: 0x0000A9E9
		internal static bool IsNullableValueType(Type type)
		{
			return Nullable.GetUnderlyingType(type) != null;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000C7F7 File Offset: 0x0000A9F7
		internal static bool TypeAllowsNullValue(Type type)
		{
			return !type.IsValueType || TypeHelper.IsNullableValueType(type);
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000C80C File Offset: 0x0000AA0C
		internal static bool IsSimpleType(Type type)
		{
			return type.IsPrimitive || type.Equals(typeof(string)) || type.Equals(typeof(DateTime)) || type.Equals(typeof(decimal)) || type.Equals(typeof(Guid)) || type.Equals(typeof(DateTimeOffset)) || type.Equals(typeof(TimeSpan));
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000C890 File Offset: 0x0000AA90
		internal static bool IsSimpleUnderlyingType(Type type)
		{
			Type underlyingType = Nullable.GetUnderlyingType(type);
			if (underlyingType != null)
			{
				type = underlyingType;
			}
			return TypeHelper.IsSimpleType(type);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000C8B6 File Offset: 0x0000AAB6
		internal static bool HasStringConverter(Type type)
		{
			return TypeDescriptor.GetConverter(type).CanConvertFrom(typeof(string));
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000C8D0 File Offset: 0x0000AAD0
		internal static ReadOnlyCollection<T> OfType<T>(object[] objects) where T : class
		{
			int num = objects.Length;
			List<T> list = new List<T>(num);
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				T t = objects[i] as T;
				if (t != null)
				{
					list.Add(t);
					num2++;
				}
			}
			list.Capacity = num2;
			return new ReadOnlyCollection<T>(list);
		}

		// Token: 0x040000E0 RID: 224
		private static readonly Type TaskGenericType = typeof(Task<>);

		// Token: 0x040000E1 RID: 225
		internal static readonly Type HttpControllerType = typeof(IHttpController);

		// Token: 0x040000E2 RID: 226
		internal static readonly Type ApiControllerType = typeof(ApiController);
	}
}
