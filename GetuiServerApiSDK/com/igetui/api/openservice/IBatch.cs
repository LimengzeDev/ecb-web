using System;
using com.igetui.api.openservice.igetui;

namespace com.igetui.api.openservice
{
	// Token: 0x02000028 RID: 40
	public interface IBatch
	{
		// Token: 0x0600046E RID: 1134
		void setApiUrl(string apiUrl);

		// Token: 0x0600046F RID: 1135
		string add(SingleMessage message, Target target);

		// Token: 0x06000470 RID: 1136
		string submit();

		// Token: 0x06000471 RID: 1137
		string retry();
	}
}
