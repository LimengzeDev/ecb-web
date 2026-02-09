using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003B5 RID: 949
	public class DataControlFieldHeaderCell : DataControlFieldCell
	{
		// Token: 0x06002DE6 RID: 11750 RVA: 0x00095DDB File Offset: 0x00093FDB
		public DataControlFieldHeaderCell(DataControlField containingField) : base(HtmlTextWriterTag.Th, containingField)
		{
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06002DE7 RID: 11751 RVA: 0x00095DE8 File Offset: 0x00093FE8
		// (set) Token: 0x06002DE8 RID: 11752 RVA: 0x00095E15 File Offset: 0x00094015
		public virtual string AbbreviatedText
		{
			get
			{
				object obj = this.ViewState["AbbrText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["AbbrText"] = value;
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06002DE9 RID: 11753 RVA: 0x00095E28 File Offset: 0x00094028
		// (set) Token: 0x06002DEA RID: 11754 RVA: 0x00095E51 File Offset: 0x00094051
		public virtual TableHeaderScope Scope
		{
			get
			{
				object obj = this.ViewState["Scope"];
				if (obj != null)
				{
					return (TableHeaderScope)obj;
				}
				return TableHeaderScope.NotSet;
			}
			set
			{
				this.ViewState["Scope"] = value;
			}
		}

		// Token: 0x06002DEB RID: 11755 RVA: 0x00095E6C File Offset: 0x0009406C
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			TableHeaderScope scope = this.Scope;
			if (scope != TableHeaderScope.NotSet)
			{
				if (scope == TableHeaderScope.Column)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Scope, "col");
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Scope, "row");
				}
			}
			string abbreviatedText = this.AbbreviatedText;
			if (!string.IsNullOrEmpty(abbreviatedText))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Abbr, abbreviatedText);
			}
		}
	}
}
