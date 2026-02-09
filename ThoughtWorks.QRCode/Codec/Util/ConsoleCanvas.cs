using System;
using ThoughtWorks.QRCode.Geom;

namespace ThoughtWorks.QRCode.Codec.Util
{
	// Token: 0x02000013 RID: 19
	public class ConsoleCanvas : DebugCanvas
	{
		// Token: 0x06000095 RID: 149 RVA: 0x00007C4C File Offset: 0x00006C4C
		public void println(string str)
		{
			Console.WriteLine(str);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00007C56 File Offset: 0x00006C56
		public void drawPoint(Point point, int color)
		{
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00007C59 File Offset: 0x00006C59
		public void drawCross(Point point, int color)
		{
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00007C5C File Offset: 0x00006C5C
		public void drawPoints(Point[] points, int color)
		{
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00007C5F File Offset: 0x00006C5F
		public void drawLine(Line line, int color)
		{
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00007C62 File Offset: 0x00006C62
		public void drawLines(Line[] lines, int color)
		{
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00007C65 File Offset: 0x00006C65
		public void drawPolygon(Point[] points, int color)
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00007C68 File Offset: 0x00006C68
		public void drawMatrix(bool[][] matrix)
		{
		}
	}
}
