using System;

namespace System.Web.Security
{
	// Token: 0x020005DB RID: 1499
	internal class FileAccessFailedErrorFormatter : ErrorFormatter
	{
		// Token: 0x06004BBD RID: 19389 RVA: 0x00101FDD File Offset: 0x001001DD
		internal FileAccessFailedErrorFormatter(string strFile)
		{
			this._strFile = strFile;
			if (this._strFile == null)
			{
				this._strFile = string.Empty;
			}
		}

		// Token: 0x17001642 RID: 5698
		// (get) Token: 0x06004BBE RID: 19390 RVA: 0x00100F80 File Offset: 0x000FF180
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_Title");
			}
		}

		// Token: 0x17001643 RID: 5699
		// (get) Token: 0x06004BBF RID: 19391 RVA: 0x00101FFF File Offset: 0x001001FF
		protected override string Description
		{
			get
			{
				return SR.GetString("Assess_Denied_Description3");
			}
		}

		// Token: 0x17001644 RID: 5700
		// (get) Token: 0x06004BC0 RID: 19392 RVA: 0x0010200B File Offset: 0x0010020B
		protected override string MiscSectionTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_Section_Title3");
			}
		}

		// Token: 0x17001645 RID: 5701
		// (get) Token: 0x06004BC1 RID: 19393 RVA: 0x00102018 File Offset: 0x00100218
		protected override string MiscSectionContent
		{
			get
			{
				string @string;
				if (this._strFile.Length > 0)
				{
					@string = SR.GetString("Assess_Denied_Misc_Content3", new object[]
					{
						HttpRuntime.GetSafePath(this._strFile)
					});
				}
				else
				{
					@string = SR.GetString("Assess_Denied_Misc_Content3_2");
				}
				this.AdaptiveMiscContent.Add(@string);
				return @string;
			}
		}

		// Token: 0x17001646 RID: 5702
		// (get) Token: 0x06004BC2 RID: 19394 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string ColoredSquareTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001647 RID: 5703
		// (get) Token: 0x06004BC3 RID: 19395 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override string ColoredSquareContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001648 RID: 5704
		// (get) Token: 0x06004BC4 RID: 19396 RVA: 0x0000782E File Offset: 0x00005A2E
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040028CC RID: 10444
		private string _strFile;
	}
}
