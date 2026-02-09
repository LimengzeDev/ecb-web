using System;

namespace NPOI.Util.IO
{
	// Token: 0x02000123 RID: 291
	public interface DelayableLittleEndianOutput : LittleEndianOutput
	{
		// Token: 0x06000A4B RID: 2635
		LittleEndianOutput CreateDelayedOutput(int size);
	}
}
