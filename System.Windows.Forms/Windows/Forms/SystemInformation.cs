using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using Microsoft.Win32;

namespace System.Windows.Forms
{
	// Token: 0x02000371 RID: 881
	public class SystemInformation
	{
		// Token: 0x0600373C RID: 14140 RVA: 0x000027DB File Offset: 0x000009DB
		private SystemInformation()
		{
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x0600373D RID: 14141 RVA: 0x000FA084 File Offset: 0x000F8284
		public static bool DragFullWindows
		{
			get
			{
				int num = 0;
				UnsafeNativeMethods.SystemParametersInfo(38, 0, ref num, 0);
				return num != 0;
			}
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x0600373E RID: 14142 RVA: 0x000FA0A4 File Offset: 0x000F82A4
		public static bool HighContrast
		{
			get
			{
				SystemInformation.EnsureSystemEvents();
				if (SystemInformation.systemEventsDirty)
				{
					NativeMethods.HIGHCONTRAST_I highcontrast_I = default(NativeMethods.HIGHCONTRAST_I);
					highcontrast_I.cbSize = Marshal.SizeOf(highcontrast_I);
					highcontrast_I.dwFlags = 0;
					highcontrast_I.lpszDefaultScheme = IntPtr.Zero;
					bool flag = UnsafeNativeMethods.SystemParametersInfo(66, highcontrast_I.cbSize, ref highcontrast_I, 0);
					if (flag)
					{
						SystemInformation.highContrast = ((highcontrast_I.dwFlags & 1) != 0);
					}
					else
					{
						SystemInformation.highContrast = false;
					}
					SystemInformation.systemEventsDirty = false;
				}
				return SystemInformation.highContrast;
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x0600373F RID: 14143 RVA: 0x000FA124 File Offset: 0x000F8324
		public static int MouseWheelScrollLines
		{
			get
			{
				if (SystemInformation.NativeMouseWheelSupport)
				{
					int result = 0;
					UnsafeNativeMethods.SystemParametersInfo(104, 0, ref result, 0);
					return result;
				}
				IntPtr intPtr = IntPtr.Zero;
				intPtr = UnsafeNativeMethods.FindWindow("MouseZ", "Magellan MSWHEEL");
				if (intPtr != IntPtr.Zero)
				{
					int msg = SafeNativeMethods.RegisterWindowMessage("MSH_SCROLL_LINES_MSG");
					int num = (int)UnsafeNativeMethods.SendMessage(new HandleRef(null, intPtr), msg, 0, 0);
					if (num != 0)
					{
						return num;
					}
				}
				return 3;
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06003740 RID: 14144 RVA: 0x000FA191 File Offset: 0x000F8391
		public static Size PrimaryMonitorSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(0), UnsafeNativeMethods.GetSystemMetrics(1));
			}
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06003741 RID: 14145 RVA: 0x000FA1A4 File Offset: 0x000F83A4
		public static int VerticalScrollBarWidth
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(2);
			}
		}

		// Token: 0x06003742 RID: 14146 RVA: 0x000FA1AC File Offset: 0x000F83AC
		public static int GetVerticalScrollBarWidthForDpi(int dpi)
		{
			if (DpiHelper.EnableDpiChangedMessageHandling)
			{
				return UnsafeNativeMethods.TryGetSystemMetricsForDpi(2, (uint)dpi);
			}
			return UnsafeNativeMethods.GetSystemMetrics(2);
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06003743 RID: 14147 RVA: 0x000FA1C3 File Offset: 0x000F83C3
		public static int HorizontalScrollBarHeight
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(3);
			}
		}

		// Token: 0x06003744 RID: 14148 RVA: 0x000FA1CB File Offset: 0x000F83CB
		public static int GetHorizontalScrollBarHeightForDpi(int dpi)
		{
			if (DpiHelper.EnableDpiChangedMessageHandling)
			{
				return UnsafeNativeMethods.TryGetSystemMetricsForDpi(3, (uint)dpi);
			}
			return UnsafeNativeMethods.GetSystemMetrics(3);
		}

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06003745 RID: 14149 RVA: 0x000FA1E2 File Offset: 0x000F83E2
		public static int CaptionHeight
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(4);
			}
		}

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06003746 RID: 14150 RVA: 0x000FA1EA File Offset: 0x000F83EA
		public static Size BorderSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(5), UnsafeNativeMethods.GetSystemMetrics(6));
			}
		}

		// Token: 0x06003747 RID: 14151 RVA: 0x000FA1FD File Offset: 0x000F83FD
		public static Size GetBorderSizeForDpi(int dpi)
		{
			if (DpiHelper.EnableDpiChangedMessageHandling)
			{
				return new Size(UnsafeNativeMethods.TryGetSystemMetricsForDpi(5, (uint)dpi), UnsafeNativeMethods.TryGetSystemMetricsForDpi(6, (uint)dpi));
			}
			return SystemInformation.BorderSize;
		}

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06003748 RID: 14152 RVA: 0x000FA21F File Offset: 0x000F841F
		public static Size FixedFrameBorderSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(7), UnsafeNativeMethods.GetSystemMetrics(8));
			}
		}

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06003749 RID: 14153 RVA: 0x000FA232 File Offset: 0x000F8432
		public static int VerticalScrollBarThumbHeight
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(9);
			}
		}

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x0600374A RID: 14154 RVA: 0x000FA23B File Offset: 0x000F843B
		public static int HorizontalScrollBarThumbWidth
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(10);
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x0600374B RID: 14155 RVA: 0x000FA244 File Offset: 0x000F8444
		public static Size IconSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(11), UnsafeNativeMethods.GetSystemMetrics(12));
			}
		}

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x0600374C RID: 14156 RVA: 0x000FA259 File Offset: 0x000F8459
		public static Size CursorSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(13), UnsafeNativeMethods.GetSystemMetrics(14));
			}
		}

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x0600374D RID: 14157 RVA: 0x000FA26E File Offset: 0x000F846E
		public static Font MenuFont
		{
			get
			{
				return SystemInformation.GetMenuFontHelper(0U, false);
			}
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x000FA277 File Offset: 0x000F8477
		public static Font GetMenuFontForDpi(int dpi)
		{
			return SystemInformation.GetMenuFontHelper((uint)dpi, DpiHelper.EnableDpiChangedMessageHandling);
		}

		// Token: 0x0600374F RID: 14159 RVA: 0x000FA284 File Offset: 0x000F8484
		private static Font GetMenuFontHelper(uint dpi, bool useDpi)
		{
			Font result = null;
			NativeMethods.NONCLIENTMETRICS nonclientmetrics = new NativeMethods.NONCLIENTMETRICS();
			bool flag;
			if (useDpi)
			{
				flag = UnsafeNativeMethods.TrySystemParametersInfoForDpi(41, nonclientmetrics.cbSize, nonclientmetrics, 0, dpi);
			}
			else
			{
				flag = UnsafeNativeMethods.SystemParametersInfo(41, nonclientmetrics.cbSize, nonclientmetrics, 0);
			}
			if (flag && nonclientmetrics.lfMenuFont != null)
			{
				IntSecurity.ObjectFromWin32Handle.Assert();
				try
				{
					result = Font.FromLogFont(nonclientmetrics.lfMenuFont);
				}
				catch
				{
					result = Control.DefaultFont;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			return result;
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06003750 RID: 14160 RVA: 0x000FA310 File Offset: 0x000F8510
		public static int MenuHeight
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(15);
			}
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06003751 RID: 14161 RVA: 0x000FA319 File Offset: 0x000F8519
		public static PowerStatus PowerStatus
		{
			get
			{
				if (SystemInformation.powerStatus == null)
				{
					SystemInformation.powerStatus = new PowerStatus();
				}
				return SystemInformation.powerStatus;
			}
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06003752 RID: 14162 RVA: 0x000FA334 File Offset: 0x000F8534
		public static Rectangle WorkingArea
		{
			get
			{
				NativeMethods.RECT rect = default(NativeMethods.RECT);
				UnsafeNativeMethods.SystemParametersInfo(48, 0, ref rect, 0);
				return Rectangle.FromLTRB(rect.left, rect.top, rect.right, rect.bottom);
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06003753 RID: 14163 RVA: 0x000FA372 File Offset: 0x000F8572
		public static int KanjiWindowHeight
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(18);
			}
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06003754 RID: 14164 RVA: 0x000FA37B File Offset: 0x000F857B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool MousePresent
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(19) != 0;
			}
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06003755 RID: 14165 RVA: 0x000FA387 File Offset: 0x000F8587
		public static int VerticalScrollBarArrowHeight
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(20);
			}
		}

		// Token: 0x06003756 RID: 14166 RVA: 0x000FA390 File Offset: 0x000F8590
		public static int VerticalScrollBarArrowHeightForDpi(int dpi)
		{
			return UnsafeNativeMethods.TryGetSystemMetricsForDpi(21, (uint)dpi);
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06003757 RID: 14167 RVA: 0x000FA39A File Offset: 0x000F859A
		public static int HorizontalScrollBarArrowWidth
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(21);
			}
		}

		// Token: 0x06003758 RID: 14168 RVA: 0x000FA3A3 File Offset: 0x000F85A3
		public static int GetHorizontalScrollBarArrowWidthForDpi(int dpi)
		{
			if (DpiHelper.EnableDpiChangedMessageHandling)
			{
				return UnsafeNativeMethods.TryGetSystemMetricsForDpi(21, (uint)dpi);
			}
			return UnsafeNativeMethods.GetSystemMetrics(21);
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06003759 RID: 14169 RVA: 0x000FA3BC File Offset: 0x000F85BC
		public static bool DebugOS
		{
			get
			{
				IntSecurity.SensitiveSystemInformation.Demand();
				return UnsafeNativeMethods.GetSystemMetrics(22) != 0;
			}
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x0600375A RID: 14170 RVA: 0x000FA3D2 File Offset: 0x000F85D2
		public static bool MouseButtonsSwapped
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(23) != 0;
			}
		}

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x0600375B RID: 14171 RVA: 0x000FA3DE File Offset: 0x000F85DE
		public static Size MinimumWindowSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(28), UnsafeNativeMethods.GetSystemMetrics(29));
			}
		}

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x0600375C RID: 14172 RVA: 0x000FA3F3 File Offset: 0x000F85F3
		public static Size CaptionButtonSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(30), UnsafeNativeMethods.GetSystemMetrics(31));
			}
		}

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x0600375D RID: 14173 RVA: 0x000FA408 File Offset: 0x000F8608
		public static Size FrameBorderSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(32), UnsafeNativeMethods.GetSystemMetrics(33));
			}
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x0600375E RID: 14174 RVA: 0x000FA41D File Offset: 0x000F861D
		public static Size MinWindowTrackSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(34), UnsafeNativeMethods.GetSystemMetrics(35));
			}
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x0600375F RID: 14175 RVA: 0x000FA432 File Offset: 0x000F8632
		public static Size DoubleClickSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(36), UnsafeNativeMethods.GetSystemMetrics(37));
			}
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06003760 RID: 14176 RVA: 0x000FA447 File Offset: 0x000F8647
		public static int DoubleClickTime
		{
			get
			{
				return SafeNativeMethods.GetDoubleClickTime();
			}
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06003761 RID: 14177 RVA: 0x000FA44E File Offset: 0x000F864E
		public static Size IconSpacingSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(38), UnsafeNativeMethods.GetSystemMetrics(39));
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06003762 RID: 14178 RVA: 0x000FA463 File Offset: 0x000F8663
		public static bool RightAlignedMenus
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(40) != 0;
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06003763 RID: 14179 RVA: 0x000FA46F File Offset: 0x000F866F
		public static bool PenWindows
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(41) != 0;
			}
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06003764 RID: 14180 RVA: 0x000FA47B File Offset: 0x000F867B
		public static bool DbcsEnabled
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(42) != 0;
			}
		}

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06003765 RID: 14181 RVA: 0x000FA487 File Offset: 0x000F8687
		public static int MouseButtons
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(43);
			}
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06003766 RID: 14182 RVA: 0x000FA490 File Offset: 0x000F8690
		public static bool Secure
		{
			get
			{
				IntSecurity.SensitiveSystemInformation.Demand();
				return UnsafeNativeMethods.GetSystemMetrics(44) != 0;
			}
		}

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06003767 RID: 14183 RVA: 0x000FA4A6 File Offset: 0x000F86A6
		public static Size Border3DSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(45), UnsafeNativeMethods.GetSystemMetrics(46));
			}
		}

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06003768 RID: 14184 RVA: 0x000FA4BB File Offset: 0x000F86BB
		public static Size MinimizedWindowSpacingSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(47), UnsafeNativeMethods.GetSystemMetrics(48));
			}
		}

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06003769 RID: 14185 RVA: 0x000FA4D0 File Offset: 0x000F86D0
		public static Size SmallIconSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(49), UnsafeNativeMethods.GetSystemMetrics(50));
			}
		}

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x0600376A RID: 14186 RVA: 0x000FA4E5 File Offset: 0x000F86E5
		public static int ToolWindowCaptionHeight
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(51);
			}
		}

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x0600376B RID: 14187 RVA: 0x000FA4EE File Offset: 0x000F86EE
		public static Size ToolWindowCaptionButtonSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(52), UnsafeNativeMethods.GetSystemMetrics(53));
			}
		}

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x0600376C RID: 14188 RVA: 0x000FA503 File Offset: 0x000F8703
		public static Size MenuButtonSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(54), UnsafeNativeMethods.GetSystemMetrics(55));
			}
		}

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x0600376D RID: 14189 RVA: 0x000FA518 File Offset: 0x000F8718
		public static ArrangeStartingPosition ArrangeStartingPosition
		{
			get
			{
				ArrangeStartingPosition arrangeStartingPosition = ArrangeStartingPosition.BottomRight | ArrangeStartingPosition.Hide | ArrangeStartingPosition.TopLeft;
				int systemMetrics = UnsafeNativeMethods.GetSystemMetrics(56);
				return arrangeStartingPosition & (ArrangeStartingPosition)systemMetrics;
			}
		}

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x0600376E RID: 14190 RVA: 0x000FA534 File Offset: 0x000F8734
		public static ArrangeDirection ArrangeDirection
		{
			get
			{
				ArrangeDirection arrangeDirection = ArrangeDirection.Down;
				int systemMetrics = UnsafeNativeMethods.GetSystemMetrics(56);
				return arrangeDirection & (ArrangeDirection)systemMetrics;
			}
		}

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x0600376F RID: 14191 RVA: 0x000FA54E File Offset: 0x000F874E
		public static Size MinimizedWindowSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(57), UnsafeNativeMethods.GetSystemMetrics(58));
			}
		}

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06003770 RID: 14192 RVA: 0x000FA563 File Offset: 0x000F8763
		public static Size MaxWindowTrackSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(59), UnsafeNativeMethods.GetSystemMetrics(60));
			}
		}

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06003771 RID: 14193 RVA: 0x000FA578 File Offset: 0x000F8778
		public static Size PrimaryMonitorMaximizedWindowSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(61), UnsafeNativeMethods.GetSystemMetrics(62));
			}
		}

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06003772 RID: 14194 RVA: 0x000FA58D File Offset: 0x000F878D
		public static bool Network
		{
			get
			{
				return (UnsafeNativeMethods.GetSystemMetrics(63) & 1) != 0;
			}
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06003773 RID: 14195 RVA: 0x000FA59B File Offset: 0x000F879B
		public static bool TerminalServerSession
		{
			get
			{
				return (UnsafeNativeMethods.GetSystemMetrics(4096) & 1) != 0;
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06003774 RID: 14196 RVA: 0x000FA5AC File Offset: 0x000F87AC
		public static BootMode BootMode
		{
			get
			{
				IntSecurity.SensitiveSystemInformation.Demand();
				return (BootMode)UnsafeNativeMethods.GetSystemMetrics(67);
			}
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06003775 RID: 14197 RVA: 0x000FA5BF File Offset: 0x000F87BF
		public static Size DragSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(68), UnsafeNativeMethods.GetSystemMetrics(69));
			}
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06003776 RID: 14198 RVA: 0x000FA5D4 File Offset: 0x000F87D4
		public static bool ShowSounds
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(70) != 0;
			}
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06003777 RID: 14199 RVA: 0x000FA5E0 File Offset: 0x000F87E0
		public static Size MenuCheckSize
		{
			get
			{
				return new Size(UnsafeNativeMethods.GetSystemMetrics(71), UnsafeNativeMethods.GetSystemMetrics(72));
			}
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06003778 RID: 14200 RVA: 0x000FA5F5 File Offset: 0x000F87F5
		public static bool MidEastEnabled
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(74) != 0;
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06003779 RID: 14201 RVA: 0x000FA601 File Offset: 0x000F8801
		private static bool MultiMonitorSupport
		{
			get
			{
				if (!SystemInformation.checkMultiMonitorSupport)
				{
					SystemInformation.multiMonitorSupport = (UnsafeNativeMethods.GetSystemMetrics(80) != 0);
					SystemInformation.checkMultiMonitorSupport = true;
				}
				return SystemInformation.multiMonitorSupport;
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x0600377A RID: 14202 RVA: 0x000FA624 File Offset: 0x000F8824
		public static bool NativeMouseWheelSupport
		{
			get
			{
				if (!SystemInformation.checkNativeMouseWheelSupport)
				{
					SystemInformation.nativeMouseWheelSupport = (UnsafeNativeMethods.GetSystemMetrics(75) != 0);
					SystemInformation.checkNativeMouseWheelSupport = true;
				}
				return SystemInformation.nativeMouseWheelSupport;
			}
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x0600377B RID: 14203 RVA: 0x000FA648 File Offset: 0x000F8848
		public static bool MouseWheelPresent
		{
			get
			{
				bool result = false;
				if (!SystemInformation.NativeMouseWheelSupport)
				{
					IntPtr value = IntPtr.Zero;
					value = UnsafeNativeMethods.FindWindow("MouseZ", "Magellan MSWHEEL");
					if (value != IntPtr.Zero)
					{
						result = true;
					}
				}
				else
				{
					result = (UnsafeNativeMethods.GetSystemMetrics(75) != 0);
				}
				return result;
			}
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x0600377C RID: 14204 RVA: 0x000FA694 File Offset: 0x000F8894
		public static Rectangle VirtualScreen
		{
			get
			{
				if (SystemInformation.MultiMonitorSupport)
				{
					return new Rectangle(UnsafeNativeMethods.GetSystemMetrics(76), UnsafeNativeMethods.GetSystemMetrics(77), UnsafeNativeMethods.GetSystemMetrics(78), UnsafeNativeMethods.GetSystemMetrics(79));
				}
				Size primaryMonitorSize = SystemInformation.PrimaryMonitorSize;
				return new Rectangle(0, 0, primaryMonitorSize.Width, primaryMonitorSize.Height);
			}
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x0600377D RID: 14205 RVA: 0x000FA6E5 File Offset: 0x000F88E5
		public static int MonitorCount
		{
			get
			{
				if (SystemInformation.MultiMonitorSupport)
				{
					return UnsafeNativeMethods.GetSystemMetrics(80);
				}
				return 1;
			}
		}

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x0600377E RID: 14206 RVA: 0x000FA6F7 File Offset: 0x000F88F7
		public static bool MonitorsSameDisplayFormat
		{
			get
			{
				return !SystemInformation.MultiMonitorSupport || UnsafeNativeMethods.GetSystemMetrics(81) != 0;
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x0600377F RID: 14207 RVA: 0x000FA70C File Offset: 0x000F890C
		public static string ComputerName
		{
			get
			{
				IntSecurity.SensitiveSystemInformation.Demand();
				StringBuilder stringBuilder = new StringBuilder(256);
				UnsafeNativeMethods.GetComputerName(stringBuilder, new int[]
				{
					stringBuilder.Capacity
				});
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06003780 RID: 14208 RVA: 0x000FA74A File Offset: 0x000F894A
		public static string UserDomainName
		{
			get
			{
				return Environment.UserDomainName;
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06003781 RID: 14209 RVA: 0x000FA754 File Offset: 0x000F8954
		public static bool UserInteractive
		{
			get
			{
				if (Environment.OSVersion.Platform == PlatformID.Win32NT)
				{
					IntPtr intPtr = IntPtr.Zero;
					intPtr = UnsafeNativeMethods.GetProcessWindowStation();
					if (intPtr != IntPtr.Zero && SystemInformation.processWinStation != intPtr)
					{
						SystemInformation.isUserInteractive = true;
						int num = 0;
						NativeMethods.USEROBJECTFLAGS userobjectflags = new NativeMethods.USEROBJECTFLAGS();
						if (UnsafeNativeMethods.GetUserObjectInformation(new HandleRef(null, intPtr), 1, userobjectflags, Marshal.SizeOf(userobjectflags), ref num) && (userobjectflags.dwFlags & 1) == 0)
						{
							SystemInformation.isUserInteractive = false;
						}
						SystemInformation.processWinStation = intPtr;
					}
				}
				else
				{
					SystemInformation.isUserInteractive = true;
				}
				return SystemInformation.isUserInteractive;
			}
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06003782 RID: 14210 RVA: 0x000FA7E0 File Offset: 0x000F89E0
		public static string UserName
		{
			get
			{
				IntSecurity.SensitiveSystemInformation.Demand();
				StringBuilder stringBuilder = new StringBuilder(256);
				UnsafeNativeMethods.GetUserName(stringBuilder, new int[]
				{
					stringBuilder.Capacity
				});
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06003783 RID: 14211 RVA: 0x000FA81E File Offset: 0x000F8A1E
		private static void EnsureSystemEvents()
		{
			if (!SystemInformation.systemEventsAttached)
			{
				SystemEvents.UserPreferenceChanged += SystemInformation.OnUserPreferenceChanged;
				SystemInformation.systemEventsAttached = true;
			}
		}

		// Token: 0x06003784 RID: 14212 RVA: 0x000FA83E File Offset: 0x000F8A3E
		private static void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs pref)
		{
			SystemInformation.systemEventsDirty = true;
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06003785 RID: 14213 RVA: 0x000FA848 File Offset: 0x000F8A48
		public static bool IsDropShadowEnabled
		{
			get
			{
				if (OSFeature.Feature.OnXp)
				{
					int num = 0;
					UnsafeNativeMethods.SystemParametersInfo(4132, 0, ref num, 0);
					return num != 0;
				}
				return false;
			}
		}

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06003786 RID: 14214 RVA: 0x000FA878 File Offset: 0x000F8A78
		public static bool IsFlatMenuEnabled
		{
			get
			{
				if (OSFeature.Feature.OnXp)
				{
					int num = 0;
					UnsafeNativeMethods.SystemParametersInfo(4130, 0, ref num, 0);
					return num != 0;
				}
				return false;
			}
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06003787 RID: 14215 RVA: 0x000FA8A8 File Offset: 0x000F8AA8
		public static bool IsFontSmoothingEnabled
		{
			get
			{
				int num = 0;
				UnsafeNativeMethods.SystemParametersInfo(74, 0, ref num, 0);
				return num != 0;
			}
		}

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06003788 RID: 14216 RVA: 0x000FA8C8 File Offset: 0x000F8AC8
		public static int FontSmoothingContrast
		{
			get
			{
				if (OSFeature.Feature.OnXp)
				{
					int result = 0;
					UnsafeNativeMethods.SystemParametersInfo(8204, 0, ref result, 0);
					return result;
				}
				throw new NotSupportedException(SR.GetString("SystemInformationFeatureNotSupported"));
			}
		}

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06003789 RID: 14217 RVA: 0x000FA904 File Offset: 0x000F8B04
		public static int FontSmoothingType
		{
			get
			{
				if (OSFeature.Feature.OnXp)
				{
					int result = 0;
					UnsafeNativeMethods.SystemParametersInfo(8202, 0, ref result, 0);
					return result;
				}
				throw new NotSupportedException(SR.GetString("SystemInformationFeatureNotSupported"));
			}
		}

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x0600378A RID: 14218 RVA: 0x000FA940 File Offset: 0x000F8B40
		public static int IconHorizontalSpacing
		{
			get
			{
				int result = 0;
				UnsafeNativeMethods.SystemParametersInfo(13, 0, ref result, 0);
				return result;
			}
		}

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x0600378B RID: 14219 RVA: 0x000FA95C File Offset: 0x000F8B5C
		public static int IconVerticalSpacing
		{
			get
			{
				int result = 0;
				UnsafeNativeMethods.SystemParametersInfo(24, 0, ref result, 0);
				return result;
			}
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x0600378C RID: 14220 RVA: 0x000FA978 File Offset: 0x000F8B78
		public static bool IsIconTitleWrappingEnabled
		{
			get
			{
				int num = 0;
				UnsafeNativeMethods.SystemParametersInfo(25, 0, ref num, 0);
				return num != 0;
			}
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x0600378D RID: 14221 RVA: 0x000FA998 File Offset: 0x000F8B98
		public static bool MenuAccessKeysUnderlined
		{
			get
			{
				int num = 0;
				UnsafeNativeMethods.SystemParametersInfo(4106, 0, ref num, 0);
				return num != 0;
			}
		}

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x0600378E RID: 14222 RVA: 0x000FA9BC File Offset: 0x000F8BBC
		public static int KeyboardDelay
		{
			get
			{
				int result = 0;
				UnsafeNativeMethods.SystemParametersInfo(22, 0, ref result, 0);
				return result;
			}
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x0600378F RID: 14223 RVA: 0x000FA9D8 File Offset: 0x000F8BD8
		public static bool IsKeyboardPreferred
		{
			get
			{
				int num = 0;
				UnsafeNativeMethods.SystemParametersInfo(68, 0, ref num, 0);
				return num != 0;
			}
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06003790 RID: 14224 RVA: 0x000FA9F8 File Offset: 0x000F8BF8
		public static int KeyboardSpeed
		{
			get
			{
				int result = 0;
				UnsafeNativeMethods.SystemParametersInfo(10, 0, ref result, 0);
				return result;
			}
		}

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06003791 RID: 14225 RVA: 0x000FAA14 File Offset: 0x000F8C14
		public static Size MouseHoverSize
		{
			get
			{
				int height = 0;
				int width = 0;
				UnsafeNativeMethods.SystemParametersInfo(100, 0, ref height, 0);
				UnsafeNativeMethods.SystemParametersInfo(98, 0, ref width, 0);
				return new Size(width, height);
			}
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06003792 RID: 14226 RVA: 0x000FAA44 File Offset: 0x000F8C44
		public static int MouseHoverTime
		{
			get
			{
				int result = 0;
				UnsafeNativeMethods.SystemParametersInfo(102, 0, ref result, 0);
				return result;
			}
		}

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06003793 RID: 14227 RVA: 0x000FAA60 File Offset: 0x000F8C60
		public static int MouseSpeed
		{
			get
			{
				int result = 0;
				UnsafeNativeMethods.SystemParametersInfo(112, 0, ref result, 0);
				return result;
			}
		}

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06003794 RID: 14228 RVA: 0x000FAA7C File Offset: 0x000F8C7C
		public static bool IsSnapToDefaultEnabled
		{
			get
			{
				int num = 0;
				UnsafeNativeMethods.SystemParametersInfo(95, 0, ref num, 0);
				return num != 0;
			}
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06003795 RID: 14229 RVA: 0x000FAA9C File Offset: 0x000F8C9C
		public static LeftRightAlignment PopupMenuAlignment
		{
			get
			{
				bool flag = false;
				UnsafeNativeMethods.SystemParametersInfo(27, 0, ref flag, 0);
				if (flag)
				{
					return LeftRightAlignment.Left;
				}
				return LeftRightAlignment.Right;
			}
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06003796 RID: 14230 RVA: 0x000FAAC0 File Offset: 0x000F8CC0
		public static bool IsMenuFadeEnabled
		{
			get
			{
				if (OSFeature.Feature.OnXp || OSFeature.Feature.OnWin2k)
				{
					int num = 0;
					UnsafeNativeMethods.SystemParametersInfo(4114, 0, ref num, 0);
					return num != 0;
				}
				return false;
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06003797 RID: 14231 RVA: 0x000FAAFC File Offset: 0x000F8CFC
		public static int MenuShowDelay
		{
			get
			{
				int result = 0;
				UnsafeNativeMethods.SystemParametersInfo(106, 0, ref result, 0);
				return result;
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06003798 RID: 14232 RVA: 0x000FAB18 File Offset: 0x000F8D18
		public static bool IsComboBoxAnimationEnabled
		{
			get
			{
				int num = 0;
				UnsafeNativeMethods.SystemParametersInfo(4100, 0, ref num, 0);
				return num != 0;
			}
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06003799 RID: 14233 RVA: 0x000FAB3C File Offset: 0x000F8D3C
		public static bool IsTitleBarGradientEnabled
		{
			get
			{
				int num = 0;
				UnsafeNativeMethods.SystemParametersInfo(4104, 0, ref num, 0);
				return num != 0;
			}
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x0600379A RID: 14234 RVA: 0x000FAB60 File Offset: 0x000F8D60
		public static bool IsHotTrackingEnabled
		{
			get
			{
				int num = 0;
				UnsafeNativeMethods.SystemParametersInfo(4110, 0, ref num, 0);
				return num != 0;
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x0600379B RID: 14235 RVA: 0x000FAB84 File Offset: 0x000F8D84
		public static bool IsListBoxSmoothScrollingEnabled
		{
			get
			{
				int num = 0;
				UnsafeNativeMethods.SystemParametersInfo(4102, 0, ref num, 0);
				return num != 0;
			}
		}

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x0600379C RID: 14236 RVA: 0x000FABA8 File Offset: 0x000F8DA8
		public static bool IsMenuAnimationEnabled
		{
			get
			{
				int num = 0;
				UnsafeNativeMethods.SystemParametersInfo(4098, 0, ref num, 0);
				return num != 0;
			}
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x0600379D RID: 14237 RVA: 0x000FABCC File Offset: 0x000F8DCC
		public static bool IsSelectionFadeEnabled
		{
			get
			{
				if (OSFeature.Feature.OnXp || OSFeature.Feature.OnWin2k)
				{
					int num = 0;
					UnsafeNativeMethods.SystemParametersInfo(4116, 0, ref num, 0);
					return num != 0;
				}
				return false;
			}
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x0600379E RID: 14238 RVA: 0x000FAC08 File Offset: 0x000F8E08
		public static bool IsToolTipAnimationEnabled
		{
			get
			{
				if (OSFeature.Feature.OnXp || OSFeature.Feature.OnWin2k)
				{
					int num = 0;
					UnsafeNativeMethods.SystemParametersInfo(4118, 0, ref num, 0);
					return num != 0;
				}
				return false;
			}
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x0600379F RID: 14239 RVA: 0x000FAC44 File Offset: 0x000F8E44
		public static bool UIEffectsEnabled
		{
			get
			{
				if (OSFeature.Feature.OnXp || OSFeature.Feature.OnWin2k)
				{
					int num = 0;
					UnsafeNativeMethods.SystemParametersInfo(4158, 0, ref num, 0);
					return num != 0;
				}
				return false;
			}
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x060037A0 RID: 14240 RVA: 0x000FAC80 File Offset: 0x000F8E80
		public static bool IsActiveWindowTrackingEnabled
		{
			get
			{
				int num = 0;
				UnsafeNativeMethods.SystemParametersInfo(4096, 0, ref num, 0);
				return num != 0;
			}
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x060037A1 RID: 14241 RVA: 0x000FACA4 File Offset: 0x000F8EA4
		public static int ActiveWindowTrackingDelay
		{
			get
			{
				int result = 0;
				UnsafeNativeMethods.SystemParametersInfo(8194, 0, ref result, 0);
				return result;
			}
		}

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x060037A2 RID: 14242 RVA: 0x000FACC4 File Offset: 0x000F8EC4
		public static bool IsMinimizeRestoreAnimationEnabled
		{
			get
			{
				int num = 0;
				UnsafeNativeMethods.SystemParametersInfo(72, 0, ref num, 0);
				return num != 0;
			}
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x060037A3 RID: 14243 RVA: 0x000FACE4 File Offset: 0x000F8EE4
		public static int BorderMultiplierFactor
		{
			get
			{
				int result = 0;
				UnsafeNativeMethods.SystemParametersInfo(5, 0, ref result, 0);
				return result;
			}
		}

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x060037A4 RID: 14244 RVA: 0x000FACFF File Offset: 0x000F8EFF
		public static int CaretBlinkTime
		{
			get
			{
				return (int)SafeNativeMethods.GetCaretBlinkTime();
			}
		}

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x060037A5 RID: 14245 RVA: 0x000FAD08 File Offset: 0x000F8F08
		public static int CaretWidth
		{
			get
			{
				if (OSFeature.Feature.OnXp || OSFeature.Feature.OnWin2k)
				{
					int result = 0;
					UnsafeNativeMethods.SystemParametersInfo(8198, 0, ref result, 0);
					return result;
				}
				throw new NotSupportedException(SR.GetString("SystemInformationFeatureNotSupported"));
			}
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x060037A6 RID: 14246 RVA: 0x000FAD4F File Offset: 0x000F8F4F
		public static int MouseWheelScrollDelta
		{
			get
			{
				return 120;
			}
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x060037A7 RID: 14247 RVA: 0x000FAD53 File Offset: 0x000F8F53
		public static int VerticalFocusThickness
		{
			get
			{
				if (OSFeature.Feature.OnXp)
				{
					return UnsafeNativeMethods.GetSystemMetrics(84);
				}
				throw new NotSupportedException(SR.GetString("SystemInformationFeatureNotSupported"));
			}
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x060037A8 RID: 14248 RVA: 0x000FAD78 File Offset: 0x000F8F78
		public static int HorizontalFocusThickness
		{
			get
			{
				if (OSFeature.Feature.OnXp)
				{
					return UnsafeNativeMethods.GetSystemMetrics(83);
				}
				throw new NotSupportedException(SR.GetString("SystemInformationFeatureNotSupported"));
			}
		}

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x060037A9 RID: 14249 RVA: 0x000FAD9D File Offset: 0x000F8F9D
		public static int VerticalResizeBorderThickness
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(33);
			}
		}

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x060037AA RID: 14250 RVA: 0x000FADA6 File Offset: 0x000F8FA6
		public static int HorizontalResizeBorderThickness
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(32);
			}
		}

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x060037AB RID: 14251 RVA: 0x000FADB0 File Offset: 0x000F8FB0
		public static ScreenOrientation ScreenOrientation
		{
			get
			{
				ScreenOrientation result = ScreenOrientation.Angle0;
				NativeMethods.DEVMODE devmode = default(NativeMethods.DEVMODE);
				devmode.dmSize = (short)Marshal.SizeOf(typeof(NativeMethods.DEVMODE));
				devmode.dmDriverExtra = 0;
				try
				{
					SafeNativeMethods.EnumDisplaySettings(null, -1, ref devmode);
					if ((devmode.dmFields & 128) > 0)
					{
						result = devmode.dmDisplayOrientation;
					}
				}
				catch
				{
				}
				return result;
			}
		}

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x060037AC RID: 14252 RVA: 0x000FAE1C File Offset: 0x000F901C
		public static int SizingBorderWidth
		{
			get
			{
				NativeMethods.NONCLIENTMETRICS nonclientmetrics = new NativeMethods.NONCLIENTMETRICS();
				bool flag = UnsafeNativeMethods.SystemParametersInfo(41, nonclientmetrics.cbSize, nonclientmetrics, 0);
				if (flag && nonclientmetrics.iBorderWidth > 0)
				{
					return nonclientmetrics.iBorderWidth;
				}
				return 0;
			}
		}

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x060037AD RID: 14253 RVA: 0x000FAE54 File Offset: 0x000F9054
		public static Size SmallCaptionButtonSize
		{
			get
			{
				NativeMethods.NONCLIENTMETRICS nonclientmetrics = new NativeMethods.NONCLIENTMETRICS();
				bool flag = UnsafeNativeMethods.SystemParametersInfo(41, nonclientmetrics.cbSize, nonclientmetrics, 0);
				if (flag && nonclientmetrics.iSmCaptionHeight > 0 && nonclientmetrics.iSmCaptionWidth > 0)
				{
					return new Size(nonclientmetrics.iSmCaptionWidth, nonclientmetrics.iSmCaptionHeight);
				}
				return Size.Empty;
			}
		}

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x060037AE RID: 14254 RVA: 0x000FAEA4 File Offset: 0x000F90A4
		public static Size MenuBarButtonSize
		{
			get
			{
				NativeMethods.NONCLIENTMETRICS nonclientmetrics = new NativeMethods.NONCLIENTMETRICS();
				bool flag = UnsafeNativeMethods.SystemParametersInfo(41, nonclientmetrics.cbSize, nonclientmetrics, 0);
				if (flag && nonclientmetrics.iMenuHeight > 0 && nonclientmetrics.iMenuWidth > 0)
				{
					return new Size(nonclientmetrics.iMenuWidth, nonclientmetrics.iMenuHeight);
				}
				return Size.Empty;
			}
		}

		// Token: 0x060037AF RID: 14255 RVA: 0x000FAEF4 File Offset: 0x000F90F4
		internal static bool InLockedTerminalSession()
		{
			bool result = false;
			if (SystemInformation.TerminalServerSession)
			{
				IntPtr intPtr = SafeNativeMethods.OpenInputDesktop(0, false, 256);
				if (intPtr == IntPtr.Zero)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					result = (lastWin32Error == 5);
				}
				if (intPtr != IntPtr.Zero)
				{
					SafeNativeMethods.CloseDesktop(intPtr);
				}
			}
			return result;
		}

		// Token: 0x0400220B RID: 8715
		private static bool checkMultiMonitorSupport = false;

		// Token: 0x0400220C RID: 8716
		private static bool multiMonitorSupport = false;

		// Token: 0x0400220D RID: 8717
		private static bool checkNativeMouseWheelSupport = false;

		// Token: 0x0400220E RID: 8718
		private static bool nativeMouseWheelSupport = true;

		// Token: 0x0400220F RID: 8719
		private static bool highContrast = false;

		// Token: 0x04002210 RID: 8720
		private static bool systemEventsAttached = false;

		// Token: 0x04002211 RID: 8721
		private static bool systemEventsDirty = true;

		// Token: 0x04002212 RID: 8722
		private static IntPtr processWinStation = IntPtr.Zero;

		// Token: 0x04002213 RID: 8723
		private static bool isUserInteractive = false;

		// Token: 0x04002214 RID: 8724
		private static PowerStatus powerStatus = null;

		// Token: 0x04002215 RID: 8725
		private const int DefaultMouseWheelScrollLines = 3;
	}
}
