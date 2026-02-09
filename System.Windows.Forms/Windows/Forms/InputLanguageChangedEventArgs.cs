using System;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x0200028A RID: 650
	public class InputLanguageChangedEventArgs : EventArgs
	{
		// Token: 0x060026B4 RID: 9908 RVA: 0x000B7264 File Offset: 0x000B5464
		public InputLanguageChangedEventArgs(CultureInfo culture, byte charSet)
		{
			this.inputLanguage = InputLanguage.FromCulture(culture);
			this.culture = culture;
			this.charSet = charSet;
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x000B7286 File Offset: 0x000B5486
		public InputLanguageChangedEventArgs(InputLanguage inputLanguage, byte charSet)
		{
			this.inputLanguage = inputLanguage;
			this.culture = inputLanguage.Culture;
			this.charSet = charSet;
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x060026B6 RID: 9910 RVA: 0x000B72A8 File Offset: 0x000B54A8
		public InputLanguage InputLanguage
		{
			get
			{
				return this.inputLanguage;
			}
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x060026B7 RID: 9911 RVA: 0x000B72B0 File Offset: 0x000B54B0
		public CultureInfo Culture
		{
			get
			{
				return this.culture;
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x060026B8 RID: 9912 RVA: 0x000B72B8 File Offset: 0x000B54B8
		public byte CharSet
		{
			get
			{
				return this.charSet;
			}
		}

		// Token: 0x04001062 RID: 4194
		private readonly InputLanguage inputLanguage;

		// Token: 0x04001063 RID: 4195
		private readonly CultureInfo culture;

		// Token: 0x04001064 RID: 4196
		private readonly byte charSet;
	}
}
