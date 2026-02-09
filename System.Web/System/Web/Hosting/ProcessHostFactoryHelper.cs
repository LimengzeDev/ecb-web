using System;
using System.Security.Permissions;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007E4 RID: 2020
	public sealed class ProcessHostFactoryHelper : MarshalByRefObject, IProcessHostFactoryHelper
	{
		// Token: 0x06006082 RID: 24706 RVA: 0x00002AA3 File Offset: 0x00000CA3
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06006083 RID: 24707 RVA: 0x0014D810 File Offset: 0x0014BA10
		public object GetProcessHost(IProcessHostSupportFunctions functions)
		{
			object processHost;
			try
			{
				processHost = ProcessHost.GetProcessHost(functions);
			}
			catch (Exception e)
			{
				Misc.ReportUnhandledException(e, new string[]
				{
					SR.GetString("Cant_Create_Process_Host")
				});
				throw;
			}
			return processHost;
		}
	}
}
