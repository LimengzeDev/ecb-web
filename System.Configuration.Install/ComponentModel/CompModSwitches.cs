using System;
using System.Diagnostics;

namespace System.ComponentModel
{
	// Token: 0x0200001B RID: 27
	internal static class CompModSwitches
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000052C5 File Offset: 0x000034C5
		public static TraceSwitch InstallerDesign
		{
			get
			{
				if (CompModSwitches.installerDesign == null)
				{
					CompModSwitches.installerDesign = new TraceSwitch("InstallerDesign", "Enable tracing for design-time code for installers");
				}
				return CompModSwitches.installerDesign;
			}
		}

		// Token: 0x0400012A RID: 298
		private static TraceSwitch installerDesign;
	}
}
