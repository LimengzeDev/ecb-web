using System;

namespace System.Web.Configuration
{
	// Token: 0x02000705 RID: 1797
	public interface IConfigMapPathFactory
	{
		// Token: 0x060056DA RID: 22234
		IConfigMapPath Create(string virtualPath, string physicalPath);
	}
}
