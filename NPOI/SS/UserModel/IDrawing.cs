using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020003A8 RID: 936
	public interface IDrawing
	{
		// Token: 0x060023CE RID: 9166
		IPicture CreatePicture(IClientAnchor anchor, int pictureIndex);

		// Token: 0x060023CF RID: 9167
		IComment CreateCellComment(IClientAnchor anchor);

		// Token: 0x060023D0 RID: 9168
		IChart CreateChart(IClientAnchor anchor);

		// Token: 0x060023D1 RID: 9169
		IClientAnchor CreateAnchor(int dx1, int dy1, int dx2, int dy2, int col1, int row1, int col2, int row2);
	}
}
