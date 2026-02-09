using System;

namespace System.Xml
{
	// Token: 0x020000A8 RID: 168
	internal interface IDtdDefaultAttributeInfo : IDtdAttributeInfo
	{
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060005D3 RID: 1491
		string DefaultValueExpanded { get; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060005D4 RID: 1492
		object DefaultValueTyped { get; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060005D5 RID: 1493
		int ValueLineNumber { get; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060005D6 RID: 1494
		int ValueLinePosition { get; }
	}
}
