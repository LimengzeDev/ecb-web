using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Drawing
{
	// Token: 0x02000040 RID: 64
	[ComVisible(true)]
	[Serializable]
	public struct PointF
	{
		// Token: 0x06000656 RID: 1622 RVA: 0x0001A9AA File Offset: 0x00018BAA
		public PointF(float x, float y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0001A9BA File Offset: 0x00018BBA
		[Browsable(false)]
		public bool IsEmpty
		{
			get
			{
				return this.x == 0f && this.y == 0f;
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x0001A9D8 File Offset: 0x00018BD8
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x0001A9E0 File Offset: 0x00018BE0
		public float X
		{
			get
			{
				return this.x;
			}
			set
			{
				this.x = value;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x0001A9E9 File Offset: 0x00018BE9
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x0001A9F1 File Offset: 0x00018BF1
		public float Y
		{
			get
			{
				return this.y;
			}
			set
			{
				this.y = value;
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0001A9FA File Offset: 0x00018BFA
		public static PointF operator +(PointF pt, Size sz)
		{
			return PointF.Add(pt, sz);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0001AA03 File Offset: 0x00018C03
		public static PointF operator -(PointF pt, Size sz)
		{
			return PointF.Subtract(pt, sz);
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0001AA0C File Offset: 0x00018C0C
		public static PointF operator +(PointF pt, SizeF sz)
		{
			return PointF.Add(pt, sz);
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0001AA15 File Offset: 0x00018C15
		public static PointF operator -(PointF pt, SizeF sz)
		{
			return PointF.Subtract(pt, sz);
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0001AA1E File Offset: 0x00018C1E
		public static bool operator ==(PointF left, PointF right)
		{
			return left.X == right.X && left.Y == right.Y;
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0001AA42 File Offset: 0x00018C42
		public static bool operator !=(PointF left, PointF right)
		{
			return !(left == right);
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0001AA4E File Offset: 0x00018C4E
		public static PointF Add(PointF pt, Size sz)
		{
			return new PointF(pt.X + (float)sz.Width, pt.Y + (float)sz.Height);
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0001AA75 File Offset: 0x00018C75
		public static PointF Subtract(PointF pt, Size sz)
		{
			return new PointF(pt.X - (float)sz.Width, pt.Y - (float)sz.Height);
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0001AA9C File Offset: 0x00018C9C
		public static PointF Add(PointF pt, SizeF sz)
		{
			return new PointF(pt.X + sz.Width, pt.Y + sz.Height);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0001AAC1 File Offset: 0x00018CC1
		public static PointF Subtract(PointF pt, SizeF sz)
		{
			return new PointF(pt.X - sz.Width, pt.Y - sz.Height);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0001AAE8 File Offset: 0x00018CE8
		public override bool Equals(object obj)
		{
			if (!(obj is PointF))
			{
				return false;
			}
			PointF pointF = (PointF)obj;
			return pointF.X == this.X && pointF.Y == this.Y && pointF.GetType().Equals(base.GetType());
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0001AB46 File Offset: 0x00018D46
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0001AB58 File Offset: 0x00018D58
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "{{X={0}, Y={1}}}", new object[]
			{
				this.x,
				this.y
			});
		}

		// Token: 0x0400056D RID: 1389
		public static readonly PointF Empty;

		// Token: 0x0400056E RID: 1390
		private float x;

		// Token: 0x0400056F RID: 1391
		private float y;
	}
}
