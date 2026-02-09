using System;

namespace System.Diagnostics
{
	// Token: 0x02000499 RID: 1177
	internal class FilterElement : TypedElement
	{
		// Token: 0x06002BB1 RID: 11185 RVA: 0x000C5A2E File Offset: 0x000C3C2E
		public FilterElement() : base(typeof(TraceFilter))
		{
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x000C5A40 File Offset: 0x000C3C40
		public TraceFilter GetRuntimeObject()
		{
			TraceFilter traceFilter = (TraceFilter)base.BaseGetRuntimeObject();
			traceFilter.initializeData = base.InitData;
			return traceFilter;
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x000C5A66 File Offset: 0x000C3C66
		internal TraceFilter RefreshRuntimeObject(TraceFilter filter)
		{
			if (Type.GetType(this.TypeName) != filter.GetType() || base.InitData != filter.initializeData)
			{
				this._runtimeObject = null;
				return this.GetRuntimeObject();
			}
			return filter;
		}
	}
}
