using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200041B RID: 1051
	public class GridViewDeleteEventArgs : CancelEventArgs
	{
		// Token: 0x0600337D RID: 13181 RVA: 0x000A8D98 File Offset: 0x000A6F98
		public GridViewDeleteEventArgs(int rowIndex) : base(false)
		{
			this._rowIndex = rowIndex;
		}

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x0600337E RID: 13182 RVA: 0x000A8DA8 File Offset: 0x000A6FA8
		public int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x0600337F RID: 13183 RVA: 0x000A8DB0 File Offset: 0x000A6FB0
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

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06003380 RID: 13184 RVA: 0x000A8DCB File Offset: 0x000A6FCB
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

		// Token: 0x04002165 RID: 8549
		private int _rowIndex;

		// Token: 0x04002166 RID: 8550
		private OrderedDictionary _keys;

		// Token: 0x04002167 RID: 8551
		private OrderedDictionary _values;
	}
}
