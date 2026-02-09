using System;
using System.Runtime.InteropServices;

namespace System.Drawing.Imaging
{
	// Token: 0x020000A7 RID: 167
	[StructLayout(LayoutKind.Sequential)]
	public sealed class MetafileHeader
	{
		// Token: 0x060009E4 RID: 2532 RVA: 0x00003800 File Offset: 0x00001A00
		internal MetafileHeader()
		{
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x060009E5 RID: 2533 RVA: 0x0002531B File Offset: 0x0002351B
		public MetafileType Type
		{
			get
			{
				if (!this.IsWmf())
				{
					return this.emf.type;
				}
				return this.wmf.type;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x0002533C File Offset: 0x0002353C
		public int MetafileSize
		{
			get
			{
				if (!this.IsWmf())
				{
					return this.emf.size;
				}
				return this.wmf.size;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x0002535D File Offset: 0x0002355D
		public int Version
		{
			get
			{
				if (!this.IsWmf())
				{
					return this.emf.version;
				}
				return this.wmf.version;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x0002537E File Offset: 0x0002357E
		public float DpiX
		{
			get
			{
				if (!this.IsWmf())
				{
					return this.emf.dpiX;
				}
				return this.wmf.dpiX;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x0002539F File Offset: 0x0002359F
		public float DpiY
		{
			get
			{
				if (!this.IsWmf())
				{
					return this.emf.dpiY;
				}
				return this.wmf.dpiY;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x000253C0 File Offset: 0x000235C0
		public Rectangle Bounds
		{
			get
			{
				if (!this.IsWmf())
				{
					return new Rectangle(this.emf.X, this.emf.Y, this.emf.Width, this.emf.Height);
				}
				return new Rectangle(this.wmf.X, this.wmf.Y, this.wmf.Width, this.wmf.Height);
			}
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00025438 File Offset: 0x00023638
		public bool IsWmf()
		{
			if (this.wmf == null && this.emf == null)
			{
				throw SafeNativeMethods.Gdip.StatusException(2);
			}
			return this.wmf != null && (this.wmf.type == MetafileType.Wmf || this.wmf.type == MetafileType.WmfPlaceable);
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00025478 File Offset: 0x00023678
		public bool IsWmfPlaceable()
		{
			if (this.wmf == null && this.emf == null)
			{
				throw SafeNativeMethods.Gdip.StatusException(2);
			}
			return this.wmf != null && this.wmf.type == MetafileType.WmfPlaceable;
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x000254A9 File Offset: 0x000236A9
		public bool IsEmf()
		{
			if (this.wmf == null && this.emf == null)
			{
				throw SafeNativeMethods.Gdip.StatusException(2);
			}
			return this.emf != null && this.emf.type == MetafileType.Emf;
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x000254DA File Offset: 0x000236DA
		public bool IsEmfOrEmfPlus()
		{
			if (this.wmf == null && this.emf == null)
			{
				throw SafeNativeMethods.Gdip.StatusException(2);
			}
			return this.emf != null && this.emf.type >= MetafileType.Emf;
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x0002550E File Offset: 0x0002370E
		public bool IsEmfPlus()
		{
			if (this.wmf == null && this.emf == null)
			{
				throw SafeNativeMethods.Gdip.StatusException(2);
			}
			return this.emf != null && this.emf.type >= MetafileType.EmfPlusOnly;
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00025542 File Offset: 0x00023742
		public bool IsEmfPlusDual()
		{
			if (this.wmf == null && this.emf == null)
			{
				throw SafeNativeMethods.Gdip.StatusException(2);
			}
			return this.emf != null && this.emf.type == MetafileType.EmfPlusDual;
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00025573 File Offset: 0x00023773
		public bool IsEmfPlusOnly()
		{
			if (this.wmf == null && this.emf == null)
			{
				throw SafeNativeMethods.Gdip.StatusException(2);
			}
			return this.emf != null && this.emf.type == MetafileType.EmfPlusOnly;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x000255A4 File Offset: 0x000237A4
		public bool IsDisplay()
		{
			return this.IsEmfPlus() && (this.emf.emfPlusFlags & EmfPlusFlags.Display) > (EmfPlusFlags)0;
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x000255C0 File Offset: 0x000237C0
		public MetaHeader WmfHeader
		{
			get
			{
				if (this.wmf == null)
				{
					throw SafeNativeMethods.Gdip.StatusException(2);
				}
				return this.wmf.WmfHeader;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x000255DC File Offset: 0x000237DC
		public int EmfPlusHeaderSize
		{
			get
			{
				if (this.wmf == null && this.emf == null)
				{
					throw SafeNativeMethods.Gdip.StatusException(2);
				}
				if (!this.IsWmf())
				{
					return this.emf.EmfPlusHeaderSize;
				}
				return this.wmf.EmfPlusHeaderSize;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x00025614 File Offset: 0x00023814
		public int LogicalDpiX
		{
			get
			{
				if (this.wmf == null && this.emf == null)
				{
					throw SafeNativeMethods.Gdip.StatusException(2);
				}
				if (!this.IsWmf())
				{
					return this.emf.LogicalDpiX;
				}
				return this.wmf.LogicalDpiX;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x0002564C File Offset: 0x0002384C
		public int LogicalDpiY
		{
			get
			{
				if (this.wmf == null && this.emf == null)
				{
					throw SafeNativeMethods.Gdip.StatusException(2);
				}
				if (!this.IsWmf())
				{
					return this.emf.LogicalDpiX;
				}
				return this.wmf.LogicalDpiY;
			}
		}

		// Token: 0x040008F5 RID: 2293
		internal MetafileHeaderWmf wmf;

		// Token: 0x040008F6 RID: 2294
		internal MetafileHeaderEmf emf;
	}
}
