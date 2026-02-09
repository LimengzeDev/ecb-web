using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000400 RID: 1024
	public class FormViewDeletedEventArgs : EventArgs
	{
		// Token: 0x060031FA RID: 12794 RVA: 0x000A352A File Offset: 0x000A172A
		public FormViewDeletedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
		}

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x060031FB RID: 12795 RVA: 0x000A3547 File Offset: 0x000A1747
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x060031FC RID: 12796 RVA: 0x000A354F File Offset: 0x000A174F
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x060031FD RID: 12797 RVA: 0x000A3557 File Offset: 0x000A1757
		// (set) Token: 0x060031FE RID: 12798 RVA: 0x000A355F File Offset: 0x000A175F
		public bool ExceptionHandled
		{
			get
			{
				return this._exceptionHandled;
			}
			set
			{
				this._exceptionHandled = value;
			}
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x060031FF RID: 12799 RVA: 0x000A3568 File Offset: 0x000A1768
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

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06003200 RID: 12800 RVA: 0x000A3583 File Offset: 0x000A1783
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

		// Token: 0x06003201 RID: 12801 RVA: 0x000A359E File Offset: 0x000A179E
		internal void SetKeys(IOrderedDictionary keys)
		{
			this._keys = keys;
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x000A35A7 File Offset: 0x000A17A7
		internal void SetValues(IOrderedDictionary values)
		{
			this._values = values;
		}

		// Token: 0x040020EE RID: 8430
		private int _affectedRows;

		// Token: 0x040020EF RID: 8431
		private Exception _exception;

		// Token: 0x040020F0 RID: 8432
		private bool _exceptionHandled;

		// Token: 0x040020F1 RID: 8433
		private IOrderedDictionary _keys;

		// Token: 0x040020F2 RID: 8434
		private IOrderedDictionary _values;
	}
}
