using System;
using System.Collections.Generic;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x02000280 RID: 640
	internal interface IKeyboardToolTip
	{
		// Token: 0x0600265C RID: 9820
		bool CanShowToolTipsNow();

		// Token: 0x0600265D RID: 9821
		Rectangle GetNativeScreenRectangle();

		// Token: 0x0600265E RID: 9822
		IList<Rectangle> GetNeighboringToolsRectangles();

		// Token: 0x0600265F RID: 9823
		bool IsHoveredWithMouse();

		// Token: 0x06002660 RID: 9824
		bool HasRtlModeEnabled();

		// Token: 0x06002661 RID: 9825
		bool AllowsToolTip();

		// Token: 0x06002662 RID: 9826
		IWin32Window GetOwnerWindow();

		// Token: 0x06002663 RID: 9827
		void OnHooked(ToolTip toolTip);

		// Token: 0x06002664 RID: 9828
		void OnUnhooked(ToolTip toolTip);

		// Token: 0x06002665 RID: 9829
		string GetCaptionForTool(ToolTip toolTip);

		// Token: 0x06002666 RID: 9830
		bool ShowsOwnToolTip();

		// Token: 0x06002667 RID: 9831
		bool IsBeingTabbedTo();

		// Token: 0x06002668 RID: 9832
		bool AllowsChildrenToShowToolTips();
	}
}
