using System;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200039F RID: 927
	internal class ContentBuilderInternalFactory : IWebObjectFactory
	{
		// Token: 0x06002C54 RID: 11348 RVA: 0x000909B2 File Offset: 0x0008EBB2
		object IWebObjectFactory.CreateInstance()
		{
			return new ContentBuilderInternal();
		}
	}
}
