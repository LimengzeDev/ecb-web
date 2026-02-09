using System;
using System.Diagnostics;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000043 RID: 67
	internal class PerformanceMonitor
	{
		// Token: 0x060003B2 RID: 946 RVA: 0x0001881C File Offset: 0x0001781C
		public PerformanceMonitor(MySqlConnection connection)
		{
			this.connection = connection;
			string perfMonCategoryName = Resources.PerfMonCategoryName;
			if (connection.Settings.UsePerformanceMonitor && PerformanceMonitor.procedureHardQueries == null)
			{
				try
				{
					PerformanceMonitor.procedureHardQueries = new PerformanceCounter(perfMonCategoryName, "HardProcedureQueries", false);
					PerformanceMonitor.procedureSoftQueries = new PerformanceCounter(perfMonCategoryName, "SoftProcedureQueries", false);
				}
				catch (Exception ex)
				{
					Logger.LogException(ex);
				}
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00018890 File Offset: 0x00017890
		public void AddHardProcedureQuery()
		{
			if (!this.connection.Settings.UsePerformanceMonitor || PerformanceMonitor.procedureHardQueries == null)
			{
				return;
			}
			PerformanceMonitor.procedureHardQueries.Increment();
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x000188B7 File Offset: 0x000178B7
		public void AddSoftProcedureQuery()
		{
			if (!this.connection.Settings.UsePerformanceMonitor || PerformanceMonitor.procedureSoftQueries == null)
			{
				return;
			}
			PerformanceMonitor.procedureSoftQueries.Increment();
		}

		// Token: 0x040002D9 RID: 729
		private MySqlConnection connection;

		// Token: 0x040002DA RID: 730
		private static PerformanceCounter procedureHardQueries;

		// Token: 0x040002DB RID: 731
		private static PerformanceCounter procedureSoftQueries;
	}
}
