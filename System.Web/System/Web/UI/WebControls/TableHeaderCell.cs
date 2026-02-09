using System;
using System.ComponentModel;
using System.Text;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004E7 RID: 1255
	public class TableHeaderCell : TableCell
	{
		// Token: 0x06003EB1 RID: 16049 RVA: 0x000C9B3A File Offset: 0x000C7D3A
		public TableHeaderCell() : base(HtmlTextWriterTag.Th)
		{
		}

		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x06003EB2 RID: 16050 RVA: 0x000C9B44 File Offset: 0x000C7D44
		// (set) Token: 0x06003EB3 RID: 16051 RVA: 0x00095E15 File Offset: 0x00094015
		[WebCategory("Accessibility")]
		[DefaultValue("")]
		[WebSysDescription("TableHeaderCell_AbbreviatedText")]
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

		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x06003EB4 RID: 16052 RVA: 0x000C9B74 File Offset: 0x000C7D74
		// (set) Token: 0x06003EB5 RID: 16053 RVA: 0x00095E51 File Offset: 0x00094051
		[WebCategory("Accessibility")]
		[DefaultValue(TableHeaderScope.NotSet)]
		[WebSysDescription("TableHeaderCell_Scope")]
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

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x06003EB6 RID: 16054 RVA: 0x000C9BA0 File Offset: 0x000C7DA0
		// (set) Token: 0x06003EB7 RID: 16055 RVA: 0x000C9BD8 File Offset: 0x000C7DD8
		[DefaultValue(null)]
		[TypeConverter(typeof(StringArrayConverter))]
		[WebCategory("Accessibility")]
		[WebSysDescription("TableHeaderCell_CategoryText")]
		public virtual string[] CategoryText
		{
			get
			{
				object obj = this.ViewState["CategoryText"];
				if (obj == null)
				{
					return new string[0];
				}
				return (string[])((string[])obj).Clone();
			}
			set
			{
				if (value != null)
				{
					this.ViewState["CategoryText"] = (string[])value.Clone();
					return;
				}
				this.ViewState["CategoryText"] = null;
			}
		}

		// Token: 0x06003EB8 RID: 16056 RVA: 0x000C9C0C File Offset: 0x000C7E0C
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			TableHeaderScope scope = this.Scope;
			if (scope != TableHeaderScope.NotSet)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Scope, scope.ToString().ToLowerInvariant());
			}
			string abbreviatedText = this.AbbreviatedText;
			if (!string.IsNullOrEmpty(abbreviatedText))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Abbr, abbreviatedText);
			}
			string[] categoryText = this.CategoryText;
			if (categoryText.Length != 0)
			{
				bool flag = true;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string value in categoryText)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(value);
				}
				string value2 = stringBuilder.ToString();
				if (!string.IsNullOrEmpty(value2))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Axis, value2);
				}
			}
		}
	}
}
