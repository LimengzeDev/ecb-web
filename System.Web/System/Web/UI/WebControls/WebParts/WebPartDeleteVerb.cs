using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200058F RID: 1423
	internal sealed class WebPartDeleteVerb : WebPartActionVerb
	{
		// Token: 0x1700153C RID: 5436
		// (get) Token: 0x060047E8 RID: 18408 RVA: 0x000EC80A File Offset: 0x000EAA0A
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartDeleteVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x1700153D RID: 5437
		// (get) Token: 0x060047E9 RID: 18409 RVA: 0x000EC82A File Offset: 0x000EAA2A
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartDeleteVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x1700153E RID: 5438
		// (get) Token: 0x060047EA RID: 18410 RVA: 0x000EC84C File Offset: 0x000EAA4C
		// (set) Token: 0x060047EB RID: 18411 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartDeleteVerb_Description")]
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

		// Token: 0x1700153F RID: 5439
		// (get) Token: 0x060047EC RID: 18412 RVA: 0x000EC87C File Offset: 0x000EAA7C
		// (set) Token: 0x060047ED RID: 18413 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartDeleteVerb_Text")]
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

		// Token: 0x04002712 RID: 10002
		private string _defaultDescription;

		// Token: 0x04002713 RID: 10003
		private string _defaultText;
	}
}
