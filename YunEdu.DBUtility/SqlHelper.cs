using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace YunEdu.DBUtility
{
	// Token: 0x0200000A RID: 10
	public abstract class SqlHelper
	{
		// Token: 0x0600006D RID: 109 RVA: 0x00004D44 File Offset: 0x00003D44
		public static int ExecuteNonQuery(string connectionString, CommandType cmdType, string cmdText, params SqlParameter[] commandParameters)
		{
			SqlCommand sqlCommand = new SqlCommand();
			int result;
			using (SqlConnection sqlConnection = new SqlConnection(connectionString))
			{
				SqlHelper.PrepareCommand(sqlCommand, sqlConnection, null, cmdType, cmdText, commandParameters);
				int num = sqlCommand.ExecuteNonQuery();
				sqlCommand.Parameters.Clear();
				result = num;
			}
			return result;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004D9C File Offset: 0x00003D9C
		public static int ExecuteNonQuery(SqlConnection connection, CommandType cmdType, string cmdText, params SqlParameter[] commandParameters)
		{
			SqlCommand sqlCommand = new SqlCommand();
			SqlHelper.PrepareCommand(sqlCommand, connection, null, cmdType, cmdText, commandParameters);
			int result = sqlCommand.ExecuteNonQuery();
			sqlCommand.Parameters.Clear();
			return result;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004DD0 File Offset: 0x00003DD0
		public static int ExecuteNonQuery(SqlTransaction trans, CommandType cmdType, string cmdText, params SqlParameter[] commandParameters)
		{
			SqlCommand sqlCommand = new SqlCommand();
			SqlHelper.PrepareCommand(sqlCommand, trans.Connection, trans, cmdType, cmdText, commandParameters);
			int result = sqlCommand.ExecuteNonQuery();
			sqlCommand.Parameters.Clear();
			return result;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004E08 File Offset: 0x00003E08
		public static SqlDataReader ExecuteReader(string connectionString, CommandType cmdType, string cmdText, params SqlParameter[] commandParameters)
		{
			SqlCommand sqlCommand = new SqlCommand();
			SqlConnection sqlConnection = new SqlConnection(connectionString);
			SqlDataReader result;
			try
			{
				SqlHelper.PrepareCommand(sqlCommand, sqlConnection, null, cmdType, cmdText, commandParameters);
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
				sqlCommand.Parameters.Clear();
				result = sqlDataReader;
			}
			catch
			{
				sqlConnection.Close();
				throw;
			}
			return result;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00004E60 File Offset: 0x00003E60
		public static object ExecuteScalar(string connectionString, CommandType cmdType, string cmdText, params SqlParameter[] commandParameters)
		{
			SqlCommand sqlCommand = new SqlCommand();
			object result;
			using (SqlConnection sqlConnection = new SqlConnection(connectionString))
			{
				SqlHelper.PrepareCommand(sqlCommand, sqlConnection, null, cmdType, cmdText, commandParameters);
				object obj = sqlCommand.ExecuteScalar();
				sqlCommand.Parameters.Clear();
				result = obj;
			}
			return result;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004EB8 File Offset: 0x00003EB8
		public static object ExecuteScalar(SqlConnection connection, CommandType cmdType, string cmdText, params SqlParameter[] commandParameters)
		{
			SqlCommand sqlCommand = new SqlCommand();
			SqlHelper.PrepareCommand(sqlCommand, connection, null, cmdType, cmdText, commandParameters);
			object result = sqlCommand.ExecuteScalar();
			sqlCommand.Parameters.Clear();
			return result;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004EE9 File Offset: 0x00003EE9
		public static void CacheParameters(string cacheKey, params SqlParameter[] commandParameters)
		{
			SqlHelper.parmCache[cacheKey] = commandParameters;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004EF8 File Offset: 0x00003EF8
		public static SqlParameter[] GetCachedParameters(string cacheKey)
		{
			SqlParameter[] array = (SqlParameter[])SqlHelper.parmCache[cacheKey];
			if (array == null)
			{
				return null;
			}
			SqlParameter[] array2 = new SqlParameter[array.Length];
			int i = 0;
			int num = array.Length;
			while (i < num)
			{
				array2[i] = (SqlParameter)((ICloneable)array[i]).Clone();
				i++;
			}
			return array2;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004F48 File Offset: 0x00003F48
		private static void PrepareCommand(SqlCommand cmd, SqlConnection conn, SqlTransaction trans, CommandType cmdType, string cmdText, SqlParameter[] cmdParms)
		{
			if (conn.State != ConnectionState.Open)
			{
				conn.Open();
			}
			cmd.Connection = conn;
			cmd.CommandText = cmdText;
			if (trans != null)
			{
				cmd.Transaction = trans;
			}
			cmd.CommandType = cmdType;
			if (cmdParms != null)
			{
				foreach (SqlParameter value in cmdParms)
				{
					cmd.Parameters.Add(value);
				}
			}
		}

		// Token: 0x04000010 RID: 16
		public static readonly string ConnectionStringLocalTransaction = ConfigurationManager.AppSettings["SQLConnString1"];

		// Token: 0x04000011 RID: 17
		public static readonly string ConnectionStringInventoryDistributedTransaction = ConfigurationManager.AppSettings["SQLConnString2"];

		// Token: 0x04000012 RID: 18
		public static readonly string ConnectionStringOrderDistributedTransaction = ConfigurationManager.AppSettings["SQLConnString3"];

		// Token: 0x04000013 RID: 19
		public static readonly string ConnectionStringProfile = ConfigurationManager.AppSettings["SQLProfileConnString"];

		// Token: 0x04000014 RID: 20
		private static Hashtable parmCache = Hashtable.Synchronized(new Hashtable());
	}
}
