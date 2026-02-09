using System;
using System.Collections.Generic;

namespace com.igetui.api.openservice
{
	// Token: 0x02000031 RID: 49
	public interface IPushResult
	{
		// Token: 0x060004BF RID: 1215
		EPushResult getResultCode();

		// Token: 0x060004C0 RID: 1216
		string getTaskId();

		// Token: 0x060004C1 RID: 1217
		string getMessageId();

		// Token: 0x060004C2 RID: 1218
		Dictionary<string, object> getResponse();
	}
}
