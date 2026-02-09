using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Security;
using log4net;

namespace YunEdu.DBUtility
{
	// Token: 0x02000002 RID: 2
	public abstract class DbHelperSQL
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00001050
		private static bool IsHistory
		{
			get
			{
				if (HttpContext.Current.Request.Cookies["69FE6FED7CB5B1C3D69EE7A725EB43EF"] != null)
				{
					string value = HttpContext.Current.Request.Cookies["69FE6FED7CB5B1C3D69EE7A725EB43EF"].Value;
					return value == DbHelperSQL.Encrypt("true", "Xue@Yun%66");
				}
				return false;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000020B4 File Offset: 0x000010B4
		private static string ConnectionString
		{
			get
			{
				string text = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
				if (text == null)
				{
					text = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
				}
				return text;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020F0 File Offset: 0x000010F0
		private static string CommonConnectionString
		{
			get
			{
				string text = ConfigurationManager.ConnectionStrings["LocalSqlServer"].ToString();
				if (text == null)
				{
					text = ConfigurationManager.ConnectionStrings["LocalSqlServer"].ToString();
				}
				return text;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000004 RID: 4 RVA: 0x0000212C File Offset: 0x0000112C
		private static string OldConnectionString
		{
			get
			{
				string text = ConfigurationManager.ConnectionStrings["OldConnectionString"].ToString();
				if (text == null)
				{
					text = ConfigurationManager.ConnectionStrings["OldConnectionString"].ToString();
				}
				return text;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002168 File Offset: 0x00001168
		public static string[] CommonConnection
		{
			get
			{
				if (DbHelperSQL.IsHistory)
				{
					return new string[]
					{
						DbHelperSQL.OldConnectionString
					};
				}
				return new string[]
				{
					DbHelperSQL.CommonConnectionString
				};
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000021A0 File Offset: 0x000011A0
		public static string[] Connection
		{
			get
			{
				if (DbHelperSQL.IsHistory)
				{
					return new string[]
					{
						DbHelperSQL.OldConnectionString
					};
				}
				return new string[]
				{
					DbHelperSQL.ConnectionString
				};
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000021D8 File Offset: 0x000011D8
		public static string[] Connections
		{
			get
			{
				return new string[]
				{
					DbHelperSQL.CommonConnectionString,
					DbHelperSQL.ConnectionString
				};
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002200 File Offset: 0x00001200
		public static string[] OldConnection
		{
			get
			{
				return new string[]
				{
					DbHelperSQL.OldConnectionString
				};
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002220 File Offset: 0x00001220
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

		// Token: 0x0600000A RID: 10 RVA: 0x00002284 File Offset: 0x00001284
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

		// Token: 0x0600000B RID: 11 RVA: 0x00002300 File Offset: 0x00001300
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

		// Token: 0x0600000C RID: 12 RVA: 0x0000237C File Offset: 0x0000137C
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
					finally
					{
						sqlCommand.Dispose();
						sqlConnection.Close();
					}
				}
			}
			return result;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002468 File Offset: 0x00001468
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
					finally
					{
						sqlCommand.Dispose();
						sqlConnection.Close();
					}
				}
			}
			return result;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002550 File Offset: 0x00001550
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
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002684 File Offset: 0x00001684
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

		// Token: 0x06000010 RID: 16 RVA: 0x0000276C File Offset: 0x0000176C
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

		// Token: 0x06000011 RID: 17 RVA: 0x00002870 File Offset: 0x00001870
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

		// Token: 0x06000012 RID: 18 RVA: 0x00002958 File Offset: 0x00001958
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
					finally
					{
						sqlCommand.Dispose();
						sqlConnection.Close();
					}
				}
			}
			return result;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002A54 File Offset: 0x00001A54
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
					finally
					{
						sqlCommand.Dispose();
						sqlConnection.Close();
					}
				}
			}
			return result;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002B3C File Offset: 0x00001B3C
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
					finally
					{
						sqlCommand.Dispose();
						sqlConnection.Close();
					}
				}
			}
			return result;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002C40 File Offset: 0x00001C40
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
				sqlCommand.Dispose();
				sqlConnection.Close();
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], strSQL, ex.Message));
				throw new Exception(ex.Message);
			}
			return result;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002CE4 File Offset: 0x00001CE4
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

		// Token: 0x06000017 RID: 23 RVA: 0x00002D9C File Offset: 0x00001D9C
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

		// Token: 0x06000018 RID: 24 RVA: 0x00002E40 File Offset: 0x00001E40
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

		// Token: 0x06000019 RID: 25 RVA: 0x00002F04 File Offset: 0x00001F04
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

		// Token: 0x0600001A RID: 26 RVA: 0x00003000 File Offset: 0x00002000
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
							sqlCommand.ExecuteNonQuery();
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

		// Token: 0x0600001B RID: 27 RVA: 0x0000313C File Offset: 0x0000213C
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
					finally
					{
						sqlCommand.Dispose();
						sqlConnection.Close();
					}
				}
			}
			return result;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000326C File Offset: 0x0000226C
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

		// Token: 0x0600001D RID: 29 RVA: 0x0000333C File Offset: 0x0000233C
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

		// Token: 0x0600001E RID: 30 RVA: 0x00003450 File Offset: 0x00002450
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

		// Token: 0x0600001F RID: 31 RVA: 0x00003500 File Offset: 0x00002500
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

		// Token: 0x06000020 RID: 32 RVA: 0x000035B8 File Offset: 0x000025B8
		public static SqlDataReader RunProcedure(string storedProcName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			SqlDataReader result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				try
				{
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
			}
			return result;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003698 File Offset: 0x00002698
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
				finally
				{
					sqlConnection.Close();
					sqlConnection.Dispose();
				}
			}
			return result;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000037A0 File Offset: 0x000027A0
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
				finally
				{
					sqlConnection.Close();
					sqlConnection.Dispose();
				}
			}
			return result;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000038C4 File Offset: 0x000028C4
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
				finally
				{
					sqlConnection.Close();
					sqlConnection.Dispose();
				}
			}
			return result;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000039E0 File Offset: 0x000029E0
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

		// Token: 0x06000025 RID: 37 RVA: 0x00003A80 File Offset: 0x00002A80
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
				finally
				{
					sqlConnection.Close();
					sqlConnection.Dispose();
				}
			}
			return result;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003B90 File Offset: 0x00002B90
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
				finally
				{
					sqlConnection.Close();
					sqlConnection.Dispose();
				}
			}
			return result;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003CAC File Offset: 0x00002CAC
		private static SqlCommand BuildIntCommand(SqlConnection connection, string storedProcName, IDataParameter[] parameters)
		{
			DbHelperSQL.log.Info(storedProcName);
			SqlCommand sqlCommand = DbHelperSQL.BuildQueryCommand(connection, storedProcName, parameters);
			sqlCommand.Parameters.Add(new SqlParameter("ReturnValue", SqlDbType.Int, 4, ParameterDirection.ReturnValue, false, 0, 0, string.Empty, DataRowVersion.Default, null));
			return sqlCommand;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003CF8 File Offset: 0x00002CF8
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

		// Token: 0x06000029 RID: 41 RVA: 0x00003E3C File Offset: 0x00002E3C
		public static string Encrypt(string Text, string sKey)
		{
			DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
			byte[] bytes = Encoding.Default.GetBytes(Text);
			descryptoServiceProvider.Key = Encoding.ASCII.GetBytes(FormsAuthentication.HashPasswordForStoringInConfigFile(sKey, "md5").Substring(0, 8));
			descryptoServiceProvider.IV = Encoding.ASCII.GetBytes(FormsAuthentication.HashPasswordForStoringInConfigFile(sKey, "md5").Substring(0, 8));
			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, descryptoServiceProvider.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.FlushFinalBlock();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in memoryStream.ToArray())
			{
				stringBuilder.AppendFormat("{0:X2}", b);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000001 RID: 1
		private static StringBuilder strInfos = new StringBuilder();

		// Token: 0x04000002 RID: 2
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
	}
}
