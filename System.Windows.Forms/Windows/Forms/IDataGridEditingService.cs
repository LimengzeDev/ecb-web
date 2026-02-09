using System;

namespace System.Windows.Forms
{
	// Token: 0x0200027C RID: 636
	public interface IDataGridEditingService
	{
		// Token: 0x0600264A RID: 9802
		bool BeginEdit(DataGridColumnStyle gridColumn, int rowNumber);

		// Token: 0x0600264B RID: 9803
		bool EndEdit(DataGridColumnStyle gridColumn, int rowNumber, bool shouldAbort);
	}
}
