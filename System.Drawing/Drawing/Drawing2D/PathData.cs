using System;

namespace System.Drawing.Drawing2D
{
	// Token: 0x020000CC RID: 204
	public sealed class PathData
	{
		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x0002921F File Offset: 0x0002741F
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x00029227 File Offset: 0x00027427
		public PointF[] Points
		{
			get
			{
				return this.points;
			}
			set
			{
				this.points = value;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000B36 RID: 2870 RVA: 0x00029230 File Offset: 0x00027430
		// (set) Token: 0x06000B37 RID: 2871 RVA: 0x00029238 File Offset: 0x00027438
		public byte[] Types
		{
			get
			{
				return this.types;
			}
			set
			{
				this.types = value;
			}
		}

		// Token: 0x040009F1 RID: 2545
		private PointF[] points;

		// Token: 0x040009F2 RID: 2546
		private byte[] types;
	}
}
