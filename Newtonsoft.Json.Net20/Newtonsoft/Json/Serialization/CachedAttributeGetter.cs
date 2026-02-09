using System;
using System.Reflection;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000068 RID: 104
	internal static class CachedAttributeGetter<T> where T : Attribute
	{
		// Token: 0x06000561 RID: 1377 RVA: 0x00015A0C File Offset: 0x00013C0C
		public static T GetAttribute(ICustomAttributeProvider type)
		{
			return CachedAttributeGetter<T>.TypeAttributeCache.Get(type);
		}

		// Token: 0x040001B1 RID: 433
		private static readonly ThreadSafeStore<ICustomAttributeProvider, T> TypeAttributeCache = new ThreadSafeStore<ICustomAttributeProvider, T>(new System.Func<ICustomAttributeProvider, T>(JsonTypeReflector.GetAttribute<T>));
	}
}
