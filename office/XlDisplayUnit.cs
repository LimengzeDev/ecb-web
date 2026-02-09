using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200018F RID: 399
	[Guid("BF78D790-8DCF-4CF1-9CD4-4FCEB78EBE14")]
	[TypeLibType(16)]
	public enum XlDisplayUnit
	{
		// Token: 0x040009C4 RID: 2500
		xlHundreds = -2,
		// Token: 0x040009C5 RID: 2501
		xlThousands = -3,
		// Token: 0x040009C6 RID: 2502
		xlTenThousands = -4,
		// Token: 0x040009C7 RID: 2503
		xlHundredThousands = -5,
		// Token: 0x040009C8 RID: 2504
		xlMillions = -6,
		// Token: 0x040009C9 RID: 2505
		xlTenMillions = -7,
		// Token: 0x040009CA RID: 2506
		xlHundredMillions = -8,
		// Token: 0x040009CB RID: 2507
		xlThousandMillions = -9,
		// Token: 0x040009CC RID: 2508
		xlMillionMillions = -10,
		// Token: 0x040009CD RID: 2509
		xlDisplayUnitCustom = -4114,
		// Token: 0x040009CE RID: 2510
		xlDisplayUnitNone = -4142
	}
}
