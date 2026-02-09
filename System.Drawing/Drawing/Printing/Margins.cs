using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.Serialization;

namespace System.Drawing.Printing
{
	// Token: 0x02000055 RID: 85
	[TypeConverter(typeof(MarginsConverter))]
	[Serializable]
	public class Margins : ICloneable
	{
		// Token: 0x0600070C RID: 1804 RVA: 0x0001CA94 File Offset: 0x0001AC94
		public Margins() : this(100, 100, 100, 100)
		{
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0001CAA4 File Offset: 0x0001ACA4
		public Margins(int left, int right, int top, int bottom)
		{
			this.CheckMargin(left, "left");
			this.CheckMargin(right, "right");
			this.CheckMargin(top, "top");
			this.CheckMargin(bottom, "bottom");
			this.left = left;
			this.right = right;
			this.top = top;
			this.bottom = bottom;
			this.doubleLeft = (double)left;
			this.doubleRight = (double)right;
			this.doubleTop = (double)top;
			this.doubleBottom = (double)bottom;
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x0001CB26 File Offset: 0x0001AD26
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x0001CB2E File Offset: 0x0001AD2E
		public int Left
		{
			get
			{
				return this.left;
			}
			set
			{
				this.CheckMargin(value, "Left");
				this.left = value;
				this.doubleLeft = (double)value;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x0001CB4B File Offset: 0x0001AD4B
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x0001CB53 File Offset: 0x0001AD53
		public int Right
		{
			get
			{
				return this.right;
			}
			set
			{
				this.CheckMargin(value, "Right");
				this.right = value;
				this.doubleRight = (double)value;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x0001CB70 File Offset: 0x0001AD70
		// (set) Token: 0x06000713 RID: 1811 RVA: 0x0001CB78 File Offset: 0x0001AD78
		public int Top
		{
			get
			{
				return this.top;
			}
			set
			{
				this.CheckMargin(value, "Top");
				this.top = value;
				this.doubleTop = (double)value;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x0001CB95 File Offset: 0x0001AD95
		// (set) Token: 0x06000715 RID: 1813 RVA: 0x0001CB9D File Offset: 0x0001AD9D
		public int Bottom
		{
			get
			{
				return this.bottom;
			}
			set
			{
				this.CheckMargin(value, "Bottom");
				this.bottom = value;
				this.doubleBottom = (double)value;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x0001CBBA File Offset: 0x0001ADBA
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x0001CBC2 File Offset: 0x0001ADC2
		internal double DoubleLeft
		{
			get
			{
				return this.doubleLeft;
			}
			set
			{
				this.Left = (int)Math.Round(value);
				this.doubleLeft = value;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x0001CBD8 File Offset: 0x0001ADD8
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x0001CBE0 File Offset: 0x0001ADE0
		internal double DoubleRight
		{
			get
			{
				return this.doubleRight;
			}
			set
			{
				this.Right = (int)Math.Round(value);
				this.doubleRight = value;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x0001CBF6 File Offset: 0x0001ADF6
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x0001CBFE File Offset: 0x0001ADFE
		internal double DoubleTop
		{
			get
			{
				return this.doubleTop;
			}
			set
			{
				this.Top = (int)Math.Round(value);
				this.doubleTop = value;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x0001CC14 File Offset: 0x0001AE14
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x0001CC1C File Offset: 0x0001AE1C
		internal double DoubleBottom
		{
			get
			{
				return this.doubleBottom;
			}
			set
			{
				this.Bottom = (int)Math.Round(value);
				this.doubleBottom = value;
			}
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x0001CC34 File Offset: 0x0001AE34
		[OnDeserialized]
		private void OnDeserializedMethod(StreamingContext context)
		{
			if (this.doubleLeft == 0.0 && this.left != 0)
			{
				this.doubleLeft = (double)this.left;
			}
			if (this.doubleRight == 0.0 && this.right != 0)
			{
				this.doubleRight = (double)this.right;
			}
			if (this.doubleTop == 0.0 && this.top != 0)
			{
				this.doubleTop = (double)this.top;
			}
			if (this.doubleBottom == 0.0 && this.bottom != 0)
			{
				this.doubleBottom = (double)this.bottom;
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0001CCD9 File Offset: 0x0001AED9
		private void CheckMargin(int margin, string name)
		{
			if (margin < 0)
			{
				throw new ArgumentException(SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					name,
					margin,
					"0"
				}));
			}
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0001CD0A File Offset: 0x0001AF0A
		public object Clone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0001CD14 File Offset: 0x0001AF14
		public override bool Equals(object obj)
		{
			Margins margins = obj as Margins;
			return margins == this || (!(margins == null) && (margins.Left == this.Left && margins.Right == this.Right && margins.Top == this.Top) && margins.Bottom == this.Bottom);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0001CD78 File Offset: 0x0001AF78
		public override int GetHashCode()
		{
			uint num = (uint)this.Left;
			uint num2 = (uint)this.Right;
			uint num3 = (uint)this.Top;
			uint num4 = (uint)this.Bottom;
			return (int)(num ^ (num2 << 13 | num2 >> 19) ^ (num3 << 26 | num3 >> 6) ^ (num4 << 7 | num4 >> 25));
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0001CDC4 File Offset: 0x0001AFC4
		public static bool operator ==(Margins m1, Margins m2)
		{
			return m1 == null == (m2 == null) && (m1 == null || (m1.Left == m2.Left && m1.Top == m2.Top && m1.Right == m2.Right && m1.Bottom == m2.Bottom));
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0001CE1C File Offset: 0x0001B01C
		public static bool operator !=(Margins m1, Margins m2)
		{
			return !(m1 == m2);
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0001CE28 File Offset: 0x0001B028
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"[Margins Left=",
				this.Left.ToString(CultureInfo.InvariantCulture),
				" Right=",
				this.Right.ToString(CultureInfo.InvariantCulture),
				" Top=",
				this.Top.ToString(CultureInfo.InvariantCulture),
				" Bottom=",
				this.Bottom.ToString(CultureInfo.InvariantCulture),
				"]"
			});
		}

		// Token: 0x0400060C RID: 1548
		private int left;

		// Token: 0x0400060D RID: 1549
		private int right;

		// Token: 0x0400060E RID: 1550
		private int top;

		// Token: 0x0400060F RID: 1551
		private int bottom;

		// Token: 0x04000610 RID: 1552
		[OptionalField]
		private double doubleLeft;

		// Token: 0x04000611 RID: 1553
		[OptionalField]
		private double doubleRight;

		// Token: 0x04000612 RID: 1554
		[OptionalField]
		private double doubleTop;

		// Token: 0x04000613 RID: 1555
		[OptionalField]
		private double doubleBottom;
	}
}
