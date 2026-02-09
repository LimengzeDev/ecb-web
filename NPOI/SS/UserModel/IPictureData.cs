using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020003AC RID: 940
	public interface IPictureData
	{
		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06002404 RID: 9220
		byte[] Data { get; }

		// Token: 0x06002405 RID: 9221
		string SuggestFileExtension();

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06002406 RID: 9222
		string MimeType { get; }

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06002407 RID: 9223
		PictureType PictureType { get; }
	}
}
