using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000402 RID: 1026
	public class FormViewDeleteEventArgs : CancelEventArgs
	{
		// Token: 0x06003207 RID: 12807 RVA: 0x000A35B0 File Offset: 0x000A17B0
		public FormViewDeleteEventArgs(int rowIndex) : base(false)
		{
			this._rowIndex = rowIndex;
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06003208 RID: 12808 RVA: 0x000A35C0 File Offset: 0x000A17C0
		public int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06003209 RID: 12809 RVA: 0x000A35C8 File Offset: 0x000A17C8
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

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x0600320A RID: 12810 RVA: 0x000A35E3 File Offset: 0x000A17E3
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

		// Token: 0x040020F3 RID: 8435
		private int _rowIndex;

		// Token: 0x040020F4 RID: 8436
		private OrderedDictionary _keys;

		// Token: 0x040020F5 RID: 8437
		private OrderedDictionary _values;
	}
}
