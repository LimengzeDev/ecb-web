using System;
using System.Drawing;

namespace System.Windows.Forms.Internal
{
	// Token: 0x020004F7 RID: 1271
	internal abstract class WindowsBrush : MarshalByRefObject, ICloneable, IDisposable
	{
		// Token: 0x060053AC RID: 21420
		public abstract object Clone();

		// Token: 0x060053AD RID: 21421
		protected abstract void CreateBrush();

		// Token: 0x060053AE RID: 21422 RVA: 0x0015DA3E File Offset: 0x0015BC3E
		public WindowsBrush(DeviceContext dc)
		{
			this.dc = dc;
		}

		// Token: 0x060053AF RID: 21423 RVA: 0x0015DA58 File Offset: 0x0015BC58
		public WindowsBrush(DeviceContext dc, Color color)
		{
			this.dc = dc;
			this.color = color;
		}

		// Token: 0x060053B0 RID: 21424 RVA: 0x0015DA7C File Offset: 0x0015BC7C
		~WindowsBrush()
		{
			this.Dispose(false);
		}

		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x060053B1 RID: 21425 RVA: 0x0015DAAC File Offset: 0x0015BCAC
		protected DeviceContext DC
		{
			get
			{
				return this.dc;
			}
		}

		// Token: 0x060053B2 RID: 21426 RVA: 0x0015DAB4 File Offset: 0x0015BCB4
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060053B3 RID: 21427 RVA: 0x0015DAC0 File Offset: 0x0015BCC0
		protected virtual void Dispose(bool disposing)
		{
			if (this.dc != null && this.nativeHandle != IntPtr.Zero)
			{
				this.dc.DeleteObject(this.nativeHandle, GdiObjectType.Brush);
				this.nativeHandle = IntPtr.Zero;
			}
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x060053B4 RID: 21428 RVA: 0x0015DB0D File Offset: 0x0015BD0D
		public Color Color
		{
			get
			{
				return this.color;
			}
		}

		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x060053B5 RID: 21429 RVA: 0x0015DB15 File Offset: 0x0015BD15
		// (set) Token: 0x060053B6 RID: 21430 RVA: 0x0015DB35 File Offset: 0x0015BD35
		protected IntPtr NativeHandle
		{
			get
			{
				if (this.nativeHandle == IntPtr.Zero)
				{
					this.CreateBrush();
				}
				return this.nativeHandle;
			}
			set
			{
				this.nativeHandle = value;
			}
		}

		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x060053B7 RID: 21431 RVA: 0x0015DB3E File Offset: 0x0015BD3E
		public IntPtr HBrush
		{
			get
			{
				return this.NativeHandle;
			}
		}

		// Token: 0x040035EF RID: 13807
		private DeviceContext dc;

		// Token: 0x040035F0 RID: 13808
		private IntPtr nativeHandle;

		// Token: 0x040035F1 RID: 13809
		private Color color = Color.White;
	}
}
