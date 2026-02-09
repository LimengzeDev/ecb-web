using System;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000027 RID: 39
	public interface IFormatterLogger
	{
		// Token: 0x060000FE RID: 254
		void LogError(string errorPath, string errorMessage);

		// Token: 0x060000FF RID: 255
		void LogError(string errorPath, Exception exception);
	}
}
