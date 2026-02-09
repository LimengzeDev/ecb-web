using System;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000202 RID: 514
	public class HSSFPolygon : HSSFShape
	{
		// Token: 0x06001268 RID: 4712 RVA: 0x0002FB20 File Offset: 0x0002DD20
		public HSSFPolygon(HSSFShape parent, HSSFAnchor anchor) : base(parent, anchor)
		{
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06001269 RID: 4713 RVA: 0x0002FB3A File Offset: 0x0002DD3A
		// (set) Token: 0x0600126A RID: 4714 RVA: 0x0002FB42 File Offset: 0x0002DD42
		public int[] XPoints
		{
			get
			{
				return this.xPoints;
			}
			set
			{
				this.xPoints = this.CloneArray(value);
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x0600126B RID: 4715 RVA: 0x0002FB51 File Offset: 0x0002DD51
		// (set) Token: 0x0600126C RID: 4716 RVA: 0x0002FB59 File Offset: 0x0002DD59
		public int[] YPoints
		{
			get
			{
				return this.yPoints;
			}
			set
			{
				this.yPoints = this.CloneArray(value);
			}
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x0002FB68 File Offset: 0x0002DD68
		public void SetPoints(int[] xPoints, int[] yPoints)
		{
			this.xPoints = this.CloneArray(xPoints);
			this.yPoints = this.CloneArray(yPoints);
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x0002FB84 File Offset: 0x0002DD84
		private int[] CloneArray(int[] a)
		{
			int[] array = new int[a.Length];
			for (int i = 0; i < a.Length; i++)
			{
				array[i] = a[i];
			}
			return array;
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x0002FBAF File Offset: 0x0002DDAF
		public void SetPolygonDrawArea(int width, int height)
		{
			this.drawAreaWidth = width;
			this.drawAreaHeight = height;
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x0002FBBF File Offset: 0x0002DDBF
		// (set) Token: 0x06001271 RID: 4721 RVA: 0x0002FBC7 File Offset: 0x0002DDC7
		public int DrawAreaWidth
		{
			get
			{
				return this.drawAreaWidth;
			}
			set
			{
				this.drawAreaWidth = value;
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06001272 RID: 4722 RVA: 0x0002FBD0 File Offset: 0x0002DDD0
		// (set) Token: 0x06001273 RID: 4723 RVA: 0x0002FBD8 File Offset: 0x0002DDD8
		public int DrawAreaHeight
		{
			get
			{
				return this.drawAreaHeight;
			}
			set
			{
				this.drawAreaHeight = value;
			}
		}

		// Token: 0x04000824 RID: 2084
		private int[] xPoints;

		// Token: 0x04000825 RID: 2085
		private int[] yPoints;

		// Token: 0x04000826 RID: 2086
		private int drawAreaWidth = 100;

		// Token: 0x04000827 RID: 2087
		private int drawAreaHeight = 100;
	}
}
