using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000358 RID: 856
	public interface IDataFormat
	{
		// Token: 0x0600216C RID: 8556
		short GetFormat(string format);

		// Token: 0x0600216D RID: 8557
		string GetFormat(short index);
	}
}
