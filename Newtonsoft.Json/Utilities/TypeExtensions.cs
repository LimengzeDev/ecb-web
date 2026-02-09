using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000DB RID: 219
	internal static class TypeExtensions
	{
		// Token: 0x06000A39 RID: 2617 RVA: 0x00025D9A File Offset: 0x00023F9A
		public static MemberTypes MemberType(this MemberInfo memberInfo)
		{
			return memberInfo.MemberType;
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x00025DA2 File Offset: 0x00023FA2
		public static bool ContainsGenericParameters(this Type type)
		{
			return type.ContainsGenericParameters;
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00025DAA File Offset: 0x00023FAA
		public static bool IsInterface(this Type type)
		{
			return type.IsInterface;
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x00025DB2 File Offset: 0x00023FB2
		public static bool IsGenericType(this Type type)
		{
			return type.IsGenericType;
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00025DBA File Offset: 0x00023FBA
		public static bool IsGenericTypeDefinition(this Type type)
		{
			return type.IsGenericTypeDefinition;
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00025DC2 File Offset: 0x00023FC2
		public static Type BaseType(this Type type)
		{
			return type.BaseType;
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00025DCA File Offset: 0x00023FCA
		public static bool IsEnum(this Type type)
		{
			return type.IsEnum;
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00025DD2 File Offset: 0x00023FD2
		public static bool IsClass(this Type type)
		{
			return type.IsClass;
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00025DDA File Offset: 0x00023FDA
		public static bool IsSealed(this Type type)
		{
			return type.IsSealed;
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00025DE2 File Offset: 0x00023FE2
		public static bool IsAbstract(this Type type)
		{
			return type.IsAbstract;
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00025DEA File Offset: 0x00023FEA
		public static bool IsVisible(this Type type)
		{
			return type.IsVisible;
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00025DF2 File Offset: 0x00023FF2
		public static bool IsValueType(this Type type)
		{
			return type.IsValueType;
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00025DFC File Offset: 0x00023FFC
		public static bool AssignableToTypeName(this Type type, string fullTypeName, out Type match)
		{
			Type type2 = type;
			while (type2 != null)
			{
				if (string.Equals(type2.FullName, fullTypeName, StringComparison.Ordinal))
				{
					match = type2;
					return true;
				}
				type2 = type2.BaseType();
			}
			foreach (Type type3 in type.GetInterfaces())
			{
				if (string.Equals(type3.Name, fullTypeName, StringComparison.Ordinal))
				{
					match = type;
					return true;
				}
			}
			match = null;
			return false;
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00025E6C File Offset: 0x0002406C
		public static bool AssignableToTypeName(this Type type, string fullTypeName)
		{
			Type type2;
			return type.AssignableToTypeName(fullTypeName, out type2);
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00025EA0 File Offset: 0x000240A0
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

		// Token: 0x06000A48 RID: 2632 RVA: 0x00025F24 File Offset: 0x00024124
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

		// Token: 0x06000A49 RID: 2633 RVA: 0x000261D8 File Offset: 0x000243D8
		public static IEnumerable<Type> GetAllInterfaces(this Type target)
		{
			foreach (Type i in target.GetInterfaces())
			{
				yield return i;
				foreach (Type ci in i.GetInterfaces())
				{
					yield return ci;
				}
			}
			yield break;
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00026200 File Offset: 0x00024400
		public static IEnumerable<MethodInfo> GetAllMethods(this Type target)
		{
			List<Type> list = target.GetAllInterfaces().ToList<Type>();
			list.Add(target);
			return from type in list
			from method in type.GetMethods()
			select method;
		}
	}
}
