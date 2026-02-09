using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020003A0 RID: 928
	internal class CachedItemHdcInfo : IDisposable
	{
		// Token: 0x06003BF1 RID: 15345 RVA: 0x00109C9A File Offset: 0x00107E9A
		internal CachedItemHdcInfo()
		{
		}

		// Token: 0x06003BF2 RID: 15346 RVA: 0x00109CC4 File Offset: 0x00107EC4
		~CachedItemHdcInfo()
		{
			this.Dispose();
		}

		// Token: 0x06003BF3 RID: 15347 RVA: 0x00109CF0 File Offset: 0x00107EF0
		public HandleRef GetCachedItemDC(HandleRef toolStripHDC, Size bitmapSize)
		{
			if (this.cachedHDCSize.Width < bitmapSize.Width || this.cachedHDCSize.Height < bitmapSize.Height)
			{
				if (this.cachedItemHDC.Handle == IntPtr.Zero)
				{
					IntPtr handle = UnsafeNativeMethods.CreateCompatibleDC(toolStripHDC);
					this.cachedItemHDC = new HandleRef(this, handle);
				}
				this.cachedItemBitmap = new HandleRef(this, SafeNativeMethods.CreateCompatibleBitmap(toolStripHDC, bitmapSize.Width, bitmapSize.Height));
				IntPtr intPtr = SafeNativeMethods.SelectObject(this.cachedItemHDC, this.cachedItemBitmap);
				if (intPtr != IntPtr.Zero)
				{
					SafeNativeMethods.ExternalDeleteObject(new HandleRef(null, intPtr));
					intPtr = IntPtr.Zero;
				}
				this.cachedHDCSize = bitmapSize;
			}
			return this.cachedItemHDC;
		}

		// Token: 0x06003BF4 RID: 15348 RVA: 0x00109DB4 File Offset: 0x00107FB4
		private void DeleteCachedItemHDC()
		{
			if (this.cachedItemHDC.Handle != IntPtr.Zero)
			{
				if (this.cachedItemBitmap.Handle != IntPtr.Zero)
				{
					SafeNativeMethods.DeleteObject(this.cachedItemBitmap);
					this.cachedItemBitmap = NativeMethods.NullHandleRef;
				}
				UnsafeNativeMethods.DeleteCompatibleDC(this.cachedItemHDC);
			}
			this.cachedItemHDC = NativeMethods.NullHandleRef;
			this.cachedItemBitmap = NativeMethods.NullHandleRef;
			this.cachedHDCSize = Size.Empty;
		}

		// Token: 0x06003BF5 RID: 15349 RVA: 0x00109E33 File Offset: 0x00108033
		public void Dispose()
		{
			this.DeleteCachedItemHDC();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04002389 RID: 9097
		private HandleRef cachedItemHDC = NativeMethods.NullHandleRef;

		// Token: 0x0400238A RID: 9098
		private Size cachedHDCSize = Size.Empty;

		// Token: 0x0400238B RID: 9099
		private HandleRef cachedItemBitmap = NativeMethods.NullHandleRef;
	}
}
