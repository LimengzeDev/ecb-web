using System;
using System.Collections.Specialized;

namespace System.Web.Configuration
{
	// Token: 0x02000767 RID: 1895
	internal class UrlAuthFailedErrorFormatter : ErrorFormatter
	{
		// Token: 0x06005B67 RID: 23399 RVA: 0x0013CFD0 File Offset: 0x0013B1D0
		internal UrlAuthFailedErrorFormatter()
		{
		}

		// Token: 0x06005B68 RID: 23400 RVA: 0x0013CFE3 File Offset: 0x0013B1E3
		internal static string GetErrorText()
		{
			return UrlAuthFailedErrorFormatter.GetErrorText(HttpContext.Current);
		}

		// Token: 0x06005B69 RID: 23401 RVA: 0x0013CFF0 File Offset: 0x0013B1F0
		internal static string GetErrorText(HttpContext context)
		{
			bool isCustomErrorEnabled = context.IsCustomErrorEnabled;
			return new UrlAuthFailedErrorFormatter().GetErrorMessage(context, isCustomErrorEnabled);
		}

		// Token: 0x17001AC7 RID: 6855
		// (get) Token: 0x06005B6A RID: 23402 RVA: 0x00100F80 File Offset: 0x000FF180
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_Title");
			}
		}

		// Token: 0x17001AC8 RID: 6856
		// (get) Token: 0x06005B6B RID: 23403 RVA: 0x0013D010 File Offset: 0x0013B210
		protected override string Description
		{
			get
			{
				return SR.GetString("Assess_Denied_Description2");
			}
		}

		// Token: 0x17001AC9 RID: 6857
		// (get) Token: 0x06005B6C RID: 23404 RVA: 0x0013D01C File Offset: 0x0013B21C
		protected override string MiscSectionTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_Section_Title2");
			}
		}

		// Token: 0x17001ACA RID: 6858
		// (get) Token: 0x06005B6D RID: 23405 RVA: 0x0013D028 File Offset: 0x0013B228
		protected override string MiscSectionContent
		{
			get
			{
				string text = HttpUtility.FormatPlainTextAsHtml(SR.GetString("Assess_Denied_Misc_Content2"));
				this.AdaptiveMiscContent.Add(text);
				return text;
			}
		}

		// Token: 0x17001ACB RID: 6859
		// (get) Token: 0x06005B6E RID: 23406 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string ColoredSquareTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001ACC RID: 6860
		// (get) Token: 0x06005B6F RID: 23407 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string ColoredSquareContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001ACD RID: 6861
		// (get) Token: 0x06005B70 RID: 23408 RVA: 0x0013D053 File Offset: 0x0013B253
		protected override StringCollection AdaptiveMiscContent
		{
			get
			{
				return this._adaptiveMiscContent;
			}
		}

		// Token: 0x17001ACE RID: 6862
		// (get) Token: 0x06005B71 RID: 23409 RVA: 0x0000782E File Offset: 0x00005A2E
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04003034 RID: 12340
		private StringCollection _adaptiveMiscContent = new StringCollection();
	}
}
