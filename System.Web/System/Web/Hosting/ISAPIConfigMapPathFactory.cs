using System;
using System.Web.Configuration;

namespace System.Web.Hosting
{
	// Token: 0x020007BD RID: 1981
	[Serializable]
	internal class ISAPIConfigMapPathFactory : IConfigMapPathFactory
	{
		// Token: 0x06005F0E RID: 24334 RVA: 0x001482B8 File Offset: 0x001464B8
		IConfigMapPath IConfigMapPathFactory.Create(string virtualPath, string physicalPath)
		{
			return IISMapPath.GetInstance();
		}
	}
}
