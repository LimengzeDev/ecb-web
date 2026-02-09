using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200040F RID: 1039
	public class FormViewUpdatedEventArgs : EventArgs
	{
		// Token: 0x0600323B RID: 12859 RVA: 0x000A37ED File Offset: 0x000A19ED
		public FormViewUpdatedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
			this._keepInEditMode = false;
		}

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x0600323C RID: 12860 RVA: 0x000A3811 File Offset: 0x000A1A11
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x0600323D RID: 12861 RVA: 0x000A3819 File Offset: 0x000A1A19
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x0600323E RID: 12862 RVA: 0x000A3821 File Offset: 0x000A1A21
		// (set) Token: 0x0600323F RID: 12863 RVA: 0x000A3829 File Offset: 0x000A1A29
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

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06003240 RID: 12864 RVA: 0x000A3832 File Offset: 0x000A1A32
		// (set) Token: 0x06003241 RID: 12865 RVA: 0x000A383A File Offset: 0x000A1A3A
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

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06003242 RID: 12866 RVA: 0x000A3843 File Offset: 0x000A1A43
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

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06003243 RID: 12867 RVA: 0x000A385E File Offset: 0x000A1A5E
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

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06003244 RID: 12868 RVA: 0x000A3879 File Offset: 0x000A1A79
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

		// Token: 0x06003245 RID: 12869 RVA: 0x000A3894 File Offset: 0x000A1A94
		internal void SetKeys(IOrderedDictionary keys)
		{
			this._keys = keys;
		}

		// Token: 0x06003246 RID: 12870 RVA: 0x000A389D File Offset: 0x000A1A9D
		internal void SetNewValues(IOrderedDictionary newValues)
		{
			this._values = newValues;
		}

		// Token: 0x06003247 RID: 12871 RVA: 0x000A38A6 File Offset: 0x000A1AA6
		internal void SetOldValues(IOrderedDictionary oldValues)
		{
			this._oldValues = oldValues;
		}

		// Token: 0x04002108 RID: 8456
		private int _affectedRows;

		// Token: 0x04002109 RID: 8457
		private Exception _exception;

		// Token: 0x0400210A RID: 8458
		private bool _exceptionHandled;

		// Token: 0x0400210B RID: 8459
		private bool _keepInEditMode;

		// Token: 0x0400210C RID: 8460
		private IOrderedDictionary _values;

		// Token: 0x0400210D RID: 8461
		private IOrderedDictionary _keys;

		// Token: 0x0400210E RID: 8462
		private IOrderedDictionary _oldValues;
	}
}
