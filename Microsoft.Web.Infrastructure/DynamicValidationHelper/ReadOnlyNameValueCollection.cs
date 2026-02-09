using System;
using System.Collections.Specialized;

namespace Microsoft.Web.Infrastructure.DynamicValidationHelper
{
	// Token: 0x02000007 RID: 7
	internal sealed class ReadOnlyNameValueCollection : NameValueCollection
	{
		// Token: 0x0600001C RID: 28 RVA: 0x0000264C File Offset: 0x0000084C
		public ReadOnlyNameValueCollection(NameValueCollection col) : base(col)
		{
			base.IsReadOnly = true;
		}
	}
}
