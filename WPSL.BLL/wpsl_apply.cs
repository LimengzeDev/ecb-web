using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x02000002 RID: 2
	public class wpsl_apply
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public bool Exists(string ApplyNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_apply");
			stringBuilder.Append(" where ApplyNo=@ApplyNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = ApplyNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020B4 File Offset: 0x000002B4
		public bool Update(wpsl_apply model)
		{
			wpsl_goods_stock wpsl_goods_stock = new wpsl_goods_stock();
			int num = 0;
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction(IsolationLevel.Serializable);
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("update wpsl_apply set ");
					stringBuilder.Append("ColumnId=@ColumnId,");
					stringBuilder.Append("ColumnPath=@ColumnPath,");
					stringBuilder.Append("Title=@Title,");
					stringBuilder.Append("Reason=@Reason,");
					stringBuilder.Append("DeptId=@DeptId,");
					stringBuilder.Append("DeptPath=@DeptPath,");
					stringBuilder.Append("FlowId=@FlowId,");
					stringBuilder.Append("FlowCode=@FlowCode,");
					stringBuilder.Append("StatusCode=@StatusCode,");
					stringBuilder.Append("IsPrint=@IsPrint,");
					stringBuilder.Append("ApplyTime=@ApplyTime,");
					stringBuilder.Append("Applier=@Applier");
					stringBuilder.Append(" where ApplyNo=@ApplyNo ");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@Reason", SqlDbType.NVarChar, 2000),
						new SqlParameter("@DeptId", SqlDbType.Int, 4),
						new SqlParameter("@DeptPath", SqlDbType.NVarChar, 150),
						new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10),
						new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10),
						new SqlParameter("@IsPrint", SqlDbType.Bit, 1),
						new SqlParameter("@ApplyTime", SqlDbType.DateTime),
						new SqlParameter("@Applier", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50)
					};
					array[0].Value = model.ColumnId;
					array[1].Value = model.ColumnPath;
					array[2].Value = model.Title;
					array[3].Value = model.Reason;
					array[4].Value = model.DeptId;
					array[5].Value = model.DeptPath;
					array[6].Value = model.FlowId;
					array[7].Value = model.FlowCode;
					array[8].Value = model.StatusCode;
					array[9].Value = model.IsPrint;
					array[10].Value = model.ApplyTime;
					array[11].Value = model.Applier;
					array[12].Value = model.ApplyNo;
					wpsl_apply.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					Dictionary<string, int> minusSerialList = new Dictionary<string, int>();
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					string commandText = string.Concat(new object[]
					{
						"select * from wpsl_apply_goods where ApplyNo='",
						model.ApplyNo,
						"' and ColumnId=",
						model.ColumnId
					});
					sqlCommand.CommandText = commandText;
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
					DataSet dataSet = new DataSet();
					sqlDataAdapter.Fill(dataSet, "ds");
					foreach (object obj in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (!dictionary.ContainsKey(dataRow["SerialNo"].ToString()))
						{
							dictionary.Add(dataRow["SerialNo"].ToString(), int.Parse(dataRow["Num"].ToString()));
						}
						else
						{
							int? num2 = new int?(dictionary[dataRow["SerialNo"].ToString()]);
							num2 += int.Parse(dataRow["Num"].ToString());
							dictionary[dataRow["SerialNo"].ToString()] = num2.Value;
						}
					}
					stringBuilder.Clear();
					stringBuilder.Append("delete from wpsl_apply_goods where ColumnId=@ColumnId and ApplyNo=@ApplyNo");
					SqlParameter[] array2 = new SqlParameter[]
					{
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50)
					};
					array2[0].Value = model.ColumnId;
					array2[1].Value = model.ApplyNo;
					wpsl_apply.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0 && model.GoodsList.Count > 0)
					{
						foreach (wpsl_apply_goods wpsl_apply_goods in model.GoodsList)
						{
							stringBuilder.Clear();
							stringBuilder.Append("insert into wpsl_apply_goods(");
							stringBuilder.Append("Id,ApplyNo,ColumnId,ColumnPath,SerialNo,Num)");
							stringBuilder.Append(" values (");
							stringBuilder.Append("@Id,@ApplyNo,@ColumnId,@ColumnPath,@SerialNo,@Num)");
							SqlParameter[] array3 = new SqlParameter[]
							{
								new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50),
								new SqlParameter("@ColumnId", SqlDbType.Int, 4),
								new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
								new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
								new SqlParameter("@Num", SqlDbType.Int, 4)
							};
							array3[0].Value = Guid.NewGuid();
							array3[1].Value = model.ApplyNo;
							array3[2].Value = wpsl_apply_goods.ColumnId;
							array3[3].Value = wpsl_apply_goods.ColumnPath;
							array3[4].Value = wpsl_apply_goods.SerialNo;
							array3[5].Value = wpsl_apply_goods.Num;
							wpsl_apply.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
					}
					wpsl_goods_stock.PreDeliverStockNum(dictionary, minusSerialList, sqlCommand);
					sqlTransaction.Commit();
				}
				catch (SqlException ex)
				{
					sqlTransaction.Rollback();
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002830 File Offset: 0x00000A30
		public bool Delete(string ApplyNo)
		{
			int num = 0;
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction(IsolationLevel.Serializable);
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50)
					};
					array[0].Value = ApplyNo;
					stringBuilder.Append("delete from wpsl_check_records ");
					stringBuilder.Append(" where MapNo=@ApplyNo ");
					wpsl_apply.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					stringBuilder.Append("delete from wpsl_apply_records ");
					stringBuilder.Append(" where ApplyNo=@ApplyNo ");
					wpsl_apply.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					stringBuilder.Append("delete from wpsl_apply ");
					stringBuilder.Append(" where ApplyNo=@ApplyNo ");
					wpsl_apply.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					string commandText = "select * from wpsl_apply_goods where ApplyNo='" + ApplyNo + "'";
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					sqlCommand.CommandText = commandText;
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
					DataSet dataSet = new DataSet();
					sqlDataAdapter.Fill(dataSet, "ds");
					foreach (object obj in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (!dictionary.ContainsKey(dataRow["SerialNo"].ToString()))
						{
							dictionary.Add(dataRow["SerialNo"].ToString(), int.Parse(dataRow["Num"].ToString()));
						}
						else
						{
							int? num2 = new int?(dictionary[dataRow["SerialNo"].ToString()]);
							num2 += int.Parse(dataRow["Num"].ToString());
							dictionary[dataRow["SerialNo"].ToString()] = num2.Value;
						}
					}
					wpsl_goods_stock wpsl_goods_stock = new wpsl_goods_stock();
					wpsl_goods_stock.PreDeliverStockNum(dictionary, null, sqlCommand);
					stringBuilder.Append("delete from wpsl_apply_goods ");
					stringBuilder.Append(" where ApplyNo=@ApplyNo ");
					wpsl_apply.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					sqlTransaction.Commit();
				}
				catch (SqlException ex)
				{
					num = 0;
					sqlTransaction.Rollback();
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002BB0 File Offset: 0x00000DB0
		public bool DeleteList(string ApplyNolist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_apply ");
			stringBuilder.Append(" where ApplyNo in (" + ApplyNolist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002BFC File Offset: 0x00000DFC
		public wpsl_apply GetModel(string ApplyNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ApplyNo,ColumnId,ColumnPath,Title,Reason,DeptId,DeptPath,FlowId,FlowCode,StatusCode,IsPrint,ApplyTime,Applier from wpsl_apply ");
			stringBuilder.Append(" where ApplyNo=@ApplyNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = ApplyNo;
			new wpsl_apply();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002C98 File Offset: 0x00000E98
		public wpsl_apply DataRowToModel(DataRow row)
		{
			wpsl_apply wpsl_apply = new wpsl_apply();
			if (row != null)
			{
				if (row["ApplyNo"] != null)
				{
					wpsl_apply.ApplyNo = row["ApplyNo"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_apply.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_apply.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Title"] != null)
				{
					wpsl_apply.Title = row["Title"].ToString();
				}
				if (row["Reason"] != null)
				{
					wpsl_apply.Reason = row["Reason"].ToString();
				}
				if (row["DeptId"] != null && row["DeptId"].ToString() != "")
				{
					wpsl_apply.DeptId = new int?(int.Parse(row["DeptId"].ToString()));
				}
				if (row["DeptPath"] != null)
				{
					wpsl_apply.DeptPath = row["DeptPath"].ToString();
				}
				if (row["FlowId"] != null && row["FlowId"].ToString() != "")
				{
					wpsl_apply.FlowId = new Guid(row["FlowId"].ToString());
				}
				if (row["FlowCode"] != null)
				{
					wpsl_apply.FlowCode = row["FlowCode"].ToString();
				}
				if (row["StatusCode"] != null)
				{
					wpsl_apply.StatusCode = row["StatusCode"].ToString();
				}
				if (row["IsPrint"] != null && row["IsPrint"].ToString() != "")
				{
					if (row["IsPrint"].ToString() == "1" || row["IsPrint"].ToString().ToLower() == "true")
					{
						wpsl_apply.IsPrint = true;
					}
					else
					{
						wpsl_apply.IsPrint = false;
					}
				}
				if (row["ApplyTime"] != null && row["ApplyTime"].ToString() != "")
				{
					wpsl_apply.ApplyTime = new DateTime?(DateTime.Parse(row["ApplyTime"].ToString()));
				}
				if (row["Applier"] != null && row["Applier"].ToString() != "")
				{
					wpsl_apply.Applier = new Guid(row["Applier"].ToString());
				}
			}
			return wpsl_apply;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002F80 File Offset: 0x00001180
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ApplyNo,ColumnId,ColumnPath,Title,Reason,DeptId,DeptPath,FlowId,FlowCode,StatusCode,IsPrint,ApplyTime,Applier ");
			stringBuilder.Append(" FROM wpsl_apply ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002FDC File Offset: 0x000011DC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ApplyNo,ColumnId,ColumnPath,Title,Reason,DeptId,DeptPath,FlowId,FlowCode,StatusCode,IsPrint,ApplyTime,Applier ");
			stringBuilder.Append(" FROM wpsl_apply ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00003074 File Offset: 0x00001274
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_apply ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000030D0 File Offset: 0x000012D0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ApplyNo desc");
			}
			stringBuilder.Append(")AS Row, T.*  from wpsl_apply T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00003184 File Offset: 0x00001384
		private static void PrepareCommand(SqlCommand cmd, SqlConnection conn, SqlTransaction trans, string cmdText, SqlParameter[] cmdParms)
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
			cmd.CommandType = CommandType.Text;
			if (cmdParms != null)
			{
				foreach (SqlParameter sqlParameter in cmdParms)
				{
					if ((sqlParameter.Direction == ParameterDirection.InputOutput || sqlParameter.Direction == ParameterDirection.Input) && sqlParameter.Value == null)
					{
						sqlParameter.Value = DBNull.Value;
					}
					cmd.Parameters.Add(sqlParameter);
				}
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000320C File Offset: 0x0000140C
		public DataSet GetList(string filename, string tabname, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  " + filename);
			stringBuilder.Append(" FROM  " + tabname);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00003274 File Offset: 0x00001474
		public bool Add(wpsl_apply model)
		{
			int num = 0;
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction(IsolationLevel.Serializable);
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					string text = "SL" + DateTime.Now.ToString("yyyyMMdd");
					stringBuilder.Append("SELECT max(ApplyNo) FROM dbo.wpsl_apply WHERE ApplyTime BETWEEN @BeginTime AND @EndTime");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@BeginTime", SqlDbType.DateTime),
						new SqlParameter("@EndTime", SqlDbType.DateTime)
					};
					array[0].Value = DateTime.Now.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59");
					array[1].Value = DateTime.Now.ToString("yyyy-MM-dd 23:59:59");
					wpsl_apply.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					object obj = sqlCommand.ExecuteScalar();
					sqlCommand.Parameters.Clear();
					int num2 = 0;
					if (obj != null)
					{
						string text2 = obj.ToString();
						if (text2.Length > 4)
						{
							num2 = int.Parse(text2.Substring(text2.Length - 4));
						}
					}
					num2++;
					text += string.Format("{0:d4}", num2);
					model.ApplyNo = text;
					stringBuilder.Clear();
					stringBuilder.Append("insert into wpsl_apply(");
					stringBuilder.Append("ApplyNo,ColumnId,ColumnPath,Title,Reason,DeptId,DeptPath,FlowId,FlowCode,StatusCode,IsPrint,ApplyTime,Applier)");
					stringBuilder.Append(" values (");
					stringBuilder.Append("@ApplyNo,@ColumnId,@ColumnPath,@Title,@Reason,@DeptId,@DeptPath,@FlowId,@FlowCode,@StatusCode,@IsPrint,@ApplyTime,@Applier)");
					SqlParameter[] array2 = new SqlParameter[]
					{
						new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50),
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@Reason", SqlDbType.NVarChar, 2000),
						new SqlParameter("@DeptId", SqlDbType.Int, 4),
						new SqlParameter("@DeptPath", SqlDbType.NVarChar, 150),
						new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10),
						new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10),
						new SqlParameter("@IsPrint", SqlDbType.Bit, 1),
						new SqlParameter("@ApplyTime", SqlDbType.DateTime),
						new SqlParameter("@Applier", SqlDbType.UniqueIdentifier, 16)
					};
					array2[0].Value = model.ApplyNo;
					array2[1].Value = model.ColumnId;
					array2[2].Value = model.ColumnPath;
					array2[3].Value = model.Title;
					array2[4].Value = model.Reason;
					array2[5].Value = model.DeptId;
					array2[6].Value = model.DeptPath;
					array2[7].Value = model.FlowId;
					array2[8].Value = model.FlowCode;
					array2[9].Value = model.StatusCode;
					array2[10].Value = model.IsPrint;
					array2[11].Value = model.ApplyTime;
					array2[12].Value = model.Applier;
					wpsl_apply.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					if (num > 0 && model.GoodsList.Count > 0)
					{
						foreach (wpsl_apply_goods wpsl_apply_goods in model.GoodsList)
						{
							stringBuilder.Clear();
							stringBuilder.Append("insert into wpsl_apply_goods(");
							stringBuilder.Append("Id,ApplyNo,ColumnId,ColumnPath,SerialNo,Num)");
							stringBuilder.Append(" values (");
							stringBuilder.Append("@Id,@ApplyNo,@ColumnId,@ColumnPath,@SerialNo,@Num)");
							SqlParameter[] array3 = new SqlParameter[]
							{
								new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50),
								new SqlParameter("@ColumnId", SqlDbType.Int, 4),
								new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
								new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
								new SqlParameter("@Num", SqlDbType.Int, 4)
							};
							array3[0].Value = Guid.NewGuid();
							array3[1].Value = model.ApplyNo;
							array3[2].Value = wpsl_apply_goods.ColumnId;
							array3[3].Value = wpsl_apply_goods.ColumnPath;
							array3[4].Value = wpsl_apply_goods.SerialNo;
							array3[5].Value = wpsl_apply_goods.Num;
							wpsl_apply.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
							if (!dictionary.ContainsKey(wpsl_apply_goods.SerialNo))
							{
								dictionary.Add(wpsl_apply_goods.SerialNo, wpsl_apply_goods.Num.Value);
							}
							else
							{
								int? num3 = new int?(dictionary[wpsl_apply_goods.SerialNo]);
								num3 += wpsl_apply_goods.Num.Value;
								dictionary[wpsl_apply_goods.SerialNo] = num3.Value;
							}
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
						wpsl_goods_stock wpsl_goods_stock = new wpsl_goods_stock();
						wpsl_goods_stock.PreDeliverStockNum(null, dictionary, sqlCommand);
					}
					sqlTransaction.Commit();
				}
				catch (SqlException ex)
				{
					sqlTransaction.Rollback();
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num > 0;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00003900 File Offset: 0x00001B00
		public bool UpdateApply(wpsl_apply model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_apply set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("Reason=@Reason,");
			stringBuilder.Append("DeptId=@DeptId,");
			stringBuilder.Append("DeptPath=@DeptPath,");
			stringBuilder.Append("FlowId=@FlowId,");
			stringBuilder.Append("FlowCode=@FlowCode,");
			stringBuilder.Append("StatusCode=@StatusCode,");
			stringBuilder.Append("IsPrint=@IsPrint,");
			stringBuilder.Append("ApplyTime=@ApplyTime,");
			stringBuilder.Append("Applier=@Applier");
			stringBuilder.Append(" where ApplyNo=@ApplyNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Title", SqlDbType.NVarChar, 200),
				new SqlParameter("@Reason", SqlDbType.NVarChar, 2000),
				new SqlParameter("@DeptId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 150),
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsPrint", SqlDbType.Bit, 1),
				new SqlParameter("@ApplyTime", SqlDbType.DateTime),
				new SqlParameter("@Applier", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Title;
			array[3].Value = model.Reason;
			array[4].Value = model.DeptId;
			array[5].Value = model.DeptPath;
			array[6].Value = model.FlowId;
			array[7].Value = model.FlowCode;
			array[8].Value = model.StatusCode;
			array[9].Value = model.IsPrint;
			array[10].Value = model.ApplyTime;
			array[11].Value = model.Applier;
			array[12].Value = model.ApplyNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
