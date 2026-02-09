using System;

namespace System.Web
{
	// Token: 0x0200005D RID: 93
	internal class CustomErrorFailedErrorFormatter : ErrorFormatter
	{
		// Token: 0x06000640 RID: 1600 RVA: 0x00009AEB File Offset: 0x00007CEB
		internal CustomErrorFailedErrorFormatter()
		{
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x000099A1 File Offset: 0x00007BA1
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("Generic_Err_Title");
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x00009AF3 File Offset: 0x00007CF3
		protected override string Description
		{
			get
			{
				return HttpUtility.FormatPlainTextAsHtml(SR.GetString("CustomErrorFailed_Err_Desc"));
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string MiscSectionTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string MiscSectionContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x0000782E File Offset: 0x00005A2E
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x000098C3 File Offset: 0x00007AC3
		internal override bool CanBeShownToAllUsers
		{
			get
			{
				return true;
			}
		}
	}
}
