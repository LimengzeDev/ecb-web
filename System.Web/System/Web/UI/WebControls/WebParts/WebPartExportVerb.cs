using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200059F RID: 1439
	internal sealed class WebPartExportVerb : WebPartActionVerb
	{
		// Token: 0x1700155C RID: 5468
		// (get) Token: 0x06004840 RID: 18496 RVA: 0x000ECF9D File Offset: 0x000EB19D
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartExportVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x1700155D RID: 5469
		// (get) Token: 0x06004841 RID: 18497 RVA: 0x000ECFBD File Offset: 0x000EB1BD
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartExportVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x1700155E RID: 5470
		// (get) Token: 0x06004842 RID: 18498 RVA: 0x000ECFE0 File Offset: 0x000EB1E0
		// (set) Token: 0x06004843 RID: 18499 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartExportVerb_Description")]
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

		// Token: 0x1700155F RID: 5471
		// (get) Token: 0x06004844 RID: 18500 RVA: 0x000ED010 File Offset: 0x000EB210
		// (set) Token: 0x06004845 RID: 18501 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartExportVerb_Text")]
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

		// Token: 0x04002726 RID: 10022
		private string _defaultDescription;

		// Token: 0x04002727 RID: 10023
		private string _defaultText;
	}
}
