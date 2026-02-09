using System;

namespace com.igetui.api.openservice
{
	// Token: 0x0200002D RID: 45
	public interface IIGtQuery
	{
		// Token: 0x060004BA RID: 1210
		string getClientIdStatus(string appId, string clientId);

		// Token: 0x060004BB RID: 1211
		string getPushResult(string contentId);

		// Token: 0x060004BC RID: 1212
		string getUserTags(string appId, string clientId);
	}
}
