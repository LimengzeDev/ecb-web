using System;

namespace System.Windows.Forms
{
	// Token: 0x02000293 RID: 659
	public interface IDropTarget
	{
		// Token: 0x060026E2 RID: 9954
		void OnDragEnter(DragEventArgs e);

		// Token: 0x060026E3 RID: 9955
		void OnDragLeave(EventArgs e);

		// Token: 0x060026E4 RID: 9956
		void OnDragDrop(DragEventArgs e);

		// Token: 0x060026E5 RID: 9957
		void OnDragOver(DragEventArgs e);
	}
}
