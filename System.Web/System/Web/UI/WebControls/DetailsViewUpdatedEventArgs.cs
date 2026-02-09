using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003E8 RID: 1000
	public class DetailsViewUpdatedEventArgs : EventArgs
	{
		// Token: 0x06003067 RID: 12391 RVA: 0x0009E4D5 File Offset: 0x0009C6D5
		public DetailsViewUpdatedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
			this._keepInEditMode = false;
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06003068 RID: 12392 RVA: 0x0009E4F9 File Offset: 0x0009C6F9
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06003069 RID: 12393 RVA: 0x0009E501 File Offset: 0x0009C701
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x0600306A RID: 12394 RVA: 0x0009E509 File Offset: 0x0009C709
		// (set) Token: 0x0600306B RID: 12395 RVA: 0x0009E511 File Offset: 0x0009C711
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

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x0600306C RID: 12396 RVA: 0x0009E51A File Offset: 0x0009C71A
		// (set) Token: 0x0600306D RID: 12397 RVA: 0x0009E522 File Offset: 0x0009C722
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

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x0600306E RID: 12398 RVA: 0x0009E52B File Offset: 0x0009C72B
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

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x0600306F RID: 12399 RVA: 0x0009E546 File Offset: 0x0009C746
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

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06003070 RID: 12400 RVA: 0x0009E561 File Offset: 0x0009C761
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

		// Token: 0x06003071 RID: 12401 RVA: 0x0009E57C File Offset: 0x0009C77C
		internal void SetKeys(IOrderedDictionary keys)
		{
			this._keys = keys;
		}

		// Token: 0x06003072 RID: 12402 RVA: 0x0009E585 File Offset: 0x0009C785
		internal void SetNewValues(IOrderedDictionary newValues)
		{
			this._values = newValues;
		}

		// Token: 0x06003073 RID: 12403 RVA: 0x0009E58E File Offset: 0x0009C78E
		internal void SetOldValues(IOrderedDictionary oldValues)
		{
			this._oldValues = oldValues;
		}

		// Token: 0x04002086 RID: 8326
		private int _affectedRows;

		// Token: 0x04002087 RID: 8327
		private Exception _exception;

		// Token: 0x04002088 RID: 8328
		private bool _exceptionHandled;

		// Token: 0x04002089 RID: 8329
		private bool _keepInEditMode;

		// Token: 0x0400208A RID: 8330
		private IOrderedDictionary _values;

		// Token: 0x0400208B RID: 8331
		private IOrderedDictionary _keys;

		// Token: 0x0400208C RID: 8332
		private IOrderedDictionary _oldValues;
	}
}
