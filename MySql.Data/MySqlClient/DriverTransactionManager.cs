using System;
using System.Collections;
using System.Transactions;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200001A RID: 26
	internal class DriverTransactionManager
	{
		// Token: 0x0600010D RID: 269 RVA: 0x000079DC File Offset: 0x000069DC
		public static Driver GetDriverInTransaction(Transaction transaction)
		{
			Driver result;
			lock (DriverTransactionManager.driversInUse.SyncRoot)
			{
				Driver driver = (Driver)DriverTransactionManager.driversInUse[transaction.GetHashCode()];
				result = driver;
			}
			return result;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00007A34 File Offset: 0x00006A34
		public static void SetDriverInTransaction(Driver driver)
		{
			lock (DriverTransactionManager.driversInUse.SyncRoot)
			{
				DriverTransactionManager.driversInUse[driver.CurrentTransaction.BaseTransaction.GetHashCode()] = driver;
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00007A8C File Offset: 0x00006A8C
		public static void RemoveDriverInTransaction(Transaction transaction)
		{
			lock (DriverTransactionManager.driversInUse.SyncRoot)
			{
				DriverTransactionManager.driversInUse.Remove(transaction.GetHashCode());
			}
		}

		// Token: 0x04000142 RID: 322
		private static Hashtable driversInUse = new Hashtable();
	}
}
