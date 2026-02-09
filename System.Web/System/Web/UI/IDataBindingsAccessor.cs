using System;

namespace System.Web.UI
{
	// Token: 0x0200029D RID: 669
	public interface IDataBindingsAccessor
	{
		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06001F7D RID: 8061
		DataBindingCollection DataBindings { get; }

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001F7E RID: 8062
		bool HasDataBindings { get; }
	}
}
