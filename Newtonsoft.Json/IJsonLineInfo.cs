using System;

namespace Newtonsoft.Json
{
	// Token: 0x02000039 RID: 57
	public interface IJsonLineInfo
	{
		// Token: 0x060001EA RID: 490
		bool HasLineInfo();

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001EB RID: 491
		int LineNumber { get; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001EC RID: 492
		int LinePosition { get; }
	}
}
