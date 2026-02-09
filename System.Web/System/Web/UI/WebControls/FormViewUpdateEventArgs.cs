using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000411 RID: 1041
	public class FormViewUpdateEventArgs : CancelEventArgs
	{
		// Token: 0x0600324C RID: 12876 RVA: 0x000A38AF File Offset: 0x000A1AAF
		public FormViewUpdateEventArgs(object commandArgument) : base(false)
		{
			this._commandArgument = commandArgument;
		}

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x0600324D RID: 12877 RVA: 0x000A38BF File Offset: 0x000A1ABF
		public object CommandArgument
		{
			get
			{
				return this._commandArgument;
			}
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x0600324E RID: 12878 RVA: 0x000A38C7 File Offset: 0x000A1AC7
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

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x0600324F RID: 12879 RVA: 0x000A38E2 File Offset: 0x000A1AE2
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

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06003250 RID: 12880 RVA: 0x000A38FD File Offset: 0x000A1AFD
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

		// Token: 0x0400210F RID: 8463
		private object _commandArgument;

		// Token: 0x04002110 RID: 8464
		private OrderedDictionary _values;

		// Token: 0x04002111 RID: 8465
		private OrderedDictionary _keys;

		// Token: 0x04002112 RID: 8466
		private OrderedDictionary _oldValues;
	}
}
