using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x0200024B RID: 587
	[DefaultEvent("Apply")]
	[DefaultProperty("Font")]
	[SRDescription("DescriptionFontDialog")]
	public class FontDialog : CommonDialog
	{
		// Token: 0x0600228C RID: 8844 RVA: 0x000A7A4F File Offset: 0x000A5C4F
		public FontDialog()
		{
			this.Reset();
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x0600228D RID: 8845 RVA: 0x000A7DD5 File Offset: 0x000A5FD5
		// (set) Token: 0x0600228E RID: 8846 RVA: 0x000A7DE5 File Offset: 0x000A5FE5
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("FnDallowSimulationsDescr")]
		public bool AllowSimulations
		{
			get
			{
				return !this.GetOption(4096);
			}
			set
			{
				this.SetOption(4096, !value);
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x0600228F RID: 8847 RVA: 0x000A7DF6 File Offset: 0x000A5FF6
		// (set) Token: 0x06002290 RID: 8848 RVA: 0x000A7E06 File Offset: 0x000A6006
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("FnDallowVectorFontsDescr")]
		public bool AllowVectorFonts
		{
			get
			{
				return !this.GetOption(2048);
			}
			set
			{
				this.SetOption(2048, !value);
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06002291 RID: 8849 RVA: 0x000A7E17 File Offset: 0x000A6017
		// (set) Token: 0x06002292 RID: 8850 RVA: 0x000A7E27 File Offset: 0x000A6027
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("FnDallowVerticalFontsDescr")]
		public bool AllowVerticalFonts
		{
			get
			{
				return !this.GetOption(16777216);
			}
			set
			{
				this.SetOption(16777216, !value);
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06002293 RID: 8851 RVA: 0x000A7E38 File Offset: 0x000A6038
		// (set) Token: 0x06002294 RID: 8852 RVA: 0x000A7E48 File Offset: 0x000A6048
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("FnDallowScriptChangeDescr")]
		public bool AllowScriptChange
		{
			get
			{
				return !this.GetOption(4194304);
			}
			set
			{
				this.SetOption(4194304, !value);
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06002295 RID: 8853 RVA: 0x000A7E59 File Offset: 0x000A6059
		// (set) Token: 0x06002296 RID: 8854 RVA: 0x000A7E7A File Offset: 0x000A607A
		[SRCategory("CatData")]
		[SRDescription("FnDcolorDescr")]
		[DefaultValue(typeof(Color), "Black")]
		public Color Color
		{
			get
			{
				if (this.usingDefaultIndirectColor)
				{
					return ColorTranslator.FromWin32(ColorTranslator.ToWin32(this.color));
				}
				return this.color;
			}
			set
			{
				if (!value.IsEmpty)
				{
					this.color = value;
					this.usingDefaultIndirectColor = false;
					return;
				}
				this.color = SystemColors.ControlText;
				this.usingDefaultIndirectColor = true;
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06002297 RID: 8855 RVA: 0x000A7EA6 File Offset: 0x000A60A6
		// (set) Token: 0x06002298 RID: 8856 RVA: 0x000A7EB3 File Offset: 0x000A60B3
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("FnDfixedPitchOnlyDescr")]
		public bool FixedPitchOnly
		{
			get
			{
				return this.GetOption(16384);
			}
			set
			{
				this.SetOption(16384, value);
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06002299 RID: 8857 RVA: 0x000A7EC4 File Offset: 0x000A60C4
		// (set) Token: 0x0600229A RID: 8858 RVA: 0x000A7F41 File Offset: 0x000A6141
		[SRCategory("CatData")]
		[SRDescription("FnDfontDescr")]
		public Font Font
		{
			get
			{
				Font font = this.font;
				if (font == null)
				{
					font = Control.DefaultFont;
				}
				float sizeInPoints = font.SizeInPoints;
				if (this.minSize != 0 && sizeInPoints < (float)this.MinSize)
				{
					font = new Font(font.FontFamily, (float)this.MinSize, font.Style, GraphicsUnit.Point);
				}
				if (this.maxSize != 0 && sizeInPoints > (float)this.MaxSize)
				{
					font = new Font(font.FontFamily, (float)this.MaxSize, font.Style, GraphicsUnit.Point);
				}
				return font;
			}
			set
			{
				this.font = value;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x0600229B RID: 8859 RVA: 0x000A7F4A File Offset: 0x000A614A
		// (set) Token: 0x0600229C RID: 8860 RVA: 0x000A7F57 File Offset: 0x000A6157
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("FnDfontMustExistDescr")]
		public bool FontMustExist
		{
			get
			{
				return this.GetOption(65536);
			}
			set
			{
				this.SetOption(65536, value);
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x0600229D RID: 8861 RVA: 0x000A7F65 File Offset: 0x000A6165
		// (set) Token: 0x0600229E RID: 8862 RVA: 0x000A7F6D File Offset: 0x000A616D
		[SRCategory("CatData")]
		[DefaultValue(0)]
		[SRDescription("FnDmaxSizeDescr")]
		public int MaxSize
		{
			get
			{
				return this.maxSize;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				this.maxSize = value;
				if (this.maxSize > 0 && this.maxSize < this.minSize)
				{
					this.minSize = this.maxSize;
				}
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x0600229F RID: 8863 RVA: 0x000A7FA0 File Offset: 0x000A61A0
		// (set) Token: 0x060022A0 RID: 8864 RVA: 0x000A7FA8 File Offset: 0x000A61A8
		[SRCategory("CatData")]
		[DefaultValue(0)]
		[SRDescription("FnDminSizeDescr")]
		public int MinSize
		{
			get
			{
				return this.minSize;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				this.minSize = value;
				if (this.maxSize > 0 && this.maxSize < this.minSize)
				{
					this.maxSize = this.minSize;
				}
			}
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x060022A1 RID: 8865 RVA: 0x000A7FDB File Offset: 0x000A61DB
		protected int Options
		{
			get
			{
				return this.options;
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x060022A2 RID: 8866 RVA: 0x000A7FE3 File Offset: 0x000A61E3
		// (set) Token: 0x060022A3 RID: 8867 RVA: 0x000A7FF0 File Offset: 0x000A61F0
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("FnDscriptsOnlyDescr")]
		public bool ScriptsOnly
		{
			get
			{
				return this.GetOption(1024);
			}
			set
			{
				this.SetOption(1024, value);
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x060022A4 RID: 8868 RVA: 0x000A7FFE File Offset: 0x000A61FE
		// (set) Token: 0x060022A5 RID: 8869 RVA: 0x000A800B File Offset: 0x000A620B
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("FnDshowApplyDescr")]
		public bool ShowApply
		{
			get
			{
				return this.GetOption(512);
			}
			set
			{
				this.SetOption(512, value);
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060022A6 RID: 8870 RVA: 0x000A8019 File Offset: 0x000A6219
		// (set) Token: 0x060022A7 RID: 8871 RVA: 0x000A8021 File Offset: 0x000A6221
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("FnDshowColorDescr")]
		public bool ShowColor
		{
			get
			{
				return this.showColor;
			}
			set
			{
				this.showColor = value;
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060022A8 RID: 8872 RVA: 0x000A802A File Offset: 0x000A622A
		// (set) Token: 0x060022A9 RID: 8873 RVA: 0x000A8037 File Offset: 0x000A6237
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("FnDshowEffectsDescr")]
		public bool ShowEffects
		{
			get
			{
				return this.GetOption(256);
			}
			set
			{
				this.SetOption(256, value);
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x060022AA RID: 8874 RVA: 0x000A8045 File Offset: 0x000A6245
		// (set) Token: 0x060022AB RID: 8875 RVA: 0x000A804E File Offset: 0x000A624E
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("FnDshowHelpDescr")]
		public bool ShowHelp
		{
			get
			{
				return this.GetOption(4);
			}
			set
			{
				this.SetOption(4, value);
			}
		}

		// Token: 0x14000181 RID: 385
		// (add) Token: 0x060022AC RID: 8876 RVA: 0x000A8058 File Offset: 0x000A6258
		// (remove) Token: 0x060022AD RID: 8877 RVA: 0x000A806B File Offset: 0x000A626B
		[SRDescription("FnDapplyDescr")]
		public event EventHandler Apply
		{
			add
			{
				base.Events.AddHandler(FontDialog.EventApply, value);
			}
			remove
			{
				base.Events.RemoveHandler(FontDialog.EventApply, value);
			}
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x000A807E File Offset: 0x000A627E
		internal bool GetOption(int option)
		{
			return (this.options & option) != 0;
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x000A808C File Offset: 0x000A628C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override IntPtr HookProc(IntPtr hWnd, int msg, IntPtr wparam, IntPtr lparam)
		{
			if (msg != 272)
			{
				if (msg != 273 || (int)wparam != 1026)
				{
					goto IL_110;
				}
				NativeMethods.LOGFONT logfont = new NativeMethods.LOGFONT();
				UnsafeNativeMethods.SendMessage(new HandleRef(null, hWnd), 1025, 0, logfont);
				this.UpdateFont(logfont);
				int num = (int)UnsafeNativeMethods.SendDlgItemMessage(new HandleRef(null, hWnd), 1139, 327, IntPtr.Zero, IntPtr.Zero);
				if (num != -1)
				{
					this.UpdateColor((int)UnsafeNativeMethods.SendDlgItemMessage(new HandleRef(null, hWnd), 1139, 336, (IntPtr)num, IntPtr.Zero));
				}
				if (NativeWindow.WndProcShouldBeDebuggable)
				{
					this.OnApply(EventArgs.Empty);
					goto IL_110;
				}
				try
				{
					this.OnApply(EventArgs.Empty);
					goto IL_110;
				}
				catch (Exception t)
				{
					Application.OnThreadException(t);
					goto IL_110;
				}
			}
			if (!this.showColor)
			{
				IntPtr dlgItem = UnsafeNativeMethods.GetDlgItem(new HandleRef(null, hWnd), 1139);
				SafeNativeMethods.ShowWindow(new HandleRef(null, dlgItem), 0);
				dlgItem = UnsafeNativeMethods.GetDlgItem(new HandleRef(null, hWnd), 1091);
				SafeNativeMethods.ShowWindow(new HandleRef(null, dlgItem), 0);
			}
			IL_110:
			return base.HookProc(hWnd, msg, wparam, lparam);
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x000A81C4 File Offset: 0x000A63C4
		protected virtual void OnApply(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[FontDialog.EventApply];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x000A81F4 File Offset: 0x000A63F4
		public override void Reset()
		{
			this.options = 257;
			this.font = null;
			this.color = SystemColors.ControlText;
			this.usingDefaultIndirectColor = true;
			this.showColor = false;
			this.minSize = 0;
			this.maxSize = 0;
			this.SetOption(262144, true);
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x000A8246 File Offset: 0x000A6446
		private void ResetFont()
		{
			this.font = null;
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x000A8250 File Offset: 0x000A6450
		protected override bool RunDialog(IntPtr hWndOwner)
		{
			NativeMethods.WndProc lpfnHook = new NativeMethods.WndProc(this.HookProc);
			NativeMethods.CHOOSEFONT choosefont = new NativeMethods.CHOOSEFONT();
			IntPtr dc = UnsafeNativeMethods.GetDC(NativeMethods.NullHandleRef);
			NativeMethods.LOGFONT logfont = new NativeMethods.LOGFONT();
			Graphics graphics = Graphics.FromHdcInternal(dc);
			IntSecurity.ObjectFromWin32Handle.Assert();
			try
			{
				this.Font.ToLogFont(logfont, graphics);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
				graphics.Dispose();
			}
			UnsafeNativeMethods.ReleaseDC(NativeMethods.NullHandleRef, new HandleRef(null, dc));
			IntPtr intPtr = IntPtr.Zero;
			bool result;
			try
			{
				intPtr = Marshal.AllocCoTaskMem(Marshal.SizeOf(typeof(NativeMethods.LOGFONT)));
				Marshal.StructureToPtr(logfont, intPtr, false);
				choosefont.lStructSize = Marshal.SizeOf(typeof(NativeMethods.CHOOSEFONT));
				choosefont.hwndOwner = hWndOwner;
				choosefont.hDC = IntPtr.Zero;
				choosefont.lpLogFont = intPtr;
				choosefont.Flags = (this.Options | 64 | 8);
				if (this.minSize > 0 || this.maxSize > 0)
				{
					choosefont.Flags |= 8192;
				}
				if (this.ShowColor || this.ShowEffects)
				{
					choosefont.rgbColors = ColorTranslator.ToWin32(this.color);
				}
				else
				{
					choosefont.rgbColors = ColorTranslator.ToWin32(SystemColors.ControlText);
				}
				choosefont.lpfnHook = lpfnHook;
				choosefont.hInstance = UnsafeNativeMethods.GetModuleHandle(null);
				choosefont.nSizeMin = this.minSize;
				if (this.maxSize == 0)
				{
					choosefont.nSizeMax = int.MaxValue;
				}
				else
				{
					choosefont.nSizeMax = this.maxSize;
				}
				if (!SafeNativeMethods.ChooseFont(choosefont))
				{
					result = false;
				}
				else
				{
					NativeMethods.LOGFONT logfont2 = (NativeMethods.LOGFONT)UnsafeNativeMethods.PtrToStructure(intPtr, typeof(NativeMethods.LOGFONT));
					if (logfont2.lfFaceName != null && logfont2.lfFaceName.Length > 0)
					{
						logfont = logfont2;
						this.UpdateFont(logfont);
						this.UpdateColor(choosefont.rgbColors);
					}
					result = true;
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(intPtr);
				}
			}
			return result;
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x000A8468 File Offset: 0x000A6668
		internal void SetOption(int option, bool value)
		{
			if (value)
			{
				this.options |= option;
				return;
			}
			this.options &= ~option;
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x000A848B File Offset: 0x000A668B
		private bool ShouldSerializeFont()
		{
			return !this.Font.Equals(Control.DefaultFont);
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x000A84A0 File Offset: 0x000A66A0
		public override string ToString()
		{
			string str = base.ToString();
			return str + ",  Font: " + this.Font.ToString();
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x000A84CA File Offset: 0x000A66CA
		private void UpdateColor(int rgb)
		{
			if (ColorTranslator.ToWin32(this.color) != rgb)
			{
				this.color = ColorTranslator.FromOle(rgb);
				this.usingDefaultIndirectColor = false;
			}
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x000A84F0 File Offset: 0x000A66F0
		private void UpdateFont(NativeMethods.LOGFONT lf)
		{
			IntPtr dc = UnsafeNativeMethods.GetDC(NativeMethods.NullHandleRef);
			try
			{
				Font font = null;
				try
				{
					IntSecurity.UnmanagedCode.Assert();
					try
					{
						font = Font.FromLogFont(lf, dc);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					this.font = ControlPaint.FontInPoints(font);
				}
				finally
				{
					if (font != null)
					{
						font.Dispose();
					}
				}
			}
			finally
			{
				UnsafeNativeMethods.ReleaseDC(NativeMethods.NullHandleRef, new HandleRef(null, dc));
			}
		}

		// Token: 0x04000F06 RID: 3846
		protected static readonly object EventApply = new object();

		// Token: 0x04000F07 RID: 3847
		private const int defaultMinSize = 0;

		// Token: 0x04000F08 RID: 3848
		private const int defaultMaxSize = 0;

		// Token: 0x04000F09 RID: 3849
		private int options;

		// Token: 0x04000F0A RID: 3850
		private Font font;

		// Token: 0x04000F0B RID: 3851
		private Color color;

		// Token: 0x04000F0C RID: 3852
		private int minSize;

		// Token: 0x04000F0D RID: 3853
		private int maxSize;

		// Token: 0x04000F0E RID: 3854
		private bool showColor;

		// Token: 0x04000F0F RID: 3855
		private bool usingDefaultIndirectColor;
	}
}
