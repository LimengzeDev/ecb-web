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
	// Token: 0x0200001C RID: 28
	public abstract class DbHelperSQL
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00008610 File Offset: 0x00006810
		private static string ConnectionString
		{
			get
			{
				string text = ConfigurationManager.AppSettings["ConnectionString"].ToString();
				bool flag = string.IsNullOrWhiteSpace(text);
				if (flag)
				{
					text = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
				}
				return text;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000117 RID: 279 RVA: 0x0000865C File Offset: 0x0000685C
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

		// Token: 0x06000118 RID: 280 RVA: 0x0000867C File Offset: 0x0000687C
		public static int GetMaxID(string FieldName, string TableName)
		{
			int result;
			try
			{
				string sqlstring = "select max(" + FieldName + ")+1 from " + TableName;
				object single = DbHelperSQL.GetSingle(sqlstring, null);
				bool flag = single == null;
				if (flag)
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

		// Token: 0x06000119 RID: 281 RVA: 0x000086EC File Offset: 0x000068EC
		public static bool Exists(string strSql, string[] ConnStr = null)
		{
			bool result;
			try
			{
				object single = DbHelperSQL.GetSingle(strSql, ConnStr);
				bool flag = object.Equals(single, null) || object.Equals(single, DBNull.Value);
				int num;
				if (flag)
				{
					num = 0;
				}
				else
				{
					num = int.Parse(single.ToString());
				}
				bool flag2 = num == 0;
				if (flag2)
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

		// Token: 0x0600011A RID: 282 RVA: 0x00008780 File Offset: 0x00006980
		public static bool Exists(string strSql, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			bool result;
			try
			{
				object single = DbHelperSQL.GetSingle(strSql, cmdParms, ConnStr);
				bool flag = object.Equals(single, null) || object.Equals(single, DBNull.Value);
				int num;
				if (flag)
				{
					num = 0;
				}
				else
				{
					num = int.Parse(single.ToString());
				}
				bool flag2 = num == 0;
				if (flag2)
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

		// Token: 0x0600011B RID: 283 RVA: 0x00008818 File Offset: 0x00006A18
		public static int ExecuteSql(string SQLString, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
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
						DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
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

		// Token: 0x0600011C RID: 284 RVA: 0x00008900 File Offset: 0x00006B00
		public static int ExecuteSqlByTime(string SQLString, int Times, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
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
						DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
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

		// Token: 0x0600011D RID: 285 RVA: 0x000089E4 File Offset: 0x00006BE4
		public static int ExecuteSqlTran(ArrayList SQLStringList, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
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
						bool flag2 = text.Trim().Length > 1;
						if (flag2)
						{
							sqlCommand.CommandText = text;
							num += sqlCommand.ExecuteNonQuery();
							DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], text));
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

		// Token: 0x0600011E RID: 286 RVA: 0x00008B2C File Offset: 0x00006D2C
		public static int ExecuteSql(string SQLString, string content, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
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
					DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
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

		// Token: 0x0600011F RID: 287 RVA: 0x00008C2C File Offset: 0x00006E2C
		public static object ExecuteSqlGet(string SQLString, string content, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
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
					DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
					bool flag2 = object.Equals(obj, null) || object.Equals(obj, DBNull.Value);
					if (flag2)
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

		// Token: 0x06000120 RID: 288 RVA: 0x00008D50 File Offset: 0x00006F50
		public static int ExecuteSqlInsertImg(string strSQL, byte[] fs, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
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
					DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], strSQL));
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

		// Token: 0x06000121 RID: 289 RVA: 0x00008E4C File Offset: 0x0000704C
		public static object GetSingle(string SQLString, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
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
						DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
						bool flag2 = object.Equals(obj, null) || object.Equals(obj, DBNull.Value);
						if (flag2)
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

		// Token: 0x06000122 RID: 290 RVA: 0x00008F4C File Offset: 0x0000714C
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
						DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", _connstr, SQLString));
						bool flag = object.Equals(obj, null) || object.Equals(obj, DBNull.Value);
						if (flag)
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

		// Token: 0x06000123 RID: 291 RVA: 0x00009030 File Offset: 0x00007230
		public static object GetSingle(string SQLString, int Times, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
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
						DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
						bool flag2 = object.Equals(obj, null) || object.Equals(obj, DBNull.Value);
						if (flag2)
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

		// Token: 0x06000124 RID: 292 RVA: 0x00009138 File Offset: 0x00007338
		public static SqlDataReader ExecuteReader(string strSQL, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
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
				DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], strSQL));
				result = sqlDataReader;
			}
			catch (SqlException ex)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], strSQL, ex.Message));
				throw new Exception(ex.Message);
			}
			return result;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000091E0 File Offset: 0x000073E0
		public static DataSet Query(string SQLString, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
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
					DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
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

		// Token: 0x06000126 RID: 294 RVA: 0x000092AC File Offset: 0x000074AC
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
					DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", _connstr, SQLString));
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

		// Token: 0x06000127 RID: 295 RVA: 0x00009358 File Offset: 0x00007558
		public static DataSet Query(string SQLString, int Times, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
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
					DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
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

		// Token: 0x06000128 RID: 296 RVA: 0x00009430 File Offset: 0x00007630
		public static int ExecuteSql(string SQLString, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				StringBuilder stringBuilder = new StringBuilder();
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					try
					{
						stringBuilder = DbHelperSQL.PrepareCommand(sqlCommand, sqlConnection, null, SQLString, cmdParms);
						int num = sqlCommand.ExecuteNonQuery();
						sqlCommand.Parameters.Clear();
						DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], SQLString, stringBuilder.ToString()));
						result = num;
					}
					catch (SqlException ex)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
						{
							ConnStr[0],
							SQLString,
							stringBuilder.ToString(),
							ex.Message
						}));
						throw new Exception(ex.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00009538 File Offset: 0x00007738
		public static void ExecuteSqlTran(Hashtable SQLStringList, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				sqlConnection.Open();
				using (SqlTransaction sqlTransaction = sqlConnection.BeginTransaction())
				{
					SqlCommand sqlCommand = new SqlCommand();
					StringBuilder stringBuilder = new StringBuilder();
					try
					{
						foreach (object obj in SQLStringList)
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
							string text = dictionaryEntry.Key.ToString();
							SqlParameter[] cmdParms = (SqlParameter[])dictionaryEntry.Value;
							stringBuilder = DbHelperSQL.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, text, cmdParms);
							int num = sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
							sqlTransaction.Commit();
							DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], text, stringBuilder.ToString()));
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

		// Token: 0x0600012A RID: 298 RVA: 0x00009698 File Offset: 0x00007898
		public static object GetSingle(string SQLString, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			object result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					StringBuilder stringBuilder = new StringBuilder();
					try
					{
						stringBuilder = DbHelperSQL.PrepareCommand(sqlCommand, sqlConnection, null, SQLString, cmdParms);
						object obj = sqlCommand.ExecuteScalar();
						sqlCommand.Parameters.Clear();
						DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], SQLString, stringBuilder.ToString()));
						bool flag2 = object.Equals(obj, null) || object.Equals(obj, DBNull.Value);
						if (flag2)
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
							stringBuilder.ToString(),
							ex.Message
						}));
						throw new Exception(ex.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000097C8 File Offset: 0x000079C8
		public static SqlDataReader ExecuteReader(string SQLString, string[] ConnStr = null, params SqlParameter[] cmdParms)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			SqlConnection conn = new SqlConnection(ConnStr[0]);
			SqlCommand sqlCommand = new SqlCommand();
			StringBuilder stringBuilder = new StringBuilder();
			SqlDataReader result;
			try
			{
				stringBuilder = DbHelperSQL.PrepareCommand(sqlCommand, conn, null, SQLString, cmdParms);
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				sqlCommand.Parameters.Clear();
				DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], SQLString, stringBuilder.ToString()));
				result = sqlDataReader;
			}
			catch (SqlException ex)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
				{
					ConnStr[0],
					SQLString,
					stringBuilder.ToString(),
					ex.Message
				}));
				throw new Exception(ex.Message);
			}
			return result;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000098A0 File Offset: 0x00007AA0
		public static DataSet Query(string SQLString, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				SqlCommand sqlCommand = new SqlCommand();
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder = DbHelperSQL.PrepareCommand(sqlCommand, sqlConnection, null, SQLString, cmdParms);
				using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
				{
					DataSet dataSet = new DataSet();
					try
					{
						DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], SQLString, stringBuilder.ToString()));
						sqlDataAdapter.Fill(dataSet, "ds");
						sqlCommand.Parameters.Clear();
					}
					catch (SqlException ex)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
						{
							ConnStr[0],
							SQLString,
							stringBuilder.ToString(),
							ex.Message
						}));
						throw new Exception(ex.Message);
					}
					result = dataSet;
				}
			}
			return result;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000099C4 File Offset: 0x00007BC4
		public static DataSet QueryNolog(string SQLString, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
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

		// Token: 0x0600012E RID: 302 RVA: 0x00009A88 File Offset: 0x00007C88
		private static StringBuilder PrepareCommand(SqlCommand cmd, SqlConnection conn, SqlTransaction trans, string cmdText, SqlParameter[] cmdParms)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = conn.State != ConnectionState.Open;
			if (flag)
			{
				conn.Open();
			}
			cmd.Connection = conn;
			cmd.CommandText = cmdText;
			bool flag2 = trans != null;
			if (flag2)
			{
				cmd.Transaction = trans;
			}
			cmd.CommandType = CommandType.Text;
			bool flag3 = cmdParms != null;
			if (flag3)
			{
				foreach (SqlParameter sqlParameter in cmdParms)
				{
					stringBuilder.AppendFormat("{1}=={0}=={2}\r\n", sqlParameter.ParameterName, sqlParameter.SqlDbType, sqlParameter.Value);
					bool flag4 = (sqlParameter.Direction == ParameterDirection.InputOutput || sqlParameter.Direction == ParameterDirection.Input) && sqlParameter.Value == null;
					if (flag4)
					{
						sqlParameter.Value = DBNull.Value;
					}
					cmd.Parameters.Add(sqlParameter);
				}
			}
			return stringBuilder;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00009B80 File Offset: 0x00007D80
		public static SqlDataReader RunProcedure(string storedProcName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			StringBuilder stringBuilder = new StringBuilder();
			SqlDataReader result;
			try
			{
				SqlConnection sqlConnection = new SqlConnection(ConnStr[0]);
				sqlConnection.Open();
				SqlCommand sqlCommand = DbHelperSQL.BuildQueryCommand(sqlConnection, storedProcName, parameters, stringBuilder);
				sqlCommand.CommandTimeout = 0;
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], storedProcName, stringBuilder.ToString()));
				result = sqlDataReader;
			}
			catch (SqlException ex)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
				{
					ConnStr[0],
					storedProcName,
					stringBuilder.ToString(),
					ex.Message
				}));
				throw new Exception(ex.Message);
			}
			return result;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00009C60 File Offset: 0x00007E60
		public static DataSet RunProcedureReturnMoreDateTable(string storedProcName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				StringBuilder stringBuilder = new StringBuilder();
				try
				{
					DataSet dataSet = new DataSet();
					sqlConnection.Open();
					new SqlDataAdapter(storedProcName, sqlConnection)
					{
						SelectCommand = DbHelperSQL.BuildQueryCommand(sqlConnection, storedProcName, parameters, stringBuilder)
					}.Fill(dataSet);
					sqlConnection.Close();
					DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], storedProcName, stringBuilder.ToString()));
					result = dataSet;
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						stringBuilder.ToString(),
						ex.Message
					}));
					throw new Exception(ex.Message);
				}
			}
			return result;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00009D64 File Offset: 0x00007F64
		public static DataSet RunProcedure(string storedProcName, IDataParameter[] parameters, string tableName, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				StringBuilder stringBuilder = new StringBuilder();
				try
				{
					DataSet dataSet = new DataSet();
					sqlConnection.Open();
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
					sqlDataAdapter.SelectCommand = DbHelperSQL.BuildQueryCommand(sqlConnection, storedProcName, parameters, stringBuilder);
					bool flag2 = tableName == "";
					if (flag2)
					{
						sqlDataAdapter.Fill(dataSet);
					}
					else
					{
						sqlDataAdapter.Fill(dataSet, tableName);
					}
					DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], storedProcName, stringBuilder.ToString()));
					sqlConnection.Close();
					result = dataSet;
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						stringBuilder.ToString(),
						ex.Message
					}));
					throw new Exception(ex.Message);
				}
			}
			return result;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00009E84 File Offset: 0x00008084
		public static DataSet RunProcedure(string storedProcName, IDataParameter[] parameters, string tableName, int Times, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				StringBuilder stringBuilder = new StringBuilder();
				try
				{
					DataSet dataSet = new DataSet();
					sqlConnection.Open();
					new SqlDataAdapter
					{
						SelectCommand = DbHelperSQL.BuildQueryCommand(sqlConnection, storedProcName, parameters, stringBuilder),
						SelectCommand = 
						{
							CommandTimeout = Times
						}
					}.Fill(dataSet, tableName);
					DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], storedProcName, stringBuilder.ToString()));
					sqlConnection.Close();
					result = dataSet;
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						stringBuilder.ToString(),
						ex.Message
					}));
					throw new Exception(ex.Message);
				}
			}
			return result;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00009F98 File Offset: 0x00008198
		private static SqlCommand BuildQueryCommand(SqlConnection connection, string storedProcName, IDataParameter[] parameters, StringBuilder strInfos)
		{
			strInfos.Clear();
			SqlCommand sqlCommand = new SqlCommand(storedProcName, connection);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			foreach (SqlParameter sqlParameter in parameters)
			{
				bool flag = sqlParameter != null;
				if (flag)
				{
					strInfos.AppendFormat("{1}=={0}=={2}\r\n", sqlParameter.ParameterName, sqlParameter.SqlDbType, sqlParameter.Value);
					bool flag2 = (sqlParameter.Direction == ParameterDirection.InputOutput || sqlParameter.Direction == ParameterDirection.Input) && sqlParameter.Value == null;
					if (flag2)
					{
						sqlParameter.Value = DBNull.Value;
					}
					sqlCommand.Parameters.Add(sqlParameter);
				}
			}
			return sqlCommand;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000A054 File Offset: 0x00008254
		public static int RunProcedure(string storedProcName, IDataParameter[] parameters, out int rowsAffected, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				StringBuilder stringBuilder = new StringBuilder();
				try
				{
					sqlConnection.Open();
					SqlCommand sqlCommand = DbHelperSQL.BuildIntCommand(sqlConnection, storedProcName, parameters, stringBuilder);
					rowsAffected = sqlCommand.ExecuteNonQuery();
					int num = (int)sqlCommand.Parameters["ReturnValue"].Value;
					DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], storedProcName, stringBuilder.ToString()));
					result = num;
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						stringBuilder.ToString(),
						ex.Message
					}));
					throw new Exception(ex.Message);
				}
			}
			return result;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000A158 File Offset: 0x00008358
		public static int RunProcedure(string storedProcName, IDataParameter[] parameters, out int rowsAffected, int Times, string[] ConnStr = null)
		{
			bool flag = ConnStr == null || ConnStr.Length == 0;
			if (flag)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection sqlConnection = new SqlConnection(ConnStr[0]))
			{
				StringBuilder stringBuilder = new StringBuilder();
				try
				{
					sqlConnection.Open();
					SqlCommand sqlCommand = DbHelperSQL.BuildIntCommand(sqlConnection, storedProcName, parameters, stringBuilder);
					sqlCommand.CommandTimeout = Times;
					rowsAffected = sqlCommand.ExecuteNonQuery();
					int num = (int)sqlCommand.Parameters["ReturnValue"].Value;
					DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}", ConnStr[0], storedProcName, stringBuilder.ToString()));
					result = num;
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n参数：\r\n{2}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						stringBuilder.ToString(),
						ex.Message
					}));
					throw new Exception(ex.Message);
				}
			}
			return result;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000A268 File Offset: 0x00008468
		private static SqlCommand BuildIntCommand(SqlConnection connection, string storedProcName, IDataParameter[] parameters, StringBuilder strInfos)
		{
			DbHelperSQL.log.Debug(storedProcName);
			SqlCommand sqlCommand = DbHelperSQL.BuildQueryCommand(connection, storedProcName, parameters, strInfos);
			sqlCommand.Parameters.Add(new SqlParameter("ReturnValue", SqlDbType.Int, 4, ParameterDirection.ReturnValue, false, 0, 0, string.Empty, DataRowVersion.Default, null));
			return sqlCommand;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000A2B8 File Offset: 0x000084B8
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
				DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStrs[0], SqlStr[0]));
				DbHelperSQL.log.Debug(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStrs[1], SqlStr[1]));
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

		// Token: 0x0400007F RID: 127
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
	}
}
