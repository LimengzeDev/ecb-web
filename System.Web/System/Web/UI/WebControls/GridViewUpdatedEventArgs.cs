using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000429 RID: 1065
	public class GridViewUpdatedEventArgs : EventArgs
	{
		// Token: 0x060033BF RID: 13247 RVA: 0x000A8FC4 File Offset: 0x000A71C4
		public GridViewUpdatedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
			this._keepInEditMode = false;
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x060033C0 RID: 13248 RVA: 0x000A8FE8 File Offset: 0x000A71E8
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x060033C1 RID: 13249 RVA: 0x000A8FF0 File Offset: 0x000A71F0
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x060033C2 RID: 13250 RVA: 0x000A8FF8 File Offset: 0x000A71F8
		// (set) Token: 0x060033C3 RID: 13251 RVA: 0x000A9000 File Offset: 0x000A7200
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

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x060033C4 RID: 13252 RVA: 0x000A9009 File Offset: 0x000A7209
		// (set) Token: 0x060033C5 RID: 13253 RVA: 0x000A9011 File Offset: 0x000A7211
		public bool KeepInEditMode
		{
			get
			{
				return this._keepInEditMode;
			}
			set
			{
				this._keepInEditMode = value;
			}
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x060033C6 RID: 13254 RVA: 0x000A901A File Offset: 0x000A721A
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

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x060033C7 RID: 13255 RVA: 0x000A9035 File Offset: 0x000A7235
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

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x060033C8 RID: 13256 RVA: 0x000A9050 File Offset: 0x000A7250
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

		// Token: 0x060033C9 RID: 13257 RVA: 0x000A906B File Offset: 0x000A726B
		internal void SetKeys(IOrderedDictionary keys)
		{
			this._keys = keys;
		}

		// Token: 0x060033CA RID: 13258 RVA: 0x000A9074 File Offset: 0x000A7274
		internal void SetNewValues(IOrderedDictionary newValues)
		{
			this._values = newValues;
		}

		// Token: 0x060033CB RID: 13259 RVA: 0x000A907D File Offset: 0x000A727D
		internal void SetOldValues(IOrderedDictionary oldValues)
		{
			this._oldValues = oldValues;
		}

		// Token: 0x04002174 RID: 8564
		private int _affectedRows;

		// Token: 0x04002175 RID: 8565
		private Exception _exception;

		// Token: 0x04002176 RID: 8566
		private bool _exceptionHandled;

		// Token: 0x04002177 RID: 8567
		private IOrderedDictionary _values;

		// Token: 0x04002178 RID: 8568
		private IOrderedDictionary _keys;

		// Token: 0x04002179 RID: 8569
		private IOrderedDictionary _oldValues;

		// Token: 0x0400217A RID: 8570
		private bool _keepInEditMode;
	}
}
