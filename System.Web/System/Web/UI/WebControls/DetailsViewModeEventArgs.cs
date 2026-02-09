using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003E1 RID: 993
	public class DetailsViewModeEventArgs : CancelEventArgs
	{
		// Token: 0x06003049 RID: 12361 RVA: 0x0009E3AB File Offset: 0x0009C5AB
		public DetailsViewModeEventArgs(DetailsViewMode mode, bool cancelingEdit) : base(false)
		{
			this._mode = mode;
			this._cancelingEdit = cancelingEdit;
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x0600304A RID: 12362 RVA: 0x0009E3C2 File Offset: 0x0009C5C2
		public bool CancelingEdit
		{
			get
			{
				return this._cancelingEdit;
			}
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x0600304B RID: 12363 RVA: 0x0009E3CA File Offset: 0x0009C5CA
		// (set) Token: 0x0600304C RID: 12364 RVA: 0x0009E3D2 File Offset: 0x0009C5D2
		public DetailsViewMode NewMode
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

		// Token: 0x0400207F RID: 8319
		private DetailsViewMode _mode;

		// Token: 0x04002080 RID: 8320
		private bool _cancelingEdit;
	}
}
