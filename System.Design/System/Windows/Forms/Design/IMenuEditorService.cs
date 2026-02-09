using System;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002F7 RID: 759
	public interface IMenuEditorService
	{
		// Token: 0x06001E4A RID: 7754
		Menu GetMenu();

		// Token: 0x06001E4B RID: 7755
		bool IsActive();

		// Token: 0x06001E4C RID: 7756
		void SetMenu(Menu menu);

		// Token: 0x06001E4D RID: 7757
		void SetSelection(MenuItem item);

		// Token: 0x06001E4E RID: 7758
		bool MessageFilter(ref Message m);
	}
}
