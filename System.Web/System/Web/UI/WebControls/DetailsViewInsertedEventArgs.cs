using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003DC RID: 988
	public class DetailsViewInsertedEventArgs : EventArgs
	{
		// Token: 0x06003035 RID: 12341 RVA: 0x0009E2FE File Offset: 0x0009C4FE
		public DetailsViewInsertedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
			this._keepInInsertMode = false;
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06003036 RID: 12342 RVA: 0x0009E322 File Offset: 0x0009C522
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x06003037 RID: 12343 RVA: 0x0009E32A File Offset: 0x0009C52A
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x06003038 RID: 12344 RVA: 0x0009E332 File Offset: 0x0009C532
		// (set) Token: 0x06003039 RID: 12345 RVA: 0x0009E33A File Offset: 0x0009C53A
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

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x0600303A RID: 12346 RVA: 0x0009E343 File Offset: 0x0009C543
		// (set) Token: 0x0600303B RID: 12347 RVA: 0x0009E34B File Offset: 0x0009C54B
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

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x0600303C RID: 12348 RVA: 0x0009E354 File Offset: 0x0009C554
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

		// Token: 0x0600303D RID: 12349 RVA: 0x0009E36F File Offset: 0x0009C56F
		internal void SetValues(IOrderedDictionary values)
		{
			this._values = values;
		}

		// Token: 0x04002074 RID: 8308
		private int _affectedRows;

		// Token: 0x04002075 RID: 8309
		private Exception _exception;

		// Token: 0x04002076 RID: 8310
		private bool _exceptionHandled;

		// Token: 0x04002077 RID: 8311
		private bool _keepInInsertMode;

		// Token: 0x04002078 RID: 8312
		private IOrderedDictionary _values;
	}
}
