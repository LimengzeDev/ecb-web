using System;
using System.Configuration.Provider;
using System.Threading;

namespace System.Web.Management
{
	// Token: 0x02000188 RID: 392
	public abstract class WebEventProvider : ProviderBase
	{
		// Token: 0x06001523 RID: 5411
		public abstract void ProcessEvent(WebBaseEvent raisedEvent);

		// Token: 0x06001524 RID: 5412
		public abstract void Shutdown();

		// Token: 0x06001525 RID: 5413
		public abstract void Flush();

		// Token: 0x06001526 RID: 5414 RVA: 0x00040CDE File Offset: 0x0003EEDE
		internal void LogException(Exception e)
		{
			if (Interlocked.CompareExchange(ref this._exceptionLogged, 1, 0) == 0)
			{
				UnsafeNativeMethods.LogWebeventProviderFailure(HttpRuntime.AppDomainAppVirtualPath, this.Name, e.ToString());
			}
		}

		// Token: 0x04001629 RID: 5673
		private int _exceptionLogged;
	}
}
