using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005A7 RID: 1447
	internal sealed class WebPartMinimizeVerb : WebPartActionVerb
	{
		// Token: 0x17001583 RID: 5507
		// (get) Token: 0x06004950 RID: 18768 RVA: 0x000F3D71 File Offset: 0x000F1F71
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartMinimizeVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x17001584 RID: 5508
		// (get) Token: 0x06004951 RID: 18769 RVA: 0x000F3D91 File Offset: 0x000F1F91
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartMinimizeVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x17001585 RID: 5509
		// (get) Token: 0x06004952 RID: 18770 RVA: 0x000F3DB4 File Offset: 0x000F1FB4
		// (set) Token: 0x06004953 RID: 18771 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartMinimizeVerb_Description")]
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

		// Token: 0x17001586 RID: 5510
		// (get) Token: 0x06004954 RID: 18772 RVA: 0x000F3DE4 File Offset: 0x000F1FE4
		// (set) Token: 0x06004955 RID: 18773 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartMinimizeVerb_Text")]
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

		// Token: 0x04002797 RID: 10135
		private string _defaultDescription;

		// Token: 0x04002798 RID: 10136
		private string _defaultText;
	}
}
