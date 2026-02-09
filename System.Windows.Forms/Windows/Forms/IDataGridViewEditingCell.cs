using System;

namespace System.Windows.Forms
{
	// Token: 0x020001BF RID: 447
	public interface IDataGridViewEditingCell
	{
		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06001D10 RID: 7440
		// (set) Token: 0x06001D11 RID: 7441
		object EditingCellFormattedValue { get; set; }

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06001D12 RID: 7442
		// (set) Token: 0x06001D13 RID: 7443
		bool EditingCellValueChanged { get; set; }

		// Token: 0x06001D14 RID: 7444
		object GetEditingCellFormattedValue(DataGridViewDataErrorContexts context);

		// Token: 0x06001D15 RID: 7445
		void PrepareEditingCellForEdit(bool selectAll);
	}
}
