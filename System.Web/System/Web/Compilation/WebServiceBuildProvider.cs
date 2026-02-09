using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000860 RID: 2144
	internal class WebServiceBuildProvider : SimpleHandlerBuildProvider
	{
		// Token: 0x06006568 RID: 25960 RVA: 0x00164B34 File Offset: 0x00162D34
		protected override SimpleWebHandlerParser CreateParser()
		{
			return new WebServiceParser(base.VirtualPath);
		}
	}
}
