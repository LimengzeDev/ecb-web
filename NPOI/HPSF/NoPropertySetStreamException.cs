using System;

namespace NPOI.HPSF
{
	// Token: 0x02000157 RID: 343
	[Serializable]
	public class NoPropertySetStreamException : HPSFException
	{
		// Token: 0x060009E1 RID: 2529 RVA: 0x0002709C File Offset: 0x0002529C
		public NoPropertySetStreamException()
		{
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x000270A4 File Offset: 0x000252A4
		public NoPropertySetStreamException(string msg) : base(msg)
		{
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x000270AD File Offset: 0x000252AD
		public NoPropertySetStreamException(Exception reason) : base(reason)
		{
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x000270B6 File Offset: 0x000252B6
		public NoPropertySetStreamException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}
