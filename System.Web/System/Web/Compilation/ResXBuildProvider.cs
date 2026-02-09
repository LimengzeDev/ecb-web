using System;
using System.IO;
using System.Resources;
using System.Web.Hosting;

namespace System.Web.Compilation
{
	// Token: 0x0200085C RID: 2140
	internal sealed class ResXBuildProvider : BaseResourcesBuildProvider
	{
		// Token: 0x0600654E RID: 25934 RVA: 0x00164704 File Offset: 0x00162904
		protected override IResourceReader GetResourceReader(Stream inputStream)
		{
			ResXResourceReader resXResourceReader = new ResXResourceReader(inputStream);
			string path = HostingEnvironment.MapPath(base.VirtualPath);
			resXResourceReader.BasePath = Path.GetDirectoryName(path);
			return resXResourceReader;
		}
	}
}
