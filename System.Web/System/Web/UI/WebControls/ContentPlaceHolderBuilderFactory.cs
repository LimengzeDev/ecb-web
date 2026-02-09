using System;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003A3 RID: 931
	internal class ContentPlaceHolderBuilderFactory : IWebObjectFactory
	{
		// Token: 0x06002C6B RID: 11371 RVA: 0x00090BF1 File Offset: 0x0008EDF1
		object IWebObjectFactory.CreateInstance()
		{
			return new ContentPlaceHolderBuilder();
		}
	}
}
