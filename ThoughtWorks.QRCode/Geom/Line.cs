using System;
using ThoughtWorks.QRCode.Codec.Util;

namespace ThoughtWorks.QRCode.Geom
{
	// Token: 0x0200000E RID: 14
	public class Line
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00006B18 File Offset: 0x00005B18
		public virtual bool Horizontal
		{
			get
			{
				return this.y1 == this.y2;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00006B44 File Offset: 0x00005B44
		public virtual bool Vertical
		{
			get
			{
				return this.x1 == this.x2;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00006B70 File Offset: 0x00005B70
		public virtual Point Center
		{
			get
			{
				int x = (this.x1 + this.x2) / 2;
				int y = (this.y1 + this.y2) / 2;
				return new Point(x, y);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00006BAC File Offset: 0x00005BAC
		public virtual int Length
		{
			get
			{
				int num = Math.Abs(this.x2 - this.x1);
				int num2 = Math.Abs(this.y2 - this.y1);
				return QRCodeUtility.sqrt(num * num + num2 * num2);
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00006BF4 File Offset: 0x00005BF4
		public Line()
		{
			this.x1 = (this.y1 = (this.x2 = (this.y2 = 0)));
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00006C2C File Offset: 0x00005C2C
		public Line(int x1, int y1, int x2, int y2)
		{
			this.x1 = x1;
			this.y1 = y1;
			this.x2 = x2;
			this.y2 = y2;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00006C54 File Offset: 0x00005C54
		public Line(Point p1, Point p2)
		{
			this.x1 = p1.X;
			this.y1 = p1.Y;
			this.x2 = p2.X;
			this.y2 = p2.Y;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00006C90 File Offset: 0x00005C90
		public virtual Point getP1()
		{
			return new Point(this.x1, this.y1);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00006CB4 File Offset: 0x00005CB4
		public virtual Point getP2()
		{
			return new Point(this.x2, this.y2);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00006CD7 File Offset: 0x00005CD7
		public virtual void setLine(int x1, int y1, int x2, int y2)
		{
			this.x1 = x1;
			this.y1 = y1;
			this.x2 = x2;
			this.y2 = y2;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00006CF7 File Offset: 0x00005CF7
		public virtual void setP1(Point p1)
		{
			this.x1 = p1.X;
			this.y1 = p1.Y;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00006D12 File Offset: 0x00005D12
		public virtual void setP1(int x1, int y1)
		{
			this.x1 = x1;
			this.y1 = y1;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00006D23 File Offset: 0x00005D23
		public virtual void setP2(Point p2)
		{
			this.x2 = p2.X;
			this.y2 = p2.Y;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00006D3E File Offset: 0x00005D3E
		public virtual void setP2(int x2, int y2)
		{
			this.x2 = x2;
			this.y2 = y2;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00006D4F File Offset: 0x00005D4F
		public virtual void translate(int dx, int dy)
		{
			this.x1 += dx;
			this.y1 += dy;
			this.x2 += dx;
			this.y2 += dy;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00006D8C File Offset: 0x00005D8C
		public static bool isNeighbor(Line line1, Line line2)
		{
			return Math.Abs(line1.getP1().X - line2.getP1().X) < 2 && Math.Abs(line1.getP1().Y - line2.getP1().Y) < 2 && Math.Abs(line1.getP2().X - line2.getP2().X) < 2 && Math.Abs(line1.getP2().Y - line2.getP2().Y) < 2;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00006E2C File Offset: 0x00005E2C
		public static bool isCross(Line line1, Line line2)
		{
			if (line1.Horizontal && line2.Vertical)
			{
				if (line1.getP1().Y > line2.getP1().Y && line1.getP1().Y < line2.getP2().Y && line2.getP1().X > line1.getP1().X && line2.getP1().X < line1.getP2().X)
				{
					return true;
				}
			}
			else if (line1.Vertical && line2.Horizontal)
			{
				if (line1.getP1().X > line2.getP1().X && line1.getP1().X < line2.getP2().X && line2.getP1().Y > line1.getP1().Y && line2.getP1().Y < line1.getP2().Y)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00006F58 File Offset: 0x00005F58
		public static Line getLongest(Line[] lines)
		{
			Line line = new Line();
			for (int i = 0; i < lines.Length; i++)
			{
				if (lines[i].Length > line.Length)
				{
					line = lines[i];
				}
			}
			return line;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00006FA4 File Offset: 0x00005FA4
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"(",
				Convert.ToString(this.x1),
				",",
				Convert.ToString(this.y1),
				")-(",
				Convert.ToString(this.x2),
				",",
				Convert.ToString(this.y2),
				")"
			});
		}

		// Token: 0x0400002D RID: 45
		internal int x1;

		// Token: 0x0400002E RID: 46
		internal int y1;

		// Token: 0x0400002F RID: 47
		internal int x2;

		// Token: 0x04000030 RID: 48
		internal int y2;
	}
}
