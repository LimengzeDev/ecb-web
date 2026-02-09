using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000404 RID: 1028
	public class FormViewInsertedEventArgs : EventArgs
	{
		// Token: 0x0600320F RID: 12815 RVA: 0x000A35FE File Offset: 0x000A17FE
		public FormViewInsertedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
			this._keepInInsertMode = false;
		}

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06003210 RID: 12816 RVA: 0x000A3622 File Offset: 0x000A1822
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06003211 RID: 12817 RVA: 0x000A362A File Offset: 0x000A182A
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06003212 RID: 12818 RVA: 0x000A3632 File Offset: 0x000A1832
		// (set) Token: 0x06003213 RID: 12819 RVA: 0x000A363A File Offset: 0x000A183A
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

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06003214 RID: 12820 RVA: 0x000A3643 File Offset: 0x000A1843
		// (set) Token: 0x06003215 RID: 12821 RVA: 0x000A364B File Offset: 0x000A184B
		public bool KeepInInsertMode
		{
			get
			{
				return this._keepInInsertMode;
			}
			set
			{
				this._keepInInsertMode = value;
			}
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06003216 RID: 12822 RVA: 0x000A3654 File Offset: 0x000A1854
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

		// Token: 0x06003217 RID: 12823 RVA: 0x000A366F File Offset: 0x000A186F
		internal void SetValues(IOrderedDictionary values)
		{
			this._values = values;
		}

		// Token: 0x040020F6 RID: 8438
		private int _affectedRows;

		// Token: 0x040020F7 RID: 8439
		private Exception _exception;

		// Token: 0x040020F8 RID: 8440
		private bool _exceptionHandled;

		// Token: 0x040020F9 RID: 8441
		private bool _keepInInsertMode;

		// Token: 0x040020FA RID: 8442
		private IOrderedDictionary _values;
	}
}
