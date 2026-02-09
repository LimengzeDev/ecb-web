using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004A6 RID: 1190
	[DefaultProperty("QueryStringField")]
	public class QueryStringParameter : Parameter
	{
		// Token: 0x06003B94 RID: 15252 RVA: 0x00090BF8 File Offset: 0x0008EDF8
		public QueryStringParameter()
		{
		}

		// Token: 0x06003B95 RID: 15253 RVA: 0x000C18CA File Offset: 0x000BFACA
		public QueryStringParameter(string name, string queryStringField) : base(name)
		{
			this.QueryStringField = queryStringField;
		}

		// Token: 0x06003B96 RID: 15254 RVA: 0x000C18DA File Offset: 0x000BFADA
		public QueryStringParameter(string name, DbType dbType, string queryStringField) : base(name, dbType)
		{
			this.QueryStringField = queryStringField;
		}

		// Token: 0x06003B97 RID: 15255 RVA: 0x000C18EB File Offset: 0x000BFAEB
		public QueryStringParameter(string name, TypeCode type, string queryStringField) : base(name, type)
		{
			this.QueryStringField = queryStringField;
		}

		// Token: 0x06003B98 RID: 15256 RVA: 0x000C18FC File Offset: 0x000BFAFC
		protected QueryStringParameter(QueryStringParameter original) : base(original)
		{
			this.QueryStringField = original.QueryStringField;
			this.ValidateInput = original.ValidateInput;
		}

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x06003B99 RID: 15257 RVA: 0x000C1920 File Offset: 0x000BFB20
		// (set) Token: 0x06003B9A RID: 15258 RVA: 0x000C194D File Offset: 0x000BFB4D
		[DefaultValue("")]
		[WebCategory("Parameter")]
		[WebSysDescription("QueryStringParameter_QueryStringField")]
		public string QueryStringField
		{
			get
			{
				object obj = base.ViewState["QueryStringField"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.QueryStringField != value)
				{
					base.ViewState["QueryStringField"] = value;
					base.OnParameterChanged();
				}
			}
		}

		// Token: 0x06003B9B RID: 15259 RVA: 0x000C1974 File Offset: 0x000BFB74
		protected override Parameter Clone()
		{
			return new QueryStringParameter(this);
		}

		// Token: 0x06003B9C RID: 15260 RVA: 0x000C197C File Offset: 0x000BFB7C
		protected internal override object Evaluate(HttpContext context, Control control)
		{
			if (context == null || context.Request == null)
			{
				return null;
			}
			NameValueCollection nameValueCollection = this.ValidateInput ? context.Request.QueryString : context.Request.Unvalidated.QueryString;
			return nameValueCollection[this.QueryStringField];
		}

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x06003B9D RID: 15261 RVA: 0x000C19C8 File Offset: 0x000BFBC8
		// (set) Token: 0x06003B9E RID: 15262 RVA: 0x000C19F1 File Offset: 0x000BFBF1
		[WebCategory("Behavior")]
		[WebSysDescription("Parameter_ValidateInput")]
		[DefaultValue(true)]
		public bool ValidateInput
		{
			get
			{
				object obj = base.ViewState["ValidateInput"];
				return obj == null || (bool)obj;
			}
			set
			{
				if (this.ValidateInput != value)
				{
					base.ViewState["ValidateInput"] = value;
					base.OnParameterChanged();
				}
			}
		}
	}
}
