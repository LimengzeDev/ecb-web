using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using Microsoft.Win32;

namespace System.Windows.Forms.VisualStyles
{
	// Token: 0x02000448 RID: 1096
	public sealed class VisualStyleRenderer
	{
		// Token: 0x06004CCF RID: 19663 RVA: 0x0013B1A6 File Offset: 0x001393A6
		static VisualStyleRenderer()
		{
			SystemEvents.UserPreferenceChanging += VisualStyleRenderer.OnUserPreferenceChanging;
		}

		// Token: 0x170012EE RID: 4846
		// (get) Token: 0x06004CD0 RID: 19664 RVA: 0x0013B1D7 File Offset: 0x001393D7
		private static bool AreClientAreaVisualStylesSupported
		{
			get
			{
				return VisualStyleInformation.IsEnabledByUser && (Application.VisualStyleState & VisualStyleState.ClientAreaEnabled) == VisualStyleState.ClientAreaEnabled;
			}
		}

		// Token: 0x170012EF RID: 4847
		// (get) Token: 0x06004CD1 RID: 19665 RVA: 0x0013B1EC File Offset: 0x001393EC
		public static bool IsSupported
		{
			get
			{
				bool flag = VisualStyleRenderer.AreClientAreaVisualStylesSupported;
				if (flag)
				{
					IntPtr handle = VisualStyleRenderer.GetHandle("BUTTON", false);
					flag = (handle != IntPtr.Zero);
				}
				return flag;
			}
		}

		// Token: 0x06004CD2 RID: 19666 RVA: 0x0013B21B File Offset: 0x0013941B
		public static bool IsElementDefined(VisualStyleElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return VisualStyleRenderer.IsCombinationDefined(element.ClassName, element.Part);
		}

		// Token: 0x06004CD3 RID: 19667 RVA: 0x0013B23C File Offset: 0x0013943C
		internal static bool IsCombinationDefined(string className, int part)
		{
			bool flag = false;
			if (!VisualStyleRenderer.IsSupported)
			{
				if (!VisualStyleInformation.IsEnabledByUser)
				{
					throw new InvalidOperationException(SR.GetString("VisualStyleNotActive"));
				}
				throw new InvalidOperationException(SR.GetString("VisualStylesDisabledInClientArea"));
			}
			else
			{
				if (className == null)
				{
					throw new ArgumentNullException("className");
				}
				IntPtr handle = VisualStyleRenderer.GetHandle(className, false);
				if (handle != IntPtr.Zero)
				{
					flag = (part == 0 || SafeNativeMethods.IsThemePartDefined(new HandleRef(null, handle), part, 0));
				}
				if (!flag)
				{
					using (VisualStyleRenderer.ThemeHandle themeHandle = VisualStyleRenderer.ThemeHandle.Create(className, false))
					{
						if (themeHandle != null)
						{
							flag = SafeNativeMethods.IsThemePartDefined(new HandleRef(null, themeHandle.NativeHandle), part, 0);
						}
						if (flag)
						{
							VisualStyleRenderer.RefreshCache();
						}
					}
				}
				return flag;
			}
		}

		// Token: 0x06004CD4 RID: 19668 RVA: 0x0013B2FC File Offset: 0x001394FC
		public VisualStyleRenderer(VisualStyleElement element) : this(element.ClassName, element.Part, element.State)
		{
		}

		// Token: 0x06004CD5 RID: 19669 RVA: 0x0013B316 File Offset: 0x00139516
		public VisualStyleRenderer(string className, int part, int state)
		{
			if (!VisualStyleRenderer.IsCombinationDefined(className, part))
			{
				throw new ArgumentException(SR.GetString("VisualStylesInvalidCombination"));
			}
			this._class = className;
			this.part = part;
			this.state = state;
		}

		// Token: 0x170012F0 RID: 4848
		// (get) Token: 0x06004CD6 RID: 19670 RVA: 0x0013B34C File Offset: 0x0013954C
		public string Class
		{
			get
			{
				return this._class;
			}
		}

		// Token: 0x170012F1 RID: 4849
		// (get) Token: 0x06004CD7 RID: 19671 RVA: 0x0013B354 File Offset: 0x00139554
		public int Part
		{
			get
			{
				return this.part;
			}
		}

		// Token: 0x170012F2 RID: 4850
		// (get) Token: 0x06004CD8 RID: 19672 RVA: 0x0013B35C File Offset: 0x0013955C
		public int State
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x170012F3 RID: 4851
		// (get) Token: 0x06004CD9 RID: 19673 RVA: 0x0013B364 File Offset: 0x00139564
		public IntPtr Handle
		{
			get
			{
				if (VisualStyleRenderer.IsSupported)
				{
					return VisualStyleRenderer.GetHandle(this._class);
				}
				if (!VisualStyleInformation.IsEnabledByUser)
				{
					throw new InvalidOperationException(SR.GetString("VisualStyleNotActive"));
				}
				throw new InvalidOperationException(SR.GetString("VisualStylesDisabledInClientArea"));
			}
		}

		// Token: 0x06004CDA RID: 19674 RVA: 0x0013B39F File Offset: 0x0013959F
		public void SetParameters(VisualStyleElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this.SetParameters(element.ClassName, element.Part, element.State);
		}

		// Token: 0x06004CDB RID: 19675 RVA: 0x0013B3C7 File Offset: 0x001395C7
		public void SetParameters(string className, int part, int state)
		{
			if (!VisualStyleRenderer.IsCombinationDefined(className, part))
			{
				throw new ArgumentException(SR.GetString("VisualStylesInvalidCombination"));
			}
			this._class = className;
			this.part = part;
			this.state = state;
		}

		// Token: 0x06004CDC RID: 19676 RVA: 0x0013B3F7 File Offset: 0x001395F7
		public void DrawBackground(IDeviceContext dc, Rectangle bounds)
		{
			this.DrawBackground(dc, bounds, IntPtr.Zero);
		}

		// Token: 0x06004CDD RID: 19677 RVA: 0x0013B408 File Offset: 0x00139608
		internal void DrawBackground(IDeviceContext dc, Rectangle bounds, IntPtr hWnd)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			if (bounds.Width < 0 || bounds.Height < 0)
			{
				return;
			}
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				if (IntPtr.Zero != hWnd)
				{
					using (VisualStyleRenderer.ThemeHandle themeHandle = VisualStyleRenderer.ThemeHandle.Create(this._class, true, new HandleRef(null, hWnd)))
					{
						this.lastHResult = SafeNativeMethods.DrawThemeBackground(new HandleRef(this, themeHandle.NativeHandle), hdc, this.part, this.state, new NativeMethods.COMRECT(bounds), null);
						return;
					}
				}
				this.lastHResult = SafeNativeMethods.DrawThemeBackground(new HandleRef(this, this.Handle), hdc, this.part, this.state, new NativeMethods.COMRECT(bounds), null);
			}
		}

		// Token: 0x06004CDE RID: 19678 RVA: 0x0013B508 File Offset: 0x00139708
		public void DrawBackground(IDeviceContext dc, Rectangle bounds, Rectangle clipRectangle)
		{
			this.DrawBackground(dc, bounds, clipRectangle, IntPtr.Zero);
		}

		// Token: 0x06004CDF RID: 19679 RVA: 0x0013B518 File Offset: 0x00139718
		internal void DrawBackground(IDeviceContext dc, Rectangle bounds, Rectangle clipRectangle, IntPtr hWnd)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			if (bounds.Width < 0 || bounds.Height < 0)
			{
				return;
			}
			if (clipRectangle.Width < 0 || clipRectangle.Height < 0)
			{
				return;
			}
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				if (IntPtr.Zero != hWnd)
				{
					using (VisualStyleRenderer.ThemeHandle themeHandle = VisualStyleRenderer.ThemeHandle.Create(this._class, true, new HandleRef(null, hWnd)))
					{
						this.lastHResult = SafeNativeMethods.DrawThemeBackground(new HandleRef(this, themeHandle.NativeHandle), hdc, this.part, this.state, new NativeMethods.COMRECT(bounds), new NativeMethods.COMRECT(clipRectangle));
						return;
					}
				}
				this.lastHResult = SafeNativeMethods.DrawThemeBackground(new HandleRef(this, this.Handle), hdc, this.part, this.state, new NativeMethods.COMRECT(bounds), new NativeMethods.COMRECT(clipRectangle));
			}
		}

		// Token: 0x06004CE0 RID: 19680 RVA: 0x0013B638 File Offset: 0x00139838
		public Rectangle DrawEdge(IDeviceContext dc, Rectangle bounds, Edges edges, EdgeStyle style, EdgeEffects effects)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			if (!ClientUtils.IsEnumValid_Masked(edges, (int)edges, 31U))
			{
				throw new InvalidEnumArgumentException("edges", (int)edges, typeof(Edges));
			}
			if (!ClientUtils.IsEnumValid_NotSequential(style, (int)style, new int[]
			{
				5,
				10,
				6,
				9
			}))
			{
				throw new InvalidEnumArgumentException("style", (int)style, typeof(EdgeStyle));
			}
			if (!ClientUtils.IsEnumValid_Masked(effects, (int)effects, 55296U))
			{
				throw new InvalidEnumArgumentException("effects", (int)effects, typeof(EdgeEffects));
			}
			NativeMethods.COMRECT comrect = new NativeMethods.COMRECT();
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				this.lastHResult = SafeNativeMethods.DrawThemeEdge(new HandleRef(this, this.Handle), hdc, this.part, this.state, new NativeMethods.COMRECT(bounds), (int)style, (int)(edges | (Edges)effects | (Edges)8192), comrect);
			}
			return Rectangle.FromLTRB(comrect.left, comrect.top, comrect.right, comrect.bottom);
		}

		// Token: 0x06004CE1 RID: 19681 RVA: 0x0013B778 File Offset: 0x00139978
		public void DrawImage(Graphics g, Rectangle bounds, Image image)
		{
			if (g == null)
			{
				throw new ArgumentNullException("g");
			}
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			if (bounds.Width < 0 || bounds.Height < 0)
			{
				return;
			}
			g.DrawImage(image, bounds);
		}

		// Token: 0x06004CE2 RID: 19682 RVA: 0x0013B7B4 File Offset: 0x001399B4
		public void DrawImage(Graphics g, Rectangle bounds, ImageList imageList, int imageIndex)
		{
			if (g == null)
			{
				throw new ArgumentNullException("g");
			}
			if (imageList == null)
			{
				throw new ArgumentNullException("imageList");
			}
			if (imageIndex < 0 || imageIndex >= imageList.Images.Count)
			{
				throw new ArgumentOutOfRangeException("imageIndex", SR.GetString("InvalidArgument", new object[]
				{
					"imageIndex",
					imageIndex.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (bounds.Width < 0 || bounds.Height < 0)
			{
				return;
			}
			g.DrawImage(imageList.Images[imageIndex], bounds);
		}

		// Token: 0x06004CE3 RID: 19683 RVA: 0x0013B84C File Offset: 0x00139A4C
		public void DrawParentBackground(IDeviceContext dc, Rectangle bounds, Control childControl)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			if (childControl == null)
			{
				throw new ArgumentNullException("childControl");
			}
			if (bounds.Width < 0 || bounds.Height < 0)
			{
				return;
			}
			if (childControl.Handle != IntPtr.Zero)
			{
				using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
				{
					HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
					this.lastHResult = SafeNativeMethods.DrawThemeParentBackground(new HandleRef(this, childControl.Handle), hdc, new NativeMethods.COMRECT(bounds));
				}
			}
		}

		// Token: 0x06004CE4 RID: 19684 RVA: 0x0013B8FC File Offset: 0x00139AFC
		public void DrawText(IDeviceContext dc, Rectangle bounds, string textToDraw)
		{
			this.DrawText(dc, bounds, textToDraw, false);
		}

		// Token: 0x06004CE5 RID: 19685 RVA: 0x0013B908 File Offset: 0x00139B08
		public void DrawText(IDeviceContext dc, Rectangle bounds, string textToDraw, bool drawDisabled)
		{
			this.DrawText(dc, bounds, textToDraw, drawDisabled, TextFormatFlags.HorizontalCenter);
		}

		// Token: 0x06004CE6 RID: 19686 RVA: 0x0013B918 File Offset: 0x00139B18
		public void DrawText(IDeviceContext dc, Rectangle bounds, string textToDraw, bool drawDisabled, TextFormatFlags flags)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			if (bounds.Width < 0 || bounds.Height < 0)
			{
				return;
			}
			int dwTextFlags = drawDisabled ? 1 : 0;
			if (!string.IsNullOrEmpty(textToDraw))
			{
				using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
				{
					HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
					this.lastHResult = SafeNativeMethods.DrawThemeText(new HandleRef(this, this.Handle), hdc, this.part, this.state, textToDraw, textToDraw.Length, (int)flags, dwTextFlags, new NativeMethods.COMRECT(bounds));
				}
			}
		}

		// Token: 0x06004CE7 RID: 19687 RVA: 0x0013B9D0 File Offset: 0x00139BD0
		public Rectangle GetBackgroundContentRectangle(IDeviceContext dc, Rectangle bounds)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			if (bounds.Width < 0 || bounds.Height < 0)
			{
				return Rectangle.Empty;
			}
			NativeMethods.COMRECT comrect = new NativeMethods.COMRECT();
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				this.lastHResult = SafeNativeMethods.GetThemeBackgroundContentRect(new HandleRef(this, this.Handle), hdc, this.part, this.state, new NativeMethods.COMRECT(bounds), comrect);
			}
			return Rectangle.FromLTRB(comrect.left, comrect.top, comrect.right, comrect.bottom);
		}

		// Token: 0x06004CE8 RID: 19688 RVA: 0x0013BA94 File Offset: 0x00139C94
		public Rectangle GetBackgroundExtent(IDeviceContext dc, Rectangle contentBounds)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			if (contentBounds.Width < 0 || contentBounds.Height < 0)
			{
				return Rectangle.Empty;
			}
			NativeMethods.COMRECT comrect = new NativeMethods.COMRECT();
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				this.lastHResult = SafeNativeMethods.GetThemeBackgroundExtent(new HandleRef(this, this.Handle), hdc, this.part, this.state, new NativeMethods.COMRECT(contentBounds), comrect);
			}
			return Rectangle.FromLTRB(comrect.left, comrect.top, comrect.right, comrect.bottom);
		}

		// Token: 0x06004CE9 RID: 19689 RVA: 0x0013BB58 File Offset: 0x00139D58
		[SuppressUnmanagedCodeSecurity]
		public Region GetBackgroundRegion(IDeviceContext dc, Rectangle bounds)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			if (bounds.Width < 0 || bounds.Height < 0)
			{
				return null;
			}
			IntPtr zero = IntPtr.Zero;
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				this.lastHResult = SafeNativeMethods.GetThemeBackgroundRegion(new HandleRef(this, this.Handle), hdc, this.part, this.state, new NativeMethods.COMRECT(bounds), ref zero);
			}
			if (zero == IntPtr.Zero)
			{
				return null;
			}
			Region result = Region.FromHrgn(zero);
			SafeNativeMethods.ExternalDeleteObject(new HandleRef(null, zero));
			return result;
		}

		// Token: 0x06004CEA RID: 19690 RVA: 0x0013BC20 File Offset: 0x00139E20
		public bool GetBoolean(BooleanProperty prop)
		{
			if (!ClientUtils.IsEnumValid(prop, (int)prop, 2201, 2213))
			{
				throw new InvalidEnumArgumentException("prop", (int)prop, typeof(BooleanProperty));
			}
			bool result = false;
			this.lastHResult = SafeNativeMethods.GetThemeBool(new HandleRef(this, this.Handle), this.part, this.state, (int)prop, ref result);
			return result;
		}

		// Token: 0x06004CEB RID: 19691 RVA: 0x0013BC84 File Offset: 0x00139E84
		public Color GetColor(ColorProperty prop)
		{
			if (!ClientUtils.IsEnumValid(prop, (int)prop, 3801, 3823))
			{
				throw new InvalidEnumArgumentException("prop", (int)prop, typeof(ColorProperty));
			}
			int win32Color = 0;
			this.lastHResult = SafeNativeMethods.GetThemeColor(new HandleRef(this, this.Handle), this.part, this.state, (int)prop, ref win32Color);
			return ColorTranslator.FromWin32(win32Color);
		}

		// Token: 0x06004CEC RID: 19692 RVA: 0x0013BCF0 File Offset: 0x00139EF0
		public int GetEnumValue(EnumProperty prop)
		{
			if (!ClientUtils.IsEnumValid(prop, (int)prop, 4001, 4015))
			{
				throw new InvalidEnumArgumentException("prop", (int)prop, typeof(EnumProperty));
			}
			int result = 0;
			this.lastHResult = SafeNativeMethods.GetThemeEnumValue(new HandleRef(this, this.Handle), this.part, this.state, (int)prop, ref result);
			return result;
		}

		// Token: 0x06004CED RID: 19693 RVA: 0x0013BD54 File Offset: 0x00139F54
		public string GetFilename(FilenameProperty prop)
		{
			if (!ClientUtils.IsEnumValid(prop, (int)prop, 3001, 3008))
			{
				throw new InvalidEnumArgumentException("prop", (int)prop, typeof(FilenameProperty));
			}
			StringBuilder stringBuilder = new StringBuilder(512);
			this.lastHResult = SafeNativeMethods.GetThemeFilename(new HandleRef(this, this.Handle), this.part, this.state, (int)prop, stringBuilder, stringBuilder.Capacity);
			return stringBuilder.ToString();
		}

		// Token: 0x06004CEE RID: 19694 RVA: 0x0013BDCC File Offset: 0x00139FCC
		public Font GetFont(IDeviceContext dc, FontProperty prop)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			if (!ClientUtils.IsEnumValid(prop, (int)prop, 2601, 2601))
			{
				throw new InvalidEnumArgumentException("prop", (int)prop, typeof(FontProperty));
			}
			NativeMethods.LOGFONT logfont = new NativeMethods.LOGFONT();
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				this.lastHResult = SafeNativeMethods.GetThemeFont(new HandleRef(this, this.Handle), hdc, this.part, this.state, (int)prop, logfont);
			}
			Font result = null;
			if (NativeMethods.Succeeded(this.lastHResult))
			{
				IntSecurity.ObjectFromWin32Handle.Assert();
				try
				{
					result = Font.FromLogFont(logfont);
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06004CEF RID: 19695 RVA: 0x0013BEC4 File Offset: 0x0013A0C4
		public int GetInteger(IntegerProperty prop)
		{
			if (!ClientUtils.IsEnumValid(prop, (int)prop, 2401, 2424))
			{
				throw new InvalidEnumArgumentException("prop", (int)prop, typeof(IntegerProperty));
			}
			int result = 0;
			this.lastHResult = SafeNativeMethods.GetThemeInt(new HandleRef(this, this.Handle), this.part, this.state, (int)prop, ref result);
			return result;
		}

		// Token: 0x06004CF0 RID: 19696 RVA: 0x0013BF28 File Offset: 0x0013A128
		public Size GetPartSize(IDeviceContext dc, ThemeSizeType type)
		{
			return this.GetPartSize(dc, type, IntPtr.Zero);
		}

		// Token: 0x06004CF1 RID: 19697 RVA: 0x0013BF38 File Offset: 0x0013A138
		internal Size GetPartSize(IDeviceContext dc, ThemeSizeType type, IntPtr hWnd)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			if (!ClientUtils.IsEnumValid(type, (int)type, 0, 2))
			{
				throw new InvalidEnumArgumentException("type", (int)type, typeof(ThemeSizeType));
			}
			NativeMethods.SIZE size = new NativeMethods.SIZE();
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				if (DpiHelper.EnableDpiChangedMessageHandling && IntPtr.Zero != hWnd)
				{
					using (VisualStyleRenderer.ThemeHandle themeHandle = VisualStyleRenderer.ThemeHandle.Create(this._class, true, new HandleRef(null, hWnd)))
					{
						this.lastHResult = SafeNativeMethods.GetThemePartSize(new HandleRef(this, themeHandle.NativeHandle), hdc, this.part, this.state, null, type, size);
						goto IL_EC;
					}
				}
				this.lastHResult = SafeNativeMethods.GetThemePartSize(new HandleRef(this, this.Handle), hdc, this.part, this.state, null, type, size);
			}
			IL_EC:
			return new Size(size.cx, size.cy);
		}

		// Token: 0x06004CF2 RID: 19698 RVA: 0x0013C060 File Offset: 0x0013A260
		public Size GetPartSize(IDeviceContext dc, Rectangle bounds, ThemeSizeType type)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			if (!ClientUtils.IsEnumValid(type, (int)type, 0, 2))
			{
				throw new InvalidEnumArgumentException("type", (int)type, typeof(ThemeSizeType));
			}
			NativeMethods.SIZE size = new NativeMethods.SIZE();
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				this.lastHResult = SafeNativeMethods.GetThemePartSize(new HandleRef(this, this.Handle), hdc, this.part, this.state, new NativeMethods.COMRECT(bounds), type, size);
			}
			return new Size(size.cx, size.cy);
		}

		// Token: 0x06004CF3 RID: 19699 RVA: 0x0013C124 File Offset: 0x0013A324
		public Point GetPoint(PointProperty prop)
		{
			if (!ClientUtils.IsEnumValid(prop, (int)prop, 3401, 3408))
			{
				throw new InvalidEnumArgumentException("prop", (int)prop, typeof(PointProperty));
			}
			NativeMethods.POINT point = new NativeMethods.POINT();
			this.lastHResult = SafeNativeMethods.GetThemePosition(new HandleRef(this, this.Handle), this.part, this.state, (int)prop, point);
			return new Point(point.x, point.y);
		}

		// Token: 0x06004CF4 RID: 19700 RVA: 0x0013C19C File Offset: 0x0013A39C
		public Padding GetMargins(IDeviceContext dc, MarginProperty prop)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			if (!ClientUtils.IsEnumValid(prop, (int)prop, 3601, 3603))
			{
				throw new InvalidEnumArgumentException("prop", (int)prop, typeof(MarginProperty));
			}
			NativeMethods.MARGINS margins = default(NativeMethods.MARGINS);
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hDC = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				this.lastHResult = SafeNativeMethods.GetThemeMargins(new HandleRef(this, this.Handle), hDC, this.part, this.state, (int)prop, ref margins);
			}
			return new Padding(margins.cxLeftWidth, margins.cyTopHeight, margins.cxRightWidth, margins.cyBottomHeight);
		}

		// Token: 0x06004CF5 RID: 19701 RVA: 0x0013C274 File Offset: 0x0013A474
		public string GetString(StringProperty prop)
		{
			if (!ClientUtils.IsEnumValid(prop, (int)prop, 3201, 3201))
			{
				throw new InvalidEnumArgumentException("prop", (int)prop, typeof(StringProperty));
			}
			StringBuilder stringBuilder = new StringBuilder(512);
			this.lastHResult = SafeNativeMethods.GetThemeString(new HandleRef(this, this.Handle), this.part, this.state, (int)prop, stringBuilder, stringBuilder.Capacity);
			return stringBuilder.ToString();
		}

		// Token: 0x06004CF6 RID: 19702 RVA: 0x0013C2EC File Offset: 0x0013A4EC
		public Rectangle GetTextExtent(IDeviceContext dc, string textToDraw, TextFormatFlags flags)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			if (string.IsNullOrEmpty(textToDraw))
			{
				throw new ArgumentNullException("textToDraw");
			}
			NativeMethods.COMRECT comrect = new NativeMethods.COMRECT();
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				this.lastHResult = SafeNativeMethods.GetThemeTextExtent(new HandleRef(this, this.Handle), hdc, this.part, this.state, textToDraw, textToDraw.Length, (int)flags, null, comrect);
			}
			return Rectangle.FromLTRB(comrect.left, comrect.top, comrect.right, comrect.bottom);
		}

		// Token: 0x06004CF7 RID: 19703 RVA: 0x0013C3AC File Offset: 0x0013A5AC
		public Rectangle GetTextExtent(IDeviceContext dc, Rectangle bounds, string textToDraw, TextFormatFlags flags)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			if (string.IsNullOrEmpty(textToDraw))
			{
				throw new ArgumentNullException("textToDraw");
			}
			NativeMethods.COMRECT comrect = new NativeMethods.COMRECT();
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				this.lastHResult = SafeNativeMethods.GetThemeTextExtent(new HandleRef(this, this.Handle), hdc, this.part, this.state, textToDraw, textToDraw.Length, (int)flags, new NativeMethods.COMRECT(bounds), comrect);
			}
			return Rectangle.FromLTRB(comrect.left, comrect.top, comrect.right, comrect.bottom);
		}

		// Token: 0x06004CF8 RID: 19704 RVA: 0x0013C474 File Offset: 0x0013A674
		public TextMetrics GetTextMetrics(IDeviceContext dc)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			TextMetrics result = default(TextMetrics);
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				this.lastHResult = SafeNativeMethods.GetThemeTextMetrics(new HandleRef(this, this.Handle), hdc, this.part, this.state, ref result);
			}
			return result;
		}

		// Token: 0x06004CF9 RID: 19705 RVA: 0x0013C500 File Offset: 0x0013A700
		public HitTestCode HitTestBackground(IDeviceContext dc, Rectangle backgroundRectangle, Point pt, HitTestOptions options)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			int result = 0;
			NativeMethods.POINTSTRUCT ptTest = new NativeMethods.POINTSTRUCT(pt.X, pt.Y);
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				this.lastHResult = SafeNativeMethods.HitTestThemeBackground(new HandleRef(this, this.Handle), hdc, this.part, this.state, (int)options, new NativeMethods.COMRECT(backgroundRectangle), NativeMethods.NullHandleRef, ptTest, ref result);
			}
			return (HitTestCode)result;
		}

		// Token: 0x06004CFA RID: 19706 RVA: 0x0013C5A8 File Offset: 0x0013A7A8
		public HitTestCode HitTestBackground(Graphics g, Rectangle backgroundRectangle, Region region, Point pt, HitTestOptions options)
		{
			if (g == null)
			{
				throw new ArgumentNullException("g");
			}
			IntPtr hrgn = region.GetHrgn(g);
			return this.HitTestBackground(g, backgroundRectangle, hrgn, pt, options);
		}

		// Token: 0x06004CFB RID: 19707 RVA: 0x0013C5D8 File Offset: 0x0013A7D8
		public HitTestCode HitTestBackground(IDeviceContext dc, Rectangle backgroundRectangle, IntPtr hRgn, Point pt, HitTestOptions options)
		{
			if (dc == null)
			{
				throw new ArgumentNullException("dc");
			}
			int result = 0;
			NativeMethods.POINTSTRUCT ptTest = new NativeMethods.POINTSTRUCT(pt.X, pt.Y);
			using (WindowsGraphicsWrapper windowsGraphicsWrapper = new WindowsGraphicsWrapper(dc, TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform))
			{
				HandleRef hdc = new HandleRef(windowsGraphicsWrapper, windowsGraphicsWrapper.WindowsGraphics.DeviceContext.Hdc);
				this.lastHResult = SafeNativeMethods.HitTestThemeBackground(new HandleRef(this, this.Handle), hdc, this.part, this.state, (int)options, new NativeMethods.COMRECT(backgroundRectangle), new HandleRef(this, hRgn), ptTest, ref result);
			}
			return (HitTestCode)result;
		}

		// Token: 0x06004CFC RID: 19708 RVA: 0x0013C684 File Offset: 0x0013A884
		public bool IsBackgroundPartiallyTransparent()
		{
			return SafeNativeMethods.IsThemeBackgroundPartiallyTransparent(new HandleRef(this, this.Handle), this.part, this.state);
		}

		// Token: 0x170012F4 RID: 4852
		// (get) Token: 0x06004CFD RID: 19709 RVA: 0x0013C6A3 File Offset: 0x0013A8A3
		public int LastHResult
		{
			get
			{
				return this.lastHResult;
			}
		}

		// Token: 0x06004CFE RID: 19710 RVA: 0x0013C6AB File Offset: 0x0013A8AB
		private static void CreateThemeHandleHashtable()
		{
			VisualStyleRenderer.themeHandles = new Hashtable(VisualStyleRenderer.numberOfPossibleClasses);
		}

		// Token: 0x06004CFF RID: 19711 RVA: 0x0013C6BC File Offset: 0x0013A8BC
		private static void OnUserPreferenceChanging(object sender, UserPreferenceChangingEventArgs ea)
		{
			if (ea.Category == UserPreferenceCategory.VisualStyle)
			{
				VisualStyleRenderer.globalCacheVersion += 1L;
			}
		}

		// Token: 0x06004D00 RID: 19712 RVA: 0x0013C6D8 File Offset: 0x0013A8D8
		private static void RefreshCache()
		{
			if (VisualStyleRenderer.themeHandles != null)
			{
				string[] array = new string[VisualStyleRenderer.themeHandles.Keys.Count];
				VisualStyleRenderer.themeHandles.Keys.CopyTo(array, 0);
				foreach (string text in array)
				{
					VisualStyleRenderer.ThemeHandle themeHandle = (VisualStyleRenderer.ThemeHandle)VisualStyleRenderer.themeHandles[text];
					if (themeHandle != null)
					{
						themeHandle.Dispose();
					}
					if (VisualStyleRenderer.AreClientAreaVisualStylesSupported)
					{
						themeHandle = VisualStyleRenderer.ThemeHandle.Create(text, false);
						if (themeHandle != null)
						{
							VisualStyleRenderer.themeHandles[text] = themeHandle;
						}
					}
				}
			}
		}

		// Token: 0x06004D01 RID: 19713 RVA: 0x0013C764 File Offset: 0x0013A964
		private static IntPtr GetHandle(string className)
		{
			return VisualStyleRenderer.GetHandle(className, true);
		}

		// Token: 0x06004D02 RID: 19714 RVA: 0x0013C770 File Offset: 0x0013A970
		private static IntPtr GetHandle(string className, bool throwExceptionOnFail)
		{
			if (VisualStyleRenderer.themeHandles == null)
			{
				VisualStyleRenderer.CreateThemeHandleHashtable();
			}
			if (VisualStyleRenderer.threadCacheVersion != VisualStyleRenderer.globalCacheVersion)
			{
				VisualStyleRenderer.RefreshCache();
				VisualStyleRenderer.threadCacheVersion = VisualStyleRenderer.globalCacheVersion;
			}
			VisualStyleRenderer.ThemeHandle themeHandle;
			if (!VisualStyleRenderer.themeHandles.Contains(className))
			{
				themeHandle = VisualStyleRenderer.ThemeHandle.Create(className, throwExceptionOnFail);
				if (themeHandle == null)
				{
					return IntPtr.Zero;
				}
				VisualStyleRenderer.themeHandles.Add(className, themeHandle);
			}
			else
			{
				themeHandle = (VisualStyleRenderer.ThemeHandle)VisualStyleRenderer.themeHandles[className];
			}
			return themeHandle.NativeHandle;
		}

		// Token: 0x0400316B RID: 12651
		private const TextFormatFlags AllGraphicsProperties = TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform;

		// Token: 0x0400316C RID: 12652
		internal const int EdgeAdjust = 8192;

		// Token: 0x0400316D RID: 12653
		private string _class;

		// Token: 0x0400316E RID: 12654
		private int part;

		// Token: 0x0400316F RID: 12655
		private int state;

		// Token: 0x04003170 RID: 12656
		private int lastHResult;

		// Token: 0x04003171 RID: 12657
		private static int numberOfPossibleClasses = VisualStyleElement.Count;

		// Token: 0x04003172 RID: 12658
		[ThreadStatic]
		private static Hashtable themeHandles = null;

		// Token: 0x04003173 RID: 12659
		[ThreadStatic]
		private static long threadCacheVersion = 0L;

		// Token: 0x04003174 RID: 12660
		private static long globalCacheVersion = 0L;

		// Token: 0x02000823 RID: 2083
		private class ThemeHandle : IDisposable
		{
			// Token: 0x06006E83 RID: 28291 RVA: 0x00194A9A File Offset: 0x00192C9A
			private ThemeHandle(IntPtr hTheme)
			{
				this._hTheme = hTheme;
			}

			// Token: 0x170017DB RID: 6107
			// (get) Token: 0x06006E84 RID: 28292 RVA: 0x00194AB4 File Offset: 0x00192CB4
			public IntPtr NativeHandle
			{
				get
				{
					return this._hTheme;
				}
			}

			// Token: 0x06006E85 RID: 28293 RVA: 0x00194ABC File Offset: 0x00192CBC
			public static VisualStyleRenderer.ThemeHandle Create(string className, bool throwExceptionOnFail)
			{
				return VisualStyleRenderer.ThemeHandle.Create(className, throwExceptionOnFail, new HandleRef(null, IntPtr.Zero));
			}

			// Token: 0x06006E86 RID: 28294 RVA: 0x00194AD0 File Offset: 0x00192CD0
			internal static VisualStyleRenderer.ThemeHandle Create(string className, bool throwExceptionOnFail, HandleRef hWndRef)
			{
				IntPtr intPtr = IntPtr.Zero;
				try
				{
					intPtr = SafeNativeMethods.OpenThemeData(hWndRef, className);
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
					if (throwExceptionOnFail)
					{
						throw new InvalidOperationException(SR.GetString("VisualStyleHandleCreationFailed"), ex);
					}
					return null;
				}
				if (!(intPtr == IntPtr.Zero))
				{
					return new VisualStyleRenderer.ThemeHandle(intPtr);
				}
				if (throwExceptionOnFail)
				{
					throw new InvalidOperationException(SR.GetString("VisualStyleHandleCreationFailed"));
				}
				return null;
			}

			// Token: 0x06006E87 RID: 28295 RVA: 0x00194B4C File Offset: 0x00192D4C
			public void Dispose()
			{
				if (this._hTheme != IntPtr.Zero)
				{
					SafeNativeMethods.CloseThemeData(new HandleRef(null, this._hTheme));
					this._hTheme = IntPtr.Zero;
				}
				GC.SuppressFinalize(this);
			}

			// Token: 0x06006E88 RID: 28296 RVA: 0x00194B84 File Offset: 0x00192D84
			~ThemeHandle()
			{
				this.Dispose();
			}

			// Token: 0x04004267 RID: 16999
			private IntPtr _hTheme = IntPtr.Zero;
		}
	}
}
