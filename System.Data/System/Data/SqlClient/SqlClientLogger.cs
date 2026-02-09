using System;

namespace System.Data.SqlClient
{
	// Token: 0x020001E1 RID: 481
	public class SqlClientLogger
	{
		// Token: 0x06001E2C RID: 7724 RVA: 0x000D5110 File Offset: 0x000D4510
		public void LogInfo(string type, string method, string message)
		{
			Bid.Trace(string.Format("<sc|{0}|{1}|{2}>{3}\n", new object[]
			{
				type,
				method,
				SqlClientLogger.LogLevel.Info,
				message
			}));
		}

		// Token: 0x06001E2D RID: 7725 RVA: 0x000D5148 File Offset: 0x000D4548
		public void LogError(string type, string method, string message)
		{
			Bid.Trace(string.Format("<sc|{0}|{1}|{2}>{3}\n", new object[]
			{
				type,
				method,
				SqlClientLogger.LogLevel.Error,
				message
			}));
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x000D5180 File Offset: 0x000D4580
		public bool LogAssert(bool value, string type, string method, string message)
		{
			if (!value)
			{
				this.LogError(type, method, message);
			}
			return value;
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001E2F RID: 7727 RVA: 0x000D519C File Offset: 0x000D459C
		public bool IsLoggingEnabled
		{
			get
			{
				return Bid.TraceOn;
			}
		}

		// Token: 0x020003D4 RID: 980
		internal enum LogLevel
		{
			// Token: 0x040020EC RID: 8428
			Info,
			// Token: 0x040020ED RID: 8429
			Error
		}
	}
}
