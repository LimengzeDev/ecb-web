using System;
using System.Globalization;
using System.Resources;

namespace System.ComponentModel.Design
{
	// Token: 0x020005F2 RID: 1522
	public interface IResourceService
	{
		// Token: 0x06003833 RID: 14387
		IResourceReader GetResourceReader(CultureInfo info);

		// Token: 0x06003834 RID: 14388
		IResourceWriter GetResourceWriter(CultureInfo info);
	}
}
