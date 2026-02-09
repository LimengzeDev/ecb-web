using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200005F RID: 95
	internal class UsageAdvisor
	{
		// Token: 0x06000514 RID: 1300 RVA: 0x0001F0A3 File Offset: 0x0001E0A3
		public UsageAdvisor(MySqlConnection conn)
		{
			this.conn = conn;
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0001F0B2 File Offset: 0x0001E0B2
		public void ReadPartialResultSet(string cmdText)
		{
			if (!this.conn.Settings.UseUsageAdvisor)
			{
				return;
			}
			this.LogUAWarning(cmdText, "Not all rows in resultset were read.");
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0001F0D3 File Offset: 0x0001E0D3
		public void UsingNoIndex(string cmdText)
		{
			if (!this.conn.Settings.UseUsageAdvisor)
			{
				return;
			}
			this.LogUAWarning(cmdText, "Not using an index.");
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0001F0F4 File Offset: 0x0001E0F4
		public void UsingBadIndex(string cmdText)
		{
			if (!this.conn.Settings.UseUsageAdvisor)
			{
				return;
			}
			this.LogUAWarning(cmdText, "Using a bad index.");
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0001F115 File Offset: 0x0001E115
		public void AbortingSequentialAccess(MySqlField[] fields, int startIndex)
		{
			if (!this.conn.Settings.UseUsageAdvisor)
			{
				return;
			}
			this.LogUAHeader(null);
			Logger.WriteLine("");
			Logger.WriteLine("A rowset that was being accessed using SequentialAccess had to load all of its remaining columns.  This can cause performance problems.  This is most likely due to calling Prepare() on a command before reading all the columns of a rowset that is being accessed with SequentialAccess");
			UsageAdvisor.LogUAFooter();
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0001F14C File Offset: 0x0001E14C
		public void ReadPartialRowSet(string cmdText, bool[] uaFieldsUsed, MySqlField[] fields)
		{
			if (!this.conn.Settings.UseUsageAdvisor)
			{
				return;
			}
			this.LogUAHeader(cmdText);
			Logger.WriteLine("Reason: Every column was not accessed.  Consider a more focused query.");
			Logger.Write("Fields not accessed: ");
			for (int i = 0; i < uaFieldsUsed.Length; i++)
			{
				if (!uaFieldsUsed[i])
				{
					Logger.Write(" " + fields[i].ColumnName);
				}
			}
			Logger.WriteLine(" ");
			UsageAdvisor.LogUAFooter();
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0001F1C0 File Offset: 0x0001E1C0
		public void Converting(string cmdText, string columnName, string fromType, string toType)
		{
			if (!this.conn.Settings.UseUsageAdvisor)
			{
				return;
			}
			this.LogUAHeader(cmdText);
			Logger.WriteLine("Reason: Performing unnecessary conversion on field " + columnName + ".");
			Logger.WriteLine("From: " + fromType + " to " + toType);
			UsageAdvisor.LogUAFooter();
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0001F218 File Offset: 0x0001E218
		private void LogUAWarning(string cmdText, string reason)
		{
			this.LogUAHeader(cmdText);
			Logger.WriteLine("Reason: " + reason);
			UsageAdvisor.LogUAFooter();
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0001F238 File Offset: 0x0001E238
		private void LogUAHeader(string cmdText)
		{
			Logger.WriteLine("USAGE ADVISOR WARNING -------------");
			Logger.WriteLine("Host: " + this.conn.Settings.Server);
			if (cmdText != null && cmdText.Length > 0)
			{
				Logger.WriteLine("Command Text:  " + cmdText);
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0001F28A File Offset: 0x0001E28A
		private static void LogUAFooter()
		{
			Logger.WriteLine("-----------------------------------");
		}

		// Token: 0x0400034F RID: 847
		private MySqlConnection conn;
	}
}
