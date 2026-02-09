using System;
using System.ComponentModel;
using System.Drawing.Internal;
using System.Globalization;

namespace System.Drawing
{
	// Token: 0x02000041 RID: 65
	[Serializable]
	public struct RectangleF
	{
		// Token: 0x0600066A RID: 1642 RVA: 0x0001AB8B File Offset: 0x00018D8B
		public RectangleF(float x, float y, float width, float height)
		{
			this.x = x;
			this.y = y;
			this.width = width;
			this.height = height;
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0001ABAA File Offset: 0x00018DAA
		public RectangleF(PointF location, SizeF size)
		{
			this.x = location.X;
			this.y = location.Y;
			this.width = size.Width;
			this.height = size.Height;
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0001ABE0 File Offset: 0x00018DE0
		public static RectangleF FromLTRB(float left, float top, float right, float bottom)
		{
			return new RectangleF(left, top, right - left, bottom - top);
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x0001ABEF File Offset: 0x00018DEF
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x0001AC02 File Offset: 0x00018E02
		[Browsable(false)]
		public PointF Location
		{
			get
			{
				return new PointF(this.X, this.Y);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x0001AC1E File Offset: 0x00018E1E
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x0001AC31 File Offset: 0x00018E31
		[Browsable(false)]
		public SizeF Size
		{
			get
			{
				return new SizeF(this.Width, this.Height);
			}
			set
			{
				this.Width = value.Width;
				this.Height = value.Height;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x0001AC4D File Offset: 0x00018E4D
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x0001AC55 File Offset: 0x00018E55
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

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x0001AC5E File Offset: 0x00018E5E
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x0001AC66 File Offset: 0x00018E66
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

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x0001AC6F File Offset: 0x00018E6F
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x0001AC77 File Offset: 0x00018E77
		public float Width
		{
			get
			{
				return this.width;
			}
			set
			{
				this.width = value;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x0001AC80 File Offset: 0x00018E80
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x0001AC88 File Offset: 0x00018E88
		public float Height
		{
			get
			{
				return this.height;
			}
			set
			{
				this.height = value;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x0001AC91 File Offset: 0x00018E91
		[Browsable(false)]
		public float Left
		{
			get
			{
				return this.X;
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x0001AC99 File Offset: 0x00018E99
		[Browsable(false)]
		public float Top
		{
			get
			{
				return this.Y;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x0001ACA1 File Offset: 0x00018EA1
		[Browsable(false)]
		public float Right
		{
			get
			{
				return this.X + this.Width;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0001ACB0 File Offset: 0x00018EB0
		[Browsable(false)]
		public float Bottom
		{
			get
			{
				return this.Y + this.Height;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0001ACBF File Offset: 0x00018EBF
		[Browsable(false)]
		public bool IsEmpty
		{
			get
			{
				return this.Width <= 0f || this.Height <= 0f;
			}
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0001ACE0 File Offset: 0x00018EE0
		public override bool Equals(object obj)
		{
			if (!(obj is RectangleF))
			{
				return false;
			}
			RectangleF rectangleF = (RectangleF)obj;
			return rectangleF.X == this.X && rectangleF.Y == this.Y && rectangleF.Width == this.Width && rectangleF.Height == this.Height;
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0001AD3C File Offset: 0x00018F3C
		public static bool operator ==(RectangleF left, RectangleF right)
		{
			return left.X == right.X && left.Y == right.Y && left.Width == right.Width && left.Height == right.Height;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0001AD8B File Offset: 0x00018F8B
		public static bool operator !=(RectangleF left, RectangleF right)
		{
			return !(left == right);
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0001AD97 File Offset: 0x00018F97
		public bool Contains(float x, float y)
		{
			return this.X <= x && x < this.X + this.Width && this.Y <= y && y < this.Y + this.Height;
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0001ADCD File Offset: 0x00018FCD
		public bool Contains(PointF pt)
		{
			return this.Contains(pt.X, pt.Y);
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0001ADE4 File Offset: 0x00018FE4
		public bool Contains(RectangleF rect)
		{
			return this.X <= rect.X && rect.X + rect.Width <= this.X + this.Width && this.Y <= rect.Y && rect.Y + rect.Height <= this.Y + this.Height;
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0001AE50 File Offset: 0x00019050
		public override int GetHashCode()
		{
			return (int)((uint)this.X ^ ((uint)this.Y << 13 | (uint)this.Y >> 19) ^ ((uint)this.Width << 26 | (uint)this.Width >> 6) ^ ((uint)this.Height << 7 | (uint)this.Height >> 25));
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0001AEA4 File Offset: 0x000190A4
		public void Inflate(float x, float y)
		{
			this.X -= x;
			this.Y -= y;
			this.Width += 2f * x;
			this.Height += 2f * y;
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0001AEF5 File Offset: 0x000190F5
		public void Inflate(SizeF size)
		{
			this.Inflate(size.Width, size.Height);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0001AF0C File Offset: 0x0001910C
		public static RectangleF Inflate(RectangleF rect, float x, float y)
		{
			RectangleF result = rect;
			result.Inflate(x, y);
			return result;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0001AF28 File Offset: 0x00019128
		public void Intersect(RectangleF rect)
		{
			RectangleF rectangleF = RectangleF.Intersect(rect, this);
			this.X = rectangleF.X;
			this.Y = rectangleF.Y;
			this.Width = rectangleF.Width;
			this.Height = rectangleF.Height;
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0001AF78 File Offset: 0x00019178
		public static RectangleF Intersect(RectangleF a, RectangleF b)
		{
			float num = Math.Max(a.X, b.X);
			float num2 = Math.Min(a.X + a.Width, b.X + b.Width);
			float num3 = Math.Max(a.Y, b.Y);
			float num4 = Math.Min(a.Y + a.Height, b.Y + b.Height);
			if (num2 >= num && num4 >= num3)
			{
				return new RectangleF(num, num3, num2 - num, num4 - num3);
			}
			return RectangleF.Empty;
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0001B010 File Offset: 0x00019210
		public bool IntersectsWith(RectangleF rect)
		{
			return rect.X < this.X + this.Width && this.X < rect.X + rect.Width && rect.Y < this.Y + this.Height && this.Y < rect.Y + rect.Height;
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0001B07C File Offset: 0x0001927C
		public static RectangleF Union(RectangleF a, RectangleF b)
		{
			float num = Math.Min(a.X, b.X);
			float num2 = Math.Max(a.X + a.Width, b.X + b.Width);
			float num3 = Math.Min(a.Y, b.Y);
			float num4 = Math.Max(a.Y + a.Height, b.Y + b.Height);
			return new RectangleF(num, num3, num2 - num, num4 - num3);
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0001B106 File Offset: 0x00019306
		public void Offset(PointF pos)
		{
			this.Offset(pos.X, pos.Y);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0001B11C File Offset: 0x0001931C
		public void Offset(float x, float y)
		{
			this.X += x;
			this.Y += y;
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0001B13A File Offset: 0x0001933A
		internal GPRECTF ToGPRECTF()
		{
			return new GPRECTF(this.X, this.Y, this.Width, this.Height);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0001B159 File Offset: 0x00019359
		public static implicit operator RectangleF(Rectangle r)
		{
			return new RectangleF((float)r.X, (float)r.Y, (float)r.Width, (float)r.Height);
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0001B180 File Offset: 0x00019380
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{X=",
				this.X.ToString(CultureInfo.CurrentCulture),
				",Y=",
				this.Y.ToString(CultureInfo.CurrentCulture),
				",Width=",
				this.Width.ToString(CultureInfo.CurrentCulture),
				",Height=",
				this.Height.ToString(CultureInfo.CurrentCulture),
				"}"
			});
		}

		// Token: 0x04000570 RID: 1392
		public static readonly RectangleF Empty;

		// Token: 0x04000571 RID: 1393
		private float x;

		// Token: 0x04000572 RID: 1394
		private float y;

		// Token: 0x04000573 RID: 1395
		private float width;

		// Token: 0x04000574 RID: 1396
		private float height;
	}
}
