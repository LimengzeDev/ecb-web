using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000307 RID: 775
	public class PaintEventArgs : EventArgs, IDisposable
	{
		// Token: 0x06002EFD RID: 12029 RVA: 0x000D9EE6 File Offset: 0x000D80E6
		public PaintEventArgs(Graphics graphics, Rectangle clipRect)
		{
			if (graphics == null)
			{
				throw new ArgumentNullException("graphics");
			}
			this.graphics = graphics;
			this.clipRect = clipRect;
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x000D9F20 File Offset: 0x000D8120
		internal PaintEventArgs(IntPtr dc, Rectangle clipRect)
		{
			this.dc = dc;
			this.clipRect = clipRect;
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x000D9F4C File Offset: 0x000D814C
		~PaintEventArgs()
		{
			this.Dispose(false);
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06002F00 RID: 12032 RVA: 0x000D9F7C File Offset: 0x000D817C
		public Rectangle ClipRectangle
		{
			get
			{
				return this.clipRect;
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06002F01 RID: 12033 RVA: 0x000D9F84 File Offset: 0x000D8184
		internal IntPtr HDC
		{
			get
			{
				if (this.graphics == null)
				{
					return this.dc;
				}
				return IntPtr.Zero;
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06002F02 RID: 12034 RVA: 0x000D9F9C File Offset: 0x000D819C
		public Graphics Graphics
		{
			get
			{
				if (this.graphics == null && this.dc != IntPtr.Zero)
				{
					this.oldPal = Control.SetUpPalette(this.dc, false, false);
					this.graphics = Graphics.FromHdcInternal(this.dc);
					this.graphics.PageUnit = GraphicsUnit.Pixel;
					this.savedGraphicsState = this.graphics.Save();
				}
				return this.graphics;
			}
		}

		// Token: 0x06002F03 RID: 12035 RVA: 0x000DA00A File Offset: 0x000D820A
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002F04 RID: 12036 RVA: 0x000DA01C File Offset: 0x000D821C
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.graphics != null && this.dc != IntPtr.Zero)
			{
				this.graphics.Dispose();
			}
			if (this.oldPal != IntPtr.Zero && this.dc != IntPtr.Zero)
			{
				SafeNativeMethods.SelectPalette(new HandleRef(this, this.dc), new HandleRef(this, this.oldPal), 0);
				this.oldPal = IntPtr.Zero;
			}
		}

		// Token: 0x06002F05 RID: 12037 RVA: 0x000DA09F File Offset: 0x000D829F
		internal void ResetGraphics()
		{
			if (this.graphics != null && this.savedGraphicsState != null)
			{
				this.graphics.Restore(this.savedGraphicsState);
				this.savedGraphicsState = null;
			}
		}

		// Token: 0x04001D54 RID: 7508
		private Graphics graphics;

		// Token: 0x04001D55 RID: 7509
		private GraphicsState savedGraphicsState;

		// Token: 0x04001D56 RID: 7510
		private readonly IntPtr dc = IntPtr.Zero;

		// Token: 0x04001D57 RID: 7511
		private IntPtr oldPal = IntPtr.Zero;

		// Token: 0x04001D58 RID: 7512
		private readonly Rectangle clipRect;
	}
}
