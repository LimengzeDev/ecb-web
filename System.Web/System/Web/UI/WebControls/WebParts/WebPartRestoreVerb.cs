using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005AB RID: 1451
	internal sealed class WebPartRestoreVerb : WebPartActionVerb
	{
		// Token: 0x17001596 RID: 5526
		// (get) Token: 0x06004989 RID: 18825 RVA: 0x000F48B8 File Offset: 0x000F2AB8
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartRestoreVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x17001597 RID: 5527
		// (get) Token: 0x0600498A RID: 18826 RVA: 0x000F48D8 File Offset: 0x000F2AD8
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartRestoreVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x17001598 RID: 5528
		// (get) Token: 0x0600498B RID: 18827 RVA: 0x000F48F8 File Offset: 0x000F2AF8
		// (set) Token: 0x0600498C RID: 18828 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartRestoreVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return this.DefaultDescription;
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001599 RID: 5529
		// (get) Token: 0x0600498D RID: 18829 RVA: 0x000F4928 File Offset: 0x000F2B28
		// (set) Token: 0x0600498E RID: 18830 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartRestoreVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return this.DefaultText;
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}

		// Token: 0x040027A9 RID: 10153
		private string _defaultDescription;

		// Token: 0x040027AA RID: 10154
		private string _defaultText;
	}
}
