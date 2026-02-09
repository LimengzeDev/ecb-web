using System;

namespace System.Web.Security
{
	// Token: 0x020005D4 RID: 1492
	internal class AuthFailedErrorFormatter : ErrorFormatter
	{
		// Token: 0x06004B8E RID: 19342 RVA: 0x00009AEB File Offset: 0x00007CEB
		internal AuthFailedErrorFormatter()
		{
		}

		// Token: 0x06004B8F RID: 19343 RVA: 0x00100F1C File Offset: 0x000FF11C
		internal static string GetErrorText()
		{
			if (AuthFailedErrorFormatter._strErrorText != null)
			{
				return AuthFailedErrorFormatter._strErrorText;
			}
			object syncObject = AuthFailedErrorFormatter._syncObject;
			lock (syncObject)
			{
				if (AuthFailedErrorFormatter._strErrorText == null)
				{
					AuthFailedErrorFormatter._strErrorText = new AuthFailedErrorFormatter().GetErrorMessage();
				}
			}
			return AuthFailedErrorFormatter._strErrorText;
		}

		// Token: 0x1700163A RID: 5690
		// (get) Token: 0x06004B90 RID: 19344 RVA: 0x00100F80 File Offset: 0x000FF180
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_Title");
			}
		}

		// Token: 0x1700163B RID: 5691
		// (get) Token: 0x06004B91 RID: 19345 RVA: 0x00100F8C File Offset: 0x000FF18C
		protected override string Description
		{
			get
			{
				return SR.GetString("Assess_Denied_Description1");
			}
		}

		// Token: 0x1700163C RID: 5692
		// (get) Token: 0x06004B92 RID: 19346 RVA: 0x00100F98 File Offset: 0x000FF198
		protected override string MiscSectionTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_MiscTitle1");
			}
		}

		// Token: 0x1700163D RID: 5693
		// (get) Token: 0x06004B93 RID: 19347 RVA: 0x00100FA4 File Offset: 0x000FF1A4
		protected override string MiscSectionContent
		{
			get
			{
				string @string = SR.GetString("Assess_Denied_MiscContent1");
				this.AdaptiveMiscContent.Add(@string);
				return @string;
			}
		}

		// Token: 0x1700163E RID: 5694
		// (get) Token: 0x06004B94 RID: 19348 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string ColoredSquareTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700163F RID: 5695
		// (get) Token: 0x06004B95 RID: 19349 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string ColoredSquareContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001640 RID: 5696
		// (get) Token: 0x06004B96 RID: 19350 RVA: 0x0000782E File Offset: 0x00005A2E
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040028B2 RID: 10418
		private static string _strErrorText;

		// Token: 0x040028B3 RID: 10419
		private static object _syncObject = new object();
	}
}
