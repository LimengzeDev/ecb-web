using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Web.Hosting
{
	// Token: 0x0200079D RID: 1949
	[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
	public sealed class AppDomainFactory : IAppDomainFactory
	{
		// Token: 0x06005CB2 RID: 23730 RVA: 0x0014074A File Offset: 0x0013E94A
		public AppDomainFactory()
		{
			this._realFactory = new AppManagerAppDomainFactory();
		}

		// Token: 0x06005CB3 RID: 23731 RVA: 0x0014075D File Offset: 0x0013E95D
		[return: MarshalAs(UnmanagedType.Interface)]
		public object Create(string module, string typeName, string appId, string appPath, string strUrlOfAppOrigin, int iZone)
		{
			return this._realFactory.Create(appId, appPath);
		}

		// Token: 0x040030CE RID: 12494
		private AppManagerAppDomainFactory _realFactory;
	}
}
