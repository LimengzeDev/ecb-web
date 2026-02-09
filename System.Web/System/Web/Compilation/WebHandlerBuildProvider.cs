using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000861 RID: 2145
	internal class WebHandlerBuildProvider : SimpleHandlerBuildProvider
	{
		// Token: 0x0600656A RID: 25962 RVA: 0x00164B49 File Offset: 0x00162D49
		protected override SimpleWebHandlerParser CreateParser()
		{
			return new WebHandlerParser(base.VirtualPath);
		}
	}
}
