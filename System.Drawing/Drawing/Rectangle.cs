using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Drawing
{
	// Token: 0x0200002C RID: 44
	[TypeConverter(typeof(RectangleConverter))]
	[ComVisible(true)]
	[Serializable]
	public struct Rectangle
	{
		// Token: 0x0600046F RID: 1135 RVA: 0x0001554A File Offset: 0x0001374A
		public Rectangle(int x, int y, int width, int height)
		{
			this.x = x;
			this.y = y;
			this.width = width;
			this.height = height;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00015569 File Offset: 0x00013769
		public Rectangle(Point location, Size size)
		{
			this.x = location.X;
			this.y = location.Y;
			this.width = size.Width;
			this.height = size.Height;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0001559F File Offset: 0x0001379F
		public static Rectangle FromLTRB(int left, int top, int right, int bottom)
		{
			return new Rectangle(left, top, right - left, bottom - top);
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x000155AE File Offset: 0x000137AE
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x000155C1 File Offset: 0x000137C1
		[Browsable(false)]
		public Point Location
		{
			get
			{
				return new Point(this.X, this.Y);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x000155DD File Offset: 0x000137DD
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x000155F0 File Offset: 0x000137F0
		[Browsable(false)]
		public Size Size
		{
			get
			{
				return new Size(this.Width, this.Height);
			}
			set
			{
				this.Width = value.Width;
				this.Height = value.Height;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0001560C File Offset: 0x0001380C
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x00015614 File Offset: 0x00013814
		public int X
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

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x0001561D File Offset: 0x0001381D
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x00015625 File Offset: 0x00013825
		public int Y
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

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x0001562E File Offset: 0x0001382E
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x00015636 File Offset: 0x00013836
		public int Width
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

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0001563F File Offset: 0x0001383F
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x00015647 File Offset: 0x00013847
		public int Height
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

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00015650 File Offset: 0x00013850
		[Browsable(false)]
		public int Left
		{
			get
			{
				return this.X;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x00015658 File Offset: 0x00013858
		[Browsable(false)]
		public int Top
		{
			get
			{
				return this.Y;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00015660 File Offset: 0x00013860
		[Browsable(false)]
		public int Right
		{
			get
			{
				return this.X + this.Width;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0001566F File Offset: 0x0001386F
		[Browsable(false)]
		public int Bottom
		{
			get
			{
				return this.Y + this.Height;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x0001567E File Offset: 0x0001387E
		[Browsable(false)]
		public bool IsEmpty
		{
			get
			{
				return this.height == 0 && this.width == 0 && this.x == 0 && this.y == 0;
			}
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x000156A4 File Offset: 0x000138A4
		public override bool Equals(object obj)
		{
			if (!(obj is Rectangle))
			{
				return false;
			}
			Rectangle rectangle = (Rectangle)obj;
			return rectangle.X == this.X && rectangle.Y == this.Y && rectangle.Width == this.Width && rectangle.Height == this.Height;
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00015700 File Offset: 0x00013900
		public static bool operator ==(Rectangle left, Rectangle right)
		{
			return left.X == right.X && left.Y == right.Y && left.Width == right.Width && left.Height == right.Height;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0001574F File Offset: 0x0001394F
		public static bool operator !=(Rectangle left, Rectangle right)
		{
			return !(left == right);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0001575B File Offset: 0x0001395B
		public static Rectangle Ceiling(RectangleF value)
		{
			return new Rectangle((int)Math.Ceiling((double)value.X), (int)Math.Ceiling((double)value.Y), (int)Math.Ceiling((double)value.Width), (int)Math.Ceiling((double)value.Height));
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0001579A File Offset: 0x0001399A
		public static Rectangle Truncate(RectangleF value)
		{
			return new Rectangle((int)value.X, (int)value.Y, (int)value.Width, (int)value.Height);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x000157C1 File Offset: 0x000139C1
		public static Rectangle Round(RectangleF value)
		{
			return new Rectangle((int)Math.Round((double)value.X), (int)Math.Round((double)value.Y), (int)Math.Round((double)value.Width), (int)Math.Round((double)value.Height));
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00015800 File Offset: 0x00013A00
		public bool Contains(int x, int y)
		{
			return this.X <= x && x < this.X + this.Width && this.Y <= y && y < this.Y + this.Height;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00015836 File Offset: 0x00013A36
		public bool Contains(Point pt)
		{
			return this.Contains(pt.X, pt.Y);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001584C File Offset: 0x00013A4C
		public bool Contains(Rectangle rect)
		{
			return this.X <= rect.X && rect.X + rect.Width <= this.X + this.Width && this.Y <= rect.Y && rect.Y + rect.Height <= this.Y + this.Height;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x000158B8 File Offset: 0x00013AB8
		public override int GetHashCode()
		{
			return this.X ^ (this.Y << 13 | (int)((uint)this.Y >> 19)) ^ (this.Width << 26 | (int)((uint)this.Width >> 6)) ^ (this.Height << 7 | (int)((uint)this.Height >> 25));
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00015905 File Offset: 0x00013B05
		public void Inflate(int width, int height)
		{
			this.X -= width;
			this.Y -= height;
			this.Width += 2 * width;
			this.Height += 2 * height;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00015943 File Offset: 0x00013B43
		public void Inflate(Size size)
		{
			this.Inflate(size.Width, size.Height);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0001595C File Offset: 0x00013B5C
		public static Rectangle Inflate(Rectangle rect, int x, int y)
		{
			Rectangle result = rect;
			result.Inflate(x, y);
			return result;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00015978 File Offset: 0x00013B78
		public void Intersect(Rectangle rect)
		{
			Rectangle rectangle = Rectangle.Intersect(rect, this);
			this.X = rectangle.X;
			this.Y = rectangle.Y;
			this.Width = rectangle.Width;
			this.Height = rectangle.Height;
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x000159C8 File Offset: 0x00013BC8
		public static Rectangle Intersect(Rectangle a, Rectangle b)
		{
			int num = Math.Max(a.X, b.X);
			int num2 = Math.Min(a.X + a.Width, b.X + b.Width);
			int num3 = Math.Max(a.Y, b.Y);
			int num4 = Math.Min(a.Y + a.Height, b.Y + b.Height);
			if (num2 >= num && num4 >= num3)
			{
				return new Rectangle(num, num3, num2 - num, num4 - num3);
			}
			return Rectangle.Empty;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00015A60 File Offset: 0x00013C60
		public bool IntersectsWith(Rectangle rect)
		{
			return rect.X < this.X + this.Width && this.X < rect.X + rect.Width && rect.Y < this.Y + this.Height && this.Y < rect.Y + rect.Height;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00015ACC File Offset: 0x00013CCC
		public static Rectangle Union(Rectangle a, Rectangle b)
		{
			int num = Math.Min(a.X, b.X);
			int num2 = Math.Max(a.X + a.Width, b.X + b.Width);
			int num3 = Math.Min(a.Y, b.Y);
			int num4 = Math.Max(a.Y + a.Height, b.Y + b.Height);
			return new Rectangle(num, num3, num2 - num, num4 - num3);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00015B56 File Offset: 0x00013D56
		public void Offset(Point pos)
		{
			this.Offset(pos.X, pos.Y);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00015B6C File Offset: 0x00013D6C
		public void Offset(int x, int y)
		{
			this.X += x;
			this.Y += y;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00015B8C File Offset: 0x00013D8C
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

		// Token: 0x040002FF RID: 767
		public static readonly Rectangle Empty;

		// Token: 0x04000300 RID: 768
		private int x;

		// Token: 0x04000301 RID: 769
		private int y;

		// Token: 0x04000302 RID: 770
		private int width;

		// Token: 0x04000303 RID: 771
		private int height;
	}
}
