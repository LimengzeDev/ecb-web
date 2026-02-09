using System;

namespace System.Windows.Forms
{
	// Token: 0x02000303 RID: 771
	public class OSFeature : FeatureSupport
	{
		// Token: 0x06002EBF RID: 11967 RVA: 0x000D924A File Offset: 0x000D744A
		protected OSFeature()
		{
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06002EC0 RID: 11968 RVA: 0x000D9252 File Offset: 0x000D7452
		public static OSFeature Feature
		{
			get
			{
				if (OSFeature.feature == null)
				{
					OSFeature.feature = new OSFeature();
				}
				return OSFeature.feature;
			}
		}

		// Token: 0x06002EC1 RID: 11969 RVA: 0x000D926C File Offset: 0x000D746C
		public override Version GetVersionPresent(object feature)
		{
			Version result = null;
			if (feature == OSFeature.LayeredWindows)
			{
				if (Environment.OSVersion.Platform == PlatformID.Win32NT && Environment.OSVersion.Version.CompareTo(new Version(5, 0, 0, 0)) >= 0)
				{
					result = new Version(0, 0, 0, 0);
				}
			}
			else if (feature == OSFeature.Themes)
			{
				if (!OSFeature.themeSupportTested)
				{
					try
					{
						SafeNativeMethods.IsAppThemed();
						OSFeature.themeSupport = true;
					}
					catch
					{
						OSFeature.themeSupport = false;
					}
					OSFeature.themeSupportTested = true;
				}
				if (OSFeature.themeSupport)
				{
					result = new Version(0, 0, 0, 0);
				}
			}
			return result;
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06002EC2 RID: 11970 RVA: 0x000D9308 File Offset: 0x000D7508
		internal bool OnXp
		{
			get
			{
				bool result = false;
				if (Environment.OSVersion.Platform == PlatformID.Win32NT)
				{
					result = (Environment.OSVersion.Version.CompareTo(new Version(5, 1, 0, 0)) >= 0);
				}
				return result;
			}
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06002EC3 RID: 11971 RVA: 0x000D9344 File Offset: 0x000D7544
		internal bool OnWin2k
		{
			get
			{
				bool result = false;
				if (Environment.OSVersion.Platform == PlatformID.Win32NT)
				{
					result = (Environment.OSVersion.Version.CompareTo(new Version(5, 0, 0, 0)) >= 0);
				}
				return result;
			}
		}

		// Token: 0x06002EC4 RID: 11972 RVA: 0x000D9380 File Offset: 0x000D7580
		public static bool IsPresent(SystemParameter enumVal)
		{
			switch (enumVal)
			{
			case SystemParameter.DropShadow:
				return OSFeature.Feature.OnXp;
			case SystemParameter.FlatMenu:
				return OSFeature.Feature.OnXp;
			case SystemParameter.FontSmoothingContrastMetric:
				return OSFeature.Feature.OnXp;
			case SystemParameter.FontSmoothingTypeMetric:
				return OSFeature.Feature.OnXp;
			case SystemParameter.MenuFadeEnabled:
				return OSFeature.Feature.OnWin2k;
			case SystemParameter.SelectionFade:
				return OSFeature.Feature.OnWin2k;
			case SystemParameter.ToolTipAnimationMetric:
				return OSFeature.Feature.OnWin2k;
			case SystemParameter.UIEffects:
				return OSFeature.Feature.OnWin2k;
			case SystemParameter.CaretWidthMetric:
				return OSFeature.Feature.OnWin2k;
			case SystemParameter.VerticalFocusThicknessMetric:
				return OSFeature.Feature.OnXp;
			case SystemParameter.HorizontalFocusThicknessMetric:
				return OSFeature.Feature.OnXp;
			default:
				return false;
			}
		}

		// Token: 0x04001D44 RID: 7492
		public static readonly object LayeredWindows = new object();

		// Token: 0x04001D45 RID: 7493
		public static readonly object Themes = new object();

		// Token: 0x04001D46 RID: 7494
		private static OSFeature feature = null;

		// Token: 0x04001D47 RID: 7495
		private static bool themeSupportTested = false;

		// Token: 0x04001D48 RID: 7496
		private static bool themeSupport = false;
	}
}
