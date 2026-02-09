using System;
using System.Reflection;
using log4net;

namespace ECB.API.Common
{
	// Token: 0x02000023 RID: 35
	public static class LogerHelper
	{
		// Token: 0x06000174 RID: 372 RVA: 0x0000BF3E File Offset: 0x0000A13E
		public static void Debug(string message)
		{
			LogerHelper.log.Debug(message);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000BF4D File Offset: 0x0000A14D
		public static void Error(string message)
		{
			LogerHelper.log.Error(message);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000BF5C File Offset: 0x0000A15C
		public static void Info(string message)
		{
			LogerHelper.log.Info(message);
		}

		// Token: 0x040000B4 RID: 180
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
	}
}
