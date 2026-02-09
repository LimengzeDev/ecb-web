using System;
using System.Diagnostics;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000528 RID: 1320
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	internal static class CompModSwitches
	{
		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x060031F8 RID: 12792 RVA: 0x000DFDFD File Offset: 0x000DDFFD
		public static BooleanSwitch CommonDesignerServices
		{
			get
			{
				if (CompModSwitches.commonDesignerServices == null)
				{
					CompModSwitches.commonDesignerServices = new BooleanSwitch("CommonDesignerServices", "Assert if any common designer service is not found.");
				}
				return CompModSwitches.commonDesignerServices;
			}
		}

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x060031F9 RID: 12793 RVA: 0x000DFE25 File Offset: 0x000DE025
		public static TraceSwitch EventLog
		{
			get
			{
				if (CompModSwitches.eventLog == null)
				{
					CompModSwitches.eventLog = new TraceSwitch("EventLog", "Enable tracing for the EventLog component.");
				}
				return CompModSwitches.eventLog;
			}
		}

		// Token: 0x0400293B RID: 10555
		private static volatile BooleanSwitch commonDesignerServices;

		// Token: 0x0400293C RID: 10556
		private static volatile TraceSwitch eventLog;
	}
}
