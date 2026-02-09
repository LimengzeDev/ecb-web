using System;
using Microsoft.Win32;

namespace System.Windows.Forms
{
	// Token: 0x0200021E RID: 542
	internal class DisplayInformation
	{
		// Token: 0x06002117 RID: 8471 RVA: 0x000A3FDA File Offset: 0x000A21DA
		static DisplayInformation()
		{
			SystemEvents.UserPreferenceChanging += DisplayInformation.UserPreferenceChanging;
			SystemEvents.DisplaySettingsChanging += DisplayInformation.DisplaySettingsChanging;
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06002118 RID: 8472 RVA: 0x000A3FFE File Offset: 0x000A21FE
		public static short BitsPerPixel
		{
			get
			{
				if (DisplayInformation.bitsPerPixel == 0)
				{
					DisplayInformation.bitsPerPixel = (short)Screen.PrimaryScreen.BitsPerPixel;
				}
				return DisplayInformation.bitsPerPixel;
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06002119 RID: 8473 RVA: 0x000A401C File Offset: 0x000A221C
		public static bool LowResolution
		{
			get
			{
				if (DisplayInformation.lowResSettingValid && !DisplayInformation.lowRes)
				{
					return DisplayInformation.lowRes;
				}
				DisplayInformation.lowRes = (DisplayInformation.BitsPerPixel <= 8);
				DisplayInformation.lowResSettingValid = true;
				return DisplayInformation.lowRes;
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x0600211A RID: 8474 RVA: 0x000A404D File Offset: 0x000A224D
		public static bool HighContrast
		{
			get
			{
				if (DisplayInformation.highContrastSettingValid)
				{
					return DisplayInformation.highContrast;
				}
				DisplayInformation.highContrast = SystemInformation.HighContrast;
				DisplayInformation.highContrastSettingValid = true;
				return DisplayInformation.highContrast;
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x0600211B RID: 8475 RVA: 0x000A4071 File Offset: 0x000A2271
		public static bool IsDropShadowEnabled
		{
			get
			{
				if (DisplayInformation.dropShadowSettingValid)
				{
					return DisplayInformation.dropShadowEnabled;
				}
				DisplayInformation.dropShadowEnabled = SystemInformation.IsDropShadowEnabled;
				DisplayInformation.dropShadowSettingValid = true;
				return DisplayInformation.dropShadowEnabled;
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x0600211C RID: 8476 RVA: 0x000A4095 File Offset: 0x000A2295
		public static bool TerminalServer
		{
			get
			{
				if (DisplayInformation.terminalSettingValid)
				{
					return DisplayInformation.isTerminalServerSession;
				}
				DisplayInformation.isTerminalServerSession = SystemInformation.TerminalServerSession;
				DisplayInformation.terminalSettingValid = true;
				return DisplayInformation.isTerminalServerSession;
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x0600211D RID: 8477 RVA: 0x000A40B9 File Offset: 0x000A22B9
		public static bool MenuAccessKeysUnderlined
		{
			get
			{
				if (DisplayInformation.menuAccessKeysUnderlinedValid)
				{
					return DisplayInformation.menuAccessKeysUnderlined;
				}
				DisplayInformation.menuAccessKeysUnderlined = SystemInformation.MenuAccessKeysUnderlined;
				DisplayInformation.menuAccessKeysUnderlinedValid = true;
				return DisplayInformation.menuAccessKeysUnderlined;
			}
		}

		// Token: 0x0600211E RID: 8478 RVA: 0x000A40DD File Offset: 0x000A22DD
		private static void DisplaySettingsChanging(object obj, EventArgs ea)
		{
			DisplayInformation.highContrastSettingValid = false;
			DisplayInformation.lowResSettingValid = false;
			DisplayInformation.terminalSettingValid = false;
			DisplayInformation.dropShadowSettingValid = false;
			DisplayInformation.menuAccessKeysUnderlinedValid = false;
		}

		// Token: 0x0600211F RID: 8479 RVA: 0x000A40FD File Offset: 0x000A22FD
		private static void UserPreferenceChanging(object obj, UserPreferenceChangingEventArgs e)
		{
			DisplayInformation.highContrastSettingValid = false;
			DisplayInformation.lowResSettingValid = false;
			DisplayInformation.terminalSettingValid = false;
			DisplayInformation.dropShadowSettingValid = false;
			DisplayInformation.bitsPerPixel = 0;
			if (e.Category == UserPreferenceCategory.General)
			{
				DisplayInformation.menuAccessKeysUnderlinedValid = false;
			}
		}

		// Token: 0x04000E39 RID: 3641
		private static bool highContrast;

		// Token: 0x04000E3A RID: 3642
		private static bool lowRes;

		// Token: 0x04000E3B RID: 3643
		private static bool isTerminalServerSession;

		// Token: 0x04000E3C RID: 3644
		private static bool highContrastSettingValid;

		// Token: 0x04000E3D RID: 3645
		private static bool lowResSettingValid;

		// Token: 0x04000E3E RID: 3646
		private static bool terminalSettingValid;

		// Token: 0x04000E3F RID: 3647
		private static short bitsPerPixel;

		// Token: 0x04000E40 RID: 3648
		private static bool dropShadowSettingValid;

		// Token: 0x04000E41 RID: 3649
		private static bool dropShadowEnabled;

		// Token: 0x04000E42 RID: 3650
		private static bool menuAccessKeysUnderlinedValid;

		// Token: 0x04000E43 RID: 3651
		private static bool menuAccessKeysUnderlined;
	}
}
