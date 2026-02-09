using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Web.Http.Internal;

namespace System.Web.Http.Filters
{
	// Token: 0x02000050 RID: 80
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
	public abstract class FilterAttribute : Attribute, IFilter
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x00008458 File Offset: 0x00006658
		public virtual bool AllowMultiple
		{
			get
			{
				return FilterAttribute.AllowsMultiple(base.GetType());
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00008488 File Offset: 0x00006688
		private static bool AllowsMultiple(Type attributeType)
		{
			return FilterAttribute._attributeUsageCache.GetOrAdd(attributeType, delegate(Type type)
			{
				bool inherit = true;
				return type.GetCustomAttributes(inherit).First<AttributeUsageAttribute>().AllowMultiple;
			});
		}

		// Token: 0x04000081 RID: 129
		private static readonly ConcurrentDictionary<Type, bool> _attributeUsageCache = new ConcurrentDictionary<Type, bool>();
	}
}
