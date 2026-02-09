using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Text;
using log4net;

namespace ECB.API.Common
{
	// Token: 0x02000019 RID: 25
	public abstract class DbHelperSQL
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003C50 File Offset: 0x00001E50
		private static string ConnectionString
		{
			get
			{
				string text = ConfigurationManager.AppSettings["ConnectionString"].ToString();
				if (string.IsNullOrWhiteSpace(text))
				{
					text = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
				}
				return text;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00003C9C File Offset: 0x00001E9C
		public static string[] Connection
		{
			get
			{
				return new string[]
				{
					DbHelperSQL.ConnectionString
				};
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003CC0 File Offset: 0x00001EC0
		public static int GetMaxID(string FieldName, string TableName)
		{
			int result;
			try
			{
				string sqlstring = "select max(" + FieldName + ")+1 from " + TableName;
				object single = DbHelperSQL.GetSingle(sqlstring, null);
				if (single == null)
				{
					result = 1;
				}
				else
				{
					result = int.Parse(single.ToString());
				}
			}
			catch (Exception ex)
			{
				DbHelperSQL.log.Error(ex.Message);
				result = 1;
			}
			return result;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003D34 File Offset: 0x00001F34
		public static bool Exists(string strSql, string[] ConnStr = null)
		{
			bool result;
			try
			{
				object single = DbHelperSQL.GetSingle(strSql, ConnStr);
				int num;
				if (object.Equals(single, null) || object.Equals(single, DBNull.Value))
				{
					num = 0;
				}
				else
				{
					num = int.Parse(single.ToString());
				}
				if (num == 0)
				{
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], strSql, ex.Message));
				result = false;
			}
			return result;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003DD0 File Offset: 0x00001FD0
		public static bool Exists(string strSql, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			bool result;
			try
			{
				object single = DbHelperSQL.GetSingle(strSql, cmdParms, ConnStr);
				int num;
				if (object.Equals(single, null) || object.Equals(single, DBNull.Value))
				{
					num = 0;
				}
				else
				{
					num = int.Parse(single.ToString());
				}
				if (num == 0)
				{
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], strSql, ex.Message));
				result = false;
			}
			return result;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003E6C File Offset: 0x0000206C
		public static int ExecuteSql(string SQLString, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				using (SqlCommand sqlCommand = new SqlCommand(SQLString, sqlConnection))
				{
					sqlCommand.CommandTimeout = 180;
					try
					{
						sqlConnection.Open();
						int num = sqlCommand.ExecuteNonQuery();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
						result = num;
					}
					catch (SqlException ex)
					{
						sqlConnection.Close();
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, ex.Message));
						throw new Exception(ex.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003F68 File Offset: 0x00002168
		public static int ExecuteSqlByTime(string SQLString, int Times, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				using (SqlCommand sqlCommand = new SqlCommand(SQLString, sqlConnection))
				{
					try
					{
						sqlConnection.Open();
						sqlCommand.CommandTimeout = Times;
						int num = sqlCommand.ExecuteNonQuery();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
						result = num;
					}
					catch (SqlException ex)
					{
						sqlConnection.Close();
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, ex.Message));
						throw new Exception(ex.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00004060 File Offset: 0x00002260
		public static int ExecuteSqlTran(ArrayList SQLStringList, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int num = 0;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				sqlCommand.Transaction = sqlTransaction;
				int index = 0;
				try
				{
					for (int i = 0; i < SQLStringList.Count; i++)
					{
						index = i;
						string text = SQLStringList[i].ToString();
						if (text.Trim().Length > 1)
						{
							sqlCommand.CommandText = text;
							num += sqlCommand.ExecuteNonQuery();
							DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], text));
						}
					}
					sqlTransaction.Commit();
				}
				catch (SqlException ex)
				{
					sqlTransaction.Rollback();
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLStringList[index], ex.Message));
					throw new Exception(ex.Message);
				}
			}
			return num;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000041B8 File Offset: 0x000023B8
		public static int ExecuteSql(string SQLString, string content, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				SqlCommand sqlCommand = new SqlCommand(SQLString, sqlConnection);
				SqlParameter sqlParameter = new SqlParameter("@content", SqlDbType.NText);
				sqlParameter.Value = content;
				sqlCommand.Parameters.Add(sqlParameter);
				try
				{
					sqlConnection.Open();
					int num = sqlCommand.ExecuteNonQuery();
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
					result = num;
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, ex.Message));
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return result;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000042C4 File Offset: 0x000024C4
		public static object ExecuteSqlGet(string SQLString, string content, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			object result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				SqlCommand sqlCommand = new SqlCommand(SQLString, sqlConnection);
				SqlParameter sqlParameter = new SqlParameter("@content", SqlDbType.NText);
				sqlParameter.Value = content;
				sqlCommand.Parameters.Add(sqlParameter);
				try
				{
					sqlConnection.Open();
					object obj = sqlCommand.ExecuteScalar();
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
					if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
					{
						result = null;
					}
					else
					{
						result = obj;
					}
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, ex.Message));
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return result;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000043F8 File Offset: 0x000025F8
		public static int ExecuteSqlInsertImg(string strSQL, byte[] fs, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				SqlCommand sqlCommand = new SqlCommand(strSQL, sqlConnection);
				SqlParameter sqlParameter = new SqlParameter("@fs", SqlDbType.Image);
				sqlParameter.Value = fs;
				sqlCommand.Parameters.Add(sqlParameter);
				try
				{
					sqlConnection.Open();
					int num = sqlCommand.ExecuteNonQuery();
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], strSQL));
					result = num;
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], strSQL, ex.Message));
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return result;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00004504 File Offset: 0x00002704
		public static object GetSingle(string SQLString, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			object result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				using (SqlCommand sqlCommand = new SqlCommand(SQLString, sqlConnection))
				{
					try
					{
						sqlConnection.Open();
						object obj = sqlCommand.ExecuteScalar();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
						if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
						{
							result = null;
						}
						else
						{
							result = obj;
						}
					}
					catch (SqlException ex)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, ex.Message));
						sqlConnection.Close();
						throw new Exception(ex.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000461C File Offset: 0x0000281C
		public static object GetSingle(string SQLString, string _connstr)
		{
			object result;
			using (SqlConnection sqlConnection = new SqlConnection(_connstr))
			{
				using (SqlCommand sqlCommand = new SqlCommand(SQLString, sqlConnection))
				{
					try
					{
						sqlConnection.Open();
						object obj = sqlCommand.ExecuteScalar();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", _connstr, SQLString));
						if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
						{
							result = null;
						}
						else
						{
							result = obj;
						}
					}
					catch (SqlException ex)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", _connstr, SQLString, ex.Message));
						sqlConnection.Close();
						throw new Exception(ex.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004710 File Offset: 0x00002910
		public static object GetSingle(string SQLString, int Times, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			object result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				using (SqlCommand sqlCommand = new SqlCommand(SQLString, sqlConnection))
				{
					try
					{
						sqlConnection.Open();
						sqlCommand.CommandTimeout = Times;
						object obj = sqlCommand.ExecuteScalar();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
						if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
						{
							result = null;
						}
						else
						{
							result = obj;
						}
					}
					catch (SqlException ex)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, ex.Message));
						sqlConnection.Close();
						throw new Exception(ex.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004830 File Offset: 0x00002A30
		public static SqlDataReader ExecuteReader(string strSQL, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			SqlConnection sqlConnection = new SqlConnection(ConnStr[0]);
			SqlCommand sqlCommand = new SqlCommand(strSQL, sqlConnection);
			SqlDataReader result;
			try
			{
				sqlConnection.Open();
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
				DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], strSQL));
				result = sqlDataReader;
			}
			catch (SqlException ex)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], strSQL, ex.Message));
				throw new Exception(ex.Message);
			}
			return result;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000048DC File Offset: 0x00002ADC
		public static DataSet Query(string SQLString, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				DataSet dataSet = new DataSet();
				try
				{
					sqlConnection.Open();
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(SQLString, sqlConnection);
					sqlDataAdapter.Fill(dataSet, "ds");
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, ex.Message));
					throw new Exception(ex.Message);
				}
				result = dataSet;
			}
			return result;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000049B4 File Offset: 0x00002BB4
		public static DataSet Query(string SQLString, string _connstr)
		{
			DataSet result;
			using (SqlConnection sqlConnection = new SqlConnection(_connstr))
			{
				DataSet dataSet = new DataSet();
				try
				{
					sqlConnection.Open();
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(SQLString, sqlConnection);
					sqlDataAdapter.Fill(dataSet, "ds");
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", _connstr, SQLString));
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", _connstr, SQLString, ex.Message));
					throw new Exception(ex.Message);
				}
				result = dataSet;
			}
			return result;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004A6C File Offset: 0x00002C6C
		public static DataSet Query(string SQLString, int Times, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				DataSet dataSet = new DataSet();
				try
				{
					sqlConnection.Open();
					new SqlDataAdapter(SQLString, sqlConnection)
					{
						SelectCommand = 
						{
							CommandTimeout = Times
						}
					}.Fill(dataSet, "ds");
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, ex.Message));
					throw new Exception(ex.Message);
				}
				result = dataSet;
			}
			return result;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00004B54 File Offset: 0x00002D54
		public static int ExecuteSql(string SQLString, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					try
					{
						DbHelperSQL.PrepareCommand(sqlCommand, sqlConnection, null, SQLString, cmdParms);
						int num = sqlCommand.ExecuteNonQuery();
						sqlCommand.Parameters.Clear();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], SQLString, DbHelperSQL.strInfos.ToString()));
						result = num;
					}
					catch (SqlException ex)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
						{
							ConnStr[0],
							SQLString,
							DbHelperSQL.strInfos.ToString(),
							ex.Message
						}));
						throw new Exception(ex.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00004C78 File Offset: 0x00002E78
		public static void ExecuteSqlTran(Hashtable SQLStringList, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				sqlConnection.Open();
				using (SqlTransaction sqlTransaction = sqlConnection.BeginTransaction())
				{
					SqlCommand sqlCommand = new SqlCommand();
					try
					{
						foreach (object obj in SQLStringList)
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
							string text = dictionaryEntry.Key.ToString();
							SqlParameter[] cmdParms = (SqlParameter[])dictionaryEntry.Value;
							DbHelperSQL.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, text, cmdParms);
							int num = sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
							sqlTransaction.Commit();
							DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], text, DbHelperSQL.strInfos.ToString()));
						}
					}
					catch (Exception ex)
					{
						DbHelperSQL.log.Error(ex.Message);
						sqlTransaction.Rollback();
						throw;
					}
				}
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004E28 File Offset: 0x00003028
		public static object GetSingle(string SQLString, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			object result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					try
					{
						DbHelperSQL.PrepareCommand(sqlCommand, sqlConnection, null, SQLString, cmdParms);
						object obj = sqlCommand.ExecuteScalar();
						sqlCommand.Parameters.Clear();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], SQLString, DbHelperSQL.strInfos.ToString()));
						if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
						{
							result = null;
						}
						else
						{
							result = obj;
						}
					}
					catch (SqlException ex)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
						{
							ConnStr[0],
							SQLString,
							DbHelperSQL.strInfos.ToString(),
							ex.Message
						}));
						throw new Exception(ex.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004F74 File Offset: 0x00003174
		public static SqlDataReader ExecuteReader(string SQLString, string[] ConnStr = null, params SqlParameter[] cmdParms)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			SqlConnection conn = new SqlConnection(ConnStr[0]);
			SqlCommand sqlCommand = new SqlCommand();
			SqlDataReader result;
			try
			{
				DbHelperSQL.PrepareCommand(sqlCommand, conn, null, SQLString, cmdParms);
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				sqlCommand.Parameters.Clear();
				DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], SQLString, DbHelperSQL.strInfos.ToString()));
				result = sqlDataReader;
			}
			catch (SqlException ex)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
				{
					ConnStr[0],
					SQLString,
					DbHelperSQL.strInfos.ToString(),
					ex.Message
				}));
				throw new Exception(ex.Message);
			}
			return result;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000505C File Offset: 0x0000325C
		public static DataSet Query(string SQLString, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				SqlCommand sqlCommand = new SqlCommand();
				DbHelperSQL.PrepareCommand(sqlCommand, sqlConnection, null, SQLString, cmdParms);
				using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
				{
					DataSet dataSet = new DataSet();
					try
					{
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], SQLString, DbHelperSQL.strInfos.ToString()));
						sqlDataAdapter.Fill(dataSet, "ds");
						sqlCommand.Parameters.Clear();
					}
					catch (SqlException ex)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
						{
							ConnStr[0],
							SQLString,
							DbHelperSQL.strInfos.ToString(),
							ex.Message
						}));
						throw new Exception(ex.Message);
					}
					result = dataSet;
				}
			}
			return result;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000519C File Offset: 0x0000339C
		public static DataSet QueryNolog(string SQLString, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				SqlCommand sqlCommand = new SqlCommand();
				DbHelperSQL.PrepareCommand(sqlCommand, sqlConnection, null, SQLString, cmdParms);
				using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
				{
					DataSet dataSet = new DataSet();
					try
					{
						sqlDataAdapter.Fill(dataSet, "ds");
						sqlCommand.Parameters.Clear();
					}
					catch (SqlException ex)
					{
						throw new Exception(ex.Message);
					}
					result = dataSet;
				}
			}
			return result;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00005274 File Offset: 0x00003474
		private static void PrepareCommand(SqlCommand cmd, SqlConnection conn, SqlTransaction trans, string cmdText, SqlParameter[] cmdParms)
		{
			DbHelperSQL.strInfos.Clear();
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
			cmd.CommandType = CommandType.Text;
			if (cmdParms != null)
			{
				foreach (SqlParameter sqlParameter in cmdParms)
				{
					DbHelperSQL.strInfos.AppendFormat("{1}=={0}=={2}\r\n", sqlParameter.ParameterName, sqlParameter.SqlDbType, sqlParameter.Value);
					if ((sqlParameter.Direction == ParameterDirection.InputOutput || sqlParameter.Direction == ParameterDirection.Input) && sqlParameter.Value == null)
					{
						sqlParameter.Value = DBNull.Value;
					}
					cmd.Parameters.Add(sqlParameter);
				}
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000535C File Offset: 0x0000355C
		public static SqlDataReader RunProcedure(string storedProcName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			SqlDataReader result;
			try
			{
				SqlConnection sqlConnection = new SqlConnection(ConnStr[0]);
				sqlConnection.Open();
				SqlCommand sqlCommand = DbHelperSQL.BuildQueryCommand(sqlConnection, storedProcName, parameters);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], storedProcName, DbHelperSQL.strInfos.ToString()));
				result = sqlDataReader;
			}
			catch (SqlException ex)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
				{
					ConnStr[0],
					storedProcName,
					DbHelperSQL.strInfos.ToString(),
					ex.Message
				}));
				throw new Exception(ex.Message);
			}
			return result;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000543C File Offset: 0x0000363C
		public static DataSet RunProcedureReturnMoreDateTable(string storedProcName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				try
				{
					DataSet dataSet = new DataSet();
					sqlConnection.Open();
					new SqlDataAdapter(storedProcName, sqlConnection)
					{
						SelectCommand = DbHelperSQL.BuildQueryCommand(sqlConnection, storedProcName, parameters)
					}.Fill(dataSet);
					sqlConnection.Close();
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], storedProcName, DbHelperSQL.strInfos.ToString()));
					result = dataSet;
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						DbHelperSQL.strInfos.ToString(),
						ex.Message
					}));
					throw new Exception(ex.Message);
				}
			}
			return result;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00005550 File Offset: 0x00003750
		public static DataSet RunProcedure(string storedProcName, IDataParameter[] parameters, string tableName, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				try
				{
					DataSet dataSet = new DataSet();
					sqlConnection.Open();
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
					sqlDataAdapter.SelectCommand = DbHelperSQL.BuildQueryCommand(sqlConnection, storedProcName, parameters);
					if (tableName == "")
					{
						sqlDataAdapter.Fill(dataSet);
					}
					else
					{
						sqlDataAdapter.Fill(dataSet, tableName);
					}
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], storedProcName, DbHelperSQL.strInfos.ToString()));
					sqlConnection.Close();
					result = dataSet;
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						DbHelperSQL.strInfos.ToString(),
						ex.Message
					}));
					throw new Exception(ex.Message);
				}
			}
			return result;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00005684 File Offset: 0x00003884
		public static DataSet RunProcedure(string storedProcName, IDataParameter[] parameters, string tableName, int Times, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				try
				{
					DataSet dataSet = new DataSet();
					sqlConnection.Open();
					new SqlDataAdapter
					{
						SelectCommand = DbHelperSQL.BuildQueryCommand(sqlConnection, storedProcName, parameters),
						SelectCommand = 
						{
							CommandTimeout = Times
						}
					}.Fill(dataSet, tableName);
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], storedProcName, DbHelperSQL.strInfos.ToString()));
					sqlConnection.Close();
					result = dataSet;
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						DbHelperSQL.strInfos.ToString(),
						ex.Message
					}));
					throw new Exception(ex.Message);
				}
			}
			return result;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000057A8 File Offset: 0x000039A8
		private static SqlCommand BuildQueryCommand(SqlConnection connection, string storedProcName, IDataParameter[] parameters)
		{
			DbHelperSQL.strInfos.Clear();
			SqlCommand sqlCommand = new SqlCommand(storedProcName, connection);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			foreach (SqlParameter sqlParameter in parameters)
			{
				if (sqlParameter != null)
				{
					DbHelperSQL.strInfos.AppendFormat("{1}=={0}=={2}\r\n", sqlParameter.ParameterName, sqlParameter.SqlDbType, sqlParameter.Value);
					if ((sqlParameter.Direction == ParameterDirection.InputOutput || sqlParameter.Direction == ParameterDirection.Input) && sqlParameter.Value == null)
					{
						sqlParameter.Value = DBNull.Value;
					}
					sqlCommand.Parameters.Add(sqlParameter);
				}
			}
			return sqlCommand;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000587C File Offset: 0x00003A7C
		public static int RunProcedure(string storedProcName, IDataParameter[] parameters, out int rowsAffected, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				try
				{
					sqlConnection.Open();
					SqlCommand sqlCommand = DbHelperSQL.BuildIntCommand(sqlConnection, storedProcName, parameters);
					rowsAffected = sqlCommand.ExecuteNonQuery();
					int num = (int)sqlCommand.Parameters["ReturnValue"].Value;
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], storedProcName, DbHelperSQL.strInfos.ToString()));
					result = num;
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						DbHelperSQL.strInfos.ToString(),
						ex.Message
					}));
					throw new Exception(ex.Message);
				}
			}
			return result;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00005990 File Offset: 0x00003B90
		public static int RunProcedure(string storedProcName, IDataParameter[] parameters, out int rowsAffected, int Times, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				try
				{
					sqlConnection.Open();
					SqlCommand sqlCommand = DbHelperSQL.BuildIntCommand(sqlConnection, storedProcName, parameters);
					sqlCommand.CommandTimeout = Times;
					rowsAffected = sqlCommand.ExecuteNonQuery();
					int num = (int)sqlCommand.Parameters["ReturnValue"].Value;
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], storedProcName, DbHelperSQL.strInfos.ToString()));
					result = num;
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						DbHelperSQL.strInfos.ToString(),
						ex.Message
					}));
					throw new Exception(ex.Message);
				}
			}
			return result;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00005AB0 File Offset: 0x00003CB0
		private static SqlCommand BuildIntCommand(SqlConnection connection, string storedProcName, IDataParameter[] parameters)
		{
			DbHelperSQL.log.Info(storedProcName);
			SqlCommand sqlCommand = DbHelperSQL.BuildQueryCommand(connection, storedProcName, parameters);
			sqlCommand.Parameters.Add(new SqlParameter("ReturnValue", SqlDbType.Int, 4, ParameterDirection.ReturnValue, false, 0, 0, string.Empty, DataRowVersion.Default, null));
			return sqlCommand;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00005B00 File Offset: 0x00003D00
		public static bool ExecuteSqlTran(string[] SqlStr, string[] ConnStrs)
		{
			bool result = false;
			SqlConnection sqlConnection = new SqlConnection(ConnStrs[0]);
			SqlConnection sqlConnection2 = new SqlConnection(ConnStrs[1]);
			sqlConnection.Open();
			sqlConnection2.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			SqlTransaction sqlTransaction2 = sqlConnection2.BeginTransaction();
			SqlCommand sqlCommand = new SqlCommand(SqlStr[0], sqlConnection, sqlTransaction);
			SqlCommand sqlCommand2 = new SqlCommand(SqlStr[1], sqlConnection2, sqlTransaction2);
			try
			{
				sqlCommand.ExecuteNonQuery();
				sqlCommand2.ExecuteNonQuery();
				sqlTransaction.Commit();
				sqlTransaction2.Commit();
				DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStrs[0], SqlStr[0]));
				DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStrs[1], SqlStr[1]));
				result = true;
			}
			catch (Exception ex)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStrs[0], SqlStr[0], ex.Message));
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStrs[1], SqlStr[1], ex.Message));
				sqlTransaction.Rollback();
				sqlTransaction2.Rollback();
			}
			finally
			{
				sqlConnection.Close();
				sqlConnection2.Close();
				sqlTransaction.Dispose();
				sqlTransaction2.Dispose();
				sqlCommand.Dispose();
				sqlCommand2.Dispose();
			}
			return result;
		}

		// Token: 0x0400007A RID: 122
		private static StringBuilder strInfos = new StringBuilder();

		// Token: 0x0400007B RID: 123
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
	}
}
