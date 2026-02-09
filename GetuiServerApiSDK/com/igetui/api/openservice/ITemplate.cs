using System;
using com.gexin.rp.sdk.dto;

namespace com.igetui.api.openservice
{
	// Token: 0x02000033 RID: 51
	public interface ITemplate
	{
		// Token: 0x060004C4 RID: 1220
		Transparent getTransparent();

		// Token: 0x060004C5 RID: 1221
		string getTransmissionContent();

		// Token: 0x060004C6 RID: 1222
		string getPushType();

		// Token: 0x060004C7 RID: 1223
		PushInfo getPushInfo();
	}
}
