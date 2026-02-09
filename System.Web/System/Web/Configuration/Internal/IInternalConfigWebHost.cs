using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration.Internal
{
	// Token: 0x02000780 RID: 1920
	[ComVisible(false)]
	public interface IInternalConfigWebHost
	{
		// Token: 0x06005C40 RID: 23616
		void GetSiteIDAndVPathFromConfigPath(string configPath, out string siteID, out string vpath);

		// Token: 0x06005C41 RID: 23617
		string GetConfigPathFromSiteIDAndVPath(string siteID, string vpath);
	}
}
