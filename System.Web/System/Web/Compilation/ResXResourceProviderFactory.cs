using System;

namespace System.Web.Compilation
{
	// Token: 0x0200085A RID: 2138
	internal class ResXResourceProviderFactory : ResourceProviderFactory
	{
		// Token: 0x06006549 RID: 25929 RVA: 0x001646D6 File Offset: 0x001628D6
		public override IResourceProvider CreateGlobalResourceProvider(string classKey)
		{
			return new GlobalResXResourceProvider(classKey);
		}

		// Token: 0x0600654A RID: 25930 RVA: 0x001646DE File Offset: 0x001628DE
		public override IResourceProvider CreateLocalResourceProvider(string virtualPath)
		{
			return new LocalResXResourceProvider(VirtualPath.Create(virtualPath));
		}
	}
}
