using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020000AE RID: 174
	public interface PictureData
	{
		// Token: 0x060005A0 RID: 1440
		byte[] GetData();

		// Token: 0x060005A1 RID: 1441
		string SuggestFileExtension();
	}
}
