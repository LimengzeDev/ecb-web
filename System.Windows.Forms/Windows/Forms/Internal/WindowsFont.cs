using System;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.Internal
{
	// Token: 0x020004F8 RID: 1272
	internal sealed class WindowsFont : MarshalByRefObject, ICloneable, IDisposable
	{
		// Token: 0x060053B8 RID: 21432 RVA: 0x0015DB48 File Offset: 0x0015BD48
		private void CreateFont()
		{
			this.hFont = IntUnsafeNativeMethods.CreateFontIndirect(this.logFont);
			if (this.hFont == IntPtr.Zero)
			{
				this.logFont.lfFaceName = "Microsoft Sans Serif";
				this.logFont.lfOutPrecision = 7;
				this.hFont = IntUnsafeNativeMethods.CreateFontIndirect(this.logFont);
			}
			IntUnsafeNativeMethods.GetObject(new HandleRef(this, this.hFont), this.logFont);
			this.ownHandle = true;
		}

		// Token: 0x060053B9 RID: 21433 RVA: 0x0015DBC4 File Offset: 0x0015BDC4
		public WindowsFont(string faceName) : this(faceName, 8.25f, FontStyle.Regular, 1, WindowsFontQuality.Default)
		{
		}

		// Token: 0x060053BA RID: 21434 RVA: 0x0015DBD5 File Offset: 0x0015BDD5
		public WindowsFont(string faceName, float size) : this(faceName, size, FontStyle.Regular, 1, WindowsFontQuality.Default)
		{
		}

		// Token: 0x060053BB RID: 21435 RVA: 0x0015DBE2 File Offset: 0x0015BDE2
		public WindowsFont(string faceName, float size, FontStyle style) : this(faceName, size, style, 1, WindowsFontQuality.Default)
		{
		}

		// Token: 0x060053BC RID: 21436 RVA: 0x0015DBF0 File Offset: 0x0015BDF0
		public WindowsFont(string faceName, float size, FontStyle style, byte charSet, WindowsFontQuality fontQuality)
		{
			this.fontSize = -1f;
			base..ctor();
			this.logFont = new IntNativeMethods.LOGFONT();
			int num = (int)Math.Ceiling((double)((float)WindowsGraphicsCacheManager.MeasurementGraphics.DeviceContext.DpiY * size / 72f));
			this.logFont.lfHeight = -num;
			this.logFont.lfFaceName = ((faceName != null) ? faceName : "Microsoft Sans Serif");
			this.logFont.lfCharSet = charSet;
			this.logFont.lfOutPrecision = 4;
			this.logFont.lfQuality = (byte)fontQuality;
			this.logFont.lfWeight = (((style & FontStyle.Bold) == FontStyle.Bold) ? 700 : 400);
			this.logFont.lfItalic = (((style & FontStyle.Italic) == FontStyle.Italic) ? 1 : 0);
			this.logFont.lfUnderline = (((style & FontStyle.Underline) == FontStyle.Underline) ? 1 : 0);
			this.logFont.lfStrikeOut = (((style & FontStyle.Strikeout) == FontStyle.Strikeout) ? 1 : 0);
			this.style = style;
			this.CreateFont();
		}

		// Token: 0x060053BD RID: 21437 RVA: 0x0015DCEC File Offset: 0x0015BEEC
		private WindowsFont(IntNativeMethods.LOGFONT lf, bool createHandle)
		{
			this.fontSize = -1f;
			base..ctor();
			this.logFont = lf;
			if (this.logFont.lfFaceName == null)
			{
				this.logFont.lfFaceName = "Microsoft Sans Serif";
			}
			this.style = FontStyle.Regular;
			if (lf.lfWeight == 700)
			{
				this.style |= FontStyle.Bold;
			}
			if (lf.lfItalic == 1)
			{
				this.style |= FontStyle.Italic;
			}
			if (lf.lfUnderline == 1)
			{
				this.style |= FontStyle.Underline;
			}
			if (lf.lfStrikeOut == 1)
			{
				this.style |= FontStyle.Strikeout;
			}
			if (createHandle)
			{
				this.CreateFont();
			}
		}

		// Token: 0x060053BE RID: 21438 RVA: 0x0015DD9E File Offset: 0x0015BF9E
		public static WindowsFont FromFont(Font font)
		{
			return WindowsFont.FromFont(font, WindowsFontQuality.Default);
		}

		// Token: 0x060053BF RID: 21439 RVA: 0x0015DDA8 File Offset: 0x0015BFA8
		public static WindowsFont FromFont(Font font, WindowsFontQuality fontQuality)
		{
			string text = font.FontFamily.Name;
			if (text != null && text.Length > 1 && text[0] == '@')
			{
				text = text.Substring(1);
			}
			return new WindowsFont(text, font.SizeInPoints, font.Style, font.GdiCharSet, fontQuality);
		}

		// Token: 0x060053C0 RID: 21440 RVA: 0x0015DDFC File Offset: 0x0015BFFC
		public static WindowsFont FromHdc(IntPtr hdc)
		{
			IntPtr currentObject = IntUnsafeNativeMethods.GetCurrentObject(new HandleRef(null, hdc), 6);
			return WindowsFont.FromHfont(currentObject);
		}

		// Token: 0x060053C1 RID: 21441 RVA: 0x0015DE1D File Offset: 0x0015C01D
		public static WindowsFont FromHfont(IntPtr hFont)
		{
			return WindowsFont.FromHfont(hFont, false);
		}

		// Token: 0x060053C2 RID: 21442 RVA: 0x0015DE28 File Offset: 0x0015C028
		public static WindowsFont FromHfont(IntPtr hFont, bool takeOwnership)
		{
			IntNativeMethods.LOGFONT logfont = new IntNativeMethods.LOGFONT();
			IntUnsafeNativeMethods.GetObject(new HandleRef(null, hFont), logfont);
			return new WindowsFont(logfont, false)
			{
				hFont = hFont,
				ownHandle = takeOwnership
			};
		}

		// Token: 0x060053C3 RID: 21443 RVA: 0x0015DE60 File Offset: 0x0015C060
		~WindowsFont()
		{
			this.Dispose(false);
		}

		// Token: 0x060053C4 RID: 21444 RVA: 0x0015DE90 File Offset: 0x0015C090
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060053C5 RID: 21445 RVA: 0x0015DE9C File Offset: 0x0015C09C
		internal void Dispose(bool disposing)
		{
			bool flag = false;
			if (this.ownHandle && (!this.ownedByCacheManager || !disposing) && (this.everOwnedByCacheManager || !disposing || !DeviceContexts.IsFontInUse(this)))
			{
				IntUnsafeNativeMethods.DeleteObject(new HandleRef(this, this.hFont));
				this.hFont = IntPtr.Zero;
				this.ownHandle = false;
				flag = true;
			}
			if (disposing && (flag || !this.ownHandle))
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x060053C6 RID: 21446 RVA: 0x0015DF0C File Offset: 0x0015C10C
		public override bool Equals(object font)
		{
			WindowsFont windowsFont = font as WindowsFont;
			return windowsFont != null && (windowsFont == this || (this.Name == windowsFont.Name && this.LogFontHeight == windowsFont.LogFontHeight && this.Style == windowsFont.Style && this.CharSet == windowsFont.CharSet && this.Quality == windowsFont.Quality));
		}

		// Token: 0x060053C7 RID: 21447 RVA: 0x0015DF78 File Offset: 0x0015C178
		public override int GetHashCode()
		{
			return (int)(((int)this.Style << 13 | this.Style >> 19) ^ (FontStyle)((int)this.CharSet << 26 | (int)((uint)this.CharSet >> 6)) ^ (FontStyle)((uint)this.Size << 7 | (uint)this.Size >> 25));
		}

		// Token: 0x060053C8 RID: 21448 RVA: 0x0015DFB5 File Offset: 0x0015C1B5
		public object Clone()
		{
			return new WindowsFont(this.logFont, true);
		}

		// Token: 0x060053C9 RID: 21449 RVA: 0x0015DFC4 File Offset: 0x0015C1C4
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "[{0}: Name={1}, Size={2} points, Height={3} pixels, Sytle={4}]", new object[]
			{
				base.GetType().Name,
				this.logFont.lfFaceName,
				this.Size,
				this.Height,
				this.Style
			});
		}

		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x060053CA RID: 21450 RVA: 0x0015E02C File Offset: 0x0015C22C
		public IntPtr Hfont
		{
			get
			{
				return this.hFont;
			}
		}

		// Token: 0x1700143C RID: 5180
		// (get) Token: 0x060053CB RID: 21451 RVA: 0x0015E034 File Offset: 0x0015C234
		public bool Italic
		{
			get
			{
				return this.logFont.lfItalic == 1;
			}
		}

		// Token: 0x1700143D RID: 5181
		// (get) Token: 0x060053CC RID: 21452 RVA: 0x0015E044 File Offset: 0x0015C244
		// (set) Token: 0x060053CD RID: 21453 RVA: 0x0015E04C File Offset: 0x0015C24C
		public bool OwnedByCacheManager
		{
			get
			{
				return this.ownedByCacheManager;
			}
			set
			{
				if (value)
				{
					this.everOwnedByCacheManager = true;
				}
				this.ownedByCacheManager = value;
			}
		}

		// Token: 0x1700143E RID: 5182
		// (get) Token: 0x060053CE RID: 21454 RVA: 0x0015E05F File Offset: 0x0015C25F
		public WindowsFontQuality Quality
		{
			get
			{
				return (WindowsFontQuality)this.logFont.lfQuality;
			}
		}

		// Token: 0x1700143F RID: 5183
		// (get) Token: 0x060053CF RID: 21455 RVA: 0x0015E06C File Offset: 0x0015C26C
		public FontStyle Style
		{
			get
			{
				return this.style;
			}
		}

		// Token: 0x17001440 RID: 5184
		// (get) Token: 0x060053D0 RID: 21456 RVA: 0x0015E074 File Offset: 0x0015C274
		public int Height
		{
			get
			{
				if (this.lineSpacing == 0)
				{
					WindowsGraphics measurementGraphics = WindowsGraphicsCacheManager.MeasurementGraphics;
					measurementGraphics.DeviceContext.SelectFont(this);
					IntNativeMethods.TEXTMETRIC textMetrics = measurementGraphics.GetTextMetrics();
					this.lineSpacing = textMetrics.tmHeight;
				}
				return this.lineSpacing;
			}
		}

		// Token: 0x17001441 RID: 5185
		// (get) Token: 0x060053D1 RID: 21457 RVA: 0x0015E0B5 File Offset: 0x0015C2B5
		public byte CharSet
		{
			get
			{
				return this.logFont.lfCharSet;
			}
		}

		// Token: 0x17001442 RID: 5186
		// (get) Token: 0x060053D2 RID: 21458 RVA: 0x0015E0C2 File Offset: 0x0015C2C2
		public int LogFontHeight
		{
			get
			{
				return this.logFont.lfHeight;
			}
		}

		// Token: 0x17001443 RID: 5187
		// (get) Token: 0x060053D3 RID: 21459 RVA: 0x0015E0CF File Offset: 0x0015C2CF
		public string Name
		{
			get
			{
				return this.logFont.lfFaceName;
			}
		}

		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x060053D4 RID: 21460 RVA: 0x0015E0DC File Offset: 0x0015C2DC
		public float Size
		{
			get
			{
				if (this.fontSize < 0f)
				{
					WindowsGraphics measurementGraphics = WindowsGraphicsCacheManager.MeasurementGraphics;
					measurementGraphics.DeviceContext.SelectFont(this);
					IntNativeMethods.TEXTMETRIC textMetrics = measurementGraphics.GetTextMetrics();
					int num = (this.logFont.lfHeight > 0) ? textMetrics.tmHeight : (textMetrics.tmHeight - textMetrics.tmInternalLeading);
					this.fontSize = (float)num * 72f / (float)measurementGraphics.DeviceContext.DpiY;
				}
				return this.fontSize;
			}
		}

		// Token: 0x060053D5 RID: 21461 RVA: 0x0015E158 File Offset: 0x0015C358
		public static WindowsFontQuality WindowsFontQualityFromTextRenderingHint(Graphics g)
		{
			if (g == null)
			{
				return WindowsFontQuality.Default;
			}
			switch (g.TextRenderingHint)
			{
			case TextRenderingHint.SingleBitPerPixelGridFit:
				return WindowsFontQuality.Proof;
			case TextRenderingHint.SingleBitPerPixel:
				return WindowsFontQuality.Draft;
			case TextRenderingHint.AntiAliasGridFit:
				return WindowsFontQuality.AntiAliased;
			case TextRenderingHint.AntiAlias:
				return WindowsFontQuality.AntiAliased;
			case TextRenderingHint.ClearTypeGridFit:
				if (Environment.OSVersion.Version.Major == 5 && Environment.OSVersion.Version.Minor >= 1)
				{
					return WindowsFontQuality.ClearTypeNatural;
				}
				return WindowsFontQuality.ClearType;
			}
			return WindowsFontQuality.Default;
		}

		// Token: 0x040035F2 RID: 13810
		private const int LogFontNameOffset = 28;

		// Token: 0x040035F3 RID: 13811
		private IntPtr hFont;

		// Token: 0x040035F4 RID: 13812
		private float fontSize;

		// Token: 0x040035F5 RID: 13813
		private int lineSpacing;

		// Token: 0x040035F6 RID: 13814
		private bool ownHandle;

		// Token: 0x040035F7 RID: 13815
		private bool ownedByCacheManager;

		// Token: 0x040035F8 RID: 13816
		private bool everOwnedByCacheManager;

		// Token: 0x040035F9 RID: 13817
		private IntNativeMethods.LOGFONT logFont;

		// Token: 0x040035FA RID: 13818
		private FontStyle style;

		// Token: 0x040035FB RID: 13819
		private const string defaultFaceName = "Microsoft Sans Serif";

		// Token: 0x040035FC RID: 13820
		private const float defaultFontSize = 8.25f;

		// Token: 0x040035FD RID: 13821
		private const int defaultFontHeight = 13;
	}
}
