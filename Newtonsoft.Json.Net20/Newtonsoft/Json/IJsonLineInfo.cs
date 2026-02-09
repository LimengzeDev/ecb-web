using System;

namespace Newtonsoft.Json
{
	// Token: 0x02000016 RID: 22
	public interface IJsonLineInfo
	{
		// Token: 0x060000EC RID: 236
		bool HasLineInfo();

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000ED RID: 237
		int LineNumber { get; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000EE RID: 238
		int LinePosition { get; }
	}
}
