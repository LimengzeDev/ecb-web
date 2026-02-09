using System;
using System.Collections.Generic;
using System.Drawing;

namespace System.Windows.Forms.Internal
{
	// Token: 0x020004FA RID: 1274
	internal class WindowsGraphicsCacheManager
	{
		// Token: 0x060053D7 RID: 21463 RVA: 0x000027DB File Offset: 0x000009DB
		private WindowsGraphicsCacheManager()
		{
		}

		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x060053D8 RID: 21464 RVA: 0x0015E1C2 File Offset: 0x0015C3C2
		private static List<KeyValuePair<Font, WindowsFont>> WindowsFontCache
		{
			get
			{
				if (WindowsGraphicsCacheManager.windowsFontCache == null)
				{
					WindowsGraphicsCacheManager.currentIndex = -1;
					WindowsGraphicsCacheManager.windowsFontCache = new List<KeyValuePair<Font, WindowsFont>>(10);
				}
				return WindowsGraphicsCacheManager.windowsFontCache;
			}
		}

		// Token: 0x17001446 RID: 5190
		// (get) Token: 0x060053D9 RID: 21465 RVA: 0x0015E1E2 File Offset: 0x0015C3E2
		public static WindowsGraphics MeasurementGraphics
		{
			get
			{
				if (WindowsGraphicsCacheManager.measurementGraphics == null || WindowsGraphicsCacheManager.measurementGraphics.DeviceContext == null)
				{
					WindowsGraphicsCacheManager.measurementGraphics = WindowsGraphics.CreateMeasurementWindowsGraphics();
				}
				return WindowsGraphicsCacheManager.measurementGraphics;
			}
		}

		// Token: 0x060053DA RID: 21466 RVA: 0x0015E206 File Offset: 0x0015C406
		internal static WindowsGraphics GetCurrentMeasurementGraphics()
		{
			return WindowsGraphicsCacheManager.measurementGraphics;
		}

		// Token: 0x060053DB RID: 21467 RVA: 0x0015E20D File Offset: 0x0015C40D
		public static WindowsFont GetWindowsFont(Font font)
		{
			return WindowsGraphicsCacheManager.GetWindowsFont(font, WindowsFontQuality.Default);
		}

		// Token: 0x060053DC RID: 21468 RVA: 0x0015E218 File Offset: 0x0015C418
		public static WindowsFont GetWindowsFont(Font font, WindowsFontQuality fontQuality)
		{
			if (font == null)
			{
				return null;
			}
			int i = 0;
			int num = WindowsGraphicsCacheManager.currentIndex;
			while (i < WindowsGraphicsCacheManager.WindowsFontCache.Count)
			{
				if (WindowsGraphicsCacheManager.WindowsFontCache[num].Key.Equals(font))
				{
					WindowsFont value = WindowsGraphicsCacheManager.WindowsFontCache[num].Value;
					if (value.Quality == fontQuality)
					{
						return value;
					}
				}
				num--;
				i++;
				if (num < 0)
				{
					num = 9;
				}
			}
			WindowsFont windowsFont = WindowsFont.FromFont(font, fontQuality);
			KeyValuePair<Font, WindowsFont> keyValuePair = new KeyValuePair<Font, WindowsFont>(font, windowsFont);
			WindowsGraphicsCacheManager.currentIndex++;
			if (WindowsGraphicsCacheManager.currentIndex == 10)
			{
				WindowsGraphicsCacheManager.currentIndex = 0;
			}
			if (WindowsGraphicsCacheManager.WindowsFontCache.Count == 10)
			{
				WindowsFont windowsFont2 = null;
				bool flag = false;
				int num2 = WindowsGraphicsCacheManager.currentIndex;
				int num3 = num2 + 1;
				while (!flag)
				{
					if (num3 >= 10)
					{
						num3 = 0;
					}
					if (num3 == num2)
					{
						flag = true;
					}
					windowsFont2 = WindowsGraphicsCacheManager.WindowsFontCache[num3].Value;
					if (!DeviceContexts.IsFontInUse(windowsFont2))
					{
						WindowsGraphicsCacheManager.currentIndex = num3;
						break;
					}
					num3++;
					windowsFont2 = null;
				}
				if (windowsFont2 != null)
				{
					WindowsGraphicsCacheManager.WindowsFontCache[WindowsGraphicsCacheManager.currentIndex] = keyValuePair;
					windowsFont.OwnedByCacheManager = true;
					windowsFont2.OwnedByCacheManager = false;
					windowsFont2.Dispose();
				}
				else
				{
					windowsFont.OwnedByCacheManager = false;
				}
			}
			else
			{
				windowsFont.OwnedByCacheManager = true;
				WindowsGraphicsCacheManager.WindowsFontCache.Add(keyValuePair);
			}
			return windowsFont;
		}

		// Token: 0x04003606 RID: 13830
		[ThreadStatic]
		private static WindowsGraphics measurementGraphics;

		// Token: 0x04003607 RID: 13831
		private const int CacheSize = 10;

		// Token: 0x04003608 RID: 13832
		[ThreadStatic]
		private static int currentIndex;

		// Token: 0x04003609 RID: 13833
		[ThreadStatic]
		private static List<KeyValuePair<Font, WindowsFont>> windowsFontCache;
	}
}
