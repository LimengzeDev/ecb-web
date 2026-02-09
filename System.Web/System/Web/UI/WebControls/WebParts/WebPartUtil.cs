using System;
using System.Reflection;
using System.Web.Compilation;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005B1 RID: 1457
	internal static class WebPartUtil
	{
		// Token: 0x060049B7 RID: 18871 RVA: 0x000F4D45 File Offset: 0x000F2F45
		internal static object CreateObjectFromType(Type type)
		{
			return HttpRuntime.FastCreatePublicInstance(type);
		}

		// Token: 0x060049B8 RID: 18872 RVA: 0x000F4D4D File Offset: 0x000F2F4D
		internal static Type DeserializeType(string typeName, bool throwOnError)
		{
			return BuildManager.GetType(typeName, throwOnError);
		}

		// Token: 0x060049B9 RID: 18873 RVA: 0x000F4D58 File Offset: 0x000F2F58
		internal static Type[] GetTypesForConstructor(ConstructorInfo constructor)
		{
			ParameterInfo[] parameters = constructor.GetParameters();
			Type[] array = new Type[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i] = parameters[i].ParameterType;
			}
			return array;
		}

		// Token: 0x060049BA RID: 18874 RVA: 0x000F4D90 File Offset: 0x000F2F90
		internal static bool IsConnectionPointTypeValid(Type connectionPointType, bool isConsumer)
		{
			if (connectionPointType == null)
			{
				return true;
			}
			if (!connectionPointType.IsPublic && !connectionPointType.IsNestedPublic)
			{
				return false;
			}
			Type c = isConsumer ? typeof(ConsumerConnectionPoint) : typeof(ProviderConnectionPoint);
			if (!connectionPointType.IsSubclassOf(c))
			{
				return false;
			}
			Type[] types = isConsumer ? ConsumerConnectionPoint.ConstructorTypes : ProviderConnectionPoint.ConstructorTypes;
			ConstructorInfo constructor = connectionPointType.GetConstructor(types);
			return !(constructor == null);
		}

		// Token: 0x060049BB RID: 18875 RVA: 0x000F4E03 File Offset: 0x000F3003
		internal static string SerializeType(Type type)
		{
			if (type.Assembly.GlobalAssemblyCache)
			{
				return type.AssemblyQualifiedName;
			}
			return type.FullName;
		}
	}
}
