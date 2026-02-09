using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200042B RID: 1067
	public class GridViewUpdateEventArgs : CancelEventArgs
	{
		// Token: 0x060033D0 RID: 13264 RVA: 0x000A9086 File Offset: 0x000A7286
		public GridViewUpdateEventArgs(int rowIndex) : base(false)
		{
			this._rowIndex = rowIndex;
		}

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x060033D1 RID: 13265 RVA: 0x000A9096 File Offset: 0x000A7296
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

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x060033D2 RID: 13266 RVA: 0x000A90B1 File Offset: 0x000A72B1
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

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x060033D3 RID: 13267 RVA: 0x000A90CC File Offset: 0x000A72CC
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

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x060033D4 RID: 13268 RVA: 0x000A90E7 File Offset: 0x000A72E7
		public int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x0400217B RID: 8571
		private int _rowIndex;

		// Token: 0x0400217C RID: 8572
		private OrderedDictionary _values;

		// Token: 0x0400217D RID: 8573
		private OrderedDictionary _keys;

		// Token: 0x0400217E RID: 8574
		private OrderedDictionary _oldValues;
	}
}
