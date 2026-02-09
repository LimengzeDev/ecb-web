using System;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000A6 RID: 166
	public interface IRpcController
	{
		// Token: 0x06000B82 RID: 2946
		void Reset();

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000B83 RID: 2947
		bool Failed { get; }

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000B84 RID: 2948
		string ErrorText { get; }

		// Token: 0x06000B85 RID: 2949
		void StartCancel();

		// Token: 0x06000B86 RID: 2950
		void SetFailed(string reason);

		// Token: 0x06000B87 RID: 2951
		bool IsCanceled();

		// Token: 0x06000B88 RID: 2952
		void NotifyOnCancel(Action<object> callback);
	}
}
