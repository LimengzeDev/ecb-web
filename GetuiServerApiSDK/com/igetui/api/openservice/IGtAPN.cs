using System;
using System.Collections.Generic;
using com.igetui.api.openservice.igetui;

namespace com.igetui.api.openservice
{
	// Token: 0x02000029 RID: 41
	internal interface IGtAPN
	{
		// Token: 0x06000472 RID: 1138
		string pushAPNMessageToSingle(string appId, string deviceToken, SingleMessage message);

		// Token: 0x06000473 RID: 1139
		string pushAPNMessageToList(string appId, string contentId, List<string> deviceTokenList);

		// Token: 0x06000474 RID: 1140
		string getAPNContentId(string appId, ListMessage message);
	}
}
