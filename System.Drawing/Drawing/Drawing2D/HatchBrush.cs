using System;
using System.Runtime.InteropServices;

namespace System.Drawing.Drawing2D
{
	// Token: 0x020000C3 RID: 195
	public sealed class HatchBrush : Brush
	{
		// Token: 0x06000AD9 RID: 2777 RVA: 0x00027C17 File Offset: 0x00025E17
		public HatchBrush(HatchStyle hatchstyle, Color foreColor) : this(hatchstyle, foreColor, Color.FromArgb(-16777216))
		{
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00027C2C File Offset: 0x00025E2C
		public HatchBrush(HatchStyle hatchstyle, Color foreColor, Color backColor)
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCreateHatchBrush((int)hatchstyle, foreColor.ToArgb(), backColor.ToArgb(), out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			base.SetNativeBrushInternal(zero);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0001BFF2 File Offset: 0x0001A1F2
		internal HatchBrush(IntPtr nativeBrush)
		{
			base.SetNativeBrushInternal(nativeBrush);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00027C70 File Offset: 0x00025E70
		public override object Clone()
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCloneBrush(new HandleRef(this, base.NativeBrush), out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return new HatchBrush(zero);
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x00027CA8 File Offset: 0x00025EA8
		public HatchStyle HatchStyle
		{
			get
			{
				int result = 0;
				int num = SafeNativeMethods.Gdip.GdipGetHatchStyle(new HandleRef(this, base.NativeBrush), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return (HatchStyle)result;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x00027CD8 File Offset: 0x00025ED8
		public Color ForegroundColor
		{
			get
			{
				int argb;
				int num = SafeNativeMethods.Gdip.GdipGetHatchForegroundColor(new HandleRef(this, base.NativeBrush), out argb);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return Color.FromArgb(argb);
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x00027D0C File Offset: 0x00025F0C
		public Color BackgroundColor
		{
			get
			{
				int argb;
				int num = SafeNativeMethods.Gdip.GdipGetHatchBackgroundColor(new HandleRef(this, base.NativeBrush), out argb);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return Color.FromArgb(argb);
			}
		}
	}
}
