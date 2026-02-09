using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004D3 RID: 1235
	public class SqlDataSourceFilteringEventArgs : CancelEventArgs
	{
		// Token: 0x06003D8C RID: 15756 RVA: 0x000C6323 File Offset: 0x000C4523
		public SqlDataSourceFilteringEventArgs(IOrderedDictionary parameterValues)
		{
			this._parameterValues = parameterValues;
		}

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x06003D8D RID: 15757 RVA: 0x000C6332 File Offset: 0x000C4532
		public IOrderedDictionary ParameterValues
		{
			get
			{
				return this._parameterValues;
			}
		}

		// Token: 0x040023C1 RID: 9153
		private IOrderedDictionary _parameterValues;
	}
}
