using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x0200028C RID: 652
	public class InputLanguageChangingEventArgs : CancelEventArgs
	{
		// Token: 0x060026BD RID: 9917 RVA: 0x000B72C0 File Offset: 0x000B54C0
		public InputLanguageChangingEventArgs(CultureInfo culture, bool sysCharSet)
		{
			this.inputLanguage = InputLanguage.FromCulture(culture);
			this.culture = culture;
			this.sysCharSet = sysCharSet;
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x000B72E2 File Offset: 0x000B54E2
		public InputLanguageChangingEventArgs(InputLanguage inputLanguage, bool sysCharSet)
		{
			if (inputLanguage == null)
			{
				throw new ArgumentNullException("inputLanguage");
			}
			this.inputLanguage = inputLanguage;
			this.culture = inputLanguage.Culture;
			this.sysCharSet = sysCharSet;
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x060026BF RID: 9919 RVA: 0x000B7312 File Offset: 0x000B5512
		public InputLanguage InputLanguage
		{
			get
			{
				return this.inputLanguage;
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x060026C0 RID: 9920 RVA: 0x000B731A File Offset: 0x000B551A
		public CultureInfo Culture
		{
			get
			{
				return this.culture;
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x060026C1 RID: 9921 RVA: 0x000B7322 File Offset: 0x000B5522
		public bool SysCharSet
		{
			get
			{
				return this.sysCharSet;
			}
		}

		// Token: 0x04001065 RID: 4197
		private readonly InputLanguage inputLanguage;

		// Token: 0x04001066 RID: 4198
		private readonly CultureInfo culture;

		// Token: 0x04001067 RID: 4199
		private readonly bool sysCharSet;
	}
}
