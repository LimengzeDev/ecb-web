using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000301 RID: 769
	[ComVisible(true)]
	internal interface ISupportInSituService
	{
		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06001E8E RID: 7822
		bool IgnoreMessages { get; }

		// Token: 0x06001E8F RID: 7823
		void HandleKeyChar();

		// Token: 0x06001E90 RID: 7824
		IntPtr GetEditWindow();
	}
}
