using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020001C8 RID: 456
	public interface DataFormat
	{
		// Token: 0x06001146 RID: 4422
		short GetFormat(string format);

		// Token: 0x06001147 RID: 4423
		string GetFormat(short index);
	}
}
