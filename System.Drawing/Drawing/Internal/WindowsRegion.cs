using System;
using System.Internal;
using System.Runtime.InteropServices;

namespace System.Drawing.Internal
{
	// Token: 0x020000DF RID: 223
	internal sealed class WindowsRegion : MarshalByRefObject, ICloneable, IDisposable
	{
		// Token: 0x06000BA1 RID: 2977 RVA: 0x000037F8 File Offset: 0x000019F8
		private WindowsRegion()
		{
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0002A810 File Offset: 0x00028A10
		public WindowsRegion(Rectangle rect)
		{
			this.CreateRegion(rect);
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0002A81F File Offset: 0x00028A1F
		public WindowsRegion(int x, int y, int width, int height)
		{
			this.CreateRegion(new Rectangle(x, y, width, height));
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0002A838 File Offset: 0x00028A38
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

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0002A876 File Offset: 0x00028A76
		public static WindowsRegion FromRegion(Region region, Graphics g)
		{
			if (region.IsInfinite(g))
			{
				return new WindowsRegion();
			}
			return WindowsRegion.FromHregion(region.GetHrgn(g), true);
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0002A894 File Offset: 0x00028A94
		public object Clone()
		{
			if (!this.IsInfinite)
			{
				return new WindowsRegion(this.ToRectangle());
			}
			return new WindowsRegion();
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0002A8AF File Offset: 0x00028AAF
		public IntNativeMethods.RegionFlags CombineRegion(WindowsRegion region1, WindowsRegion region2, RegionCombineMode mode)
		{
			return IntUnsafeNativeMethods.CombineRgn(new HandleRef(this, this.HRegion), new HandleRef(region1, region1.HRegion), new HandleRef(region2, region2.HRegion), mode);
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x0002A8DB File Offset: 0x00028ADB
		private void CreateRegion(Rectangle rect)
		{
			this.nativeHandle = IntSafeNativeMethods.CreateRectRgn(rect.X, rect.Y, rect.X + rect.Width, rect.Y + rect.Height);
			this.ownHandle = true;
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x0002A91B File Offset: 0x00028B1B
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0002A924 File Offset: 0x00028B24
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

		// Token: 0x06000BAB RID: 2987 RVA: 0x0002A974 File Offset: 0x00028B74
		~WindowsRegion()
		{
			this.Dispose(false);
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000BAC RID: 2988 RVA: 0x0002A9A4 File Offset: 0x00028BA4
		public IntPtr HRegion
		{
			get
			{
				return this.nativeHandle;
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x0002A9AC File Offset: 0x00028BAC
		public bool IsInfinite
		{
			get
			{
				return this.nativeHandle == IntPtr.Zero;
			}
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0002A9C0 File Offset: 0x00028BC0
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

		// Token: 0x04000A5B RID: 2651
		private IntPtr nativeHandle;

		// Token: 0x04000A5C RID: 2652
		private bool ownHandle;
	}
}
