using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200058E RID: 1422
	internal sealed class WebPartConnectVerb : WebPartActionVerb
	{
		// Token: 0x17001538 RID: 5432
		// (get) Token: 0x060047E1 RID: 18401 RVA: 0x000EC76C File Offset: 0x000EA96C
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartConnectVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x17001539 RID: 5433
		// (get) Token: 0x060047E2 RID: 18402 RVA: 0x000EC78C File Offset: 0x000EA98C
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartConnectVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x1700153A RID: 5434
		// (get) Token: 0x060047E3 RID: 18403 RVA: 0x000EC7AC File Offset: 0x000EA9AC
		// (set) Token: 0x060047E4 RID: 18404 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartConnectVerb_Description")]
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

		// Token: 0x1700153B RID: 5435
		// (get) Token: 0x060047E5 RID: 18405 RVA: 0x000EC7DC File Offset: 0x000EA9DC
		// (set) Token: 0x060047E6 RID: 18406 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartConnectVerb_Text")]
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

		// Token: 0x04002710 RID: 10000
		private string _defaultDescription;

		// Token: 0x04002711 RID: 10001
		private string _defaultText;
	}
}
