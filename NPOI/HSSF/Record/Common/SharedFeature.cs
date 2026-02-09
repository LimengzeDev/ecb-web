using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Common
{
	// Token: 0x020000EE RID: 238
	public interface SharedFeature
	{
		// Token: 0x060005F1 RID: 1521
		string ToString();

		// Token: 0x060005F2 RID: 1522
		void Serialize(ILittleEndianOutput out1);

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060005F3 RID: 1523
		int DataSize { get; }
	}
}
