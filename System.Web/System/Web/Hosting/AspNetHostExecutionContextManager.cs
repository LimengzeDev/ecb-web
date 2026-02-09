using System;
using System.Security.Permissions;
using System.Threading;

namespace System.Web.Hosting
{
	// Token: 0x0200079B RID: 1947
	[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
	internal sealed class AspNetHostExecutionContextManager : HostExecutionContextManager
	{
		// Token: 0x06005CAC RID: 23724 RVA: 0x00140648 File Offset: 0x0013E848
		public override HostExecutionContext Capture()
		{
			ThreadContext threadContext = ThreadContext.Current;
			if (threadContext != null)
			{
				return new AspNetHostExecutionContextManager.AspNetHostExecutionContext(base.Capture(), threadContext.HttpContext.ThreadContextId);
			}
			return base.Capture();
		}

		// Token: 0x06005CAD RID: 23725 RVA: 0x0014067C File Offset: 0x0013E87C
		public override void Revert(object previousState)
		{
			AspNetHostExecutionContextManager.RevertAction revertAction = previousState as AspNetHostExecutionContextManager.RevertAction;
			if (revertAction != null)
			{
				revertAction();
				return;
			}
			base.Revert(previousState);
		}

		// Token: 0x06005CAE RID: 23726 RVA: 0x001406A4 File Offset: 0x0013E8A4
		public override object SetHostExecutionContext(HostExecutionContext hostExecutionContext)
		{
			AspNetHostExecutionContextManager.AspNetHostExecutionContext aspNetHostExecutionContext = hostExecutionContext as AspNetHostExecutionContextManager.AspNetHostExecutionContext;
			if (aspNetHostExecutionContext == null)
			{
				return base.SetHostExecutionContext(hostExecutionContext);
			}
			object baseRevertParameter = null;
			if (aspNetHostExecutionContext.BaseContext != null)
			{
				baseRevertParameter = base.SetHostExecutionContext(aspNetHostExecutionContext.BaseContext);
			}
			ThreadContext threadContext = ThreadContext.Current;
			if (threadContext != null && threadContext.HttpContext.ThreadContextId == aspNetHostExecutionContext.HttpContextThreadContextId)
			{
				Action threadContextCleanupAction = threadContext.EnterExecutionContext();
				return new AspNetHostExecutionContextManager.RevertAction(delegate()
				{
					threadContextCleanupAction();
					if (baseRevertParameter != null)
					{
						this.<>n__0(baseRevertParameter);
					}
				});
			}
			return baseRevertParameter;
		}

		// Token: 0x02000A56 RID: 2646
		// (Invoke) Token: 0x06006ECE RID: 28366
		private delegate void RevertAction();

		// Token: 0x02000A57 RID: 2647
		private sealed class AspNetHostExecutionContext : HostExecutionContext
		{
			// Token: 0x06006ED1 RID: 28369 RVA: 0x0018ACC3 File Offset: 0x00188EC3
			internal AspNetHostExecutionContext(HostExecutionContext baseContext, object httpContextThreadContextId)
			{
				this.BaseContext = baseContext;
				this.HttpContextThreadContextId = httpContextThreadContextId;
			}

			// Token: 0x06006ED2 RID: 28370 RVA: 0x0018ACD9 File Offset: 0x00188ED9
			private AspNetHostExecutionContext(AspNetHostExecutionContextManager.AspNetHostExecutionContext original) : this(AspNetHostExecutionContextManager.AspNetHostExecutionContext.CreateCopyHelper(original.BaseContext), original.HttpContextThreadContextId)
			{
			}

			// Token: 0x06006ED3 RID: 28371 RVA: 0x0018ACF2 File Offset: 0x00188EF2
			public override HostExecutionContext CreateCopy()
			{
				return new AspNetHostExecutionContextManager.AspNetHostExecutionContext(this);
			}

			// Token: 0x06006ED4 RID: 28372 RVA: 0x0018ACFA File Offset: 0x00188EFA
			private static HostExecutionContext CreateCopyHelper(HostExecutionContext hostExecutionContext)
			{
				if (hostExecutionContext == null)
				{
					return null;
				}
				return hostExecutionContext.CreateCopy();
			}

			// Token: 0x06006ED5 RID: 28373 RVA: 0x0018AD07 File Offset: 0x00188F07
			public override void Dispose(bool disposing)
			{
				if (disposing && this.BaseContext != null)
				{
					this.BaseContext.Dispose();
				}
			}

			// Token: 0x04003B71 RID: 15217
			public readonly HostExecutionContext BaseContext;

			// Token: 0x04003B72 RID: 15218
			public readonly object HttpContextThreadContextId;
		}
	}
}
