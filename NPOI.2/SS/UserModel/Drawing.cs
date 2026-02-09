using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020001C7 RID: 455
	public interface Drawing
	{
		// Token: 0x06001142 RID: 4418
		Picture CreatePicture(ClientAnchor anchor, int pictureIndex);

		// Token: 0x06001143 RID: 4419
		Comment CreateCellComment(ClientAnchor anchor);

		// Token: 0x06001144 RID: 4420
		bool ContainsChart();

		// Token: 0x06001145 RID: 4421
		Textbox CreateTextbox(ClientAnchor anchor);
	}
}
