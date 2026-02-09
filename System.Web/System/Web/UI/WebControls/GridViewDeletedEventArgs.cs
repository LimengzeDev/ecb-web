using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000419 RID: 1049
	public class GridViewDeletedEventArgs : EventArgs
	{
		// Token: 0x06003370 RID: 13168 RVA: 0x000A8D12 File Offset: 0x000A6F12
		public GridViewDeletedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
		}

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06003371 RID: 13169 RVA: 0x000A8D2F File Offset: 0x000A6F2F
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06003372 RID: 13170 RVA: 0x000A8D37 File Offset: 0x000A6F37
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06003373 RID: 13171 RVA: 0x000A8D3F File Offset: 0x000A6F3F
		// (set) Token: 0x06003374 RID: 13172 RVA: 0x000A8D47 File Offset: 0x000A6F47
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

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x06003375 RID: 13173 RVA: 0x000A8D50 File Offset: 0x000A6F50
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

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x06003376 RID: 13174 RVA: 0x000A8D6B File Offset: 0x000A6F6B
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

		// Token: 0x06003377 RID: 13175 RVA: 0x000A8D86 File Offset: 0x000A6F86
		internal void SetKeys(IOrderedDictionary keys)
		{
			this._keys = keys;
		}

		// Token: 0x06003378 RID: 13176 RVA: 0x000A8D8F File Offset: 0x000A6F8F
		internal void SetValues(IOrderedDictionary values)
		{
			this._values = values;
		}

		// Token: 0x04002160 RID: 8544
		private int _affectedRows;

		// Token: 0x04002161 RID: 8545
		private Exception _exception;

		// Token: 0x04002162 RID: 8546
		private bool _exceptionHandled;

		// Token: 0x04002163 RID: 8547
		private IOrderedDictionary _keys;

		// Token: 0x04002164 RID: 8548
		private IOrderedDictionary _values;
	}
}
