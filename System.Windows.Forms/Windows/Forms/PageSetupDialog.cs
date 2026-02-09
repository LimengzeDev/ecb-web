using System;
using System.ComponentModel;
using System.Drawing.Printing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x0200043B RID: 1083
	[DefaultProperty("Document")]
	[SRDescription("DescriptionPageSetupDialog")]
	public sealed class PageSetupDialog : CommonDialog
	{
		// Token: 0x06004B58 RID: 19288 RVA: 0x000A7A4F File Offset: 0x000A5C4F
		public PageSetupDialog()
		{
			this.Reset();
		}

		// Token: 0x17001277 RID: 4727
		// (get) Token: 0x06004B59 RID: 19289 RVA: 0x00136B64 File Offset: 0x00134D64
		// (set) Token: 0x06004B5A RID: 19290 RVA: 0x00136B6C File Offset: 0x00134D6C
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("PSDallowMarginsDescr")]
		public bool AllowMargins
		{
			get
			{
				return this.allowMargins;
			}
			set
			{
				this.allowMargins = value;
			}
		}

		// Token: 0x17001278 RID: 4728
		// (get) Token: 0x06004B5B RID: 19291 RVA: 0x00136B75 File Offset: 0x00134D75
		// (set) Token: 0x06004B5C RID: 19292 RVA: 0x00136B7D File Offset: 0x00134D7D
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("PSDallowOrientationDescr")]
		public bool AllowOrientation
		{
			get
			{
				return this.allowOrientation;
			}
			set
			{
				this.allowOrientation = value;
			}
		}

		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x06004B5D RID: 19293 RVA: 0x00136B86 File Offset: 0x00134D86
		// (set) Token: 0x06004B5E RID: 19294 RVA: 0x00136B8E File Offset: 0x00134D8E
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("PSDallowPaperDescr")]
		public bool AllowPaper
		{
			get
			{
				return this.allowPaper;
			}
			set
			{
				this.allowPaper = value;
			}
		}

		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x06004B5F RID: 19295 RVA: 0x00136B97 File Offset: 0x00134D97
		// (set) Token: 0x06004B60 RID: 19296 RVA: 0x00136B9F File Offset: 0x00134D9F
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("PSDallowPrinterDescr")]
		public bool AllowPrinter
		{
			get
			{
				return this.allowPrinter;
			}
			set
			{
				this.allowPrinter = value;
			}
		}

		// Token: 0x1700127B RID: 4731
		// (get) Token: 0x06004B61 RID: 19297 RVA: 0x00136BA8 File Offset: 0x00134DA8
		// (set) Token: 0x06004B62 RID: 19298 RVA: 0x00136BB0 File Offset: 0x00134DB0
		[SRCategory("CatData")]
		[DefaultValue(null)]
		[SRDescription("PDdocumentDescr")]
		public PrintDocument Document
		{
			get
			{
				return this.printDocument;
			}
			set
			{
				this.printDocument = value;
				if (this.printDocument != null)
				{
					this.pageSettings = this.printDocument.DefaultPageSettings;
					this.printerSettings = this.printDocument.PrinterSettings;
				}
			}
		}

		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x06004B63 RID: 19299 RVA: 0x00136BE3 File Offset: 0x00134DE3
		// (set) Token: 0x06004B64 RID: 19300 RVA: 0x00136BEB File Offset: 0x00134DEB
		[DefaultValue(false)]
		[SRDescription("PSDenableMetricDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public bool EnableMetric
		{
			get
			{
				return this.enableMetric;
			}
			set
			{
				this.enableMetric = value;
			}
		}

		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x06004B65 RID: 19301 RVA: 0x00136BF4 File Offset: 0x00134DF4
		// (set) Token: 0x06004B66 RID: 19302 RVA: 0x00136BFC File Offset: 0x00134DFC
		[SRCategory("CatData")]
		[SRDescription("PSDminMarginsDescr")]
		public Margins MinMargins
		{
			get
			{
				return this.minMargins;
			}
			set
			{
				if (value == null)
				{
					value = new Margins(0, 0, 0, 0);
				}
				this.minMargins = value;
			}
		}

		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x06004B67 RID: 19303 RVA: 0x00136C19 File Offset: 0x00134E19
		// (set) Token: 0x06004B68 RID: 19304 RVA: 0x00136C21 File Offset: 0x00134E21
		[SRCategory("CatData")]
		[DefaultValue(null)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("PSDpageSettingsDescr")]
		public PageSettings PageSettings
		{
			get
			{
				return this.pageSettings;
			}
			set
			{
				this.pageSettings = value;
				this.printDocument = null;
			}
		}

		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x06004B69 RID: 19305 RVA: 0x00136C31 File Offset: 0x00134E31
		// (set) Token: 0x06004B6A RID: 19306 RVA: 0x00136C39 File Offset: 0x00134E39
		[SRCategory("CatData")]
		[DefaultValue(null)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("PSDprinterSettingsDescr")]
		public PrinterSettings PrinterSettings
		{
			get
			{
				return this.printerSettings;
			}
			set
			{
				this.printerSettings = value;
				this.printDocument = null;
			}
		}

		// Token: 0x17001280 RID: 4736
		// (get) Token: 0x06004B6B RID: 19307 RVA: 0x00136C49 File Offset: 0x00134E49
		// (set) Token: 0x06004B6C RID: 19308 RVA: 0x00136C51 File Offset: 0x00134E51
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("PSDshowHelpDescr")]
		public bool ShowHelp
		{
			get
			{
				return this.showHelp;
			}
			set
			{
				this.showHelp = value;
			}
		}

		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x06004B6D RID: 19309 RVA: 0x00136C5A File Offset: 0x00134E5A
		// (set) Token: 0x06004B6E RID: 19310 RVA: 0x00136C62 File Offset: 0x00134E62
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("PSDshowNetworkDescr")]
		public bool ShowNetwork
		{
			get
			{
				return this.showNetwork;
			}
			set
			{
				this.showNetwork = value;
			}
		}

		// Token: 0x06004B6F RID: 19311 RVA: 0x00136C6C File Offset: 0x00134E6C
		private int GetFlags()
		{
			int num = 0;
			num |= 8192;
			if (!this.allowMargins)
			{
				num |= 16;
			}
			if (!this.allowOrientation)
			{
				num |= 256;
			}
			if (!this.allowPaper)
			{
				num |= 512;
			}
			if (!this.allowPrinter || this.printerSettings == null)
			{
				num |= 32;
			}
			if (this.showHelp)
			{
				num |= 2048;
			}
			if (!this.showNetwork)
			{
				num |= 2097152;
			}
			if (this.minMargins != null)
			{
				num |= 1;
			}
			if (this.pageSettings.Margins != null)
			{
				num |= 2;
			}
			return num;
		}

		// Token: 0x06004B70 RID: 19312 RVA: 0x00136D10 File Offset: 0x00134F10
		public override void Reset()
		{
			this.allowMargins = true;
			this.allowOrientation = true;
			this.allowPaper = true;
			this.allowPrinter = true;
			this.MinMargins = null;
			this.pageSettings = null;
			this.printDocument = null;
			this.printerSettings = null;
			this.showHelp = false;
			this.showNetwork = true;
		}

		// Token: 0x06004B71 RID: 19313 RVA: 0x00136D63 File Offset: 0x00134F63
		private void ResetMinMargins()
		{
			this.MinMargins = null;
		}

		// Token: 0x06004B72 RID: 19314 RVA: 0x00136D6C File Offset: 0x00134F6C
		private bool ShouldSerializeMinMargins()
		{
			return this.minMargins.Left != 0 || this.minMargins.Right != 0 || this.minMargins.Top != 0 || this.minMargins.Bottom != 0;
		}

		// Token: 0x06004B73 RID: 19315 RVA: 0x00136DA8 File Offset: 0x00134FA8
		private static void UpdateSettings(NativeMethods.PAGESETUPDLG data, PageSettings pageSettings, PrinterSettings printerSettings)
		{
			IntSecurity.AllPrintingAndUnmanagedCode.Assert();
			try
			{
				pageSettings.SetHdevmode(data.hDevMode);
				if (printerSettings != null)
				{
					printerSettings.SetHdevmode(data.hDevMode);
					printerSettings.SetHdevnames(data.hDevNames);
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			Margins margins = new Margins();
			margins.Left = data.marginLeft;
			margins.Top = data.marginTop;
			margins.Right = data.marginRight;
			margins.Bottom = data.marginBottom;
			PrinterUnit fromUnit = ((data.Flags & 8) != 0) ? PrinterUnit.HundredthsOfAMillimeter : PrinterUnit.ThousandthsOfAnInch;
			pageSettings.Margins = PrinterUnitConvert.Convert(margins, fromUnit, PrinterUnit.Display);
		}

		// Token: 0x06004B74 RID: 19316 RVA: 0x00136E54 File Offset: 0x00135054
		protected override bool RunDialog(IntPtr hwndOwner)
		{
			IntSecurity.SafePrinting.Demand();
			NativeMethods.WndProc lpfnPageSetupHook = new NativeMethods.WndProc(this.HookProc);
			if (this.pageSettings == null)
			{
				throw new ArgumentException(SR.GetString("PSDcantShowWithoutPage"));
			}
			NativeMethods.PAGESETUPDLG pagesetupdlg = new NativeMethods.PAGESETUPDLG();
			pagesetupdlg.lStructSize = Marshal.SizeOf(pagesetupdlg);
			pagesetupdlg.Flags = this.GetFlags();
			pagesetupdlg.hwndOwner = hwndOwner;
			pagesetupdlg.lpfnPageSetupHook = lpfnPageSetupHook;
			PrinterUnit toUnit = PrinterUnit.ThousandthsOfAnInch;
			if (this.EnableMetric)
			{
				StringBuilder stringBuilder = new StringBuilder(2);
				int localeInfo = UnsafeNativeMethods.GetLocaleInfo(NativeMethods.LOCALE_USER_DEFAULT, 13, stringBuilder, stringBuilder.Capacity);
				if (localeInfo > 0 && int.Parse(stringBuilder.ToString(), CultureInfo.InvariantCulture) == 0)
				{
					toUnit = PrinterUnit.HundredthsOfAMillimeter;
				}
			}
			if (this.MinMargins != null)
			{
				Margins margins = PrinterUnitConvert.Convert(this.MinMargins, PrinterUnit.Display, toUnit);
				pagesetupdlg.minMarginLeft = margins.Left;
				pagesetupdlg.minMarginTop = margins.Top;
				pagesetupdlg.minMarginRight = margins.Right;
				pagesetupdlg.minMarginBottom = margins.Bottom;
			}
			if (this.pageSettings.Margins != null)
			{
				Margins margins2 = PrinterUnitConvert.Convert(this.pageSettings.Margins, PrinterUnit.Display, toUnit);
				pagesetupdlg.marginLeft = margins2.Left;
				pagesetupdlg.marginTop = margins2.Top;
				pagesetupdlg.marginRight = margins2.Right;
				pagesetupdlg.marginBottom = margins2.Bottom;
			}
			pagesetupdlg.marginLeft = Math.Max(pagesetupdlg.marginLeft, pagesetupdlg.minMarginLeft);
			pagesetupdlg.marginTop = Math.Max(pagesetupdlg.marginTop, pagesetupdlg.minMarginTop);
			pagesetupdlg.marginRight = Math.Max(pagesetupdlg.marginRight, pagesetupdlg.minMarginRight);
			pagesetupdlg.marginBottom = Math.Max(pagesetupdlg.marginBottom, pagesetupdlg.minMarginBottom);
			PrinterSettings printerSettings = (this.printerSettings == null) ? this.pageSettings.PrinterSettings : this.printerSettings;
			IntSecurity.AllPrintingAndUnmanagedCode.Assert();
			try
			{
				pagesetupdlg.hDevMode = printerSettings.GetHdevmode(this.pageSettings);
				pagesetupdlg.hDevNames = printerSettings.GetHdevnames();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			bool result;
			try
			{
				if (!UnsafeNativeMethods.PageSetupDlg(pagesetupdlg))
				{
					result = false;
				}
				else
				{
					PageSetupDialog.UpdateSettings(pagesetupdlg, this.pageSettings, this.printerSettings);
					result = true;
				}
			}
			finally
			{
				UnsafeNativeMethods.GlobalFree(new HandleRef(pagesetupdlg, pagesetupdlg.hDevMode));
				UnsafeNativeMethods.GlobalFree(new HandleRef(pagesetupdlg, pagesetupdlg.hDevNames));
			}
			return result;
		}

		// Token: 0x0400278A RID: 10122
		private PrintDocument printDocument;

		// Token: 0x0400278B RID: 10123
		private PageSettings pageSettings;

		// Token: 0x0400278C RID: 10124
		private PrinterSettings printerSettings;

		// Token: 0x0400278D RID: 10125
		private bool allowMargins;

		// Token: 0x0400278E RID: 10126
		private bool allowOrientation;

		// Token: 0x0400278F RID: 10127
		private bool allowPaper;

		// Token: 0x04002790 RID: 10128
		private bool allowPrinter;

		// Token: 0x04002791 RID: 10129
		private Margins minMargins;

		// Token: 0x04002792 RID: 10130
		private bool showHelp;

		// Token: 0x04002793 RID: 10131
		private bool showNetwork;

		// Token: 0x04002794 RID: 10132
		private bool enableMetric;
	}
}
