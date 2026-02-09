using System;
using System.Drawing;
using System.Windows.Forms.Internal;

namespace System.Windows.Forms
{
	// Token: 0x02000442 RID: 1090
	internal sealed class WindowsGraphicsWrapper : IDisposable
	{
		// Token: 0x06004CA6 RID: 19622 RVA: 0x0013AA90 File Offset: 0x00138C90
		public WindowsGraphicsWrapper(IDeviceContext idc, TextFormatFlags flags)
		{
			if (idc is Graphics)
			{
				ApplyGraphicsProperties applyGraphicsProperties = ApplyGraphicsProperties.None;
				if ((flags & TextFormatFlags.PreserveGraphicsClipping) != TextFormatFlags.Default)
				{
					applyGraphicsProperties |= ApplyGraphicsProperties.Clipping;
				}
				if ((flags & TextFormatFlags.PreserveGraphicsTranslateTransform) != TextFormatFlags.Default)
				{
					applyGraphicsProperties |= ApplyGraphicsProperties.TranslateTransform;
				}
				if (applyGraphicsProperties != ApplyGraphicsProperties.None)
				{
					this.wg = WindowsGraphics.FromGraphics(idc as Graphics, applyGraphicsProperties);
				}
			}
			else
			{
				this.wg = (idc as WindowsGraphics);
				if (this.wg != null)
				{
					this.idc = idc;
				}
			}
			if (this.wg == null)
			{
				this.idc = idc;
				this.wg = WindowsGraphics.FromHdc(idc.GetHdc());
			}
			if ((flags & TextFormatFlags.LeftAndRightPadding) != TextFormatFlags.Default)
			{
				this.wg.TextPadding = TextPaddingOptions.LeftAndRightPadding;
				return;
			}
			if ((flags & TextFormatFlags.NoPadding) != TextFormatFlags.Default)
			{
				this.wg.TextPadding = TextPaddingOptions.NoPadding;
			}
		}

		// Token: 0x170012D7 RID: 4823
		// (get) Token: 0x06004CA7 RID: 19623 RVA: 0x0013AB44 File Offset: 0x00138D44
		public WindowsGraphics WindowsGraphics
		{
			get
			{
				return this.wg;
			}
		}

		// Token: 0x06004CA8 RID: 19624 RVA: 0x0013AB4C File Offset: 0x00138D4C
		~WindowsGraphicsWrapper()
		{
			this.Dispose(false);
		}

		// Token: 0x06004CA9 RID: 19625 RVA: 0x0013AB7C File Offset: 0x00138D7C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06004CAA RID: 19626 RVA: 0x0013AB8C File Offset: 0x00138D8C
		public void Dispose(bool disposing)
		{
			if (this.wg != null)
			{
				if (this.wg != this.idc)
				{
					this.wg.Dispose();
					if (this.idc != null)
					{
						this.idc.ReleaseHdc();
					}
				}
				this.idc = null;
				this.wg = null;
			}
		}

		// Token: 0x040027EF RID: 10223
		private IDeviceContext idc;

		// Token: 0x040027F0 RID: 10224
		private WindowsGraphics wg;
	}
}
