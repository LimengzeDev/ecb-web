using System;
using System.Collections.Specialized;

namespace System.Web.Configuration
{
	// Token: 0x020006AA RID: 1706
	internal class BrowserTree : OrderedDictionary
	{
		// Token: 0x060052CA RID: 21194 RVA: 0x001237DC File Offset: 0x001219DC
		internal BrowserTree() : base(StringComparer.OrdinalIgnoreCase)
		{
		}
	}
}
