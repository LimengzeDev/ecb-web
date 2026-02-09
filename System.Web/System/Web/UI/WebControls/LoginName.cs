using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000461 RID: 1121
	[Bindable(false)]
	[Designer("System.Web.UI.Design.WebControls.LoginNameDesigner,System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("FormatString")]
	public class LoginName : WebControl
	{
		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x0600367A RID: 13946 RVA: 0x000B0394 File Offset: 0x000AE594
		// (set) Token: 0x0600367B RID: 13947 RVA: 0x000B03C1 File Offset: 0x000AE5C1
		[WebCategory("Appearance")]
		[DefaultValue("{0}")]
		[Localizable(true)]
		[WebSysDescription("LoginName_FormatString")]
		public virtual string FormatString
		{
			get
			{
				object obj = this.ViewState["FormatString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "{0}";
			}
			set
			{
				this.ViewState["FormatString"] = value;
			}
		}

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x0600367C RID: 13948 RVA: 0x000851EC File Offset: 0x000833EC
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x0600367D RID: 13949 RVA: 0x000B03D4 File Offset: 0x000AE5D4
		internal string UserName
		{
			get
			{
				if (base.DesignMode)
				{
					return SR.GetString("LoginName_DesignModeUserName");
				}
				return LoginUtil.GetUserName(this);
			}
		}

		// Token: 0x0600367E RID: 13950 RVA: 0x000B03EF File Offset: 0x000AE5EF
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this.UserName))
			{
				base.Render(writer);
			}
		}

		// Token: 0x0600367F RID: 13951 RVA: 0x000B0405 File Offset: 0x000AE605
		public override void RenderBeginTag(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this.UserName))
			{
				base.RenderBeginTag(writer);
			}
		}

		// Token: 0x06003680 RID: 13952 RVA: 0x000B041B File Offset: 0x000AE61B
		public override void RenderEndTag(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this.UserName))
			{
				base.RenderEndTag(writer);
			}
		}

		// Token: 0x06003681 RID: 13953 RVA: 0x000B0434 File Offset: 0x000AE634
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			string text = this.UserName;
			if (!string.IsNullOrEmpty(text))
			{
				text = HttpUtility.HtmlEncode(text);
				string formatString = this.FormatString;
				if (formatString.Length == 0)
				{
					writer.Write(text);
					return;
				}
				try
				{
					writer.Write(string.Format(CultureInfo.CurrentCulture, formatString, new object[]
					{
						text
					}));
				}
				catch (FormatException innerException)
				{
					throw new FormatException(SR.GetString("LoginName_InvalidFormatString"), innerException);
				}
			}
		}

		// Token: 0x04002207 RID: 8711
		private const string _defaultFormatString = "{0}";
	}
}
