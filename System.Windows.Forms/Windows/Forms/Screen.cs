using System;
using System.Collections;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32;

namespace System.Windows.Forms
{
	// Token: 0x02000342 RID: 834
	public class Screen
	{
		// Token: 0x06003433 RID: 13363 RVA: 0x000EF5B3 File Offset: 0x000ED7B3
		internal Screen(IntPtr monitor) : this(monitor, IntPtr.Zero)
		{
		}

		// Token: 0x06003434 RID: 13364 RVA: 0x000EF5C4 File Offset: 0x000ED7C4
		internal Screen(IntPtr monitor, IntPtr hdc)
		{
			IntPtr intPtr = hdc;
			if (!Screen.multiMonitorSupport || monitor == (IntPtr)(-1163005939))
			{
				this.bounds = SystemInformation.VirtualScreen;
				this.primary = true;
				this.deviceName = "DISPLAY";
			}
			else
			{
				NativeMethods.MONITORINFOEX monitorinfoex = new NativeMethods.MONITORINFOEX();
				SafeNativeMethods.GetMonitorInfo(new HandleRef(null, monitor), monitorinfoex);
				this.bounds = Rectangle.FromLTRB(monitorinfoex.rcMonitor.left, monitorinfoex.rcMonitor.top, monitorinfoex.rcMonitor.right, monitorinfoex.rcMonitor.bottom);
				this.primary = ((monitorinfoex.dwFlags & 1) != 0);
				this.deviceName = new string(monitorinfoex.szDevice);
				this.deviceName = this.deviceName.TrimEnd(new char[1]);
				if (hdc == IntPtr.Zero)
				{
					intPtr = UnsafeNativeMethods.CreateDC(this.deviceName);
				}
			}
			this.hmonitor = monitor;
			this.bitDepth = UnsafeNativeMethods.GetDeviceCaps(new HandleRef(null, intPtr), 12);
			this.bitDepth *= UnsafeNativeMethods.GetDeviceCaps(new HandleRef(null, intPtr), 14);
			if (hdc != intPtr)
			{
				UnsafeNativeMethods.DeleteDC(new HandleRef(null, intPtr));
			}
		}

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06003435 RID: 13365 RVA: 0x000EF710 File Offset: 0x000ED910
		public static Screen[] AllScreens
		{
			get
			{
				if (Screen.screens == null)
				{
					if (Screen.multiMonitorSupport)
					{
						Screen.MonitorEnumCallback monitorEnumCallback = new Screen.MonitorEnumCallback();
						NativeMethods.MonitorEnumProc lpfnEnum = new NativeMethods.MonitorEnumProc(monitorEnumCallback.Callback);
						SafeNativeMethods.EnumDisplayMonitors(NativeMethods.NullHandleRef, null, lpfnEnum, IntPtr.Zero);
						if (monitorEnumCallback.screens.Count > 0)
						{
							Screen[] array = new Screen[monitorEnumCallback.screens.Count];
							monitorEnumCallback.screens.CopyTo(array, 0);
							Screen.screens = array;
						}
						else
						{
							Screen.screens = new Screen[]
							{
								new Screen((IntPtr)(-1163005939))
							};
						}
					}
					else
					{
						Screen.screens = new Screen[]
						{
							Screen.PrimaryScreen
						};
					}
					SystemEvents.DisplaySettingsChanging += Screen.OnDisplaySettingsChanging;
				}
				return Screen.screens;
			}
		}

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06003436 RID: 13366 RVA: 0x000EF7D0 File Offset: 0x000ED9D0
		public int BitsPerPixel
		{
			get
			{
				return this.bitDepth;
			}
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x06003437 RID: 13367 RVA: 0x000EF7D8 File Offset: 0x000ED9D8
		public Rectangle Bounds
		{
			get
			{
				return this.bounds;
			}
		}

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06003438 RID: 13368 RVA: 0x000EF7E0 File Offset: 0x000ED9E0
		public string DeviceName
		{
			get
			{
				return this.deviceName;
			}
		}

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06003439 RID: 13369 RVA: 0x000EF7E8 File Offset: 0x000ED9E8
		public bool Primary
		{
			get
			{
				return this.primary;
			}
		}

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x0600343A RID: 13370 RVA: 0x000EF7F0 File Offset: 0x000ED9F0
		public static Screen PrimaryScreen
		{
			get
			{
				if (Screen.multiMonitorSupport)
				{
					Screen[] allScreens = Screen.AllScreens;
					for (int i = 0; i < allScreens.Length; i++)
					{
						if (allScreens[i].primary)
						{
							return allScreens[i];
						}
					}
					return null;
				}
				return new Screen((IntPtr)(-1163005939), IntPtr.Zero);
			}
		}

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x0600343B RID: 13371 RVA: 0x000EF83C File Offset: 0x000EDA3C
		public Rectangle WorkingArea
		{
			get
			{
				if (this.currentDesktopChangedCount != Screen.DesktopChangedCount)
				{
					Interlocked.Exchange(ref this.currentDesktopChangedCount, Screen.DesktopChangedCount);
					if (!Screen.multiMonitorSupport || this.hmonitor == (IntPtr)(-1163005939))
					{
						this.workingArea = SystemInformation.WorkingArea;
					}
					else
					{
						NativeMethods.MONITORINFOEX monitorinfoex = new NativeMethods.MONITORINFOEX();
						SafeNativeMethods.GetMonitorInfo(new HandleRef(null, this.hmonitor), monitorinfoex);
						this.workingArea = Rectangle.FromLTRB(monitorinfoex.rcWork.left, monitorinfoex.rcWork.top, monitorinfoex.rcWork.right, monitorinfoex.rcWork.bottom);
					}
				}
				return this.workingArea;
			}
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x0600343C RID: 13372 RVA: 0x000EF8EC File Offset: 0x000EDAEC
		private static int DesktopChangedCount
		{
			get
			{
				if (Screen.desktopChangedCount == -1)
				{
					object obj = Screen.syncLock;
					lock (obj)
					{
						if (Screen.desktopChangedCount == -1)
						{
							SystemEvents.UserPreferenceChanged += Screen.OnUserPreferenceChanged;
							Screen.desktopChangedCount = 0;
						}
					}
				}
				return Screen.desktopChangedCount;
			}
		}

		// Token: 0x0600343D RID: 13373 RVA: 0x000EF954 File Offset: 0x000EDB54
		public override bool Equals(object obj)
		{
			if (obj is Screen)
			{
				Screen screen = (Screen)obj;
				if (this.hmonitor == screen.hmonitor)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600343E RID: 13374 RVA: 0x000EF988 File Offset: 0x000EDB88
		public static Screen FromPoint(Point point)
		{
			if (Screen.multiMonitorSupport)
			{
				NativeMethods.POINTSTRUCT pt = new NativeMethods.POINTSTRUCT(point.X, point.Y);
				return new Screen(SafeNativeMethods.MonitorFromPoint(pt, 2));
			}
			return new Screen((IntPtr)(-1163005939));
		}

		// Token: 0x0600343F RID: 13375 RVA: 0x000EF9D0 File Offset: 0x000EDBD0
		public static Screen FromRectangle(Rectangle rect)
		{
			if (Screen.multiMonitorSupport)
			{
				NativeMethods.RECT rect2 = NativeMethods.RECT.FromXYWH(rect.X, rect.Y, rect.Width, rect.Height);
				return new Screen(SafeNativeMethods.MonitorFromRect(ref rect2, 2));
			}
			return new Screen((IntPtr)(-1163005939), IntPtr.Zero);
		}

		// Token: 0x06003440 RID: 13376 RVA: 0x000EFA28 File Offset: 0x000EDC28
		public static Screen FromControl(Control control)
		{
			return Screen.FromHandleInternal(control.Handle);
		}

		// Token: 0x06003441 RID: 13377 RVA: 0x000EFA35 File Offset: 0x000EDC35
		public static Screen FromHandle(IntPtr hwnd)
		{
			IntSecurity.ObjectFromWin32Handle.Demand();
			return Screen.FromHandleInternal(hwnd);
		}

		// Token: 0x06003442 RID: 13378 RVA: 0x000EFA47 File Offset: 0x000EDC47
		internal static Screen FromHandleInternal(IntPtr hwnd)
		{
			if (Screen.multiMonitorSupport)
			{
				return new Screen(SafeNativeMethods.MonitorFromWindow(new HandleRef(null, hwnd), 2));
			}
			return new Screen((IntPtr)(-1163005939), IntPtr.Zero);
		}

		// Token: 0x06003443 RID: 13379 RVA: 0x000EFA77 File Offset: 0x000EDC77
		public static Rectangle GetWorkingArea(Point pt)
		{
			return Screen.FromPoint(pt).WorkingArea;
		}

		// Token: 0x06003444 RID: 13380 RVA: 0x000EFA84 File Offset: 0x000EDC84
		public static Rectangle GetWorkingArea(Rectangle rect)
		{
			return Screen.FromRectangle(rect).WorkingArea;
		}

		// Token: 0x06003445 RID: 13381 RVA: 0x000EFA91 File Offset: 0x000EDC91
		public static Rectangle GetWorkingArea(Control ctl)
		{
			return Screen.FromControl(ctl).WorkingArea;
		}

		// Token: 0x06003446 RID: 13382 RVA: 0x000EFA9E File Offset: 0x000EDC9E
		public static Rectangle GetBounds(Point pt)
		{
			return Screen.FromPoint(pt).Bounds;
		}

		// Token: 0x06003447 RID: 13383 RVA: 0x000EFAAB File Offset: 0x000EDCAB
		public static Rectangle GetBounds(Rectangle rect)
		{
			return Screen.FromRectangle(rect).Bounds;
		}

		// Token: 0x06003448 RID: 13384 RVA: 0x000EFAB8 File Offset: 0x000EDCB8
		public static Rectangle GetBounds(Control ctl)
		{
			return Screen.FromControl(ctl).Bounds;
		}

		// Token: 0x06003449 RID: 13385 RVA: 0x000EFAC5 File Offset: 0x000EDCC5
		public override int GetHashCode()
		{
			return (int)this.hmonitor;
		}

		// Token: 0x0600344A RID: 13386 RVA: 0x000EFAD2 File Offset: 0x000EDCD2
		private static void OnDisplaySettingsChanging(object sender, EventArgs e)
		{
			SystemEvents.DisplaySettingsChanging -= Screen.OnDisplaySettingsChanging;
			Screen.screens = null;
		}

		// Token: 0x0600344B RID: 13387 RVA: 0x000EFAEB File Offset: 0x000EDCEB
		private static void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
		{
			if (e.Category == UserPreferenceCategory.Desktop)
			{
				Interlocked.Increment(ref Screen.desktopChangedCount);
			}
		}

		// Token: 0x0600344C RID: 13388 RVA: 0x000EFB04 File Offset: 0x000EDD04
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				base.GetType().Name,
				"[Bounds=",
				this.bounds.ToString(),
				" WorkingArea=",
				this.WorkingArea.ToString(),
				" Primary=",
				this.primary.ToString(),
				" DeviceName=",
				this.deviceName
			});
		}

		// Token: 0x0400203D RID: 8253
		private readonly IntPtr hmonitor;

		// Token: 0x0400203E RID: 8254
		private readonly Rectangle bounds;

		// Token: 0x0400203F RID: 8255
		private Rectangle workingArea = Rectangle.Empty;

		// Token: 0x04002040 RID: 8256
		private readonly bool primary;

		// Token: 0x04002041 RID: 8257
		private readonly string deviceName;

		// Token: 0x04002042 RID: 8258
		private readonly int bitDepth;

		// Token: 0x04002043 RID: 8259
		private static object syncLock = new object();

		// Token: 0x04002044 RID: 8260
		private static int desktopChangedCount = -1;

		// Token: 0x04002045 RID: 8261
		private int currentDesktopChangedCount = -1;

		// Token: 0x04002046 RID: 8262
		private const int PRIMARY_MONITOR = -1163005939;

		// Token: 0x04002047 RID: 8263
		private const int MONITOR_DEFAULTTONULL = 0;

		// Token: 0x04002048 RID: 8264
		private const int MONITOR_DEFAULTTOPRIMARY = 1;

		// Token: 0x04002049 RID: 8265
		private const int MONITOR_DEFAULTTONEAREST = 2;

		// Token: 0x0400204A RID: 8266
		private const int MONITORINFOF_PRIMARY = 1;

		// Token: 0x0400204B RID: 8267
		private static bool multiMonitorSupport = UnsafeNativeMethods.GetSystemMetrics(80) != 0;

		// Token: 0x0400204C RID: 8268
		private static Screen[] screens;

		// Token: 0x02000711 RID: 1809
		private class MonitorEnumCallback
		{
			// Token: 0x06006010 RID: 24592 RVA: 0x0018A3E1 File Offset: 0x001885E1
			public virtual bool Callback(IntPtr monitor, IntPtr hdc, IntPtr lprcMonitor, IntPtr lparam)
			{
				this.screens.Add(new Screen(monitor, hdc));
				return true;
			}

			// Token: 0x04004135 RID: 16693
			public ArrayList screens = new ArrayList();
		}
	}
}
