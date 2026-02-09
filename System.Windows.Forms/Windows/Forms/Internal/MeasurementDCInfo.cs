using System;

namespace System.Windows.Forms.Internal
{
	// Token: 0x020004F2 RID: 1266
	internal static class MeasurementDCInfo
	{
		// Token: 0x06005333 RID: 21299 RVA: 0x0015D09C File Offset: 0x0015B29C
		internal static bool IsMeasurementDC(DeviceContext dc)
		{
			WindowsGraphics currentMeasurementGraphics = WindowsGraphicsCacheManager.GetCurrentMeasurementGraphics();
			return currentMeasurementGraphics != null && currentMeasurementGraphics.DeviceContext != null && currentMeasurementGraphics.DeviceContext.Hdc == dc.Hdc;
		}

		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x06005334 RID: 21300 RVA: 0x0015D0D2 File Offset: 0x0015B2D2
		// (set) Token: 0x06005335 RID: 21301 RVA: 0x0015D0E7 File Offset: 0x0015B2E7
		internal static WindowsFont LastUsedFont
		{
			get
			{
				if (MeasurementDCInfo.cachedMeasurementDCInfo != null)
				{
					return MeasurementDCInfo.cachedMeasurementDCInfo.LastUsedFont;
				}
				return null;
			}
			set
			{
				if (MeasurementDCInfo.cachedMeasurementDCInfo == null)
				{
					MeasurementDCInfo.cachedMeasurementDCInfo = new MeasurementDCInfo.CachedInfo();
				}
				MeasurementDCInfo.cachedMeasurementDCInfo.UpdateFont(value);
			}
		}

		// Token: 0x06005336 RID: 21302 RVA: 0x0015D108 File Offset: 0x0015B308
		internal static IntNativeMethods.DRAWTEXTPARAMS GetTextMargins(WindowsGraphics wg, WindowsFont font)
		{
			MeasurementDCInfo.CachedInfo cachedInfo = MeasurementDCInfo.cachedMeasurementDCInfo;
			if (cachedInfo != null && cachedInfo.LeftTextMargin > 0 && cachedInfo.RightTextMargin > 0 && font == cachedInfo.LastUsedFont)
			{
				return new IntNativeMethods.DRAWTEXTPARAMS(cachedInfo.LeftTextMargin, cachedInfo.RightTextMargin);
			}
			if (cachedInfo == null)
			{
				cachedInfo = new MeasurementDCInfo.CachedInfo();
				MeasurementDCInfo.cachedMeasurementDCInfo = cachedInfo;
			}
			IntNativeMethods.DRAWTEXTPARAMS textMargins = wg.GetTextMargins(font);
			cachedInfo.LeftTextMargin = textMargins.iLeftMargin;
			cachedInfo.RightTextMargin = textMargins.iRightMargin;
			return new IntNativeMethods.DRAWTEXTPARAMS(cachedInfo.LeftTextMargin, cachedInfo.RightTextMargin);
		}

		// Token: 0x06005337 RID: 21303 RVA: 0x0015D18C File Offset: 0x0015B38C
		internal static void ResetIfIsMeasurementDC(IntPtr hdc)
		{
			WindowsGraphics currentMeasurementGraphics = WindowsGraphicsCacheManager.GetCurrentMeasurementGraphics();
			if (currentMeasurementGraphics != null && currentMeasurementGraphics.DeviceContext != null && currentMeasurementGraphics.DeviceContext.Hdc == hdc)
			{
				MeasurementDCInfo.CachedInfo cachedInfo = MeasurementDCInfo.cachedMeasurementDCInfo;
				if (cachedInfo != null)
				{
					cachedInfo.UpdateFont(null);
				}
			}
		}

		// Token: 0x06005338 RID: 21304 RVA: 0x0015D1D0 File Offset: 0x0015B3D0
		internal static void Reset()
		{
			MeasurementDCInfo.CachedInfo cachedInfo = MeasurementDCInfo.cachedMeasurementDCInfo;
			if (cachedInfo != null)
			{
				cachedInfo.UpdateFont(null);
			}
		}

		// Token: 0x040035D0 RID: 13776
		[ThreadStatic]
		private static MeasurementDCInfo.CachedInfo cachedMeasurementDCInfo;

		// Token: 0x0200086B RID: 2155
		private sealed class CachedInfo
		{
			// Token: 0x0600705B RID: 28763 RVA: 0x0019BCCC File Offset: 0x00199ECC
			internal void UpdateFont(WindowsFont font)
			{
				if (this.LastUsedFont != font)
				{
					this.LastUsedFont = font;
					this.LeftTextMargin = -1;
					this.RightTextMargin = -1;
				}
			}

			// Token: 0x040043B1 RID: 17329
			public WindowsFont LastUsedFont;

			// Token: 0x040043B2 RID: 17330
			public int LeftTextMargin;

			// Token: 0x040043B3 RID: 17331
			public int RightTextMargin;
		}
	}
}
