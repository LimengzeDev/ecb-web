using System;
using System.Diagnostics;

namespace System.ComponentModel
{
	// Token: 0x020000F7 RID: 247
	internal static class CoreSwitches
	{
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0000C2B3 File Offset: 0x0000A4B3
		public static BooleanSwitch PerfTrack
		{
			get
			{
				if (CoreSwitches.perfTrack == null)
				{
					CoreSwitches.perfTrack = new BooleanSwitch("PERFTRACK", "Debug performance critical sections.");
				}
				return CoreSwitches.perfTrack;
			}
		}

		// Token: 0x04000422 RID: 1058
		private static BooleanSwitch perfTrack;
	}
}
