using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000070 RID: 112
	internal static class TypeExtensions
	{
		// Token: 0x06000581 RID: 1409 RVA: 0x00016278 File Offset: 0x00014478
		public static MethodInfo GetGenericMethod(this Type type, string name, params Type[] parameterTypes)
		{
			IEnumerable<MethodInfo> enumerable = from method in type.GetMethods()
			where method.Name == name
			select method;
			foreach (MethodInfo methodInfo in enumerable)
			{
				if (methodInfo.HasParameters(parameterTypes))
				{
					return methodInfo;
				}
			}
			return null;
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00016300 File Offset: 0x00014500
		public static bool HasParameters(this MethodInfo method, params Type[] parameterTypes)
		{
			Type[] array = (from parameter in method.GetParameters()
			select parameter.ParameterType).ToArray<Type>();
			if (array.Length != parameterTypes.Length)
			{
				return false;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].ToString() != parameterTypes[i].ToString())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00016388 File Offset: 0x00014588
		public static IEnumerable<Type> AllInterfaces(this Type target)
		{
			foreach (Type IF in target.GetInterfaces())
			{
				yield return IF;
				foreach (Type childIF in IF.AllInterfaces())
				{
					yield return childIF;
				}
			}
			yield break;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x000163AC File Offset: 0x000145AC
		public static IEnumerable<MethodInfo> AllMethods(this Type target)
		{
			List<Type> list = target.AllInterfaces().ToList<Type>();
			list.Add(target);
			return from type in list
			from method in type.GetMethods()
			select method;
		}
	}
}
