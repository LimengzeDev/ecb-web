using System;

namespace System.Web.Security
{
	// Token: 0x020005EC RID: 1516
	internal class PassportAuthFailedErrorFormatter : ErrorFormatter
	{
		// Token: 0x17001680 RID: 5760
		// (get) Token: 0x06004C70 RID: 19568 RVA: 0x00105104 File Offset: 0x00103304
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("PassportAuthFailed_Title");
			}
		}

		// Token: 0x17001681 RID: 5761
		// (get) Token: 0x06004C71 RID: 19569 RVA: 0x00105110 File Offset: 0x00103310
		protected override string Description
		{
			get
			{
				return SR.GetString("PassportAuthFailed_Description");
			}
		}

		// Token: 0x17001682 RID: 5762
		// (get) Token: 0x06004C72 RID: 19570 RVA: 0x00100F80 File Offset: 0x000FF180
		protected override string MiscSectionTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_Title");
			}
		}

		// Token: 0x17001683 RID: 5763
		// (get) Token: 0x06004C73 RID: 19571 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string MiscSectionContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001684 RID: 5764
		// (get) Token: 0x06004C74 RID: 19572 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string ColoredSquareTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001685 RID: 5765
		// (get) Token: 0x06004C75 RID: 19573 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string ColoredSquareContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001686 RID: 5766
		// (get) Token: 0x06004C76 RID: 19574 RVA: 0x0000782E File Offset: 0x00005A2E
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}
	}
}
