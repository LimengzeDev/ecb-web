using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003DA RID: 986
	public class DetailsViewDeleteEventArgs : CancelEventArgs
	{
		// Token: 0x0600302D RID: 12333 RVA: 0x0009E2B0 File Offset: 0x0009C4B0
		public DetailsViewDeleteEventArgs(int rowIndex) : base(false)
		{
			this._rowIndex = rowIndex;
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x0600302E RID: 12334 RVA: 0x0009E2C0 File Offset: 0x0009C4C0
		public int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x0600302F RID: 12335 RVA: 0x0009E2C8 File Offset: 0x0009C4C8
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

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06003030 RID: 12336 RVA: 0x0009E2E3 File Offset: 0x0009C4E3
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

		// Token: 0x04002071 RID: 8305
		private int _rowIndex;

		// Token: 0x04002072 RID: 8306
		private OrderedDictionary _keys;

		// Token: 0x04002073 RID: 8307
		private OrderedDictionary _values;
	}
}
