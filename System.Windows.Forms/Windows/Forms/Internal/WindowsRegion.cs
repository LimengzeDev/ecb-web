using System;
using System.Drawing;
using System.Internal;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.Internal
{
	// Token: 0x020004FE RID: 1278
	internal sealed class WindowsRegion : MarshalByRefObject, ICloneable, IDisposable
	{
		// Token: 0x06005413 RID: 21523 RVA: 0x000164EF File Offset: 0x000146EF
		private WindowsRegion()
		{
		}

		// Token: 0x06005414 RID: 21524 RVA: 0x0015F233 File Offset: 0x0015D433
		public WindowsRegion(Rectangle rect)
		{
			this.CreateRegion(rect);
		}

		// Token: 0x06005415 RID: 21525 RVA: 0x0015F242 File Offset: 0x0015D442
		public WindowsRegion(int x, int y, int width, int height)
		{
			this.CreateRegion(new Rectangle(x, y, width, height));
		}

		// Token: 0x06005416 RID: 21526 RVA: 0x0015F25C File Offset: 0x0015D45C
		public static WindowsRegion FromHregion(IntPtr hRegion, bool takeOwnership)
		{
			WindowsRegion windowsRegion = new WindowsRegion();
			if (hRegion != IntPtr.Zero)
			{
				windowsRegion.nativeHandle = hRegion;
				if (takeOwnership)
				{
					windowsRegion.ownHandle = true;
					System.Internal.HandleCollector.Add(hRegion, IntSafeNativeMethods.CommonHandles.GDI);
				}
			}
			return windowsRegion;
		}

		// Token: 0x06005417 RID: 21527 RVA: 0x0015F29A File Offset: 0x0015D49A
		public static WindowsRegion FromRegion(Region region, Graphics g)
		{
			if (region.IsInfinite(g))
			{
				return new WindowsRegion();
			}
			return WindowsRegion.FromHregion(region.GetHrgn(g), true);
		}

		// Token: 0x06005418 RID: 21528 RVA: 0x0015F2B8 File Offset: 0x0015D4B8
		public object Clone()
		{
			if (!this.IsInfinite)
			{
				return new WindowsRegion(this.ToRectangle());
			}
			return new WindowsRegion();
		}

		// Token: 0x06005419 RID: 21529 RVA: 0x0015F2D3 File Offset: 0x0015D4D3
		public IntNativeMethods.RegionFlags CombineRegion(WindowsRegion region1, WindowsRegion region2, RegionCombineMode mode)
		{
			return IntUnsafeNativeMethods.CombineRgn(new HandleRef(this, this.HRegion), new HandleRef(region1, region1.HRegion), new HandleRef(region2, region2.HRegion), mode);
		}

		// Token: 0x0600541A RID: 21530 RVA: 0x0015F2FF File Offset: 0x0015D4FF
		private void CreateRegion(Rectangle rect)
		{
			this.nativeHandle = IntSafeNativeMethods.CreateRectRgn(rect.X, rect.Y, rect.X + rect.Width, rect.Y + rect.Height);
			this.ownHandle = true;
		}

		// Token: 0x0600541B RID: 21531 RVA: 0x0015F33F File Offset: 0x0015D53F
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x0600541C RID: 21532 RVA: 0x0015F348 File Offset: 0x0015D548
		public void Dispose(bool disposing)
		{
			if (this.nativeHandle != IntPtr.Zero)
			{
				if (this.ownHandle)
				{
					IntUnsafeNativeMethods.DeleteObject(new HandleRef(this, this.nativeHandle));
				}
				this.nativeHandle = IntPtr.Zero;
				if (disposing)
				{
					GC.SuppressFinalize(this);
				}
			}
		}

		// Token: 0x0600541D RID: 21533 RVA: 0x0015F398 File Offset: 0x0015D598
		~WindowsRegion()
		{
			this.Dispose(false);
		}

		// Token: 0x1700144A RID: 5194
		// (get) Token: 0x0600541E RID: 21534 RVA: 0x0015F3C8 File Offset: 0x0015D5C8
		public IntPtr HRegion
		{
			get
			{
				return this.nativeHandle;
			}
		}

		// Token: 0x1700144B RID: 5195
		// (get) Token: 0x0600541F RID: 21535 RVA: 0x0015F3D0 File Offset: 0x0015D5D0
		public bool IsInfinite
		{
			get
			{
				return this.nativeHandle == IntPtr.Zero;
			}
		}

		// Token: 0x06005420 RID: 21536 RVA: 0x0015F3E4 File Offset: 0x0015D5E4
		public Rectangle ToRectangle()
		{
			if (this.IsInfinite)
			{
				return new Rectangle(-2147483647, -2147483647, int.MaxValue, int.MaxValue);
			}
			IntNativeMethods.RECT rect = default(IntNativeMethods.RECT);
			IntUnsafeNativeMethods.GetRgnBox(new HandleRef(this, this.nativeHandle), ref rect);
			return new Rectangle(new Point(rect.left, rect.top), rect.Size);
		}

		// Token: 0x0400362E RID: 13870
		private IntPtr nativeHandle;

		// Token: 0x0400362F RID: 13871
		private bool ownHandle;
	}
}
