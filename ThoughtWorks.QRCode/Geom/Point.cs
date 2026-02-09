using System;
using ThoughtWorks.QRCode.Codec.Util;

namespace ThoughtWorks.QRCode.Geom
{
	// Token: 0x02000025 RID: 37
	public class Point
	{
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0000F5A0 File Offset: 0x0000E5A0
		// (set) Token: 0x06000210 RID: 528 RVA: 0x0000F5B8 File Offset: 0x0000E5B8
		public virtual int X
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

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0000F5C4 File Offset: 0x0000E5C4
		// (set) Token: 0x06000212 RID: 530 RVA: 0x0000F5DC File Offset: 0x0000E5DC
		public virtual int Y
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

		// Token: 0x06000213 RID: 531 RVA: 0x0000F5E6 File Offset: 0x0000E5E6
		public Point()
		{
			this.x = 0;
			this.y = 0;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000F5FF File Offset: 0x0000E5FF
		public Point(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000F618 File Offset: 0x0000E618
		public virtual void translate(int dx, int dy)
		{
			this.x += dx;
			this.y += dy;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000F637 File Offset: 0x0000E637
		public virtual void set_Renamed(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000F648 File Offset: 0x0000E648
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"(",
				Convert.ToString(this.x),
				",",
				Convert.ToString(this.y),
				")"
			});
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000F69C File Offset: 0x0000E69C
		public static Point getCenter(Point p1, Point p2)
		{
			return new Point((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000F6D4 File Offset: 0x0000E6D4
		public bool equals(Point compare)
		{
			return this.x == compare.x && this.y == compare.y;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000F714 File Offset: 0x0000E714
		public virtual int distanceOf(Point other)
		{
			int num = other.X;
			int num2 = other.Y;
			return QRCodeUtility.sqrt((this.x - num) * (this.x - num) + (this.y - num2) * (this.y - num2));
		}

		// Token: 0x04000085 RID: 133
		public const int RIGHT = 1;

		// Token: 0x04000086 RID: 134
		public const int BOTTOM = 2;

		// Token: 0x04000087 RID: 135
		public const int LEFT = 4;

		// Token: 0x04000088 RID: 136
		public const int TOP = 8;

		// Token: 0x04000089 RID: 137
		internal int x;

		// Token: 0x0400008A RID: 138
		internal int y;
	}
}
