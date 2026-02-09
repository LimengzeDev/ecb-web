using System;
using System.IO;
using System.Resources;

namespace System.Web.Compilation
{
	// Token: 0x0200085B RID: 2139
	internal class ResourcesBuildProvider : BaseResourcesBuildProvider
	{
		// Token: 0x0600654C RID: 25932 RVA: 0x001646F3 File Offset: 0x001628F3
		protected override IResourceReader GetResourceReader(Stream inputStream)
		{
			return new ResourceReader(inputStream);
		}
	}
}
