using System;

namespace System.Web.Security
{
	// Token: 0x020005D2 RID: 1490
	internal sealed class AuthStoreErrorFormatter : ErrorFormatter
	{
		// Token: 0x06004B7B RID: 19323 RVA: 0x00009AEB File Offset: 0x00007CEB
		internal AuthStoreErrorFormatter()
		{
		}

		// Token: 0x06004B7C RID: 19324 RVA: 0x00100CF8 File Offset: 0x000FEEF8
		internal static string GetErrorText()
		{
			if (AuthStoreErrorFormatter.s_errMsg != null)
			{
				return AuthStoreErrorFormatter.s_errMsg;
			}
			object obj = AuthStoreErrorFormatter.s_Lock;
			lock (obj)
			{
				if (AuthStoreErrorFormatter.s_errMsg != null)
				{
					return AuthStoreErrorFormatter.s_errMsg;
				}
				AuthStoreErrorFormatter authStoreErrorFormatter = new AuthStoreErrorFormatter();
				AuthStoreErrorFormatter.s_errMsg = authStoreErrorFormatter.GetErrorMessage();
			}
			return AuthStoreErrorFormatter.s_errMsg;
		}

		// Token: 0x17001633 RID: 5683
		// (get) Token: 0x06004B7D RID: 19325 RVA: 0x00100D68 File Offset: 0x000FEF68
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("AuthStoreNotInstalled_Title");
			}
		}

		// Token: 0x17001634 RID: 5684
		// (get) Token: 0x06004B7E RID: 19326 RVA: 0x00100D74 File Offset: 0x000FEF74
		protected override string Description
		{
			get
			{
				return SR.GetString("AuthStoreNotInstalled_Description");
			}
		}

		// Token: 0x17001635 RID: 5685
		// (get) Token: 0x06004B7F RID: 19327 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string MiscSectionTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001636 RID: 5686
		// (get) Token: 0x06004B80 RID: 19328 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string MiscSectionContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001637 RID: 5687
		// (get) Token: 0x06004B81 RID: 19329 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string ColoredSquareTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001638 RID: 5688
		// (get) Token: 0x06004B82 RID: 19330 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string ColoredSquareContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001639 RID: 5689
		// (get) Token: 0x06004B83 RID: 19331 RVA: 0x0000782E File Offset: 0x00005A2E
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040028AF RID: 10415
		private static string s_errMsg = null;

		// Token: 0x040028B0 RID: 10416
		private static object s_Lock = new object();
	}
}
