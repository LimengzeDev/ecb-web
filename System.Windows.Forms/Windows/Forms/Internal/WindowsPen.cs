using System;
using System.Drawing;
using System.Globalization;

namespace System.Windows.Forms.Internal
{
	// Token: 0x020004FC RID: 1276
	internal sealed class WindowsPen : MarshalByRefObject, ICloneable, IDisposable
	{
		// Token: 0x06005407 RID: 21511 RVA: 0x0015EF7A File Offset: 0x0015D17A
		public WindowsPen(DeviceContext dc) : this(dc, WindowsPenStyle.Solid, 1, Color.Black)
		{
		}

		// Token: 0x06005408 RID: 21512 RVA: 0x0015EF8A File Offset: 0x0015D18A
		public WindowsPen(DeviceContext dc, Color color) : this(dc, WindowsPenStyle.Solid, 1, color)
		{
		}

		// Token: 0x06005409 RID: 21513 RVA: 0x0015EF96 File Offset: 0x0015D196
		public WindowsPen(DeviceContext dc, WindowsBrush windowsBrush) : this(dc, WindowsPenStyle.Solid, 1, windowsBrush)
		{
		}

		// Token: 0x0600540A RID: 21514 RVA: 0x0015EFA2 File Offset: 0x0015D1A2
		public WindowsPen(DeviceContext dc, WindowsPenStyle style, int width, Color color)
		{
			this.style = style;
			this.width = width;
			this.color = color;
			this.dc = dc;
		}

		// Token: 0x0600540B RID: 21515 RVA: 0x0015EFC7 File Offset: 0x0015D1C7
		public WindowsPen(DeviceContext dc, WindowsPenStyle style, int width, WindowsBrush windowsBrush)
		{
			this.style = style;
			this.wndBrush = (WindowsBrush)windowsBrush.Clone();
			this.width = width;
			this.color = windowsBrush.Color;
			this.dc = dc;
		}

		// Token: 0x0600540C RID: 21516 RVA: 0x0015F004 File Offset: 0x0015D204
		private void CreatePen()
		{
			if (this.width > 1)
			{
				this.style |= WindowsPenStyle.Geometric;
			}
			if (this.wndBrush == null)
			{
				this.nativeHandle = IntSafeNativeMethods.CreatePen((int)this.style, this.width, ColorTranslator.ToWin32(this.color));
				return;
			}
			IntNativeMethods.LOGBRUSH logbrush = new IntNativeMethods.LOGBRUSH();
			logbrush.lbColor = ColorTranslator.ToWin32(this.wndBrush.Color);
			logbrush.lbStyle = 0;
			logbrush.lbHatch = 0;
			this.nativeHandle = IntSafeNativeMethods.ExtCreatePen((int)this.style, this.width, logbrush, 0, null);
		}

		// Token: 0x0600540D RID: 21517 RVA: 0x0015F09C File Offset: 0x0015D29C
		public object Clone()
		{
			if (this.wndBrush == null)
			{
				return new WindowsPen(this.dc, this.style, this.width, this.color);
			}
			return new WindowsPen(this.dc, this.style, this.width, (WindowsBrush)this.wndBrush.Clone());
		}

		// Token: 0x0600540E RID: 21518 RVA: 0x0015F0F8 File Offset: 0x0015D2F8
		~WindowsPen()
		{
			this.Dispose(false);
		}

		// Token: 0x0600540F RID: 21519 RVA: 0x0015F128 File Offset: 0x0015D328
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06005410 RID: 21520 RVA: 0x0015F134 File Offset: 0x0015D334
		private void Dispose(bool disposing)
		{
			if (this.nativeHandle != IntPtr.Zero && this.dc != null)
			{
				this.dc.DeleteObject(this.nativeHandle, GdiObjectType.Pen);
				this.nativeHandle = IntPtr.Zero;
			}
			if (this.wndBrush != null)
			{
				this.wndBrush.Dispose();
				this.wndBrush = null;
			}
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x17001449 RID: 5193
		// (get) Token: 0x06005411 RID: 21521 RVA: 0x0015F19B File Offset: 0x0015D39B
		public IntPtr HPen
		{
			get
			{
				if (this.nativeHandle == IntPtr.Zero)
				{
					this.CreatePen();
				}
				return this.nativeHandle;
			}
		}

		// Token: 0x06005412 RID: 21522 RVA: 0x0015F1BC File Offset: 0x0015D3BC
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}: Style={1}, Color={2}, Width={3}, Brush={4}", new object[]
			{
				base.GetType().Name,
				this.style,
				this.color,
				this.width,
				(this.wndBrush != null) ? this.wndBrush.ToString() : "null"
			});
		}

		// Token: 0x04003611 RID: 13841
		private IntPtr nativeHandle;

		// Token: 0x04003612 RID: 13842
		private const int dashStyleMask = 15;

		// Token: 0x04003613 RID: 13843
		private const int endCapMask = 3840;

		// Token: 0x04003614 RID: 13844
		private const int joinMask = 61440;

		// Token: 0x04003615 RID: 13845
		private DeviceContext dc;

		// Token: 0x04003616 RID: 13846
		private WindowsBrush wndBrush;

		// Token: 0x04003617 RID: 13847
		private WindowsPenStyle style;

		// Token: 0x04003618 RID: 13848
		private Color color;

		// Token: 0x04003619 RID: 13849
		private int width;

		// Token: 0x0400361A RID: 13850
		private const int cosmeticPenWidth = 1;
	}
}
