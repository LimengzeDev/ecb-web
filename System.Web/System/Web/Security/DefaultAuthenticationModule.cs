using System;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;

namespace System.Web.Security
{
	// Token: 0x020005D3 RID: 1491
	public sealed class DefaultAuthenticationModule : IHttpModule
	{
		// Token: 0x06004B85 RID: 19333 RVA: 0x000031C1 File Offset: 0x000013C1
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public DefaultAuthenticationModule()
		{
		}

		// Token: 0x06004B86 RID: 19334 RVA: 0x00100D92 File Offset: 0x000FEF92
		[SecurityPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static DefaultAuthenticationModule CreateDefaultAuthenticationModuleWithAssert()
		{
			return new DefaultAuthenticationModule();
		}

		// Token: 0x14000127 RID: 295
		// (add) Token: 0x06004B87 RID: 19335 RVA: 0x00100D99 File Offset: 0x000FEF99
		// (remove) Token: 0x06004B88 RID: 19336 RVA: 0x00100DD7 File Offset: 0x000FEFD7
		public event DefaultAuthenticationEventHandler Authenticate
		{
			add
			{
				if (HttpRuntime.UseIntegratedPipeline)
				{
					throw new PlatformNotSupportedException(SR.GetString("Method_Not_Supported_By_Iis_Integrated_Mode", new object[]
					{
						"DefaultAuthentication.Authenticate"
					}));
				}
				this._eventHandler = (DefaultAuthenticationEventHandler)Delegate.Combine(this._eventHandler, value);
			}
			remove
			{
				this._eventHandler = (DefaultAuthenticationEventHandler)Delegate.Remove(this._eventHandler, value);
			}
		}

		// Token: 0x06004B89 RID: 19337 RVA: 0x00003A85 File Offset: 0x00001C85
		public void Dispose()
		{
		}

		// Token: 0x06004B8A RID: 19338 RVA: 0x00100DF0 File Offset: 0x000FEFF0
		public void Init(HttpApplication app)
		{
			if (HttpRuntime.UseIntegratedPipeline)
			{
				app.PostAuthenticateRequest += this.OnEnter;
				return;
			}
			app.DefaultAuthentication += this.OnEnter;
		}

		// Token: 0x06004B8B RID: 19339 RVA: 0x00100E1E File Offset: 0x000FF01E
		private void OnAuthenticate(DefaultAuthenticationEventArgs e)
		{
			if (this._eventHandler != null)
			{
				this._eventHandler(this, e);
			}
		}

		// Token: 0x06004B8C RID: 19340 RVA: 0x00100E38 File Offset: 0x000FF038
		[SecurityPermission(SecurityAction.Assert, ControlPrincipal = true)]
		private void OnEnter(object source, EventArgs eventArgs)
		{
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			if (context.Response.StatusCode > 200)
			{
				if (context.Response.StatusCode == 401)
				{
					this.WriteErrorMessage(context);
				}
				httpApplication.CompleteRequest();
				return;
			}
			if (context.User == null)
			{
				this.OnAuthenticate(new DefaultAuthenticationEventArgs(context));
				if (context.Response.StatusCode > 200)
				{
					if (context.Response.StatusCode == 401)
					{
						this.WriteErrorMessage(context);
					}
					httpApplication.CompleteRequest();
					return;
				}
			}
			if (context.User == null)
			{
				context.SetPrincipalNoDemand(new GenericPrincipal(new GenericIdentity(string.Empty, string.Empty), new string[0]), false);
			}
			Thread.CurrentPrincipal = context.User;
		}

		// Token: 0x06004B8D RID: 19341 RVA: 0x00100EFF File Offset: 0x000FF0FF
		private void WriteErrorMessage(HttpContext context)
		{
			context.Response.Write(AuthFailedErrorFormatter.GetErrorText());
			context.Response.GenerateResponseHeadersForHandler();
		}

		// Token: 0x040028B1 RID: 10417
		private DefaultAuthenticationEventHandler _eventHandler;
	}
}
