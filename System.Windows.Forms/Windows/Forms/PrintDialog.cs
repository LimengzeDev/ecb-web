using System;
using System.ComponentModel;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Windows.Forms
{
	// Token: 0x0200043D RID: 1085
	[DefaultProperty("Document")]
	[SRDescription("DescriptionPrintDialog")]
	[Designer("System.Windows.Forms.Design.PrintDialogDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public sealed class PrintDialog : CommonDialog
	{
		// Token: 0x06004B7C RID: 19324 RVA: 0x000A7A4F File Offset: 0x000A5C4F
		public PrintDialog()
		{
			this.Reset();
		}

		// Token: 0x17001283 RID: 4739
		// (get) Token: 0x06004B7D RID: 19325 RVA: 0x00137289 File Offset: 0x00135489
		// (set) Token: 0x06004B7E RID: 19326 RVA: 0x00137291 File Offset: 0x00135491
		[DefaultValue(false)]
		[SRDescription("PDallowCurrentPageDescr")]
		public bool AllowCurrentPage
		{
			get
			{
				return this.allowCurrentPage;
			}
			set
			{
				this.allowCurrentPage = value;
			}
		}

		// Token: 0x17001284 RID: 4740
		// (get) Token: 0x06004B7F RID: 19327 RVA: 0x0013729A File Offset: 0x0013549A
		// (set) Token: 0x06004B80 RID: 19328 RVA: 0x001372A2 File Offset: 0x001354A2
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("PDallowPagesDescr")]
		public bool AllowSomePages
		{
			get
			{
				return this.allowPages;
			}
			set
			{
				this.allowPages = value;
			}
		}

		// Token: 0x17001285 RID: 4741
		// (get) Token: 0x06004B81 RID: 19329 RVA: 0x001372AB File Offset: 0x001354AB
		// (set) Token: 0x06004B82 RID: 19330 RVA: 0x001372B3 File Offset: 0x001354B3
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("PDallowPrintToFileDescr")]
		public bool AllowPrintToFile
		{
			get
			{
				return this.allowPrintToFile;
			}
			set
			{
				this.allowPrintToFile = value;
			}
		}

		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x06004B83 RID: 19331 RVA: 0x001372BC File Offset: 0x001354BC
		// (set) Token: 0x06004B84 RID: 19332 RVA: 0x001372C4 File Offset: 0x001354C4
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("PDallowSelectionDescr")]
		public bool AllowSelection
		{
			get
			{
				return this.allowSelection;
			}
			set
			{
				this.allowSelection = value;
			}
		}

		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x06004B85 RID: 19333 RVA: 0x001372CD File Offset: 0x001354CD
		// (set) Token: 0x06004B86 RID: 19334 RVA: 0x001372D5 File Offset: 0x001354D5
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
				if (this.printDocument == null)
				{
					this.settings = new PrinterSettings();
					return;
				}
				this.settings = this.printDocument.PrinterSettings;
			}
		}

		// Token: 0x17001288 RID: 4744
		// (get) Token: 0x06004B87 RID: 19335 RVA: 0x00137303 File Offset: 0x00135503
		private PageSettings PageSettings
		{
			get
			{
				if (this.Document == null)
				{
					return this.PrinterSettings.DefaultPageSettings;
				}
				return this.Document.DefaultPageSettings;
			}
		}

		// Token: 0x17001289 RID: 4745
		// (get) Token: 0x06004B88 RID: 19336 RVA: 0x00137324 File Offset: 0x00135524
		// (set) Token: 0x06004B89 RID: 19337 RVA: 0x0013733F File Offset: 0x0013553F
		[SRCategory("CatData")]
		[DefaultValue(null)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("PDprinterSettingsDescr")]
		public PrinterSettings PrinterSettings
		{
			get
			{
				if (this.settings == null)
				{
					this.settings = new PrinterSettings();
				}
				return this.settings;
			}
			set
			{
				if (value != this.PrinterSettings)
				{
					this.settings = value;
					this.printDocument = null;
				}
			}
		}

		// Token: 0x1700128A RID: 4746
		// (get) Token: 0x06004B8A RID: 19338 RVA: 0x00137358 File Offset: 0x00135558
		// (set) Token: 0x06004B8B RID: 19339 RVA: 0x00137360 File Offset: 0x00135560
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("PDprintToFileDescr")]
		public bool PrintToFile
		{
			get
			{
				return this.printToFile;
			}
			set
			{
				this.printToFile = value;
			}
		}

		// Token: 0x1700128B RID: 4747
		// (get) Token: 0x06004B8C RID: 19340 RVA: 0x00137369 File Offset: 0x00135569
		// (set) Token: 0x06004B8D RID: 19341 RVA: 0x00137371 File Offset: 0x00135571
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("PDshowHelpDescr")]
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

		// Token: 0x1700128C RID: 4748
		// (get) Token: 0x06004B8E RID: 19342 RVA: 0x0013737A File Offset: 0x0013557A
		// (set) Token: 0x06004B8F RID: 19343 RVA: 0x00137382 File Offset: 0x00135582
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("PDshowNetworkDescr")]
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

		// Token: 0x1700128D RID: 4749
		// (get) Token: 0x06004B90 RID: 19344 RVA: 0x0013738B File Offset: 0x0013558B
		// (set) Token: 0x06004B91 RID: 19345 RVA: 0x00137393 File Offset: 0x00135593
		[DefaultValue(false)]
		[SRDescription("PDuseEXDialog")]
		public bool UseEXDialog
		{
			get
			{
				return this.useEXDialog;
			}
			set
			{
				this.useEXDialog = value;
			}
		}

		// Token: 0x06004B92 RID: 19346 RVA: 0x0013739C File Offset: 0x0013559C
		private int GetFlags()
		{
			int num = 0;
			if (!this.UseEXDialog || Environment.OSVersion.Platform != PlatformID.Win32NT || Environment.OSVersion.Version.Major < 5)
			{
				num |= 4096;
			}
			if (!this.allowCurrentPage)
			{
				num |= 8388608;
			}
			if (!this.allowPages)
			{
				num |= 8;
			}
			if (!this.allowPrintToFile)
			{
				num |= 524288;
			}
			if (!this.allowSelection)
			{
				num |= 4;
			}
			num |= (int)this.PrinterSettings.PrintRange;
			if (this.printToFile)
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
			if (this.PrinterSettings.Collate)
			{
				num |= 16;
			}
			return num;
		}

		// Token: 0x06004B93 RID: 19347 RVA: 0x00137460 File Offset: 0x00135660
		public override void Reset()
		{
			this.allowCurrentPage = false;
			this.allowPages = false;
			this.allowPrintToFile = true;
			this.allowSelection = false;
			this.printDocument = null;
			this.printToFile = false;
			this.settings = null;
			this.showHelp = false;
			this.showNetwork = true;
		}

		// Token: 0x06004B94 RID: 19348 RVA: 0x001374AC File Offset: 0x001356AC
		internal static NativeMethods.PRINTDLG CreatePRINTDLG()
		{
			NativeMethods.PRINTDLG printdlg;
			if (IntPtr.Size == 4)
			{
				printdlg = new NativeMethods.PRINTDLG_32();
			}
			else
			{
				printdlg = new NativeMethods.PRINTDLG_64();
			}
			printdlg.lStructSize = Marshal.SizeOf(printdlg);
			printdlg.hwndOwner = IntPtr.Zero;
			printdlg.hDevMode = IntPtr.Zero;
			printdlg.hDevNames = IntPtr.Zero;
			printdlg.Flags = 0;
			printdlg.hDC = IntPtr.Zero;
			printdlg.nFromPage = 1;
			printdlg.nToPage = 1;
			printdlg.nMinPage = 0;
			printdlg.nMaxPage = 9999;
			printdlg.nCopies = 1;
			printdlg.hInstance = IntPtr.Zero;
			printdlg.lCustData = IntPtr.Zero;
			printdlg.lpfnPrintHook = null;
			printdlg.lpfnSetupHook = null;
			printdlg.lpPrintTemplateName = null;
			printdlg.lpSetupTemplateName = null;
			printdlg.hPrintTemplate = IntPtr.Zero;
			printdlg.hSetupTemplate = IntPtr.Zero;
			return printdlg;
		}

		// Token: 0x06004B95 RID: 19349 RVA: 0x00137580 File Offset: 0x00135780
		internal static NativeMethods.PRINTDLGEX CreatePRINTDLGEX()
		{
			NativeMethods.PRINTDLGEX printdlgex = new NativeMethods.PRINTDLGEX();
			printdlgex.lStructSize = Marshal.SizeOf(printdlgex);
			printdlgex.hwndOwner = IntPtr.Zero;
			printdlgex.hDevMode = IntPtr.Zero;
			printdlgex.hDevNames = IntPtr.Zero;
			printdlgex.hDC = IntPtr.Zero;
			printdlgex.Flags = 0;
			printdlgex.Flags2 = 0;
			printdlgex.ExclusionFlags = 0;
			printdlgex.nPageRanges = 0;
			printdlgex.nMaxPageRanges = 1;
			printdlgex.pageRanges = UnsafeNativeMethods.GlobalAlloc(64, printdlgex.nMaxPageRanges * Marshal.SizeOf(typeof(NativeMethods.PRINTPAGERANGE)));
			printdlgex.nMinPage = 0;
			printdlgex.nMaxPage = 9999;
			printdlgex.nCopies = 1;
			printdlgex.hInstance = IntPtr.Zero;
			printdlgex.lpPrintTemplateName = null;
			printdlgex.nPropertyPages = 0;
			printdlgex.lphPropertyPages = IntPtr.Zero;
			printdlgex.nStartPage = NativeMethods.START_PAGE_GENERAL;
			printdlgex.dwResultAction = 0;
			return printdlgex;
		}

		// Token: 0x06004B96 RID: 19350 RVA: 0x00137664 File Offset: 0x00135864
		protected override bool RunDialog(IntPtr hwndOwner)
		{
			IntSecurity.SafePrinting.Demand();
			NativeMethods.WndProc hookProcPtr = new NativeMethods.WndProc(this.HookProc);
			bool result;
			if (!this.UseEXDialog || Environment.OSVersion.Platform != PlatformID.Win32NT || Environment.OSVersion.Version.Major < 5)
			{
				NativeMethods.PRINTDLG data = PrintDialog.CreatePRINTDLG();
				result = this.ShowPrintDialog(hwndOwner, hookProcPtr, data);
			}
			else
			{
				NativeMethods.PRINTDLGEX data2 = PrintDialog.CreatePRINTDLGEX();
				result = this.ShowPrintDialog(hwndOwner, data2);
			}
			return result;
		}

		// Token: 0x06004B97 RID: 19351 RVA: 0x001376D4 File Offset: 0x001358D4
		private bool ShowPrintDialog(IntPtr hwndOwner, NativeMethods.WndProc hookProcPtr, NativeMethods.PRINTDLG data)
		{
			data.Flags = this.GetFlags();
			data.nCopies = this.PrinterSettings.Copies;
			data.hwndOwner = hwndOwner;
			data.lpfnPrintHook = hookProcPtr;
			IntSecurity.AllPrintingAndUnmanagedCode.Assert();
			try
			{
				if (this.PageSettings == null)
				{
					data.hDevMode = this.PrinterSettings.GetHdevmode();
				}
				else
				{
					data.hDevMode = this.PrinterSettings.GetHdevmode(this.PageSettings);
				}
				data.hDevNames = this.PrinterSettings.GetHdevnames();
			}
			catch (InvalidPrinterException)
			{
				data.hDevMode = IntPtr.Zero;
				data.hDevNames = IntPtr.Zero;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			bool result;
			try
			{
				if (this.AllowSomePages)
				{
					if (this.PrinterSettings.FromPage < this.PrinterSettings.MinimumPage || this.PrinterSettings.FromPage > this.PrinterSettings.MaximumPage)
					{
						throw new ArgumentException(SR.GetString("PDpageOutOfRange", new object[]
						{
							"FromPage"
						}));
					}
					if (this.PrinterSettings.ToPage < this.PrinterSettings.MinimumPage || this.PrinterSettings.ToPage > this.PrinterSettings.MaximumPage)
					{
						throw new ArgumentException(SR.GetString("PDpageOutOfRange", new object[]
						{
							"ToPage"
						}));
					}
					if (this.PrinterSettings.ToPage < this.PrinterSettings.FromPage)
					{
						throw new ArgumentException(SR.GetString("PDpageOutOfRange", new object[]
						{
							"FromPage"
						}));
					}
					data.nFromPage = (short)this.PrinterSettings.FromPage;
					data.nToPage = (short)this.PrinterSettings.ToPage;
					data.nMinPage = (short)this.PrinterSettings.MinimumPage;
					data.nMaxPage = (short)this.PrinterSettings.MaximumPage;
				}
				if (!UnsafeNativeMethods.PrintDlg(data))
				{
					result = false;
				}
				else
				{
					IntSecurity.AllPrintingAndUnmanagedCode.Assert();
					try
					{
						PrintDialog.UpdatePrinterSettings(data.hDevMode, data.hDevNames, data.nCopies, data.Flags, this.settings, this.PageSettings);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					this.PrintToFile = ((data.Flags & 32) != 0);
					this.PrinterSettings.PrintToFile = this.PrintToFile;
					if (this.AllowSomePages)
					{
						this.PrinterSettings.FromPage = (int)data.nFromPage;
						this.PrinterSettings.ToPage = (int)data.nToPage;
					}
					if ((data.Flags & 262144) == 0 && Environment.OSVersion.Version.Major >= 6)
					{
						this.PrinterSettings.Copies = data.nCopies;
						this.PrinterSettings.Collate = ((data.Flags & 16) == 16);
					}
					result = true;
				}
			}
			finally
			{
				UnsafeNativeMethods.GlobalFree(new HandleRef(data, data.hDevMode));
				UnsafeNativeMethods.GlobalFree(new HandleRef(data, data.hDevNames));
			}
			return result;
		}

		// Token: 0x06004B98 RID: 19352 RVA: 0x00137A10 File Offset: 0x00135C10
		private unsafe bool ShowPrintDialog(IntPtr hwndOwner, NativeMethods.PRINTDLGEX data)
		{
			data.Flags = this.GetFlags();
			data.nCopies = (int)this.PrinterSettings.Copies;
			data.hwndOwner = hwndOwner;
			IntSecurity.AllPrintingAndUnmanagedCode.Assert();
			try
			{
				if (this.PageSettings == null)
				{
					data.hDevMode = this.PrinterSettings.GetHdevmode();
				}
				else
				{
					data.hDevMode = this.PrinterSettings.GetHdevmode(this.PageSettings);
				}
				data.hDevNames = this.PrinterSettings.GetHdevnames();
			}
			catch (InvalidPrinterException)
			{
				data.hDevMode = IntPtr.Zero;
				data.hDevNames = IntPtr.Zero;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			bool result;
			try
			{
				if (this.AllowSomePages)
				{
					if (this.PrinterSettings.FromPage < this.PrinterSettings.MinimumPage || this.PrinterSettings.FromPage > this.PrinterSettings.MaximumPage)
					{
						throw new ArgumentException(SR.GetString("PDpageOutOfRange", new object[]
						{
							"FromPage"
						}));
					}
					if (this.PrinterSettings.ToPage < this.PrinterSettings.MinimumPage || this.PrinterSettings.ToPage > this.PrinterSettings.MaximumPage)
					{
						throw new ArgumentException(SR.GetString("PDpageOutOfRange", new object[]
						{
							"ToPage"
						}));
					}
					if (this.PrinterSettings.ToPage < this.PrinterSettings.FromPage)
					{
						throw new ArgumentException(SR.GetString("PDpageOutOfRange", new object[]
						{
							"FromPage"
						}));
					}
					int* ptr = (int*)((void*)data.pageRanges);
					*ptr = this.PrinterSettings.FromPage;
					ptr++;
					*ptr = this.PrinterSettings.ToPage;
					data.nPageRanges = 1;
					data.nMinPage = this.PrinterSettings.MinimumPage;
					data.nMaxPage = this.PrinterSettings.MaximumPage;
				}
				data.Flags &= -2099201;
				int hr = UnsafeNativeMethods.PrintDlgEx(data);
				if (NativeMethods.Failed(hr) || data.dwResultAction == 0)
				{
					result = false;
				}
				else
				{
					IntSecurity.AllPrintingAndUnmanagedCode.Assert();
					try
					{
						PrintDialog.UpdatePrinterSettings(data.hDevMode, data.hDevNames, (short)data.nCopies, data.Flags, this.PrinterSettings, this.PageSettings);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					this.PrintToFile = ((data.Flags & 32) != 0);
					this.PrinterSettings.PrintToFile = this.PrintToFile;
					if (this.AllowSomePages)
					{
						int* ptr2 = (int*)((void*)data.pageRanges);
						this.PrinterSettings.FromPage = *ptr2;
						ptr2++;
						this.PrinterSettings.ToPage = *ptr2;
					}
					if ((data.Flags & 262144) == 0 && Environment.OSVersion.Version.Major >= 6)
					{
						this.PrinterSettings.Copies = (short)data.nCopies;
						this.PrinterSettings.Collate = ((data.Flags & 16) == 16);
					}
					result = (data.dwResultAction == 1);
				}
			}
			finally
			{
				if (data.hDevMode != IntPtr.Zero)
				{
					UnsafeNativeMethods.GlobalFree(new HandleRef(data, data.hDevMode));
				}
				if (data.hDevNames != IntPtr.Zero)
				{
					UnsafeNativeMethods.GlobalFree(new HandleRef(data, data.hDevNames));
				}
				if (data.pageRanges != IntPtr.Zero)
				{
					UnsafeNativeMethods.GlobalFree(new HandleRef(data, data.pageRanges));
				}
			}
			return result;
		}

		// Token: 0x06004B99 RID: 19353 RVA: 0x00137DCC File Offset: 0x00135FCC
		private static void UpdatePrinterSettings(IntPtr hDevMode, IntPtr hDevNames, short copies, int flags, PrinterSettings settings, PageSettings pageSettings)
		{
			settings.SetHdevmode(hDevMode);
			settings.SetHdevnames(hDevNames);
			if (pageSettings != null)
			{
				pageSettings.SetHdevmode(hDevMode);
			}
			if (settings.Copies == 1)
			{
				settings.Copies = copies;
			}
			settings.PrintRange = (PrintRange)(flags & 4194307);
		}

		// Token: 0x0400279A RID: 10138
		private const int printRangeMask = 4194307;

		// Token: 0x0400279B RID: 10139
		private PrinterSettings settings;

		// Token: 0x0400279C RID: 10140
		private PrintDocument printDocument;

		// Token: 0x0400279D RID: 10141
		private bool allowCurrentPage;

		// Token: 0x0400279E RID: 10142
		private bool allowPages;

		// Token: 0x0400279F RID: 10143
		private bool allowPrintToFile;

		// Token: 0x040027A0 RID: 10144
		private bool allowSelection;

		// Token: 0x040027A1 RID: 10145
		private bool printToFile;

		// Token: 0x040027A2 RID: 10146
		private bool showHelp;

		// Token: 0x040027A3 RID: 10147
		private bool showNetwork;

		// Token: 0x040027A4 RID: 10148
		private bool useEXDialog;
	}
}
