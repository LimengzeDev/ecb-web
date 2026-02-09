using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000052 RID: 82
	internal class ProcedureCache
	{
		// Token: 0x0600047F RID: 1151 RVA: 0x0001D084 File Offset: 0x0001C084
		public ProcedureCache(int size)
		{
			this.maxSize = size;
			this.hashQueue = new Queue<int>(this.maxSize);
			this.procHash = new Hashtable(this.maxSize);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0001D0B8 File Offset: 0x0001C0B8
		public DataSet GetProcedure(MySqlConnection conn, string spName)
		{
			int hashCode = spName.GetHashCode();
			DataSet dataSet = (DataSet)this.procHash[hashCode];
			if (dataSet == null)
			{
				dataSet = this.AddNew(conn, spName);
				conn.PerfMonitor.AddHardProcedureQuery();
				if (conn.Settings.Logging)
				{
					Logger.LogInformation(string.Format(Resources.HardProcQuery, spName));
				}
			}
			else
			{
				conn.PerfMonitor.AddSoftProcedureQuery();
				if (conn.Settings.Logging)
				{
					Logger.LogInformation(string.Format(Resources.SoftProcQuery, spName));
				}
			}
			return dataSet;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0001D144 File Offset: 0x0001C144
		private DataSet AddNew(MySqlConnection connection, string spName)
		{
			DataSet procData = ProcedureCache.GetProcData(connection, spName);
			if (this.maxSize > 0)
			{
				if (this.procHash.Keys.Count == this.maxSize)
				{
					this.TrimHash();
				}
				int hashCode = spName.GetHashCode();
				lock (this.procHash.SyncRoot)
				{
					if (!this.procHash.ContainsKey(hashCode))
					{
						this.procHash[hashCode] = procData;
						this.hashQueue.Enqueue(hashCode);
					}
				}
			}
			return procData;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0001D1E4 File Offset: 0x0001C1E4
		private void TrimHash()
		{
			int num = this.hashQueue.Dequeue();
			this.procHash.Remove(num);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0001D210 File Offset: 0x0001C210
		private static DataSet GetProcData(MySqlConnection connection, string spName)
		{
			int num = spName.IndexOf(".");
			string text = spName.Substring(0, num);
			string text2 = spName.Substring(num + 1, spName.Length - num - 1);
			string[] array = new string[4];
			array[1] = ((text.Length > 0) ? text : connection.CurrentDatabase());
			array[2] = text2;
			DataTable schema = connection.GetSchema("procedures", array);
			if (schema.Rows.Count > 1)
			{
				throw new MySqlException(Resources.ProcAndFuncSameName);
			}
			if (schema.Rows.Count == 0)
			{
				throw new MySqlException(string.Format(Resources.InvalidProcName, text2, text));
			}
			ISSchemaProvider isschemaProvider = new ISSchemaProvider(connection);
			DataTable procedureParameters = isschemaProvider.GetProcedureParameters(array, schema);
			return new DataSet
			{
				Tables = 
				{
					schema,
					procedureParameters
				}
			};
		}

		// Token: 0x04000328 RID: 808
		private Hashtable procHash;

		// Token: 0x04000329 RID: 809
		private Queue<int> hashQueue;

		// Token: 0x0400032A RID: 810
		private int maxSize;
	}
}
