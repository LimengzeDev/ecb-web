using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200059B RID: 1435
	internal sealed class WebPartEditVerb : WebPartActionVerb
	{
		// Token: 0x17001557 RID: 5463
		// (get) Token: 0x06004833 RID: 18483 RVA: 0x000ECEE6 File Offset: 0x000EB0E6
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartEditVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x17001558 RID: 5464
		// (get) Token: 0x06004834 RID: 18484 RVA: 0x000ECF06 File Offset: 0x000EB106
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartEditVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x17001559 RID: 5465
		// (get) Token: 0x06004835 RID: 18485 RVA: 0x000ECF28 File Offset: 0x000EB128
		// (set) Token: 0x06004836 RID: 18486 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartEditVerb_Description")]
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

		// Token: 0x1700155A RID: 5466
		// (get) Token: 0x06004837 RID: 18487 RVA: 0x000ECF58 File Offset: 0x000EB158
		// (set) Token: 0x06004838 RID: 18488 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartEditVerb_Text")]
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

		// Token: 0x0400271F RID: 10015
		private string _defaultDescription;

		// Token: 0x04002720 RID: 10016
		private string _defaultText;
	}
}
