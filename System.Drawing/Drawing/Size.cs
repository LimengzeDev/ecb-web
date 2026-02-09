using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Drawing
{
	// Token: 0x02000030 RID: 48
	[TypeConverter(typeof(SizeConverter))]
	[ComVisible(true)]
	[Serializable]
	public struct Size
	{
		// Token: 0x060004DD RID: 1245 RVA: 0x00016D64 File Offset: 0x00014F64
		public Size(Point pt)
		{
			this.width = pt.X;
			this.height = pt.Y;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00016D80 File Offset: 0x00014F80
		public Size(int width, int height)
		{
			this.width = width;
			this.height = height;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00016D90 File Offset: 0x00014F90
		public static implicit operator SizeF(Size p)
		{
			return new SizeF((float)p.Width, (float)p.Height);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00016DA7 File Offset: 0x00014FA7
		public static Size operator +(Size sz1, Size sz2)
		{
			return Size.Add(sz1, sz2);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00016DB0 File Offset: 0x00014FB0
		public static Size operator -(Size sz1, Size sz2)
		{
			return Size.Subtract(sz1, sz2);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00016DB9 File Offset: 0x00014FB9
		public static bool operator ==(Size sz1, Size sz2)
		{
			return sz1.Width == sz2.Width && sz1.Height == sz2.Height;
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00016DDD File Offset: 0x00014FDD
		public static bool operator !=(Size sz1, Size sz2)
		{
			return !(sz1 == sz2);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00016DE9 File Offset: 0x00014FE9
		public static explicit operator Point(Size size)
		{
			return new Point(size.Width, size.Height);
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x00016DFE File Offset: 0x00014FFE
		[Browsable(false)]
		public bool IsEmpty
		{
			get
			{
				return this.width == 0 && this.height == 0;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00016E13 File Offset: 0x00015013
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00016E1B File Offset: 0x0001501B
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

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00016E24 File Offset: 0x00015024
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00016E2C File Offset: 0x0001502C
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

		// Token: 0x060004EA RID: 1258 RVA: 0x00016E35 File Offset: 0x00015035
		public static Size Add(Size sz1, Size sz2)
		{
			return new Size(sz1.Width + sz2.Width, sz1.Height + sz2.Height);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00016E5A File Offset: 0x0001505A
		public static Size Ceiling(SizeF value)
		{
			return new Size((int)Math.Ceiling((double)value.Width), (int)Math.Ceiling((double)value.Height));
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00016E7D File Offset: 0x0001507D
		public static Size Subtract(Size sz1, Size sz2)
		{
			return new Size(sz1.Width - sz2.Width, sz1.Height - sz2.Height);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00016EA2 File Offset: 0x000150A2
		public static Size Truncate(SizeF value)
		{
			return new Size((int)value.Width, (int)value.Height);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00016EB9 File Offset: 0x000150B9
		public static Size Round(SizeF value)
		{
			return new Size((int)Math.Round((double)value.Width), (int)Math.Round((double)value.Height));
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00016EDC File Offset: 0x000150DC
		public override bool Equals(object obj)
		{
			if (!(obj is Size))
			{
				return false;
			}
			Size size = (Size)obj;
			return size.width == this.width && size.height == this.height;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00016F18 File Offset: 0x00015118
		public override int GetHashCode()
		{
			return this.width ^ this.height;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00016F28 File Offset: 0x00015128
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

		// Token: 0x04000316 RID: 790
		public static readonly Size Empty;

		// Token: 0x04000317 RID: 791
		private int width;

		// Token: 0x04000318 RID: 792
		private int height;
	}
}
