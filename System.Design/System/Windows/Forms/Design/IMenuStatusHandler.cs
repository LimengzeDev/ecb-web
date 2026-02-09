using System;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002F8 RID: 760
	internal interface IMenuStatusHandler
	{
		// Token: 0x06001E4F RID: 7759
		bool OverrideInvoke(MenuCommand cmd);

		// Token: 0x06001E50 RID: 7760
		bool OverrideStatus(MenuCommand cmd);
	}
}
