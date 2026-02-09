using System;

namespace NPOI.Util
{
	// Token: 0x0200023B RID: 571
	public interface IDelayableLittleEndianOutput : ILittleEndianOutput
	{
		// Token: 0x0600148D RID: 5261
		ILittleEndianOutput CreateDelayedOutput(int size);
	}
}
