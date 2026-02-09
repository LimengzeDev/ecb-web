using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.Http.Dependencies
{
	// Token: 0x0200008C RID: 140
	internal class EmptyResolver : IDependencyResolver, IDependencyScope, IDisposable
	{
		// Token: 0x060002F7 RID: 759 RVA: 0x0000C432 File Offset: 0x0000A632
		private EmptyResolver()
		{
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000C43A File Offset: 0x0000A63A
		public static IDependencyResolver Instance
		{
			get
			{
				return EmptyResolver._instance;
			}
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0000C441 File Offset: 0x0000A641
		public IDependencyScope BeginScope()
		{
			return this;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000C444 File Offset: 0x0000A644
		public void Dispose()
		{
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000C446 File Offset: 0x0000A646
		public object GetService(Type serviceType)
		{
			return null;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000C449 File Offset: 0x0000A649
		public IEnumerable<object> GetServices(Type serviceType)
		{
			return Enumerable.Empty<object>();
		}

		// Token: 0x040000D2 RID: 210
		private static readonly IDependencyResolver _instance = new EmptyResolver();
	}
}
