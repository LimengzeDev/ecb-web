using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Drawing
{
	// Token: 0x02000042 RID: 66
	[ComVisible(true)]
	[TypeConverter(typeof(SizeFConverter))]
	[Serializable]
	public struct SizeF
	{
		// Token: 0x06000692 RID: 1682 RVA: 0x0001B219 File Offset: 0x00019419
		public SizeF(SizeF size)
		{
			this.width = size.width;
			this.height = size.height;
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0001B233 File Offset: 0x00019433
		public SizeF(PointF pt)
		{
			this.width = pt.X;
			this.height = pt.Y;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0001B24F File Offset: 0x0001944F
		public SizeF(float width, float height)
		{
			this.width = width;
			this.height = height;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0001B25F File Offset: 0x0001945F
		public static SizeF operator +(SizeF sz1, SizeF sz2)
		{
			return SizeF.Add(sz1, sz2);
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0001B268 File Offset: 0x00019468
		public static SizeF operator -(SizeF sz1, SizeF sz2)
		{
			return SizeF.Subtract(sz1, sz2);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0001B271 File Offset: 0x00019471
		public static bool operator ==(SizeF sz1, SizeF sz2)
		{
			return sz1.Width == sz2.Width && sz1.Height == sz2.Height;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0001B295 File Offset: 0x00019495
		public static bool operator !=(SizeF sz1, SizeF sz2)
		{
			return !(sz1 == sz2);
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0001B2A1 File Offset: 0x000194A1
		public static explicit operator PointF(SizeF size)
		{
			return new PointF(size.Width, size.Height);
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x0001B2B6 File Offset: 0x000194B6
		[Browsable(false)]
		public bool IsEmpty
		{
			get
			{
				return this.width == 0f && this.height == 0f;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x0001B2D4 File Offset: 0x000194D4
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x0001B2DC File Offset: 0x000194DC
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

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x0001B2E5 File Offset: 0x000194E5
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x0001B2ED File Offset: 0x000194ED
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

		// Token: 0x0600069F RID: 1695 RVA: 0x0001B2F6 File Offset: 0x000194F6
		public static SizeF Add(SizeF sz1, SizeF sz2)
		{
			return new SizeF(sz1.Width + sz2.Width, sz1.Height + sz2.Height);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0001B31B File Offset: 0x0001951B
		public static SizeF Subtract(SizeF sz1, SizeF sz2)
		{
			return new SizeF(sz1.Width - sz2.Width, sz1.Height - sz2.Height);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0001B340 File Offset: 0x00019540
		public override bool Equals(object obj)
		{
			if (!(obj is SizeF))
			{
				return false;
			}
			SizeF sizeF = (SizeF)obj;
			return sizeF.Width == this.Width && sizeF.Height == this.Height && sizeF.GetType().Equals(base.GetType());
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0001B39E File Offset: 0x0001959E
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0001B3B0 File Offset: 0x000195B0
		public PointF ToPointF()
		{
			return (PointF)this;
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0001B3BD File Offset: 0x000195BD
		public Size ToSize()
		{
			return Size.Truncate(this);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0001B3CC File Offset: 0x000195CC
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{Width=",
				this.width.ToString(CultureInfo.CurrentCulture),
				", Height=",
				this.height.ToString(CultureInfo.CurrentCulture),
				"}"
			});
		}

		// Token: 0x04000575 RID: 1397
		public static readonly SizeF Empty;

		// Token: 0x04000576 RID: 1398
		private float width;

		// Token: 0x04000577 RID: 1399
		private float height;
	}
}
