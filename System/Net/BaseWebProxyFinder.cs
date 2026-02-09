using System;
using System.Collections.Generic;

namespace System.Net
{
	// Token: 0x020000C7 RID: 199
	internal abstract class BaseWebProxyFinder : IWebProxyFinder, IDisposable
	{
		// Token: 0x060006A4 RID: 1700 RVA: 0x000252E6 File Offset: 0x000234E6
		public BaseWebProxyFinder(AutoWebProxyScriptEngine engine)
		{
			this.engine = engine;
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x000252F5 File Offset: 0x000234F5
		public bool IsValid
		{
			get
			{
				return this.state == BaseWebProxyFinder.AutoWebProxyState.Completed || this.state == BaseWebProxyFinder.AutoWebProxyState.Uninitialized;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x0002530B File Offset: 0x0002350B
		public bool IsUnrecognizedScheme
		{
			get
			{
				return this.state == BaseWebProxyFinder.AutoWebProxyState.UnrecognizedScheme;
			}
		}

		// Token: 0x060006A7 RID: 1703
		public abstract bool GetProxies(Uri destination, out IList<string> proxyList);

		// Token: 0x060006A8 RID: 1704
		public abstract void Abort();

		// Token: 0x060006A9 RID: 1705 RVA: 0x00025316 File Offset: 0x00023516
		public virtual void Reset()
		{
			this.State = BaseWebProxyFinder.AutoWebProxyState.Uninitialized;
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0002531F File Offset: 0x0002351F
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x00025328 File Offset: 0x00023528
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x00025330 File Offset: 0x00023530
		protected BaseWebProxyFinder.AutoWebProxyState State
		{
			get
			{
				return this.state;
			}
			set
			{
				this.state = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x00025339 File Offset: 0x00023539
		protected AutoWebProxyScriptEngine Engine
		{
			get
			{
				return this.engine;
			}
		}

		// Token: 0x060006AE RID: 1710
		protected abstract void Dispose(bool disposing);

		// Token: 0x04000C86 RID: 3206
		private BaseWebProxyFinder.AutoWebProxyState state;

		// Token: 0x04000C87 RID: 3207
		private AutoWebProxyScriptEngine engine;

		// Token: 0x020006EB RID: 1771
		protected enum AutoWebProxyState
		{
			// Token: 0x04003053 RID: 12371
			Uninitialized,
			// Token: 0x04003054 RID: 12372
			DiscoveryFailure,
			// Token: 0x04003055 RID: 12373
			DownloadFailure,
			// Token: 0x04003056 RID: 12374
			CompilationFailure,
			// Token: 0x04003057 RID: 12375
			UnrecognizedScheme,
			// Token: 0x04003058 RID: 12376
			Completed
		}
	}
}
