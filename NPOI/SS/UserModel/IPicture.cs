using System;
using System.Drawing;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200036F RID: 879
	public interface IPicture
	{
		// Token: 0x0600228C RID: 8844
		void Resize();

		// Token: 0x0600228D RID: 8845
		void Resize(double scale);

		// Token: 0x0600228E RID: 8846
		void Resize(double scaleX, double scaleY);

		// Token: 0x0600228F RID: 8847
		IClientAnchor GetPreferredSize();

		// Token: 0x06002290 RID: 8848
		IClientAnchor GetPreferredSize(double scaleX, double scaleY);

		// Token: 0x06002291 RID: 8849
		Size GetImageDimension();

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06002292 RID: 8850
		IPictureData PictureData { get; }

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06002293 RID: 8851
		IClientAnchor ClientAnchor { get; }

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06002294 RID: 8852
		ISheet Sheet { get; }
	}
}
