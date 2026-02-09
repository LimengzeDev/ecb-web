using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Imaging;
using System.Drawing.Internal;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace System.Drawing.Printing
{
	// Token: 0x02000064 RID: 100
	[Serializable]
	public class PrinterSettings : ICloneable
	{
		// Token: 0x0600079E RID: 1950 RVA: 0x0001EB28 File Offset: 0x0001CD28
		public PrinterSettings()
		{
			this.defaultPageSettings = new PageSettings(this);
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x0001EB81 File Offset: 0x0001CD81
		public bool CanDuplex
		{
			get
			{
				return this.DeviceCapabilities(7, IntPtr.Zero, 0) == 1;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x0001EB93 File Offset: 0x0001CD93
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x0001EBB0 File Offset: 0x0001CDB0
		public short Copies
		{
			get
			{
				if (this.copies != -1)
				{
					return this.copies;
				}
				return this.GetModeField(ModeField.Copies, 1);
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"value",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				IntSecurity.SafePrinting.Demand();
				this.copies = value;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x0001EC10 File Offset: 0x0001CE10
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x0001EC37 File Offset: 0x0001CE37
		public bool Collate
		{
			get
			{
				if (!this.collate.IsDefault)
				{
					return (bool)this.collate;
				}
				return this.GetModeField(ModeField.Collate, 0) == 1;
			}
			set
			{
				this.collate = value;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x0001EC45 File Offset: 0x0001CE45
		public PageSettings DefaultPageSettings
		{
			get
			{
				return this.defaultPageSettings;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x0001EC4D File Offset: 0x0001CE4D
		internal string DriverName
		{
			get
			{
				return this.driverName;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x0001EC55 File Offset: 0x0001CE55
		// (set) Token: 0x060007A7 RID: 1959 RVA: 0x0001EC6F File Offset: 0x0001CE6F
		public Duplex Duplex
		{
			get
			{
				if (this.duplex != Duplex.Default)
				{
					return this.duplex;
				}
				return (Duplex)this.GetModeField(ModeField.Duplex, 1);
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, -1, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(Duplex));
				}
				this.duplex = value;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x0001EC9E File Offset: 0x0001CE9E
		// (set) Token: 0x060007A9 RID: 1961 RVA: 0x0001ECA8 File Offset: 0x0001CEA8
		public int FromPage
		{
			get
			{
				return this.fromPage;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"value",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.fromPage = value;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x0001ED00 File Offset: 0x0001CF00
		public static PrinterSettings.StringCollection InstalledPrinters
		{
			get
			{
				IntSecurity.AllPrinting.Demand();
				int level;
				int num;
				if (Environment.OSVersion.Platform == PlatformID.Win32NT)
				{
					level = 4;
					if (IntPtr.Size == 8)
					{
						num = IntPtr.Size * 2 + Marshal.SizeOf(typeof(int)) + 4;
					}
					else
					{
						num = IntPtr.Size * 2 + Marshal.SizeOf(typeof(int));
					}
				}
				else
				{
					level = 5;
					num = IntPtr.Size * 2 + Marshal.SizeOf(typeof(int)) * 3;
				}
				IntSecurity.UnmanagedCode.Assert();
				string[] array;
				try
				{
					int num2;
					int num3;
					SafeNativeMethods.EnumPrinters(6, null, level, IntPtr.Zero, 0, out num2, out num3);
					IntPtr intPtr = Marshal.AllocCoTaskMem(num2);
					int num4 = SafeNativeMethods.EnumPrinters(6, null, level, intPtr, num2, out num2, out num3);
					array = new string[num3];
					if (num4 == 0)
					{
						Marshal.FreeCoTaskMem(intPtr);
						throw new Win32Exception();
					}
					for (int i = 0; i < num3; i++)
					{
						IntPtr ptr = Marshal.ReadIntPtr((IntPtr)(checked((long)intPtr + unchecked((long)(checked(i * num))))));
						array[i] = Marshal.PtrToStringAuto(ptr);
					}
					Marshal.FreeCoTaskMem(intPtr);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				return new PrinterSettings.StringCollection(array);
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x0001EE2C File Offset: 0x0001D02C
		public bool IsDefaultPrinter
		{
			get
			{
				return this.printerName == null || this.printerName == PrinterSettings.GetDefaultPrinterName();
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x0001EE48 File Offset: 0x0001D048
		public bool IsPlotter
		{
			get
			{
				return this.GetDeviceCaps(2, 2) == 0;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x0001EE55 File Offset: 0x0001D055
		public bool IsValid
		{
			get
			{
				return this.DeviceCapabilities(18, IntPtr.Zero, -1) != -1;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x0001EE6B File Offset: 0x0001D06B
		public int LandscapeAngle
		{
			get
			{
				return this.DeviceCapabilities(17, IntPtr.Zero, 0);
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x0001EE7B File Offset: 0x0001D07B
		public int MaximumCopies
		{
			get
			{
				return this.DeviceCapabilities(18, IntPtr.Zero, 1);
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x0001EE8B File Offset: 0x0001D08B
		// (set) Token: 0x060007B1 RID: 1969 RVA: 0x0001EE94 File Offset: 0x0001D094
		public int MaximumPage
		{
			get
			{
				return this.maxPage;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"value",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.maxPage = value;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0001EEEA File Offset: 0x0001D0EA
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x0001EEF4 File Offset: 0x0001D0F4
		public int MinimumPage
		{
			get
			{
				return this.minPage;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"value",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.minPage = value;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0001EF4A File Offset: 0x0001D14A
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x0001EF52 File Offset: 0x0001D152
		internal string OutputPort
		{
			get
			{
				return this.outputPort;
			}
			set
			{
				this.outputPort = value;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0001EF5C File Offset: 0x0001D15C
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x0001EF7F File Offset: 0x0001D17F
		public string PrintFileName
		{
			get
			{
				string text = this.OutputPort;
				if (!string.IsNullOrEmpty(text))
				{
					IntSecurity.DemandReadFileIO(text);
				}
				return text;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentNullException(value);
				}
				IntSecurity.DemandWriteFileIO(value);
				this.OutputPort = value;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0001EF9D File Offset: 0x0001D19D
		public PrinterSettings.PaperSizeCollection PaperSizes
		{
			get
			{
				return new PrinterSettings.PaperSizeCollection(this.Get_PaperSizes());
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x0001EFAA File Offset: 0x0001D1AA
		public PrinterSettings.PaperSourceCollection PaperSources
		{
			get
			{
				return new PrinterSettings.PaperSourceCollection(this.Get_PaperSources());
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x0001EFB7 File Offset: 0x0001D1B7
		// (set) Token: 0x060007BB RID: 1979 RVA: 0x0001EFBF File Offset: 0x0001D1BF
		internal bool PrintDialogDisplayed
		{
			get
			{
				return this.printDialogDisplayed;
			}
			set
			{
				IntSecurity.AllPrinting.Demand();
				this.printDialogDisplayed = value;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x0001EFD2 File Offset: 0x0001D1D2
		// (set) Token: 0x060007BD RID: 1981 RVA: 0x0001EFDA File Offset: 0x0001D1DA
		public PrintRange PrintRange
		{
			get
			{
				return this.printRange;
			}
			set
			{
				if (!Enum.IsDefined(typeof(PrintRange), value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(PrintRange));
				}
				this.printRange = value;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x0001F010 File Offset: 0x0001D210
		// (set) Token: 0x060007BF RID: 1983 RVA: 0x0001F018 File Offset: 0x0001D218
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

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x0001F021 File Offset: 0x0001D221
		// (set) Token: 0x060007C1 RID: 1985 RVA: 0x0001F033 File Offset: 0x0001D233
		public string PrinterName
		{
			get
			{
				IntSecurity.AllPrinting.Demand();
				return this.PrinterNameInternal;
			}
			set
			{
				IntSecurity.AllPrinting.Demand();
				this.PrinterNameInternal = value;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x0001F046 File Offset: 0x0001D246
		// (set) Token: 0x060007C3 RID: 1987 RVA: 0x0001F05C File Offset: 0x0001D25C
		private string PrinterNameInternal
		{
			get
			{
				if (this.printerName == null)
				{
					return PrinterSettings.GetDefaultPrinterName();
				}
				return this.printerName;
			}
			set
			{
				this.cachedDevmode = null;
				this.extrainfo = null;
				this.printerName = value;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x0001F073 File Offset: 0x0001D273
		public PrinterSettings.PrinterResolutionCollection PrinterResolutions
		{
			get
			{
				return new PrinterSettings.PrinterResolutionCollection(this.Get_PrinterResolutions());
			}
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x0001F080 File Offset: 0x0001D280
		public bool IsDirectPrintingSupported(ImageFormat imageFormat)
		{
			bool result = false;
			if (imageFormat.Equals(ImageFormat.Jpeg) || imageFormat.Equals(ImageFormat.Png))
			{
				int num = imageFormat.Equals(ImageFormat.Jpeg) ? 4119 : 4120;
				int num2 = 0;
				DeviceContext deviceContext = this.CreateInformationContext(this.DefaultPageSettings);
				HandleRef hDC = new HandleRef(deviceContext, deviceContext.Hdc);
				try
				{
					result = (SafeNativeMethods.ExtEscape(hDC, 8, Marshal.SizeOf(typeof(int)), ref num, 0, out num2) > 0);
				}
				finally
				{
					deviceContext.Dispose();
				}
			}
			return result;
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0001F11C File Offset: 0x0001D31C
		public bool IsDirectPrintingSupported(Image image)
		{
			bool result = false;
			if (image.RawFormat.Equals(ImageFormat.Jpeg) || image.RawFormat.Equals(ImageFormat.Png))
			{
				MemoryStream memoryStream = new MemoryStream();
				try
				{
					image.Save(memoryStream, image.RawFormat);
					memoryStream.Position = 0L;
					using (BufferedStream bufferedStream = new BufferedStream(memoryStream))
					{
						int num = (int)bufferedStream.Length;
						byte[] array = new byte[num];
						int num2 = bufferedStream.Read(array, 0, num);
						int nEscape = image.RawFormat.Equals(ImageFormat.Jpeg) ? 4119 : 4120;
						int num3 = 0;
						DeviceContext deviceContext = this.CreateInformationContext(this.DefaultPageSettings);
						HandleRef hDC = new HandleRef(deviceContext, deviceContext.Hdc);
						try
						{
							bool flag = SafeNativeMethods.ExtEscape(hDC, 8, Marshal.SizeOf(typeof(int)), ref nEscape, 0, out num3) > 0;
							if (flag)
							{
								result = (SafeNativeMethods.ExtEscape(hDC, nEscape, num, array, Marshal.SizeOf(typeof(int)), out num3) > 0 && num3 == 1);
							}
						}
						finally
						{
							deviceContext.Dispose();
						}
					}
				}
				finally
				{
					memoryStream.Close();
				}
			}
			return result;
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0001F264 File Offset: 0x0001D464
		public bool SupportsColor
		{
			get
			{
				return this.GetDeviceCaps(12, 1) > 1;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x0001F272 File Offset: 0x0001D472
		// (set) Token: 0x060007C9 RID: 1993 RVA: 0x0001F27C File Offset: 0x0001D47C
		public int ToPage
		{
			get
			{
				return this.toPage;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"value",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.toPage = value;
			}
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0001F2D4 File Offset: 0x0001D4D4
		public object Clone()
		{
			PrinterSettings printerSettings = (PrinterSettings)base.MemberwiseClone();
			printerSettings.printDialogDisplayed = false;
			return printerSettings;
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0001F2F8 File Offset: 0x0001D4F8
		internal DeviceContext CreateDeviceContext(PageSettings pageSettings)
		{
			IntPtr hdevmodeInternal = this.GetHdevmodeInternal();
			DeviceContext result = null;
			try
			{
				IntSecurity.AllPrintingAndUnmanagedCode.Assert();
				try
				{
					pageSettings.CopyToHdevmode(hdevmodeInternal);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				result = this.CreateDeviceContext(hdevmodeInternal);
			}
			finally
			{
				SafeNativeMethods.GlobalFree(new HandleRef(null, hdevmodeInternal));
			}
			return result;
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0001F35C File Offset: 0x0001D55C
		internal DeviceContext CreateDeviceContext(IntPtr hdevmode)
		{
			IntPtr handle = SafeNativeMethods.GlobalLock(new HandleRef(null, hdevmode));
			DeviceContext result = DeviceContext.CreateDC(this.DriverName, this.PrinterNameInternal, null, new HandleRef(null, handle));
			SafeNativeMethods.GlobalUnlock(new HandleRef(null, hdevmode));
			return result;
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x0001F3A0 File Offset: 0x0001D5A0
		internal DeviceContext CreateInformationContext(PageSettings pageSettings)
		{
			IntPtr hdevmodeInternal = this.GetHdevmodeInternal();
			DeviceContext result;
			try
			{
				IntSecurity.AllPrintingAndUnmanagedCode.Assert();
				try
				{
					pageSettings.CopyToHdevmode(hdevmodeInternal);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				result = this.CreateInformationContext(hdevmodeInternal);
			}
			finally
			{
				SafeNativeMethods.GlobalFree(new HandleRef(null, hdevmodeInternal));
			}
			return result;
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x0001F404 File Offset: 0x0001D604
		internal DeviceContext CreateInformationContext(IntPtr hdevmode)
		{
			IntPtr handle = SafeNativeMethods.GlobalLock(new HandleRef(null, hdevmode));
			DeviceContext result = DeviceContext.CreateIC(this.DriverName, this.PrinterNameInternal, null, new HandleRef(null, handle));
			SafeNativeMethods.GlobalUnlock(new HandleRef(null, hdevmode));
			return result;
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x0001F446 File Offset: 0x0001D646
		public Graphics CreateMeasurementGraphics()
		{
			return this.CreateMeasurementGraphics(this.DefaultPageSettings);
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x0001F454 File Offset: 0x0001D654
		public Graphics CreateMeasurementGraphics(bool honorOriginAtMargins)
		{
			Graphics graphics = this.CreateMeasurementGraphics();
			if (graphics != null && honorOriginAtMargins)
			{
				IntSecurity.AllPrintingAndUnmanagedCode.Assert();
				try
				{
					graphics.TranslateTransform(-this.defaultPageSettings.HardMarginX, -this.defaultPageSettings.HardMarginY);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				graphics.TranslateTransform((float)this.defaultPageSettings.Margins.Left, (float)this.defaultPageSettings.Margins.Top);
			}
			return graphics;
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x0001F4DC File Offset: 0x0001D6DC
		public Graphics CreateMeasurementGraphics(PageSettings pageSettings)
		{
			DeviceContext deviceContext = this.CreateDeviceContext(pageSettings);
			Graphics graphics = Graphics.FromHdcInternal(deviceContext.Hdc);
			graphics.PrintingHelper = deviceContext;
			return graphics;
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x0001F508 File Offset: 0x0001D708
		public Graphics CreateMeasurementGraphics(PageSettings pageSettings, bool honorOriginAtMargins)
		{
			Graphics graphics = this.CreateMeasurementGraphics();
			if (graphics != null && honorOriginAtMargins)
			{
				IntSecurity.AllPrintingAndUnmanagedCode.Assert();
				try
				{
					graphics.TranslateTransform(-pageSettings.HardMarginX, -pageSettings.HardMarginY);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				graphics.TranslateTransform((float)pageSettings.Margins.Left, (float)pageSettings.Margins.Top);
			}
			return graphics;
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x0001F57C File Offset: 0x0001D77C
		private static SafeNativeMethods.PRINTDLGX86 CreatePRINTDLGX86()
		{
			return new SafeNativeMethods.PRINTDLGX86
			{
				lStructSize = Marshal.SizeOf(typeof(SafeNativeMethods.PRINTDLGX86)),
				hwndOwner = IntPtr.Zero,
				hDevMode = IntPtr.Zero,
				hDevNames = IntPtr.Zero,
				Flags = 0,
				hwndOwner = IntPtr.Zero,
				hDC = IntPtr.Zero,
				nFromPage = 1,
				nToPage = 1,
				nMinPage = 0,
				nMaxPage = 9999,
				nCopies = 1,
				hInstance = IntPtr.Zero,
				lCustData = IntPtr.Zero,
				lpfnPrintHook = IntPtr.Zero,
				lpfnSetupHook = IntPtr.Zero,
				lpPrintTemplateName = null,
				lpSetupTemplateName = null,
				hPrintTemplate = IntPtr.Zero,
				hSetupTemplate = IntPtr.Zero
			};
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0001F65C File Offset: 0x0001D85C
		private static SafeNativeMethods.PRINTDLG CreatePRINTDLG()
		{
			return new SafeNativeMethods.PRINTDLG
			{
				lStructSize = Marshal.SizeOf(typeof(SafeNativeMethods.PRINTDLG)),
				hwndOwner = IntPtr.Zero,
				hDevMode = IntPtr.Zero,
				hDevNames = IntPtr.Zero,
				Flags = 0,
				hwndOwner = IntPtr.Zero,
				hDC = IntPtr.Zero,
				nFromPage = 1,
				nToPage = 1,
				nMinPage = 0,
				nMaxPage = 9999,
				nCopies = 1,
				hInstance = IntPtr.Zero,
				lCustData = IntPtr.Zero,
				lpfnPrintHook = IntPtr.Zero,
				lpfnSetupHook = IntPtr.Zero,
				lpPrintTemplateName = null,
				lpSetupTemplateName = null,
				hPrintTemplate = IntPtr.Zero,
				hSetupTemplate = IntPtr.Zero
			};
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0001F73C File Offset: 0x0001D93C
		private int DeviceCapabilities(short capability, IntPtr pointerToBuffer, int defaultValue)
		{
			IntSecurity.AllPrinting.Assert();
			string text = this.PrinterName;
			CodeAccessPermission.RevertAssert();
			IntSecurity.UnmanagedCode.Assert();
			return PrinterSettings.FastDeviceCapabilities(capability, pointerToBuffer, defaultValue, text);
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0001F774 File Offset: 0x0001D974
		private static int FastDeviceCapabilities(short capability, IntPtr pointerToBuffer, int defaultValue, string printerName)
		{
			int num = SafeNativeMethods.DeviceCapabilities(printerName, PrinterSettings.GetOutputPort(), capability, pointerToBuffer, IntPtr.Zero);
			if (num == -1)
			{
				return defaultValue;
			}
			return num;
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x0001F79C File Offset: 0x0001D99C
		private static string GetDefaultPrinterName()
		{
			IntSecurity.UnmanagedCode.Assert();
			if (IntPtr.Size == 8)
			{
				SafeNativeMethods.PRINTDLG printdlg = PrinterSettings.CreatePRINTDLG();
				printdlg.Flags = 1024;
				if (!SafeNativeMethods.PrintDlg(printdlg))
				{
					return SR.GetString("NoDefaultPrinter");
				}
				IntPtr hDevNames = printdlg.hDevNames;
				IntPtr intPtr = SafeNativeMethods.GlobalLock(new HandleRef(printdlg, hDevNames));
				if (intPtr == IntPtr.Zero)
				{
					throw new Win32Exception();
				}
				string result = PrinterSettings.ReadOneDEVNAME(intPtr, 1);
				SafeNativeMethods.GlobalUnlock(new HandleRef(printdlg, hDevNames));
				intPtr = IntPtr.Zero;
				SafeNativeMethods.GlobalFree(new HandleRef(printdlg, printdlg.hDevNames));
				SafeNativeMethods.GlobalFree(new HandleRef(printdlg, printdlg.hDevMode));
				return result;
			}
			else
			{
				SafeNativeMethods.PRINTDLGX86 printdlgx = PrinterSettings.CreatePRINTDLGX86();
				printdlgx.Flags = 1024;
				if (!SafeNativeMethods.PrintDlg(printdlgx))
				{
					return SR.GetString("NoDefaultPrinter");
				}
				IntPtr hDevNames2 = printdlgx.hDevNames;
				IntPtr intPtr2 = SafeNativeMethods.GlobalLock(new HandleRef(printdlgx, hDevNames2));
				if (intPtr2 == IntPtr.Zero)
				{
					throw new Win32Exception();
				}
				string result2 = PrinterSettings.ReadOneDEVNAME(intPtr2, 1);
				SafeNativeMethods.GlobalUnlock(new HandleRef(printdlgx, hDevNames2));
				intPtr2 = IntPtr.Zero;
				SafeNativeMethods.GlobalFree(new HandleRef(printdlgx, printdlgx.hDevNames));
				SafeNativeMethods.GlobalFree(new HandleRef(printdlgx, printdlgx.hDevMode));
				return result2;
			}
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0001F8F0 File Offset: 0x0001DAF0
		private static string GetOutputPort()
		{
			IntSecurity.UnmanagedCode.Assert();
			if (IntPtr.Size == 8)
			{
				SafeNativeMethods.PRINTDLG printdlg = PrinterSettings.CreatePRINTDLG();
				printdlg.Flags = 1024;
				if (!SafeNativeMethods.PrintDlg(printdlg))
				{
					return SR.GetString("NoDefaultPrinter");
				}
				IntPtr hDevNames = printdlg.hDevNames;
				IntPtr intPtr = SafeNativeMethods.GlobalLock(new HandleRef(printdlg, hDevNames));
				if (intPtr == IntPtr.Zero)
				{
					throw new Win32Exception();
				}
				string result = PrinterSettings.ReadOneDEVNAME(intPtr, 2);
				SafeNativeMethods.GlobalUnlock(new HandleRef(printdlg, hDevNames));
				intPtr = IntPtr.Zero;
				SafeNativeMethods.GlobalFree(new HandleRef(printdlg, printdlg.hDevNames));
				SafeNativeMethods.GlobalFree(new HandleRef(printdlg, printdlg.hDevMode));
				return result;
			}
			else
			{
				SafeNativeMethods.PRINTDLGX86 printdlgx = PrinterSettings.CreatePRINTDLGX86();
				printdlgx.Flags = 1024;
				if (!SafeNativeMethods.PrintDlg(printdlgx))
				{
					return SR.GetString("NoDefaultPrinter");
				}
				IntPtr hDevNames2 = printdlgx.hDevNames;
				IntPtr intPtr2 = SafeNativeMethods.GlobalLock(new HandleRef(printdlgx, hDevNames2));
				if (intPtr2 == IntPtr.Zero)
				{
					throw new Win32Exception();
				}
				string result2 = PrinterSettings.ReadOneDEVNAME(intPtr2, 2);
				SafeNativeMethods.GlobalUnlock(new HandleRef(printdlgx, hDevNames2));
				intPtr2 = IntPtr.Zero;
				SafeNativeMethods.GlobalFree(new HandleRef(printdlgx, printdlgx.hDevNames));
				SafeNativeMethods.GlobalFree(new HandleRef(printdlgx, printdlgx.hDevMode));
				return result2;
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0001FA44 File Offset: 0x0001DC44
		private int GetDeviceCaps(int capability, int defaultValue)
		{
			DeviceContext deviceContext = this.CreateInformationContext(this.DefaultPageSettings);
			int result = defaultValue;
			try
			{
				result = UnsafeNativeMethods.GetDeviceCaps(new HandleRef(deviceContext, deviceContext.Hdc), capability);
			}
			catch (InvalidPrinterException)
			{
			}
			finally
			{
				deviceContext.Dispose();
			}
			return result;
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0001FA9C File Offset: 0x0001DC9C
		public IntPtr GetHdevmode()
		{
			IntSecurity.AllPrintingAndUnmanagedCode.Demand();
			IntPtr hdevmodeInternal = this.GetHdevmodeInternal();
			this.defaultPageSettings.CopyToHdevmode(hdevmodeInternal);
			return hdevmodeInternal;
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x0001FAC7 File Offset: 0x0001DCC7
		internal IntPtr GetHdevmodeInternal()
		{
			return this.GetHdevmodeInternal(this.PrinterNameInternal);
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0001FAD8 File Offset: 0x0001DCD8
		private IntPtr GetHdevmodeInternal(string printer)
		{
			int num = SafeNativeMethods.DocumentProperties(NativeMethods.NullHandleRef, NativeMethods.NullHandleRef, printer, IntPtr.Zero, NativeMethods.NullHandleRef, 0);
			if (num < 1)
			{
				throw new InvalidPrinterException(this);
			}
			IntPtr intPtr = SafeNativeMethods.GlobalAlloc(2, (uint)num);
			IntPtr intPtr2 = SafeNativeMethods.GlobalLock(new HandleRef(null, intPtr));
			if (this.cachedDevmode != null)
			{
				Marshal.Copy(this.cachedDevmode, 0, intPtr2, (int)this.devmodebytes);
			}
			else
			{
				int num2 = SafeNativeMethods.DocumentProperties(NativeMethods.NullHandleRef, NativeMethods.NullHandleRef, printer, intPtr2, NativeMethods.NullHandleRef, 2);
				if (num2 < 0)
				{
					throw new Win32Exception();
				}
			}
			SafeNativeMethods.DEVMODE devmode = (SafeNativeMethods.DEVMODE)UnsafeNativeMethods.PtrToStructure(intPtr2, typeof(SafeNativeMethods.DEVMODE));
			if (this.extrainfo != null && this.extrabytes <= devmode.dmDriverExtra)
			{
				IntPtr destination = (IntPtr)(checked((long)intPtr2 + unchecked((long)devmode.dmSize)));
				Marshal.Copy(this.extrainfo, 0, destination, (int)this.extrabytes);
			}
			if ((devmode.dmFields & 256) == 256 && this.copies != -1)
			{
				devmode.dmCopies = this.copies;
			}
			if ((devmode.dmFields & 4096) == 4096 && this.duplex != Duplex.Default)
			{
				devmode.dmDuplex = (short)this.duplex;
			}
			if ((devmode.dmFields & 32768) == 32768 && this.collate.IsNotDefault)
			{
				devmode.dmCollate = (((bool)this.collate) ? 1 : 0);
			}
			Marshal.StructureToPtr(devmode, intPtr2, false);
			int num3 = SafeNativeMethods.DocumentProperties(NativeMethods.NullHandleRef, NativeMethods.NullHandleRef, printer, intPtr2, intPtr2, 10);
			if (num3 < 0)
			{
				SafeNativeMethods.GlobalFree(new HandleRef(null, intPtr));
				SafeNativeMethods.GlobalUnlock(new HandleRef(null, intPtr));
				return IntPtr.Zero;
			}
			SafeNativeMethods.GlobalUnlock(new HandleRef(null, intPtr));
			return intPtr;
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0001FC94 File Offset: 0x0001DE94
		public IntPtr GetHdevmode(PageSettings pageSettings)
		{
			IntSecurity.AllPrintingAndUnmanagedCode.Demand();
			IntPtr hdevmodeInternal = this.GetHdevmodeInternal();
			pageSettings.CopyToHdevmode(hdevmodeInternal);
			return hdevmodeInternal;
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0001FCBC File Offset: 0x0001DEBC
		public IntPtr GetHdevnames()
		{
			IntSecurity.AllPrintingAndUnmanagedCode.Demand();
			string text = this.PrinterName;
			string text2 = this.DriverName;
			string text3 = this.OutputPort;
			int num = checked(4 + text.Length + text2.Length + text3.Length);
			short num2 = (short)(8 / Marshal.SystemDefaultCharSize);
			uint dwBytes = (uint)(checked(Marshal.SystemDefaultCharSize * ((int)num2 + num)));
			IntPtr intPtr = SafeNativeMethods.GlobalAlloc(66, dwBytes);
			IntPtr intPtr2 = SafeNativeMethods.GlobalLock(new HandleRef(null, intPtr));
			Marshal.WriteInt16(intPtr2, num2);
			num2 += this.WriteOneDEVNAME(text2, intPtr2, (int)num2);
			Marshal.WriteInt16((IntPtr)(checked((long)intPtr2 + 2L)), num2);
			num2 += this.WriteOneDEVNAME(text, intPtr2, (int)num2);
			Marshal.WriteInt16((IntPtr)(checked((long)intPtr2 + 4L)), num2);
			num2 += this.WriteOneDEVNAME(text3, intPtr2, (int)num2);
			Marshal.WriteInt16((IntPtr)(checked((long)intPtr2 + 6L)), num2);
			SafeNativeMethods.GlobalUnlock(new HandleRef(null, intPtr));
			return intPtr;
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x0001FDBD File Offset: 0x0001DFBD
		internal short GetModeField(ModeField field, short defaultValue)
		{
			return this.GetModeField(field, defaultValue, IntPtr.Zero);
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0001FDCC File Offset: 0x0001DFCC
		internal short GetModeField(ModeField field, short defaultValue, IntPtr modeHandle)
		{
			bool flag = false;
			short result;
			try
			{
				if (modeHandle == IntPtr.Zero)
				{
					try
					{
						modeHandle = this.GetHdevmodeInternal();
						flag = true;
					}
					catch (InvalidPrinterException)
					{
						return defaultValue;
					}
				}
				IntPtr lparam = SafeNativeMethods.GlobalLock(new HandleRef(this, modeHandle));
				SafeNativeMethods.DEVMODE devmode = (SafeNativeMethods.DEVMODE)UnsafeNativeMethods.PtrToStructure(lparam, typeof(SafeNativeMethods.DEVMODE));
				switch (field)
				{
				case ModeField.Orientation:
					result = devmode.dmOrientation;
					break;
				case ModeField.PaperSize:
					result = devmode.dmPaperSize;
					break;
				case ModeField.PaperLength:
					result = devmode.dmPaperLength;
					break;
				case ModeField.PaperWidth:
					result = devmode.dmPaperWidth;
					break;
				case ModeField.Copies:
					result = devmode.dmCopies;
					break;
				case ModeField.DefaultSource:
					result = devmode.dmDefaultSource;
					break;
				case ModeField.PrintQuality:
					result = devmode.dmPrintQuality;
					break;
				case ModeField.Color:
					result = devmode.dmColor;
					break;
				case ModeField.Duplex:
					result = devmode.dmDuplex;
					break;
				case ModeField.YResolution:
					result = devmode.dmYResolution;
					break;
				case ModeField.TTOption:
					result = devmode.dmTTOption;
					break;
				case ModeField.Collate:
					result = devmode.dmCollate;
					break;
				default:
					result = defaultValue;
					break;
				}
				SafeNativeMethods.GlobalUnlock(new HandleRef(this, modeHandle));
			}
			finally
			{
				if (flag)
				{
					SafeNativeMethods.GlobalFree(new HandleRef(this, modeHandle));
				}
			}
			return result;
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0001FF08 File Offset: 0x0001E108
		internal PaperSize[] Get_PaperSizes()
		{
			IntSecurity.AllPrintingAndUnmanagedCode.Assert();
			string text = this.PrinterName;
			int num = PrinterSettings.FastDeviceCapabilities(16, IntPtr.Zero, -1, text);
			if (num == -1)
			{
				return new PaperSize[0];
			}
			int num2 = Marshal.SystemDefaultCharSize * 64;
			IntPtr intPtr = Marshal.AllocCoTaskMem(checked(num2 * num));
			PrinterSettings.FastDeviceCapabilities(16, intPtr, -1, text);
			IntPtr intPtr2 = Marshal.AllocCoTaskMem(2 * num);
			PrinterSettings.FastDeviceCapabilities(2, intPtr2, -1, text);
			IntPtr intPtr3 = Marshal.AllocCoTaskMem(8 * num);
			PrinterSettings.FastDeviceCapabilities(3, intPtr3, -1, text);
			PaperSize[] array = new PaperSize[num];
			for (int i = 0; i < num; i++)
			{
				checked
				{
					string text2 = Marshal.PtrToStringAuto((IntPtr)((long)intPtr + unchecked((long)(checked(num2 * i)))), 64);
					int num3 = text2.IndexOf('\0');
					if (num3 > -1)
					{
						text2 = text2.Substring(0, num3);
					}
					short kind = Marshal.ReadInt16((IntPtr)((long)intPtr2 + unchecked((long)(checked(i * 2)))));
					int value = Marshal.ReadInt32((IntPtr)((long)intPtr3 + unchecked((long)(checked(i * 8)))));
					int value2 = Marshal.ReadInt32((IntPtr)((long)intPtr3 + unchecked((long)(checked(i * 8))) + 4L));
					array[i] = new PaperSize((PaperKind)kind, text2, PrinterUnitConvert.Convert(value, PrinterUnit.TenthsOfAMillimeter, PrinterUnit.Display), PrinterUnitConvert.Convert(value2, PrinterUnit.TenthsOfAMillimeter, PrinterUnit.Display));
				}
			}
			Marshal.FreeCoTaskMem(intPtr);
			Marshal.FreeCoTaskMem(intPtr2);
			Marshal.FreeCoTaskMem(intPtr3);
			return array;
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00020060 File Offset: 0x0001E260
		internal PaperSource[] Get_PaperSources()
		{
			IntSecurity.AllPrintingAndUnmanagedCode.Assert();
			string text = this.PrinterName;
			int num = PrinterSettings.FastDeviceCapabilities(12, IntPtr.Zero, -1, text);
			if (num == -1)
			{
				return new PaperSource[0];
			}
			int num2 = Marshal.SystemDefaultCharSize * 24;
			IntPtr intPtr = Marshal.AllocCoTaskMem(checked(num2 * num));
			PrinterSettings.FastDeviceCapabilities(12, intPtr, -1, text);
			IntPtr intPtr2 = Marshal.AllocCoTaskMem(2 * num);
			PrinterSettings.FastDeviceCapabilities(6, intPtr2, -1, text);
			PaperSource[] array = new PaperSource[num];
			for (int i = 0; i < num; i++)
			{
				checked
				{
					string text2 = Marshal.PtrToStringAuto((IntPtr)((long)intPtr + unchecked((long)(checked(num2 * i)))), 24);
					int num3 = text2.IndexOf('\0');
					if (num3 > -1)
					{
						text2 = text2.Substring(0, num3);
					}
					short kind = Marshal.ReadInt16((IntPtr)((long)intPtr2 + unchecked((long)(checked(2 * i)))));
					array[i] = new PaperSource((PaperSourceKind)kind, text2);
				}
			}
			Marshal.FreeCoTaskMem(intPtr);
			Marshal.FreeCoTaskMem(intPtr2);
			return array;
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00020150 File Offset: 0x0001E350
		internal PrinterResolution[] Get_PrinterResolutions()
		{
			IntSecurity.AllPrintingAndUnmanagedCode.Assert();
			string text = this.PrinterName;
			int num = PrinterSettings.FastDeviceCapabilities(13, IntPtr.Zero, -1, text);
			if (num == -1)
			{
				return new PrinterResolution[]
				{
					new PrinterResolution(PrinterResolutionKind.High, -4, -1),
					new PrinterResolution(PrinterResolutionKind.Medium, -3, -1),
					new PrinterResolution(PrinterResolutionKind.Low, -2, -1),
					new PrinterResolution(PrinterResolutionKind.Draft, -1, -1)
				};
			}
			PrinterResolution[] array = new PrinterResolution[num + 4];
			array[0] = new PrinterResolution(PrinterResolutionKind.High, -4, -1);
			array[1] = new PrinterResolution(PrinterResolutionKind.Medium, -3, -1);
			array[2] = new PrinterResolution(PrinterResolutionKind.Low, -2, -1);
			array[3] = new PrinterResolution(PrinterResolutionKind.Draft, -1, -1);
			IntPtr intPtr = Marshal.AllocCoTaskMem(checked(8 * num));
			PrinterSettings.FastDeviceCapabilities(13, intPtr, -1, text);
			for (int i = 0; i < num; i++)
			{
				int x;
				int y;
				checked
				{
					x = Marshal.ReadInt32((IntPtr)((long)intPtr + unchecked((long)(checked(i * 8)))));
					y = Marshal.ReadInt32((IntPtr)((long)intPtr + unchecked((long)(checked(i * 8))) + 4L));
				}
				array[i + 4] = new PrinterResolution(PrinterResolutionKind.Custom, x, y);
			}
			Marshal.FreeCoTaskMem(intPtr);
			return array;
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00020268 File Offset: 0x0001E468
		private static string ReadOneDEVNAME(IntPtr pDevnames, int slot)
		{
			checked
			{
				int num = Marshal.SystemDefaultCharSize * (int)Marshal.ReadInt16((IntPtr)((long)pDevnames + unchecked((long)(checked(slot * 2)))));
				return Marshal.PtrToStringAuto((IntPtr)((long)pDevnames + unchecked((long)num)));
			}
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x000202A8 File Offset: 0x0001E4A8
		public void SetHdevmode(IntPtr hdevmode)
		{
			IntSecurity.AllPrintingAndUnmanagedCode.Demand();
			if (hdevmode == IntPtr.Zero)
			{
				throw new ArgumentException(SR.GetString("InvalidPrinterHandle", new object[]
				{
					hdevmode
				}));
			}
			IntPtr intPtr = SafeNativeMethods.GlobalLock(new HandleRef(null, hdevmode));
			SafeNativeMethods.DEVMODE devmode = (SafeNativeMethods.DEVMODE)UnsafeNativeMethods.PtrToStructure(intPtr, typeof(SafeNativeMethods.DEVMODE));
			this.devmodebytes = devmode.dmSize;
			if (this.devmodebytes > 0)
			{
				this.cachedDevmode = new byte[(int)this.devmodebytes];
				Marshal.Copy(intPtr, this.cachedDevmode, 0, (int)this.devmodebytes);
			}
			this.extrabytes = devmode.dmDriverExtra;
			if (this.extrabytes > 0)
			{
				this.extrainfo = new byte[(int)this.extrabytes];
				Marshal.Copy((IntPtr)(checked((long)intPtr + unchecked((long)devmode.dmSize))), this.extrainfo, 0, (int)this.extrabytes);
			}
			if ((devmode.dmFields & 256) == 256)
			{
				this.copies = devmode.dmCopies;
			}
			if ((devmode.dmFields & 4096) == 4096)
			{
				this.duplex = (Duplex)devmode.dmDuplex;
			}
			if ((devmode.dmFields & 32768) == 32768)
			{
				this.collate = (devmode.dmCollate == 1);
			}
			SafeNativeMethods.GlobalUnlock(new HandleRef(null, hdevmode));
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00020404 File Offset: 0x0001E604
		public void SetHdevnames(IntPtr hdevnames)
		{
			IntSecurity.AllPrintingAndUnmanagedCode.Demand();
			if (hdevnames == IntPtr.Zero)
			{
				throw new ArgumentException(SR.GetString("InvalidPrinterHandle", new object[]
				{
					hdevnames
				}));
			}
			IntPtr pDevnames = SafeNativeMethods.GlobalLock(new HandleRef(null, hdevnames));
			this.driverName = PrinterSettings.ReadOneDEVNAME(pDevnames, 0);
			this.printerName = PrinterSettings.ReadOneDEVNAME(pDevnames, 1);
			this.outputPort = PrinterSettings.ReadOneDEVNAME(pDevnames, 2);
			this.PrintDialogDisplayed = true;
			SafeNativeMethods.GlobalUnlock(new HandleRef(null, hdevnames));
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00020490 File Offset: 0x0001E690
		public override string ToString()
		{
			string text = IntSecurity.HasPermission(IntSecurity.AllPrinting) ? this.PrinterName : "<printer name unavailable>";
			return string.Concat(new string[]
			{
				"[PrinterSettings ",
				text,
				" Copies=",
				this.Copies.ToString(CultureInfo.InvariantCulture),
				" Collate=",
				this.Collate.ToString(CultureInfo.InvariantCulture),
				" Duplex=",
				TypeDescriptor.GetConverter(typeof(Duplex)).ConvertToString((int)this.Duplex),
				" FromPage=",
				this.FromPage.ToString(CultureInfo.InvariantCulture),
				" LandscapeAngle=",
				this.LandscapeAngle.ToString(CultureInfo.InvariantCulture),
				" MaximumCopies=",
				this.MaximumCopies.ToString(CultureInfo.InvariantCulture),
				" OutputPort=",
				this.OutputPort.ToString(CultureInfo.InvariantCulture),
				" ToPage=",
				this.ToPage.ToString(CultureInfo.InvariantCulture),
				"]"
			});
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x000205DC File Offset: 0x0001E7DC
		private short WriteOneDEVNAME(string str, IntPtr bufferStart, int index)
		{
			if (str == null)
			{
				str = "";
			}
			checked
			{
				IntPtr intPtr = (IntPtr)((long)bufferStart + unchecked((long)(checked(index * Marshal.SystemDefaultCharSize))));
				if (Marshal.SystemDefaultCharSize == 1)
				{
					byte[] bytes = Encoding.Default.GetBytes(str);
					Marshal.Copy(bytes, 0, intPtr, bytes.Length);
					Marshal.WriteByte((IntPtr)((long)intPtr + unchecked((long)bytes.Length)), 0);
				}
				else
				{
					char[] array = str.ToCharArray();
					Marshal.Copy(array, 0, intPtr, array.Length);
					Marshal.WriteInt16((IntPtr)((long)intPtr + unchecked((long)(checked(array.Length * 2)))), 0);
				}
				return (short)(str.Length + 1);
			}
		}

		// Token: 0x040006D2 RID: 1746
		private const int PADDING_IA64 = 4;

		// Token: 0x040006D3 RID: 1747
		private string printerName;

		// Token: 0x040006D4 RID: 1748
		private string driverName = "";

		// Token: 0x040006D5 RID: 1749
		private string outputPort = "";

		// Token: 0x040006D6 RID: 1750
		private bool printToFile;

		// Token: 0x040006D7 RID: 1751
		private bool printDialogDisplayed;

		// Token: 0x040006D8 RID: 1752
		private short extrabytes;

		// Token: 0x040006D9 RID: 1753
		private byte[] extrainfo;

		// Token: 0x040006DA RID: 1754
		private short copies = -1;

		// Token: 0x040006DB RID: 1755
		private Duplex duplex = Duplex.Default;

		// Token: 0x040006DC RID: 1756
		private TriState collate = TriState.Default;

		// Token: 0x040006DD RID: 1757
		private PageSettings defaultPageSettings;

		// Token: 0x040006DE RID: 1758
		private int fromPage;

		// Token: 0x040006DF RID: 1759
		private int toPage;

		// Token: 0x040006E0 RID: 1760
		private int maxPage = 9999;

		// Token: 0x040006E1 RID: 1761
		private int minPage;

		// Token: 0x040006E2 RID: 1762
		private PrintRange printRange;

		// Token: 0x040006E3 RID: 1763
		private short devmodebytes;

		// Token: 0x040006E4 RID: 1764
		private byte[] cachedDevmode;

		// Token: 0x0200011F RID: 287
		public class PaperSizeCollection : ICollection, IEnumerable
		{
			// Token: 0x06000F56 RID: 3926 RVA: 0x0002DA81 File Offset: 0x0002BC81
			public PaperSizeCollection(PaperSize[] array)
			{
				this.array = array;
			}

			// Token: 0x170003E8 RID: 1000
			// (get) Token: 0x06000F57 RID: 3927 RVA: 0x0002DA90 File Offset: 0x0002BC90
			public int Count
			{
				get
				{
					return this.array.Length;
				}
			}

			// Token: 0x170003E9 RID: 1001
			public virtual PaperSize this[int index]
			{
				get
				{
					return this.array[index];
				}
			}

			// Token: 0x06000F59 RID: 3929 RVA: 0x0002DAA4 File Offset: 0x0002BCA4
			public IEnumerator GetEnumerator()
			{
				return new PrinterSettings.ArrayEnumerator(this.array, 0, this.Count);
			}

			// Token: 0x170003EA RID: 1002
			// (get) Token: 0x06000F5A RID: 3930 RVA: 0x0002DAB8 File Offset: 0x0002BCB8
			int ICollection.Count
			{
				get
				{
					return this.Count;
				}
			}

			// Token: 0x170003EB RID: 1003
			// (get) Token: 0x06000F5B RID: 3931 RVA: 0x0001E38C File Offset: 0x0001C58C
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170003EC RID: 1004
			// (get) Token: 0x06000F5C RID: 3932 RVA: 0x0002DAC0 File Offset: 0x0002BCC0
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000F5D RID: 3933 RVA: 0x0002DAC3 File Offset: 0x0002BCC3
			void ICollection.CopyTo(Array array, int index)
			{
				Array.Copy(this.array, index, array, 0, this.array.Length);
			}

			// Token: 0x06000F5E RID: 3934 RVA: 0x0002DAC3 File Offset: 0x0002BCC3
			public void CopyTo(PaperSize[] paperSizes, int index)
			{
				Array.Copy(this.array, index, paperSizes, 0, this.array.Length);
			}

			// Token: 0x06000F5F RID: 3935 RVA: 0x0002DADB File Offset: 0x0002BCDB
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06000F60 RID: 3936 RVA: 0x0002DAE4 File Offset: 0x0002BCE4
			[EditorBrowsable(EditorBrowsableState.Never)]
			public int Add(PaperSize paperSize)
			{
				PaperSize[] array = new PaperSize[this.Count + 1];
				((ICollection)this).CopyTo(array, 0);
				array[this.Count] = paperSize;
				this.array = array;
				return this.Count;
			}

			// Token: 0x04000C68 RID: 3176
			private PaperSize[] array;
		}

		// Token: 0x02000120 RID: 288
		public class PaperSourceCollection : ICollection, IEnumerable
		{
			// Token: 0x06000F61 RID: 3937 RVA: 0x0002DB1D File Offset: 0x0002BD1D
			public PaperSourceCollection(PaperSource[] array)
			{
				this.array = array;
			}

			// Token: 0x170003ED RID: 1005
			// (get) Token: 0x06000F62 RID: 3938 RVA: 0x0002DB2C File Offset: 0x0002BD2C
			public int Count
			{
				get
				{
					return this.array.Length;
				}
			}

			// Token: 0x170003EE RID: 1006
			public virtual PaperSource this[int index]
			{
				get
				{
					return this.array[index];
				}
			}

			// Token: 0x06000F64 RID: 3940 RVA: 0x0002DB40 File Offset: 0x0002BD40
			public IEnumerator GetEnumerator()
			{
				return new PrinterSettings.ArrayEnumerator(this.array, 0, this.Count);
			}

			// Token: 0x170003EF RID: 1007
			// (get) Token: 0x06000F65 RID: 3941 RVA: 0x0002DB54 File Offset: 0x0002BD54
			int ICollection.Count
			{
				get
				{
					return this.Count;
				}
			}

			// Token: 0x170003F0 RID: 1008
			// (get) Token: 0x06000F66 RID: 3942 RVA: 0x0001E38C File Offset: 0x0001C58C
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170003F1 RID: 1009
			// (get) Token: 0x06000F67 RID: 3943 RVA: 0x0002DAC0 File Offset: 0x0002BCC0
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000F68 RID: 3944 RVA: 0x0002DB5C File Offset: 0x0002BD5C
			void ICollection.CopyTo(Array array, int index)
			{
				Array.Copy(this.array, index, array, 0, this.array.Length);
			}

			// Token: 0x06000F69 RID: 3945 RVA: 0x0002DB5C File Offset: 0x0002BD5C
			public void CopyTo(PaperSource[] paperSources, int index)
			{
				Array.Copy(this.array, index, paperSources, 0, this.array.Length);
			}

			// Token: 0x06000F6A RID: 3946 RVA: 0x0002DB74 File Offset: 0x0002BD74
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06000F6B RID: 3947 RVA: 0x0002DB7C File Offset: 0x0002BD7C
			[EditorBrowsable(EditorBrowsableState.Never)]
			public int Add(PaperSource paperSource)
			{
				PaperSource[] array = new PaperSource[this.Count + 1];
				((ICollection)this).CopyTo(array, 0);
				array[this.Count] = paperSource;
				this.array = array;
				return this.Count;
			}

			// Token: 0x04000C69 RID: 3177
			private PaperSource[] array;
		}

		// Token: 0x02000121 RID: 289
		public class PrinterResolutionCollection : ICollection, IEnumerable
		{
			// Token: 0x06000F6C RID: 3948 RVA: 0x0002DBB5 File Offset: 0x0002BDB5
			public PrinterResolutionCollection(PrinterResolution[] array)
			{
				this.array = array;
			}

			// Token: 0x170003F2 RID: 1010
			// (get) Token: 0x06000F6D RID: 3949 RVA: 0x0002DBC4 File Offset: 0x0002BDC4
			public int Count
			{
				get
				{
					return this.array.Length;
				}
			}

			// Token: 0x170003F3 RID: 1011
			public virtual PrinterResolution this[int index]
			{
				get
				{
					return this.array[index];
				}
			}

			// Token: 0x06000F6F RID: 3951 RVA: 0x0002DBD8 File Offset: 0x0002BDD8
			public IEnumerator GetEnumerator()
			{
				return new PrinterSettings.ArrayEnumerator(this.array, 0, this.Count);
			}

			// Token: 0x170003F4 RID: 1012
			// (get) Token: 0x06000F70 RID: 3952 RVA: 0x0002DBEC File Offset: 0x0002BDEC
			int ICollection.Count
			{
				get
				{
					return this.Count;
				}
			}

			// Token: 0x170003F5 RID: 1013
			// (get) Token: 0x06000F71 RID: 3953 RVA: 0x0001E38C File Offset: 0x0001C58C
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170003F6 RID: 1014
			// (get) Token: 0x06000F72 RID: 3954 RVA: 0x0002DAC0 File Offset: 0x0002BCC0
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000F73 RID: 3955 RVA: 0x0002DBF4 File Offset: 0x0002BDF4
			void ICollection.CopyTo(Array array, int index)
			{
				Array.Copy(this.array, index, array, 0, this.array.Length);
			}

			// Token: 0x06000F74 RID: 3956 RVA: 0x0002DBF4 File Offset: 0x0002BDF4
			public void CopyTo(PrinterResolution[] printerResolutions, int index)
			{
				Array.Copy(this.array, index, printerResolutions, 0, this.array.Length);
			}

			// Token: 0x06000F75 RID: 3957 RVA: 0x0002DC0C File Offset: 0x0002BE0C
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06000F76 RID: 3958 RVA: 0x0002DC14 File Offset: 0x0002BE14
			[EditorBrowsable(EditorBrowsableState.Never)]
			public int Add(PrinterResolution printerResolution)
			{
				PrinterResolution[] array = new PrinterResolution[this.Count + 1];
				((ICollection)this).CopyTo(array, 0);
				array[this.Count] = printerResolution;
				this.array = array;
				return this.Count;
			}

			// Token: 0x04000C6A RID: 3178
			private PrinterResolution[] array;
		}

		// Token: 0x02000122 RID: 290
		public class StringCollection : ICollection, IEnumerable
		{
			// Token: 0x06000F77 RID: 3959 RVA: 0x0002DC4D File Offset: 0x0002BE4D
			public StringCollection(string[] array)
			{
				this.array = array;
			}

			// Token: 0x170003F7 RID: 1015
			// (get) Token: 0x06000F78 RID: 3960 RVA: 0x0002DC5C File Offset: 0x0002BE5C
			public int Count
			{
				get
				{
					return this.array.Length;
				}
			}

			// Token: 0x170003F8 RID: 1016
			public virtual string this[int index]
			{
				get
				{
					return this.array[index];
				}
			}

			// Token: 0x06000F7A RID: 3962 RVA: 0x0002DC70 File Offset: 0x0002BE70
			public IEnumerator GetEnumerator()
			{
				return new PrinterSettings.ArrayEnumerator(this.array, 0, this.Count);
			}

			// Token: 0x170003F9 RID: 1017
			// (get) Token: 0x06000F7B RID: 3963 RVA: 0x0002DC84 File Offset: 0x0002BE84
			int ICollection.Count
			{
				get
				{
					return this.Count;
				}
			}

			// Token: 0x170003FA RID: 1018
			// (get) Token: 0x06000F7C RID: 3964 RVA: 0x0001E38C File Offset: 0x0001C58C
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170003FB RID: 1019
			// (get) Token: 0x06000F7D RID: 3965 RVA: 0x0002DAC0 File Offset: 0x0002BCC0
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000F7E RID: 3966 RVA: 0x0002DC8C File Offset: 0x0002BE8C
			void ICollection.CopyTo(Array array, int index)
			{
				Array.Copy(this.array, index, array, 0, this.array.Length);
			}

			// Token: 0x06000F7F RID: 3967 RVA: 0x0002DC8C File Offset: 0x0002BE8C
			public void CopyTo(string[] strings, int index)
			{
				Array.Copy(this.array, index, strings, 0, this.array.Length);
			}

			// Token: 0x06000F80 RID: 3968 RVA: 0x0002DCA4 File Offset: 0x0002BEA4
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06000F81 RID: 3969 RVA: 0x0002DCAC File Offset: 0x0002BEAC
			[EditorBrowsable(EditorBrowsableState.Never)]
			public int Add(string value)
			{
				string[] array = new string[this.Count + 1];
				((ICollection)this).CopyTo(array, 0);
				array[this.Count] = value;
				this.array = array;
				return this.Count;
			}

			// Token: 0x04000C6B RID: 3179
			private string[] array;
		}

		// Token: 0x02000123 RID: 291
		private class ArrayEnumerator : IEnumerator
		{
			// Token: 0x06000F82 RID: 3970 RVA: 0x0002DCE5 File Offset: 0x0002BEE5
			public ArrayEnumerator(object[] array, int startIndex, int count)
			{
				this.array = array;
				this.startIndex = startIndex;
				this.endIndex = this.index + count;
				this.index = this.startIndex;
			}

			// Token: 0x170003FC RID: 1020
			// (get) Token: 0x06000F83 RID: 3971 RVA: 0x0002DD15 File Offset: 0x0002BF15
			public object Current
			{
				get
				{
					return this.item;
				}
			}

			// Token: 0x06000F84 RID: 3972 RVA: 0x0002DD20 File Offset: 0x0002BF20
			public bool MoveNext()
			{
				if (this.index >= this.endIndex)
				{
					return false;
				}
				object[] array = this.array;
				int num = this.index;
				this.index = num + 1;
				this.item = array[num];
				return true;
			}

			// Token: 0x06000F85 RID: 3973 RVA: 0x0002DD5C File Offset: 0x0002BF5C
			public void Reset()
			{
				this.index = this.startIndex;
				this.item = null;
			}

			// Token: 0x04000C6C RID: 3180
			private object[] array;

			// Token: 0x04000C6D RID: 3181
			private object item;

			// Token: 0x04000C6E RID: 3182
			private int index;

			// Token: 0x04000C6F RID: 3183
			private int startIndex;

			// Token: 0x04000C70 RID: 3184
			private int endIndex;
		}
	}
}
