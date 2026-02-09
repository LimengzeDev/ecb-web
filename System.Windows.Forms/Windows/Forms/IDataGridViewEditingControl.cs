using System;

namespace System.Windows.Forms
{
	// Token: 0x020001C0 RID: 448
	public interface IDataGridViewEditingControl
	{
		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06001D16 RID: 7446
		// (set) Token: 0x06001D17 RID: 7447
		DataGridView EditingControlDataGridView { get; set; }

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06001D18 RID: 7448
		// (set) Token: 0x06001D19 RID: 7449
		object EditingControlFormattedValue { get; set; }

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06001D1A RID: 7450
		// (set) Token: 0x06001D1B RID: 7451
		int EditingControlRowIndex { get; set; }

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06001D1C RID: 7452
		// (set) Token: 0x06001D1D RID: 7453
		bool EditingControlValueChanged { get; set; }

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06001D1E RID: 7454
		Cursor EditingPanelCursor { get; }

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06001D1F RID: 7455
		bool RepositionEditingControlOnValueChange { get; }

		// Token: 0x06001D20 RID: 7456
		void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle);

		// Token: 0x06001D21 RID: 7457
		bool EditingControlWantsInputKey(Keys keyData, bool dataGridViewWantsInputKey);

		// Token: 0x06001D22 RID: 7458
		object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context);

		// Token: 0x06001D23 RID: 7459
		void PrepareEditingControlForEdit(bool selectAll);
	}
}
