using System;
using System.ComponentModel;
using System.Data;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003A6 RID: 934
	[DefaultProperty("CookieName")]
	public class CookieParameter : Parameter
	{
		// Token: 0x06002C7A RID: 11386 RVA: 0x00090BF8 File Offset: 0x0008EDF8
		public CookieParameter()
		{
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x00090E36 File Offset: 0x0008F036
		public CookieParameter(string name, string cookieName) : base(name)
		{
			this.CookieName = cookieName;
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x00090E46 File Offset: 0x0008F046
		public CookieParameter(string name, DbType dbType, string cookieName) : base(name, dbType)
		{
			this.CookieName = cookieName;
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x00090E57 File Offset: 0x0008F057
		public CookieParameter(string name, TypeCode type, string cookieName) : base(name, type)
		{
			this.CookieName = cookieName;
		}

		// Token: 0x06002C7E RID: 11390 RVA: 0x00090E68 File Offset: 0x0008F068
		protected CookieParameter(CookieParameter original) : base(original)
		{
			this.CookieName = original.CookieName;
			this.ValidateInput = original.ValidateInput;
		}

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06002C7F RID: 11391 RVA: 0x00090E8C File Offset: 0x0008F08C
		// (set) Token: 0x06002C80 RID: 11392 RVA: 0x00090EB9 File Offset: 0x0008F0B9
		[DefaultValue("")]
		[WebCategory("Parameter")]
		[WebSysDescription("CookieParameter_CookieName")]
		public string CookieName
		{
			get
			{
				object obj = base.ViewState["CookieName"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.CookieName != value)
				{
					base.ViewState["CookieName"] = value;
					base.OnParameterChanged();
				}
			}
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x00090EE0 File Offset: 0x0008F0E0
		protected override Parameter Clone()
		{
			return new CookieParameter(this);
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x00090EE8 File Offset: 0x0008F0E8
		protected internal override object Evaluate(HttpContext context, Control control)
		{
			if (context == null || context.Request == null)
			{
				return null;
			}
			HttpCookieCollection httpCookieCollection = this.ValidateInput ? context.Request.Cookies : context.Request.Unvalidated.Cookies;
			HttpCookie httpCookie = httpCookieCollection[this.CookieName];
			if (httpCookie == null)
			{
				return null;
			}
			return httpCookie.Value;
		}

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06002C83 RID: 11395 RVA: 0x00090F40 File Offset: 0x0008F140
		// (set) Token: 0x06002C84 RID: 11396 RVA: 0x00090F69 File Offset: 0x0008F169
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
