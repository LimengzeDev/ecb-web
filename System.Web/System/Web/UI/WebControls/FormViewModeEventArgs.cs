using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000409 RID: 1033
	public class FormViewModeEventArgs : CancelEventArgs
	{
		// Token: 0x06003223 RID: 12835 RVA: 0x000A36AB File Offset: 0x000A18AB
		public FormViewModeEventArgs(FormViewMode mode, bool cancelingEdit) : base(false)
		{
			this._mode = mode;
			this._cancelingEdit = cancelingEdit;
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06003224 RID: 12836 RVA: 0x000A36C2 File Offset: 0x000A18C2
		public bool CancelingEdit
		{
			get
			{
				return this._cancelingEdit;
			}
		}

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06003225 RID: 12837 RVA: 0x000A36CA File Offset: 0x000A18CA
		// (set) Token: 0x06003226 RID: 12838 RVA: 0x000A36D2 File Offset: 0x000A18D2
		public FormViewMode NewMode
		{
			get
			{
				return this._mode;
			}
			set
			{
				this._mode = value;
			}
		}

		// Token: 0x04002101 RID: 8449
		private FormViewMode _mode;

		// Token: 0x04002102 RID: 8450
		private bool _cancelingEdit;
	}
}
