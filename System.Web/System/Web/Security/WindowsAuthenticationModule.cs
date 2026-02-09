using System;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Security
{
	// Token: 0x020005FB RID: 1531
	public sealed class WindowsAuthenticationModule : IHttpModule
	{
		// Token: 0x06004D68 RID: 19816 RVA: 0x000031C1 File Offset: 0x000013C1
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public WindowsAuthenticationModule()
		{
		}

		// Token: 0x1400012C RID: 300
		// (add) Token: 0x06004D69 RID: 19817 RVA: 0x0010CD36 File Offset: 0x0010AF36
		// (remove) Token: 0x06004D6A RID: 19818 RVA: 0x0010CD4F File Offset: 0x0010AF4F
		public event WindowsAuthenticationEventHandler Authenticate
		{
			add
			{
				this._eventHandler = (WindowsAuthenticationEventHandler)Delegate.Combine(this._eventHandler, value);
			}
			remove
			{
				this._eventHandler = (WindowsAuthenticationEventHandler)Delegate.Remove(this._eventHandler, value);
			}
		}

		// Token: 0x06004D6B RID: 19819 RVA: 0x00003A85 File Offset: 0x00001C85
		public void Dispose()
		{
		}

		// Token: 0x06004D6C RID: 19820 RVA: 0x0010CD68 File Offset: 0x0010AF68
		public void Init(HttpApplication app)
		{
			app.AuthenticateRequest += this.OnEnter;
		}

		// Token: 0x06004D6D RID: 19821 RVA: 0x0010CD7C File Offset: 0x0010AF7C
		private void OnAuthenticate(WindowsAuthenticationEventArgs e)
		{
			if (this._eventHandler != null)
			{
				this._eventHandler(this, e);
			}
			if (e.Context.User == null)
			{
				if (e.User != null)
				{
					e.Context.User = e.User;
					return;
				}
				if (e.Identity == WindowsAuthenticationModule.AnonymousIdentity)
				{
					e.Context.SetPrincipalNoDemand(WindowsAuthenticationModule.AnonymousPrincipal, false);
					return;
				}
				e.Context.SetPrincipalNoDemand(new WindowsPrincipal(e.Identity), false);
			}
		}

		// Token: 0x06004D6E RID: 19822 RVA: 0x0010CDFC File Offset: 0x0010AFFC
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true, ControlPrincipal = true)]
		private void OnEnter(object source, EventArgs eventArgs)
		{
			if (!WindowsAuthenticationModule.IsEnabled)
			{
				return;
			}
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			WindowsIdentity windowsIdentity = null;
			if (HttpRuntime.UseIntegratedPipeline)
			{
				WindowsPrincipal windowsPrincipal = context.User as WindowsPrincipal;
				if (windowsPrincipal != null)
				{
					windowsIdentity = (windowsPrincipal.Identity as WindowsIdentity);
					context.SetPrincipalNoDemand(null, false);
				}
			}
			else
			{
				string text = context.WorkerRequest.GetServerVariable("LOGON_USER");
				string text2 = context.WorkerRequest.GetServerVariable("AUTH_TYPE");
				if (text == null)
				{
					text = string.Empty;
				}
				if (text2 == null)
				{
					text2 = string.Empty;
				}
				if (text.Length == 0 && (text2.Length == 0 || StringUtil.EqualsIgnoreCase(text2, "basic")))
				{
					windowsIdentity = WindowsAuthenticationModule.AnonymousIdentity;
				}
				else
				{
					windowsIdentity = new WindowsIdentity(context.WorkerRequest.GetUserToken(), text2, WindowsAccountType.Normal, true);
				}
			}
			if (windowsIdentity != null)
			{
				this.OnAuthenticate(new WindowsAuthenticationEventArgs(windowsIdentity, context));
			}
		}

		// Token: 0x170016BF RID: 5823
		// (get) Token: 0x06004D6F RID: 19823 RVA: 0x0010CED7 File Offset: 0x0010B0D7
		internal static bool IsEnabled
		{
			get
			{
				if (!WindowsAuthenticationModule._fAuthChecked)
				{
					WindowsAuthenticationModule._fAuthRequired = (AuthenticationConfig.Mode == AuthenticationMode.Windows);
					WindowsAuthenticationModule._fAuthChecked = true;
				}
				return WindowsAuthenticationModule._fAuthRequired;
			}
		}

		// Token: 0x0400294F RID: 10575
		private WindowsAuthenticationEventHandler _eventHandler;

		// Token: 0x04002950 RID: 10576
		private static bool _fAuthChecked;

		// Token: 0x04002951 RID: 10577
		private static bool _fAuthRequired;

		// Token: 0x04002952 RID: 10578
		private static readonly WindowsIdentity AnonymousIdentity = WindowsIdentity.GetAnonymous();

		// Token: 0x04002953 RID: 10579
		internal static readonly WindowsPrincipal AnonymousPrincipal = new WindowsPrincipal(WindowsAuthenticationModule.AnonymousIdentity);
	}
}
