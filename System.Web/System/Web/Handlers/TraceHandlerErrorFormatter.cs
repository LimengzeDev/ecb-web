using System;

namespace System.Web.Handlers
{
	// Token: 0x020001A6 RID: 422
	internal class TraceHandlerErrorFormatter : ErrorFormatter
	{
		// Token: 0x06001636 RID: 5686 RVA: 0x00046491 File Offset: 0x00044691
		internal TraceHandlerErrorFormatter(bool isRemote)
		{
			this._isRemote = isRemote;
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06001637 RID: 5687 RVA: 0x000464A0 File Offset: 0x000446A0
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("Trace_Error_Title");
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06001638 RID: 5688 RVA: 0x000464AC File Offset: 0x000446AC
		protected override string Description
		{
			get
			{
				if (this._isRemote)
				{
					return SR.GetString("Trace_Error_LocalOnly_Description");
				}
				return HttpUtility.HtmlEncode(SR.GetString("Trace_Error_Enabled_Description"));
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06001639 RID: 5689 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string MiscSectionTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x0600163A RID: 5690 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string MiscSectionContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x0600163B RID: 5691 RVA: 0x000464D0 File Offset: 0x000446D0
		protected override string ColoredSquareTitle
		{
			get
			{
				string @string = SR.GetString("Generic_Err_Details_Title");
				this.AdaptiveMiscContent.Add(@string);
				return @string;
			}
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x0600163C RID: 5692 RVA: 0x000464F8 File Offset: 0x000446F8
		protected override string ColoredSquareDescription
		{
			get
			{
				string text;
				if (this._isRemote)
				{
					text = HttpUtility.HtmlEncode(SR.GetString("Trace_Error_LocalOnly_Details_Desc"));
				}
				else
				{
					text = HttpUtility.HtmlEncode(SR.GetString("Trace_Error_Enabled_Details_Desc"));
				}
				this.AdaptiveMiscContent.Add(text);
				return text;
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x0600163D RID: 5693 RVA: 0x00046540 File Offset: 0x00044740
		protected override string ColoredSquareContent
		{
			get
			{
				string content;
				if (this._isRemote)
				{
					content = HttpUtility.HtmlEncode(SR.GetString("Trace_Error_LocalOnly_Details_Sample"));
				}
				else
				{
					content = HttpUtility.HtmlEncode(SR.GetString("Trace_Error_Enabled_Details_Sample"));
				}
				return base.WrapWithLeftToRightTextFormatIfNeeded(content);
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x0600163E RID: 5694 RVA: 0x0000782E File Offset: 0x00005A2E
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x0600163F RID: 5695 RVA: 0x000098C3 File Offset: 0x00007AC3
		internal override bool CanBeShownToAllUsers
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400168B RID: 5771
		private bool _isRemote;
	}
}
