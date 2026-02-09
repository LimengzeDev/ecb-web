using System;
using System.ComponentModel;
using System.Data;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004A3 RID: 1187
	[DefaultProperty("PropertyName")]
	public class ProfileParameter : Parameter
	{
		// Token: 0x06003B87 RID: 15239 RVA: 0x00090BF8 File Offset: 0x0008EDF8
		public ProfileParameter()
		{
		}

		// Token: 0x06003B88 RID: 15240 RVA: 0x000C1648 File Offset: 0x000BF848
		public ProfileParameter(string name, string propertyName) : base(name)
		{
			this.PropertyName = propertyName;
		}

		// Token: 0x06003B89 RID: 15241 RVA: 0x000C1658 File Offset: 0x000BF858
		public ProfileParameter(string name, TypeCode type, string propertyName) : base(name, type)
		{
			this.PropertyName = propertyName;
		}

		// Token: 0x06003B8A RID: 15242 RVA: 0x000C1669 File Offset: 0x000BF869
		public ProfileParameter(string name, DbType dbType, string propertyName) : base(name, dbType)
		{
			this.PropertyName = propertyName;
		}

		// Token: 0x06003B8B RID: 15243 RVA: 0x000C167A File Offset: 0x000BF87A
		protected ProfileParameter(ProfileParameter original) : base(original)
		{
			this.PropertyName = original.PropertyName;
		}

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x06003B8C RID: 15244 RVA: 0x000C1690 File Offset: 0x000BF890
		// (set) Token: 0x06003B8D RID: 15245 RVA: 0x000C16BD File Offset: 0x000BF8BD
		[DefaultValue("")]
		[WebCategory("Parameter")]
		[WebSysDescription("ProfileParameter_PropertyName")]
		public string PropertyName
		{
			get
			{
				object obj = base.ViewState["PropertyName"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.PropertyName != value)
				{
					base.ViewState["PropertyName"] = value;
					base.OnParameterChanged();
				}
			}
		}

		// Token: 0x06003B8E RID: 15246 RVA: 0x000C16E4 File Offset: 0x000BF8E4
		protected override Parameter Clone()
		{
			return new ProfileParameter(this);
		}

		// Token: 0x06003B8F RID: 15247 RVA: 0x000C16EC File Offset: 0x000BF8EC
		protected internal override object Evaluate(HttpContext context, Control control)
		{
			if (context == null || context.Profile == null)
			{
				return null;
			}
			return DataBinder.Eval(context.Profile, this.PropertyName);
		}
	}
}
