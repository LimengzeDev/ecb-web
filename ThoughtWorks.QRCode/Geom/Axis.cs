using System;
using ThoughtWorks.QRCode.Codec.Reader;

namespace ThoughtWorks.QRCode.Geom
{
	// Token: 0x0200001D RID: 29
	public class Axis
	{
		// Token: 0x17000116 RID: 278
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x0000D8E4 File Offset: 0x0000C8E4
		public virtual Point Origin
		{
			set
			{
				this.origin = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x0000D8EE File Offset: 0x0000C8EE
		public virtual int ModulePitch
		{
			set
			{
				this.modulePitch = value;
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000D8F8 File Offset: 0x0000C8F8
		public Axis(int[] angle, int modulePitch)
		{
			this.sin = angle[0];
			this.cos = angle[1];
			this.modulePitch = modulePitch;
			this.origin = new Point();
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000D928 File Offset: 0x0000C928
		public virtual Point translate(Point offset)
		{
			int x = offset.X;
			int y = offset.Y;
			return this.translate(x, y);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000D950 File Offset: 0x0000C950
		public virtual Point translate(Point origin, Point offset)
		{
			this.Origin = origin;
			int x = offset.X;
			int y = offset.Y;
			return this.translate(x, y);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000D980 File Offset: 0x0000C980
		public virtual Point translate(Point origin, int moveX, int moveY)
		{
			this.Origin = origin;
			return this.translate(moveX, moveY);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000D9A4 File Offset: 0x0000C9A4
		public virtual Point translate(Point origin, int modulePitch, int moveX, int moveY)
		{
			this.Origin = origin;
			this.modulePitch = modulePitch;
			return this.translate(moveX, moveY);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000D9D0 File Offset: 0x0000C9D0
		public virtual Point translate(int moveX, int moveY)
		{
			long num = (long)QRCodeImageReader.DECIMAL_POINT;
			Point point = new Point();
			int num2 = (moveX == 0) ? 0 : (this.modulePitch * moveX >> (int)num);
			int num3 = (moveY == 0) ? 0 : (this.modulePitch * moveY >> (int)num);
			point.translate(num2 * this.cos - num3 * this.sin >> (int)num, num2 * this.sin + num3 * this.cos >> (int)num);
			point.translate(this.origin.X, this.origin.Y);
			return point;
		}

		// Token: 0x04000066 RID: 102
		internal int sin;

		// Token: 0x04000067 RID: 103
		internal int cos;

		// Token: 0x04000068 RID: 104
		internal int modulePitch;

		// Token: 0x04000069 RID: 105
		internal Point origin;
	}
}
