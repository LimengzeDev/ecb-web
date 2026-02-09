using System;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020000B8 RID: 184
	public abstract class HSSFAnchor
	{
		// Token: 0x06000620 RID: 1568 RVA: 0x0000DE69 File Offset: 0x0000C069
		public HSSFAnchor()
		{
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0000DE71 File Offset: 0x0000C071
		public HSSFAnchor(int dx1, int dy1, int dx2, int dy2)
		{
			this.dx1 = dx1;
			this.dy1 = dy1;
			this.dx2 = dx2;
			this.dy2 = dy2;
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0000DE96 File Offset: 0x0000C096
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x0000DE9E File Offset: 0x0000C09E
		public int Dx1
		{
			get
			{
				return this.dx1;
			}
			set
			{
				this.dx1 = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x0000DEA7 File Offset: 0x0000C0A7
		// (set) Token: 0x06000625 RID: 1573 RVA: 0x0000DEAF File Offset: 0x0000C0AF
		public int Dy1
		{
			get
			{
				return this.dy1;
			}
			set
			{
				this.dy1 = value;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0000DEB8 File Offset: 0x0000C0B8
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x0000DEC0 File Offset: 0x0000C0C0
		public int Dy2
		{
			get
			{
				return this.dy2;
			}
			set
			{
				this.dy2 = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x0000DEC9 File Offset: 0x0000C0C9
		// (set) Token: 0x06000629 RID: 1577 RVA: 0x0000DED1 File Offset: 0x0000C0D1
		public int Dx2
		{
			get
			{
				return this.dx2;
			}
			set
			{
				this.dx2 = value;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600062A RID: 1578
		public abstract bool IsHorizontallyFlipped { get; }

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600062B RID: 1579
		public abstract bool IsVerticallyFlipped { get; }

		// Token: 0x040002A3 RID: 675
		private int dx1;

		// Token: 0x040002A4 RID: 676
		private int dy1;

		// Token: 0x040002A5 RID: 677
		private int dx2;

		// Token: 0x040002A6 RID: 678
		private int dy2;
	}
}
