using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000406 RID: 1030
	public class FormViewInsertEventArgs : CancelEventArgs
	{
		// Token: 0x0600321C RID: 12828 RVA: 0x000A3678 File Offset: 0x000A1878
		public FormViewInsertEventArgs(object commandArgument) : base(false)
		{
			this._commandArgument = commandArgument;
		}

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x0600321D RID: 12829 RVA: 0x000A3688 File Offset: 0x000A1888
		public object CommandArgument
		{
			get
			{
				return this._commandArgument;
			}
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x0600321E RID: 12830 RVA: 0x000A3690 File Offset: 0x000A1890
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

		// Token: 0x040020FB RID: 8443
		private object _commandArgument;

		// Token: 0x040020FC RID: 8444
		private OrderedDictionary _values;
	}
}
