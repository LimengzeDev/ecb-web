using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003DE RID: 990
	public class DetailsViewInsertEventArgs : CancelEventArgs
	{
		// Token: 0x06003042 RID: 12354 RVA: 0x0009E378 File Offset: 0x0009C578
		public DetailsViewInsertEventArgs(object commandArgument) : base(false)
		{
			this._commandArgument = commandArgument;
		}

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06003043 RID: 12355 RVA: 0x0009E388 File Offset: 0x0009C588
		public object CommandArgument
		{
			get
			{
				return this._commandArgument;
			}
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x06003044 RID: 12356 RVA: 0x0009E390 File Offset: 0x0009C590
		public IOrderedDictionary Values
		{
			get
			{
				if (this._values == null)
				{
					this._values = new OrderedDictionary();
				}
				return this._values;
			}
		}

		// Token: 0x04002079 RID: 8313
		private object _commandArgument;

		// Token: 0x0400207A RID: 8314
		private OrderedDictionary _values;
	}
}
