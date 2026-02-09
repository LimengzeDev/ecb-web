using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000488 RID: 1160
	public class ObjectDataSourceFilteringEventArgs : CancelEventArgs
	{
		// Token: 0x060039A1 RID: 14753 RVA: 0x000BABC3 File Offset: 0x000B8DC3
		public ObjectDataSourceFilteringEventArgs(IOrderedDictionary parameterValues)
		{
			this._parameterValues = parameterValues;
		}

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x060039A2 RID: 14754 RVA: 0x000BABD2 File Offset: 0x000B8DD2
		public IOrderedDictionary ParameterValues
		{
			get
			{
				return this._parameterValues;
			}
		}

		// Token: 0x040022B8 RID: 8888
		private IOrderedDictionary _parameterValues;
	}
}
