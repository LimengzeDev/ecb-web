using System;
using System.Data;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200004F RID: 79
	public sealed class MySqlHelper
	{
		// Token: 0x06000456 RID: 1110 RVA: 0x0001C6ED File Offset: 0x0001B6ED
		private MySqlHelper()
		{
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0001C6F8 File Offset: 0x0001B6F8
		public static int ExecuteNonQuery(MySqlConnection connection, string commandText, params MySqlParameter[] commandParameters)
		{
			MySqlCommand mySqlCommand = new MySqlCommand();
			mySqlCommand.Connection = connection;
			mySqlCommand.CommandText = commandText;
			mySqlCommand.CommandType = CommandType.Text;
			if (commandParameters != null)
			{
				foreach (MySqlParameter value in commandParameters)
				{
					mySqlCommand.Parameters.Add(value);
				}
			}
			int result = mySqlCommand.ExecuteNonQuery();
			mySqlCommand.Parameters.Clear();
			return result;
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0001C75C File Offset: 0x0001B75C
		public static int ExecuteNonQuery(string connectionString, string commandText, params MySqlParameter[] parms)
		{
			int result;
			using (MySqlConnection mySqlConnection = new MySqlConnection(connectionString))
			{
				mySqlConnection.Open();
				result = MySqlHelper.ExecuteNonQuery(mySqlConnection, commandText, parms);
			}
			return result;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0001C79C File Offset: 0x0001B79C
		public static DataRow ExecuteDataRow(string connectionString, string commandText, params MySqlParameter[] parms)
		{
			DataSet dataSet = MySqlHelper.ExecuteDataset(connectionString, commandText, parms);
			if (dataSet == null)
			{
				return null;
			}
			if (dataSet.Tables.Count == 0)
			{
				return null;
			}
			if (dataSet.Tables[0].Rows.Count == 0)
			{
				return null;
			}
			return dataSet.Tables[0].Rows[0];
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0001C7F7 File Offset: 0x0001B7F7
		public static DataSet ExecuteDataset(string connectionString, string commandText)
		{
			return MySqlHelper.ExecuteDataset(connectionString, commandText, null);
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0001C804 File Offset: 0x0001B804
		public static DataSet ExecuteDataset(string connectionString, string commandText, params MySqlParameter[] commandParameters)
		{
			DataSet result;
			using (MySqlConnection mySqlConnection = new MySqlConnection(connectionString))
			{
				mySqlConnection.Open();
				result = MySqlHelper.ExecuteDataset(mySqlConnection, commandText, commandParameters);
			}
			return result;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0001C844 File Offset: 0x0001B844
		public static DataSet ExecuteDataset(MySqlConnection connection, string commandText)
		{
			return MySqlHelper.ExecuteDataset(connection, commandText, null);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0001C850 File Offset: 0x0001B850
		public static DataSet ExecuteDataset(MySqlConnection connection, string commandText, params MySqlParameter[] commandParameters)
		{
			MySqlCommand mySqlCommand = new MySqlCommand();
			mySqlCommand.Connection = connection;
			mySqlCommand.CommandText = commandText;
			mySqlCommand.CommandType = CommandType.Text;
			if (commandParameters != null)
			{
				foreach (MySqlParameter value in commandParameters)
				{
					mySqlCommand.Parameters.Add(value);
				}
			}
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
			DataSet dataSet = new DataSet();
			mySqlDataAdapter.Fill(dataSet);
			mySqlCommand.Parameters.Clear();
			return dataSet;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0001C8C8 File Offset: 0x0001B8C8
		public static void UpdateDataSet(string connectionString, string commandText, DataSet ds, string tablename)
		{
			MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
			mySqlConnection.Open();
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(commandText, mySqlConnection);
			MySqlCommandBuilder mySqlCommandBuilder = new MySqlCommandBuilder(mySqlDataAdapter);
			mySqlCommandBuilder.ToString();
			mySqlDataAdapter.Update(ds, tablename);
			mySqlConnection.Close();
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0001C908 File Offset: 0x0001B908
		private static MySqlDataReader ExecuteReader(MySqlConnection connection, MySqlTransaction transaction, string commandText, MySqlParameter[] commandParameters, bool ExternalConn)
		{
			MySqlCommand mySqlCommand = new MySqlCommand();
			mySqlCommand.Connection = connection;
			mySqlCommand.Transaction = transaction;
			mySqlCommand.CommandText = commandText;
			mySqlCommand.CommandType = CommandType.Text;
			if (commandParameters != null)
			{
				foreach (MySqlParameter value in commandParameters)
				{
					mySqlCommand.Parameters.Add(value);
				}
			}
			MySqlDataReader result;
			if (ExternalConn)
			{
				result = mySqlCommand.ExecuteReader();
			}
			else
			{
				result = mySqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
			}
			mySqlCommand.Parameters.Clear();
			return result;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0001C982 File Offset: 0x0001B982
		public static MySqlDataReader ExecuteReader(string connectionString, string commandText)
		{
			return MySqlHelper.ExecuteReader(connectionString, commandText, null);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0001C98C File Offset: 0x0001B98C
		public static MySqlDataReader ExecuteReader(string connectionString, string commandText, params MySqlParameter[] commandParameters)
		{
			MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
			mySqlConnection.Open();
			MySqlDataReader result;
			try
			{
				result = MySqlHelper.ExecuteReader(mySqlConnection, null, commandText, commandParameters, false);
			}
			catch
			{
				mySqlConnection.Close();
				throw;
			}
			return result;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0001C9D0 File Offset: 0x0001B9D0
		public static object ExecuteScalar(string connectionString, string commandText)
		{
			return MySqlHelper.ExecuteScalar(connectionString, commandText, null);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0001C9DC File Offset: 0x0001B9DC
		public static object ExecuteScalar(string connectionString, string commandText, params MySqlParameter[] commandParameters)
		{
			object result;
			using (MySqlConnection mySqlConnection = new MySqlConnection(connectionString))
			{
				mySqlConnection.Open();
				result = MySqlHelper.ExecuteScalar(mySqlConnection, commandText, commandParameters);
			}
			return result;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0001CA1C File Offset: 0x0001BA1C
		public static object ExecuteScalar(MySqlConnection connection, string commandText)
		{
			return MySqlHelper.ExecuteScalar(connection, commandText, null);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0001CA28 File Offset: 0x0001BA28
		public static object ExecuteScalar(MySqlConnection connection, string commandText, params MySqlParameter[] commandParameters)
		{
			MySqlCommand mySqlCommand = new MySqlCommand();
			mySqlCommand.Connection = connection;
			mySqlCommand.CommandText = commandText;
			mySqlCommand.CommandType = CommandType.Text;
			if (commandParameters != null)
			{
				foreach (MySqlParameter value in commandParameters)
				{
					mySqlCommand.Parameters.Add(value);
				}
			}
			object result = mySqlCommand.ExecuteScalar();
			mySqlCommand.Parameters.Clear();
			return result;
		}
	}
}
