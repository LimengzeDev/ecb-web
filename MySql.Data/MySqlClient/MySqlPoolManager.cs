using System;
using System.Collections;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000053 RID: 83
	internal class MySqlPoolManager
	{
		// Token: 0x06000485 RID: 1157 RVA: 0x0001D2F4 File Offset: 0x0001C2F4
		public static MySqlPool GetPool(MySqlConnectionStringBuilder settings)
		{
			string connectionString = settings.GetConnectionString(true);
			MySqlPool result;
			lock (MySqlPoolManager.pools.SyncRoot)
			{
				MySqlPool mySqlPool = MySqlPoolManager.pools[connectionString] as MySqlPool;
				if (mySqlPool == null)
				{
					mySqlPool = new MySqlPool(settings);
					MySqlPoolManager.pools.Add(connectionString, mySqlPool);
				}
				else
				{
					mySqlPool.Settings = settings;
				}
				result = mySqlPool;
			}
			return result;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0001D368 File Offset: 0x0001C368
		public static void RemoveConnection(Driver driver)
		{
			lock (MySqlPoolManager.pools.SyncRoot)
			{
				string connectionString = driver.Settings.GetConnectionString(true);
				MySqlPool mySqlPool = (MySqlPool)MySqlPoolManager.pools[connectionString];
				if (mySqlPool == null)
				{
					throw new MySqlException("Pooling exception: Unable to find original pool for connection");
				}
				mySqlPool.RemoveConnection(driver);
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0001D3D4 File Offset: 0x0001C3D4
		public static void ReleaseConnection(Driver driver)
		{
			lock (MySqlPoolManager.pools.SyncRoot)
			{
				string connectionString = driver.Settings.GetConnectionString(true);
				MySqlPool mySqlPool = (MySqlPool)MySqlPoolManager.pools[connectionString];
				if (mySqlPool == null)
				{
					throw new MySqlException("Pooling exception: Unable to find original pool for connection");
				}
				mySqlPool.ReleaseConnection(driver);
			}
		}

		// Token: 0x0400032B RID: 811
		private static Hashtable pools = new Hashtable();
	}
}
