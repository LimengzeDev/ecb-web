using System;
using System.Web.Hosting;

namespace System.Web.Configuration
{
	// Token: 0x0200070E RID: 1806
	internal interface IServerConfig
	{
		// Token: 0x06005712 RID: 22290
		string MapPath(IApplicationHost appHost, VirtualPath path);

		// Token: 0x06005713 RID: 22291
		string GetSiteNameFromSiteID(string siteID);

		// Token: 0x06005714 RID: 22292
		bool GetUncUser(IApplicationHost appHost, VirtualPath path, out string username, out string password);

		// Token: 0x06005715 RID: 22293
		string[] GetVirtualSubdirs(VirtualPath path, bool inApp);

		// Token: 0x06005716 RID: 22294
		long GetW3WPMemoryLimitInKB();
	}
}
