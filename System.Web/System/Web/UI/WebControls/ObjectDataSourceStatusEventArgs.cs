using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200048F RID: 1167
	public class ObjectDataSourceStatusEventArgs : EventArgs
	{
		// Token: 0x060039B8 RID: 14776 RVA: 0x000BAC18 File Offset: 0x000B8E18
		public ObjectDataSourceStatusEventArgs(object returnValue, IDictionary outputParameters) : this(returnValue, outputParameters, null)
		{
		}

		// Token: 0x060039B9 RID: 14777 RVA: 0x000BAC23 File Offset: 0x000B8E23
		public ObjectDataSourceStatusEventArgs(object returnValue, IDictionary outputParameters, Exception exception)
		{
			this._returnValue = returnValue;
			this._outputParameters = outputParameters;
			this._exception = exception;
		}

		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x060039BA RID: 14778 RVA: 0x000BAC47 File Offset: 0x000B8E47
		public IDictionary OutputParameters
		{
			get
			{
				return this._outputParameters;
			}
		}

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x060039BB RID: 14779 RVA: 0x000BAC4F File Offset: 0x000B8E4F
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x060039BC RID: 14780 RVA: 0x000BAC57 File Offset: 0x000B8E57
		// (set) Token: 0x060039BD RID: 14781 RVA: 0x000BAC5F File Offset: 0x000B8E5F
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

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x060039BE RID: 14782 RVA: 0x000BAC68 File Offset: 0x000B8E68
		public object ReturnValue
		{
			get
			{
				return this._returnValue;
			}
		}

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x060039BF RID: 14783 RVA: 0x000BAC70 File Offset: 0x000B8E70
		// (set) Token: 0x060039C0 RID: 14784 RVA: 0x000BAC78 File Offset: 0x000B8E78
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
			set
			{
				this._affectedRows = value;
			}
		}

		// Token: 0x040022BC RID: 8892
		private object _returnValue;

		// Token: 0x040022BD RID: 8893
		private IDictionary _outputParameters;

		// Token: 0x040022BE RID: 8894
		private Exception _exception;

		// Token: 0x040022BF RID: 8895
		private bool _exceptionHandled;

		// Token: 0x040022C0 RID: 8896
		private int _affectedRows = -1;
	}
}
