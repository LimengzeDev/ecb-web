using System;
using System.ServiceProcess;

namespace ECB.API.Service
{
	// Token: 0x0200000B RID: 11
	internal static class Program
	{
		// Token: 0x0600005B RID: 91 RVA: 0x000060C4 File Offset: 0x000042C4
		private static void Main()
		{
			ServiceBase[] ServicesToRun = new ServiceBase[]
			{
				new MsgService()
			};
			ServiceBase.Run(ServicesToRun);
		}
	}
}
