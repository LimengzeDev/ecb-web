using System;

namespace System.Windows.Forms
{
	// Token: 0x0200030F RID: 783
	[Flags]
	public enum BatteryChargeStatus
	{
		// Token: 0x04001D8F RID: 7567
		High = 1,
		// Token: 0x04001D90 RID: 7568
		Low = 2,
		// Token: 0x04001D91 RID: 7569
		Critical = 4,
		// Token: 0x04001D92 RID: 7570
		Charging = 8,
		// Token: 0x04001D93 RID: 7571
		NoSystemBattery = 128,
		// Token: 0x04001D94 RID: 7572
		Unknown = 255
	}
}
