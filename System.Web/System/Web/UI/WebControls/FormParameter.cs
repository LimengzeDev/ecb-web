using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003FC RID: 1020
	[DefaultProperty("FormField")]
	public class FormParameter : Parameter
	{
		// Token: 0x0600312B RID: 12587 RVA: 0x00090BF8 File Offset: 0x0008EDF8
		public FormParameter()
		{
		}

		// Token: 0x0600312C RID: 12588 RVA: 0x000A028B File Offset: 0x0009E48B
		public FormParameter(string name, string formField) : base(name)
		{
			this.FormField = formField;
		}

		// Token: 0x0600312D RID: 12589 RVA: 0x000A029B File Offset: 0x0009E49B
		public FormParameter(string name, DbType dbType, string formField) : base(name, dbType)
		{
			this.FormField = formField;
		}

		// Token: 0x0600312E RID: 12590 RVA: 0x000A02AC File Offset: 0x0009E4AC
		public FormParameter(string name, TypeCode type, string formField) : base(name, type)
		{
			this.FormField = formField;
		}

		// Token: 0x0600312F RID: 12591 RVA: 0x000A02BD File Offset: 0x0009E4BD
		protected FormParameter(FormParameter original) : base(original)
		{
			this.FormField = original.FormField;
			this.ValidateInput = original.ValidateInput;
		}

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x06003130 RID: 12592 RVA: 0x000A02E0 File Offset: 0x0009E4E0
		// (set) Token: 0x06003131 RID: 12593 RVA: 0x000A030D File Offset: 0x0009E50D
		[DefaultValue("")]
		[WebCategory("Parameter")]
		[WebSysDescription("FormParameter_FormField")]
		public string FormField
		{
			get
			{
				object obj = base.ViewState["FormField"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.FormField != value)
				{
					base.ViewState["FormField"] = value;
					base.OnParameterChanged();
				}
			}
		}

		// Token: 0x06003132 RID: 12594 RVA: 0x000A0334 File Offset: 0x0009E534
		protected override Parameter Clone()
		{
			return new FormParameter(this);
		}

		// Token: 0x06003133 RID: 12595 RVA: 0x000A033C File Offset: 0x0009E53C
		protected internal override object Evaluate(HttpContext context, Control control)
		{
			if (context == null || context.Request == null)
			{
				return null;
			}
			NameValueCollection nameValueCollection = this.ValidateInput ? context.Request.Form : context.Request.Unvalidated.Form;
			return nameValueCollection[this.FormField];
		}

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06003134 RID: 12596 RVA: 0x000A0388 File Offset: 0x0009E588
		// (set) Token: 0x06003135 RID: 12597 RVA: 0x000A03B1 File Offset: 0x0009E5B1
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
