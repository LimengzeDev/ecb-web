using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Windows.Forms.VisualStyles
{
	// Token: 0x02000447 RID: 1095
	public static class VisualStyleInformation
	{
		// Token: 0x170012DE RID: 4830
		// (get) Token: 0x06004CBE RID: 19646 RVA: 0x0013AD95 File Offset: 0x00138F95
		public static bool IsSupportedByOS
		{
			get
			{
				return OSFeature.Feature.IsPresent(OSFeature.Themes);
			}
		}

		// Token: 0x170012DF RID: 4831
		// (get) Token: 0x06004CBF RID: 19647 RVA: 0x0013ADA6 File Offset: 0x00138FA6
		public static bool IsEnabledByUser
		{
			get
			{
				return VisualStyleInformation.IsSupportedByOS && SafeNativeMethods.IsAppThemed();
			}
		}

		// Token: 0x170012E0 RID: 4832
		// (get) Token: 0x06004CC0 RID: 19648 RVA: 0x0013ADB8 File Offset: 0x00138FB8
		internal static string ThemeFilename
		{
			get
			{
				if (VisualStyleInformation.IsEnabledByUser)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					SafeNativeMethods.GetCurrentThemeName(stringBuilder, stringBuilder.Capacity, null, 0, null, 0);
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170012E1 RID: 4833
		// (get) Token: 0x06004CC1 RID: 19649 RVA: 0x0013ADF4 File Offset: 0x00138FF4
		public static string ColorScheme
		{
			get
			{
				if (VisualStyleInformation.IsEnabledByUser)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					SafeNativeMethods.GetCurrentThemeName(null, 0, stringBuilder, stringBuilder.Capacity, null, 0);
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170012E2 RID: 4834
		// (get) Token: 0x06004CC2 RID: 19650 RVA: 0x0013AE30 File Offset: 0x00139030
		public static string Size
		{
			get
			{
				if (VisualStyleInformation.IsEnabledByUser)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					SafeNativeMethods.GetCurrentThemeName(null, 0, null, 0, stringBuilder, stringBuilder.Capacity);
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170012E3 RID: 4835
		// (get) Token: 0x06004CC3 RID: 19651 RVA: 0x0013AE6C File Offset: 0x0013906C
		public static string DisplayName
		{
			get
			{
				if (VisualStyleInformation.IsEnabledByUser)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					SafeNativeMethods.GetThemeDocumentationProperty(VisualStyleInformation.ThemeFilename, VisualStyleDocProperty.DisplayName, stringBuilder, stringBuilder.Capacity);
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170012E4 RID: 4836
		// (get) Token: 0x06004CC4 RID: 19652 RVA: 0x0013AEB0 File Offset: 0x001390B0
		public static string Company
		{
			get
			{
				if (VisualStyleInformation.IsEnabledByUser)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					SafeNativeMethods.GetThemeDocumentationProperty(VisualStyleInformation.ThemeFilename, VisualStyleDocProperty.Company, stringBuilder, stringBuilder.Capacity);
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170012E5 RID: 4837
		// (get) Token: 0x06004CC5 RID: 19653 RVA: 0x0013AEF4 File Offset: 0x001390F4
		public static string Author
		{
			get
			{
				if (VisualStyleInformation.IsEnabledByUser)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					SafeNativeMethods.GetThemeDocumentationProperty(VisualStyleInformation.ThemeFilename, VisualStyleDocProperty.Author, stringBuilder, stringBuilder.Capacity);
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170012E6 RID: 4838
		// (get) Token: 0x06004CC6 RID: 19654 RVA: 0x0013AF38 File Offset: 0x00139138
		public static string Copyright
		{
			get
			{
				if (VisualStyleInformation.IsEnabledByUser)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					SafeNativeMethods.GetThemeDocumentationProperty(VisualStyleInformation.ThemeFilename, VisualStyleDocProperty.Copyright, stringBuilder, stringBuilder.Capacity);
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170012E7 RID: 4839
		// (get) Token: 0x06004CC7 RID: 19655 RVA: 0x0013AF7C File Offset: 0x0013917C
		public static string Url
		{
			get
			{
				if (VisualStyleInformation.IsEnabledByUser)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					SafeNativeMethods.GetThemeDocumentationProperty(VisualStyleInformation.ThemeFilename, VisualStyleDocProperty.Url, stringBuilder, stringBuilder.Capacity);
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170012E8 RID: 4840
		// (get) Token: 0x06004CC8 RID: 19656 RVA: 0x0013AFC0 File Offset: 0x001391C0
		public static string Version
		{
			get
			{
				if (VisualStyleInformation.IsEnabledByUser)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					SafeNativeMethods.GetThemeDocumentationProperty(VisualStyleInformation.ThemeFilename, VisualStyleDocProperty.Version, stringBuilder, stringBuilder.Capacity);
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170012E9 RID: 4841
		// (get) Token: 0x06004CC9 RID: 19657 RVA: 0x0013B004 File Offset: 0x00139204
		public static string Description
		{
			get
			{
				if (VisualStyleInformation.IsEnabledByUser)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					SafeNativeMethods.GetThemeDocumentationProperty(VisualStyleInformation.ThemeFilename, VisualStyleDocProperty.Description, stringBuilder, stringBuilder.Capacity);
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170012EA RID: 4842
		// (get) Token: 0x06004CCA RID: 19658 RVA: 0x0013B048 File Offset: 0x00139248
		public static bool SupportsFlatMenus
		{
			get
			{
				if (Application.RenderWithVisualStyles)
				{
					if (VisualStyleInformation.visualStyleRenderer == null)
					{
						VisualStyleInformation.visualStyleRenderer = new VisualStyleRenderer(VisualStyleElement.Window.Caption.Active);
					}
					else
					{
						VisualStyleInformation.visualStyleRenderer.SetParameters(VisualStyleElement.Window.Caption.Active);
					}
					return SafeNativeMethods.GetThemeSysBool(new HandleRef(null, VisualStyleInformation.visualStyleRenderer.Handle), VisualStyleSystemProperty.SupportsFlatMenus);
				}
				return false;
			}
		}

		// Token: 0x170012EB RID: 4843
		// (get) Token: 0x06004CCB RID: 19659 RVA: 0x0013B0A0 File Offset: 0x001392A0
		public static int MinimumColorDepth
		{
			get
			{
				if (Application.RenderWithVisualStyles)
				{
					if (VisualStyleInformation.visualStyleRenderer == null)
					{
						VisualStyleInformation.visualStyleRenderer = new VisualStyleRenderer(VisualStyleElement.Window.Caption.Active);
					}
					else
					{
						VisualStyleInformation.visualStyleRenderer.SetParameters(VisualStyleElement.Window.Caption.Active);
					}
					int result = 0;
					SafeNativeMethods.GetThemeSysInt(new HandleRef(null, VisualStyleInformation.visualStyleRenderer.Handle), VisualStyleSystemProperty.MinimumColorDepth, ref result);
					return result;
				}
				return 0;
			}
		}

		// Token: 0x170012EC RID: 4844
		// (get) Token: 0x06004CCC RID: 19660 RVA: 0x0013B100 File Offset: 0x00139300
		public static Color TextControlBorder
		{
			get
			{
				if (Application.RenderWithVisualStyles)
				{
					if (VisualStyleInformation.visualStyleRenderer == null)
					{
						VisualStyleInformation.visualStyleRenderer = new VisualStyleRenderer(VisualStyleElement.TextBox.TextEdit.Normal);
					}
					else
					{
						VisualStyleInformation.visualStyleRenderer.SetParameters(VisualStyleElement.TextBox.TextEdit.Normal);
					}
					return VisualStyleInformation.visualStyleRenderer.GetColor(ColorProperty.BorderColor);
				}
				return SystemColors.WindowFrame;
			}
		}

		// Token: 0x170012ED RID: 4845
		// (get) Token: 0x06004CCD RID: 19661 RVA: 0x0013B154 File Offset: 0x00139354
		public static Color ControlHighlightHot
		{
			get
			{
				if (Application.RenderWithVisualStyles)
				{
					if (VisualStyleInformation.visualStyleRenderer == null)
					{
						VisualStyleInformation.visualStyleRenderer = new VisualStyleRenderer(VisualStyleElement.Button.PushButton.Normal);
					}
					else
					{
						VisualStyleInformation.visualStyleRenderer.SetParameters(VisualStyleElement.Button.PushButton.Normal);
					}
					return VisualStyleInformation.visualStyleRenderer.GetColor(ColorProperty.AccentColorHint);
				}
				return SystemColors.ButtonHighlight;
			}
		}

		// Token: 0x0400316A RID: 12650
		[ThreadStatic]
		private static VisualStyleRenderer visualStyleRenderer;
	}
}
