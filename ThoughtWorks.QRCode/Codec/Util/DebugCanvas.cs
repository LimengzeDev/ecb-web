using System;
using ThoughtWorks.QRCode.Geom;

namespace ThoughtWorks.QRCode.Codec.Util
{
	// Token: 0x0200000F RID: 15
	public interface DebugCanvas
	{
		// Token: 0x06000077 RID: 119
		void println(string str);

		// Token: 0x06000078 RID: 120
		void drawPoint(Point point, int color);

		// Token: 0x06000079 RID: 121
		void drawCross(Point point, int color);

		// Token: 0x0600007A RID: 122
		void drawPoints(Point[] points, int color);

		// Token: 0x0600007B RID: 123
		void drawLine(Line line, int color);

		// Token: 0x0600007C RID: 124
		void drawLines(Line[] lines, int color);

		// Token: 0x0600007D RID: 125
		void drawPolygon(Point[] points, int color);

		// Token: 0x0600007E RID: 126
		void drawMatrix(bool[][] matrix);
	}
}
