using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003D8 RID: 984
	public class DetailsViewDeletedEventArgs : EventArgs
	{
		// Token: 0x06003020 RID: 12320 RVA: 0x0009E22A File Offset: 0x0009C42A
		public DetailsViewDeletedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06003021 RID: 12321 RVA: 0x0009E247 File Offset: 0x0009C447
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06003022 RID: 12322 RVA: 0x0009E24F File Offset: 0x0009C44F
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x06003023 RID: 12323 RVA: 0x0009E257 File Offset: 0x0009C457
		// (set) Token: 0x06003024 RID: 12324 RVA: 0x0009E25F File Offset: 0x0009C45F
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

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06003025 RID: 12325 RVA: 0x0009E268 File Offset: 0x0009C468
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

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06003026 RID: 12326 RVA: 0x0009E283 File Offset: 0x0009C483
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

		// Token: 0x06003027 RID: 12327 RVA: 0x0009E29E File Offset: 0x0009C49E
		internal void SetKeys(IOrderedDictionary keys)
		{
			this._keys = keys;
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x0009E2A7 File Offset: 0x0009C4A7
		internal void SetValues(IOrderedDictionary values)
		{
			this._values = values;
		}

		// Token: 0x0400206C RID: 8300
		private int _affectedRows;

		// Token: 0x0400206D RID: 8301
		private Exception _exception;

		// Token: 0x0400206E RID: 8302
		private bool _exceptionHandled;

		// Token: 0x0400206F RID: 8303
		private IOrderedDictionary _keys;

		// Token: 0x04002070 RID: 8304
		private IOrderedDictionary _values;
	}
}
