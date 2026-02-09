using System;
using System.Collections.Specialized;

namespace System.Web.UI
{
	// Token: 0x02000299 RID: 665
	public interface IBindableTemplate : ITemplate
	{
		// Token: 0x06001F75 RID: 8053
		IOrderedDictionary ExtractValues(Control container);
	}
}
