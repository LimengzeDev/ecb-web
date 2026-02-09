using System;
using System.Diagnostics;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200002C RID: 44
	internal class Logger
	{
		// Token: 0x06000223 RID: 547 RVA: 0x0000BFD4 File Offset: 0x0000AFD4
		private Logger()
		{
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000BFDC File Offset: 0x0000AFDC
		public static void LogCommand(DBCmd cmd, string text)
		{
			string s = string.Format("Executing command {0} with text ='{1}'", cmd, text);
			Logger.WriteLine(s);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000C001 File Offset: 0x0000B001
		public static void LogInformation(string msg)
		{
			Trace.WriteLine(msg);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000C00C File Offset: 0x0000B00C
		public static void LogException(Exception ex)
		{
			string s = string.Format("EXCEPTION: " + ex.Message, new object[0]);
			Logger.WriteLine(s);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000C03B File Offset: 0x0000B03B
		public static void LogWarning(string s)
		{
			Logger.WriteLine("WARNING:" + s);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000C04D File Offset: 0x0000B04D
		public static void Write(string s)
		{
			Trace.Write(s);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000C055 File Offset: 0x0000B055
		public static void WriteLine(string s)
		{
			Trace.WriteLine(string.Format("[{0}] - {1}", DateTime.Now, s));
		}
	}
}
