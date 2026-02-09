using System;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200049A RID: 1178
	public interface IWindowsFormsEditorService
	{
		// Token: 0x0600501C RID: 20508
		void CloseDropDown();

		// Token: 0x0600501D RID: 20509
		void DropDownControl(Control control);

		// Token: 0x0600501E RID: 20510
		DialogResult ShowDialog(Form dialog);
	}
}
