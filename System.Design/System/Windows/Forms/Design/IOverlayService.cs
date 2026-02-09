using System;
using System.Drawing;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002FD RID: 765
	internal interface IOverlayService
	{
		// Token: 0x06001E66 RID: 7782
		int PushOverlay(Control control);

		// Token: 0x06001E67 RID: 7783
		void RemoveOverlay(Control control);

		// Token: 0x06001E68 RID: 7784
		void InsertOverlay(Control control, int index);

		// Token: 0x06001E69 RID: 7785
		void InvalidateOverlays(Rectangle screenRectangle);

		// Token: 0x06001E6A RID: 7786
		void InvalidateOverlays(Region screenRegion);
	}
}
