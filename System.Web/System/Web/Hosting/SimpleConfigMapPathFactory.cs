using System;
using System.Web.Configuration;

namespace System.Web.Hosting
{
	// Token: 0x020007E8 RID: 2024
	[Serializable]
	internal class SimpleConfigMapPathFactory : IConfigMapPathFactory
	{
		// Token: 0x06006097 RID: 24727 RVA: 0x0014D98C File Offset: 0x0014BB8C
		IConfigMapPath IConfigMapPathFactory.Create(string virtualPath, string physicalPath)
		{
			WebConfigurationFileMap webConfigurationFileMap = new WebConfigurationFileMap();
			VirtualPath virtualPath2 = VirtualPath.Create(virtualPath);
			webConfigurationFileMap.VirtualDirectories.Add(virtualPath2.VirtualPathStringNoTrailingSlash, new VirtualDirectoryMapping(physicalPath, true));
			webConfigurationFileMap.VirtualDirectories.Add(HttpRuntime.AspClientScriptVirtualPath, new VirtualDirectoryMapping(HttpRuntime.AspClientScriptPhysicalPathInternal, false));
			return new UserMapPath(webConfigurationFileMap);
		}
	}
}
