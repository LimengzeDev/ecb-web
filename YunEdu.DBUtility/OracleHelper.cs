using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;

namespace YunEdu.DBUtility
{
	// Token: 0x02000009 RID: 9
	public abstract class OracleHelper
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600005B RID: 91 RVA: 0x0000485C File Offset: 0x0000385C
		public static string ConnectionString
		{
			get
			{
				string text = ConfigurationManager.ConnectionStrings["OracleConnection"].ToString();
				if (text == null)
				{
					text = ConfigurationManager.ConnectionStrings["OracleConnection"].ToString();
				}
				return text;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00004898 File Offset: 0x00003898
		public static string[] Connection
		{
			get
			{
				return new string[]
				{
					OracleHelper.ConnectionString
				};
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000048B8 File Offset: 0x000038B8
		public static int ExecuteSql(string SQLString, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = OracleHelper.Connection;
			}
			int result;
			using (OracleConnection oracleConnection = new OracleConnection(ConnStr[0]))
			{
				using (OracleCommand oracleCommand = new OracleCommand(SQLString, oracleConnection))
				{
					try
					{
						oracleConnection.Open();
						int num = oracleCommand.ExecuteNonQuery();
						result = num;
					}
					catch (SqlException ex)
					{
						oracleConnection.Close();
						throw new Exception(ex.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00004948 File Offset: 0x00003948
		public static DataSet Query(string SQLString, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = OracleHelper.Connection;
			}
			DataSet result;
			using (OracleConnection oracleConnection = new OracleConnection(ConnStr[0]))
			{
				DataSet dataSet = new DataSet();
				try
				{
					oracleConnection.Open();
					OracleCommand selectCommand = new OracleCommand(SQLString, oracleConnection);
					new OracleDataAdapter
					{
						SelectCommand = selectCommand
					}.Fill(dataSet);
				}
				catch (SqlException ex)
				{
					throw new Exception(ex.Message);
				}
				result = dataSet;
			}
			return result;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000049D4 File Offset: 0x000039D4
		public static int ExecuteNonQuery(string connectionString, CommandType cmdType, string cmdText, params OracleParameter[] commandParameters)
		{
			OracleCommand oracleCommand = new OracleCommand();
			int result;
			using (OracleConnection oracleConnection = new OracleConnection(connectionString))
			{
				OracleHelper.PrepareCommand(oracleCommand, oracleConnection, null, cmdType, cmdText, commandParameters);
				int num = oracleCommand.ExecuteNonQuery();
				oracleCommand.Parameters.Clear();
				result = num;
			}
			return result;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00004A2C File Offset: 0x00003A2C
		public static int ExecuteNonQuery(OracleTransaction trans, CommandType cmdType, string cmdText, params OracleParameter[] commandParameters)
		{
			OracleCommand oracleCommand = new OracleCommand();
			OracleHelper.PrepareCommand(oracleCommand, trans.Connection, trans, cmdType, cmdText, commandParameters);
			int result = oracleCommand.ExecuteNonQuery();
			oracleCommand.Parameters.Clear();
			return result;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00004A64 File Offset: 0x00003A64
		public static int ExecuteNonQuery(OracleConnection connection, CommandType cmdType, string cmdText, params OracleParameter[] commandParameters)
		{
			OracleCommand oracleCommand = new OracleCommand();
			OracleHelper.PrepareCommand(oracleCommand, connection, null, cmdType, cmdText, commandParameters);
			int result = oracleCommand.ExecuteNonQuery();
			oracleCommand.Parameters.Clear();
			return result;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00004A98 File Offset: 0x00003A98
		public static OracleDataReader ExecuteReader(string connectionString, CommandType cmdType, string cmdText, params OracleParameter[] commandParameters)
		{
			OracleCommand oracleCommand = new OracleCommand();
			OracleConnection oracleConnection = new OracleConnection(connectionString);
			OracleDataReader result;
			try
			{
				OracleHelper.PrepareCommand(oracleCommand, oracleConnection, null, cmdType, cmdText, commandParameters);
				OracleDataReader oracleDataReader = oracleCommand.ExecuteReader(CommandBehavior.CloseConnection);
				oracleCommand.Parameters.Clear();
				result = oracleDataReader;
			}
			catch
			{
				oracleConnection.Close();
				throw;
			}
			return result;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004AF0 File Offset: 0x00003AF0
		public static object ExecuteScalar(string connectionString, CommandType cmdType, string cmdText, params OracleParameter[] commandParameters)
		{
			OracleCommand oracleCommand = new OracleCommand();
			object result;
			using (OracleConnection oracleConnection = new OracleConnection(connectionString))
			{
				OracleHelper.PrepareCommand(oracleCommand, oracleConnection, null, cmdType, cmdText, commandParameters);
				object obj = oracleCommand.ExecuteScalar();
				oracleCommand.Parameters.Clear();
				result = obj;
			}
			return result;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00004B48 File Offset: 0x00003B48
		public static object ExecuteScalar(OracleTransaction transaction, CommandType commandType, string commandText, params OracleParameter[] commandParameters)
		{
			if (transaction == null)
			{
				throw new ArgumentNullException("transaction");
			}
			if (transaction != null && transaction.Connection == null)
			{
				throw new ArgumentException("The transaction was rollbacked\tor commited, please\tprovide\tan open\ttransaction.", "transaction");
			}
			OracleCommand oracleCommand = new OracleCommand();
			OracleHelper.PrepareCommand(oracleCommand, transaction.Connection, transaction, commandType, commandText, commandParameters);
			object result = oracleCommand.ExecuteScalar();
			oracleCommand.Parameters.Clear();
			return result;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00004BA8 File Offset: 0x00003BA8
		public static object ExecuteScalar(OracleConnection connectionString, CommandType cmdType, string cmdText, params OracleParameter[] commandParameters)
		{
			OracleCommand oracleCommand = new OracleCommand();
			OracleHelper.PrepareCommand(oracleCommand, connectionString, null, cmdType, cmdText, commandParameters);
			object result = oracleCommand.ExecuteScalar();
			oracleCommand.Parameters.Clear();
			return result;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004BD9 File Offset: 0x00003BD9
		public static void CacheParameters(string cacheKey, params OracleParameter[] commandParameters)
		{
			OracleHelper.parmCache[cacheKey] = commandParameters;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004BE8 File Offset: 0x00003BE8
		public static OracleParameter[] GetCachedParameters(string cacheKey)
		{
			OracleParameter[] array = (OracleParameter[])OracleHelper.parmCache[cacheKey];
			if (array == null)
			{
				return null;
			}
			OracleParameter[] array2 = new OracleParameter[array.Length];
			int i = 0;
			int num = array.Length;
			while (i < num)
			{
				array2[i] = (OracleParameter)((ICloneable)array[i]).Clone();
				i++;
			}
			return array2;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00004C38 File Offset: 0x00003C38
		private static void PrepareCommand(OracleCommand cmd, OracleConnection conn, OracleTransaction trans, CommandType cmdType, string cmdText, OracleParameter[] commandParameters)
		{
			if (conn.State != ConnectionState.Open)
			{
				conn.Open();
			}
			cmd.Connection = conn;
			cmd.CommandText = cmdText;
			cmd.CommandType = cmdType;
			if (trans != null)
			{
				cmd.Transaction = trans;
			}
			if (commandParameters != null)
			{
				foreach (OracleParameter value in commandParameters)
				{
					cmd.Parameters.Add(value);
				}
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00004C9A File Offset: 0x00003C9A
		public static string OraBit(bool value)
		{
			if (value)
			{
				return "Y";
			}
			return "N";
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004CAA File Offset: 0x00003CAA
		public static bool OraBool(string value)
		{
			return value.Equals("Y");
		}

		// Token: 0x0400000A RID: 10
		public static readonly string ConnectionStringLocalTransaction = ConfigurationManager.AppSettings["OraConnString1"];

		// Token: 0x0400000B RID: 11
		public static readonly string ConnectionStringInventoryDistributedTransaction = ConfigurationManager.AppSettings["OraConnString2"];

		// Token: 0x0400000C RID: 12
		public static readonly string ConnectionStringOrderDistributedTransaction = ConfigurationManager.AppSettings["OraConnString3"];

		// Token: 0x0400000D RID: 13
		public static readonly string ConnectionStringProfile = ConfigurationManager.AppSettings["OraProfileConnString"];

		// Token: 0x0400000E RID: 14
		public static readonly string ConnectionStringMembership = ConfigurationManager.AppSettings["OraMembershipConnString"];

		// Token: 0x0400000F RID: 15
		private static Hashtable parmCache = Hashtable.Synchronized(new Hashtable());
	}
}
