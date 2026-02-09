using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Web.Security;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000462 RID: 1122
	[Bindable(false)]
	[DefaultEvent("LoggingOut")]
	[Designer("System.Web.UI.Design.WebControls.LoginStatusDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class LoginStatus : CompositeControl
	{
		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x06003683 RID: 13955 RVA: 0x000B04B0 File Offset: 0x000AE6B0
		// (set) Token: 0x06003684 RID: 13956 RVA: 0x000B04B8 File Offset: 0x000AE6B8
		private bool LoggedIn
		{
			get
			{
				return this._loggedIn;
			}
			set
			{
				this._loggedIn = value;
			}
		}

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x06003685 RID: 13957 RVA: 0x000B04C4 File Offset: 0x000AE6C4
		// (set) Token: 0x06003686 RID: 13958 RVA: 0x000B04F1 File Offset: 0x000AE6F1
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("LoginStatus_LoginImageUrl")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		public virtual string LoginImageUrl
		{
			get
			{
				object obj = this.ViewState["LoginImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["LoginImageUrl"] = value;
			}
		}

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x06003687 RID: 13959 RVA: 0x000B0504 File Offset: 0x000AE704
		// (set) Token: 0x06003688 RID: 13960 RVA: 0x000B0536 File Offset: 0x000AE736
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("LoginStatus_DefaultLoginText")]
		[WebSysDescription("LoginStatus_LoginText")]
		public virtual string LoginText
		{
			get
			{
				object obj = this.ViewState["LoginText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("LoginStatus_DefaultLoginText");
			}
			set
			{
				this.ViewState["LoginText"] = value;
			}
		}

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x06003689 RID: 13961 RVA: 0x000B054C File Offset: 0x000AE74C
		// (set) Token: 0x0600368A RID: 13962 RVA: 0x000B0575 File Offset: 0x000AE775
		[WebCategory("Behavior")]
		[DefaultValue(LogoutAction.Refresh)]
		[Themeable(false)]
		[WebSysDescription("LoginStatus_LogoutAction")]
		public virtual LogoutAction LogoutAction
		{
			get
			{
				object obj = this.ViewState["LogoutAction"];
				if (obj != null)
				{
					return (LogoutAction)obj;
				}
				return LogoutAction.Refresh;
			}
			set
			{
				if (value < LogoutAction.Refresh || value > LogoutAction.RedirectToLoginPage)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["LogoutAction"] = value;
			}
		}

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x0600368B RID: 13963 RVA: 0x000B05A0 File Offset: 0x000AE7A0
		// (set) Token: 0x0600368C RID: 13964 RVA: 0x000B05CD File Offset: 0x000AE7CD
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("LoginStatus_LogoutImageUrl")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		public virtual string LogoutImageUrl
		{
			get
			{
				object obj = this.ViewState["LogoutImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["LogoutImageUrl"] = value;
			}
		}

		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x0600368D RID: 13965 RVA: 0x000B05E0 File Offset: 0x000AE7E0
		// (set) Token: 0x0600368E RID: 13966 RVA: 0x000B060D File Offset: 0x000AE80D
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("LoginStatus_LogoutPageUrl")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Themeable(false)]
		[UrlProperty]
		public virtual string LogoutPageUrl
		{
			get
			{
				object obj = this.ViewState["LogoutPageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["LogoutPageUrl"] = value;
			}
		}

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x0600368F RID: 13967 RVA: 0x000B0620 File Offset: 0x000AE820
		// (set) Token: 0x06003690 RID: 13968 RVA: 0x000B0652 File Offset: 0x000AE852
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("LoginStatus_DefaultLogoutText")]
		[WebSysDescription("LoginStatus_LogoutText")]
		public virtual string LogoutText
		{
			get
			{
				object obj = this.ViewState["LogoutText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("LoginStatus_DefaultLogoutText");
			}
			set
			{
				this.ViewState["LogoutText"] = value;
			}
		}

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x06003691 RID: 13969 RVA: 0x000B0665 File Offset: 0x000AE865
		private string NavigateUrl
		{
			get
			{
				if (!base.DesignMode)
				{
					return FormsAuthentication.GetLoginPage(null, true);
				}
				return "url";
			}
		}

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x06003692 RID: 13970 RVA: 0x000098C3 File Offset: 0x00007AC3
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.A;
			}
		}

		// Token: 0x140000B6 RID: 182
		// (add) Token: 0x06003693 RID: 13971 RVA: 0x000B067C File Offset: 0x000AE87C
		// (remove) Token: 0x06003694 RID: 13972 RVA: 0x000B068F File Offset: 0x000AE88F
		[WebCategory("Action")]
		[WebSysDescription("LoginStatus_LoggedOut")]
		public event EventHandler LoggedOut
		{
			add
			{
				base.Events.AddHandler(LoginStatus.EventLoggedOut, value);
			}
			remove
			{
				base.Events.RemoveHandler(LoginStatus.EventLoggedOut, value);
			}
		}

		// Token: 0x140000B7 RID: 183
		// (add) Token: 0x06003695 RID: 13973 RVA: 0x000B06A2 File Offset: 0x000AE8A2
		// (remove) Token: 0x06003696 RID: 13974 RVA: 0x000B06B5 File Offset: 0x000AE8B5
		[WebCategory("Action")]
		[WebSysDescription("LoginStatus_LoggingOut")]
		public event LoginCancelEventHandler LoggingOut
		{
			add
			{
				base.Events.AddHandler(LoginStatus.EventLoggingOut, value);
			}
			remove
			{
				base.Events.RemoveHandler(LoginStatus.EventLoggingOut, value);
			}
		}

		// Token: 0x06003697 RID: 13975 RVA: 0x000B06C8 File Offset: 0x000AE8C8
		protected internal override void CreateChildControls()
		{
			this.Controls.Clear();
			this._logInLinkButton = new LinkButton();
			this._logInImageButton = new ImageButton();
			this._logOutLinkButton = new LinkButton();
			this._logOutImageButton = new ImageButton();
			this._logInLinkButton.EnableViewState = false;
			this._logInImageButton.EnableViewState = false;
			this._logOutLinkButton.EnableViewState = false;
			this._logOutImageButton.EnableViewState = false;
			this._logInLinkButton.EnableTheming = false;
			this._logInImageButton.EnableTheming = false;
			this._logInLinkButton.CausesValidation = false;
			this._logInImageButton.CausesValidation = false;
			this._logOutLinkButton.EnableTheming = false;
			this._logOutImageButton.EnableTheming = false;
			this._logOutLinkButton.CausesValidation = false;
			this._logOutImageButton.CausesValidation = false;
			CommandEventHandler value = new CommandEventHandler(this.LogoutClicked);
			this._logOutLinkButton.Command += value;
			this._logOutImageButton.Command += value;
			value = new CommandEventHandler(this.LoginClicked);
			this._logInLinkButton.Command += value;
			this._logInImageButton.Command += value;
			this.Controls.Add(this._logOutLinkButton);
			this.Controls.Add(this._logOutImageButton);
			this.Controls.Add(this._logInLinkButton);
			this.Controls.Add(this._logInImageButton);
		}

		// Token: 0x06003698 RID: 13976 RVA: 0x000B082C File Offset: 0x000AEA2C
		private void LogoutClicked(object Source, CommandEventArgs e)
		{
			LoginCancelEventArgs loginCancelEventArgs = new LoginCancelEventArgs();
			this.OnLoggingOut(loginCancelEventArgs);
			if (loginCancelEventArgs.Cancel)
			{
				return;
			}
			FormsAuthentication.SignOut();
			this.Page.Response.Clear();
			this.Page.Response.StatusCode = 200;
			this.OnLoggedOut(EventArgs.Empty);
			switch (this.LogoutAction)
			{
			case LogoutAction.Refresh:
				if (this.Page.Form != null && string.Equals(this.Page.Form.Method, "get", StringComparison.OrdinalIgnoreCase))
				{
					this.Page.Response.Redirect(this.Page.Request.ClientFilePath.VirtualPathString, false);
					return;
				}
				this.Page.Response.Redirect(this.Page.Request.RawUrl, false);
				return;
			case LogoutAction.Redirect:
			{
				string text = this.LogoutPageUrl;
				if (!string.IsNullOrEmpty(text))
				{
					text = base.ResolveClientUrl(text);
				}
				else
				{
					text = FormsAuthentication.LoginUrl;
				}
				this.Page.Response.Redirect(text, false);
				return;
			}
			case LogoutAction.RedirectToLoginPage:
				this.Page.Response.Redirect(FormsAuthentication.LoginUrl, false);
				return;
			default:
				return;
			}
		}

		// Token: 0x06003699 RID: 13977 RVA: 0x000B0959 File Offset: 0x000AEB59
		private void LoginClicked(object Source, CommandEventArgs e)
		{
			this.Page.Response.Redirect(base.ResolveClientUrl(this.NavigateUrl), false);
		}

		// Token: 0x0600369A RID: 13978 RVA: 0x000B0978 File Offset: 0x000AEB78
		protected virtual void OnLoggedOut(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[LoginStatus.EventLoggedOut];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600369B RID: 13979 RVA: 0x000B09A8 File Offset: 0x000AEBA8
		protected virtual void OnLoggingOut(LoginCancelEventArgs e)
		{
			LoginCancelEventHandler loginCancelEventHandler = (LoginCancelEventHandler)base.Events[LoginStatus.EventLoggingOut];
			if (loginCancelEventHandler != null)
			{
				loginCancelEventHandler(this, e);
			}
		}

		// Token: 0x0600369C RID: 13980 RVA: 0x000B09D6 File Offset: 0x000AEBD6
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.LoggedIn = this.Page.Request.IsAuthenticated;
		}

		// Token: 0x0600369D RID: 13981 RVA: 0x000B09F5 File Offset: 0x000AEBF5
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.RenderContents(writer);
		}

		// Token: 0x0600369E RID: 13982 RVA: 0x000B0A00 File Offset: 0x000AEC00
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			this.SetChildProperties();
			if (this.ID != null && this.ID.Length != 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
			}
			base.RenderContents(writer);
		}

		// Token: 0x0600369F RID: 13983 RVA: 0x000B0A54 File Offset: 0x000AEC54
		private void SetChildProperties()
		{
			this.EnsureChildControls();
			this._logInLinkButton.Visible = false;
			this._logInImageButton.Visible = false;
			this._logOutLinkButton.Visible = false;
			this._logOutImageButton.Visible = false;
			bool loggedIn = this.LoggedIn;
			WebControl webControl;
			if (loggedIn)
			{
				string logoutImageUrl = this.LogoutImageUrl;
				if (logoutImageUrl.Length > 0)
				{
					this._logOutImageButton.AlternateText = this.LogoutText;
					this._logOutImageButton.ImageUrl = logoutImageUrl;
					webControl = this._logOutImageButton;
				}
				else
				{
					this._logOutLinkButton.Text = this.LogoutText;
					webControl = this._logOutLinkButton;
				}
			}
			else
			{
				string loginImageUrl = this.LoginImageUrl;
				if (loginImageUrl.Length > 0)
				{
					this._logInImageButton.AlternateText = this.LoginText;
					this._logInImageButton.ImageUrl = loginImageUrl;
					webControl = this._logInImageButton;
				}
				else
				{
					this._logInLinkButton.Text = this.LoginText;
					webControl = this._logInLinkButton;
				}
			}
			webControl.CopyBaseAttributes(this);
			webControl.ApplyStyle(base.ControlStyle);
			webControl.Visible = true;
		}

		// Token: 0x060036A0 RID: 13984 RVA: 0x000B0B5C File Offset: 0x000AED5C
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override void SetDesignModeState(IDictionary data)
		{
			if (data != null)
			{
				object obj = data["LoggedIn"];
				if (obj != null)
				{
					this.LoggedIn = (bool)obj;
				}
			}
		}

		// Token: 0x04002208 RID: 8712
		private static readonly object EventLoggingOut = new object();

		// Token: 0x04002209 RID: 8713
		private static readonly object EventLoggedOut = new object();

		// Token: 0x0400220A RID: 8714
		private LinkButton _logInLinkButton;

		// Token: 0x0400220B RID: 8715
		private ImageButton _logInImageButton;

		// Token: 0x0400220C RID: 8716
		private LinkButton _logOutLinkButton;

		// Token: 0x0400220D RID: 8717
		private ImageButton _logOutImageButton;

		// Token: 0x0400220E RID: 8718
		private bool _loggedIn;
	}
}
