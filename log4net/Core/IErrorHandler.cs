using System;

namespace log4net.Core
{
	// Token: 0x0200005C RID: 92
	public interface IErrorHandler
	{
		// Token: 0x060002F5 RID: 757
		void Error(string message, Exception e, ErrorCode errorCode);

		// Token: 0x060002F6 RID: 758
		void Error(string message, Exception e);

		// Token: 0x060002F7 RID: 759
		void Error(string message);
	}
}
