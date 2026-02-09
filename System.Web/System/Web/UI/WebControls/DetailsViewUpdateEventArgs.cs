using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003EA RID: 1002
	public class DetailsViewUpdateEventArgs : CancelEventArgs
	{
		// Token: 0x06003078 RID: 12408 RVA: 0x0009E597 File Offset: 0x0009C797
		public DetailsViewUpdateEventArgs(object commandArgument) : base(false)
		{
			this._commandArgument = commandArgument;
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06003079 RID: 12409 RVA: 0x0009E5A7 File Offset: 0x0009C7A7
		public object CommandArgument
		{
			get
			{
				return this._commandArgument;
			}
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x0600307A RID: 12410 RVA: 0x0009E5AF File Offset: 0x0009C7AF
		public IOrderedDictionary Keys
		{
			get
			{
				if (this._keys == null)
				{
					this._keys = new OrderedDictionary();
				}
				return this._keys;
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x0600307B RID: 12411 RVA: 0x0009E5CA File Offset: 0x0009C7CA
		public IOrderedDictionary NewValues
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

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x0600307C RID: 12412 RVA: 0x0009E5E5 File Offset: 0x0009C7E5
		public IOrderedDictionary OldValues
		{
			get
			{
				if (this._oldValues == null)
				{
					this._oldValues = new OrderedDictionary();
				}
				return this._oldValues;
			}
		}

		// Token: 0x0400208D RID: 8333
		private object _commandArgument;

		// Token: 0x0400208E RID: 8334
		private OrderedDictionary _values;

		// Token: 0x0400208F RID: 8335
		private OrderedDictionary _keys;

		// Token: 0x04002090 RID: 8336
		private OrderedDictionary _oldValues;
	}
}
