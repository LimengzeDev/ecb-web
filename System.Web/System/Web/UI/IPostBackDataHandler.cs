using System;
using System.Collections.Specialized;

namespace System.Web.UI
{
	// Token: 0x020002B0 RID: 688
	public interface IPostBackDataHandler
	{
		// Token: 0x06001FAE RID: 8110
		bool LoadPostData(string postDataKey, NameValueCollection postCollection);

		// Token: 0x06001FAF RID: 8111
		void RaisePostDataChangedEvent();
	}
}
