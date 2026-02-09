using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x02000008 RID: 8
	public class wpsl_entry
	{
		// Token: 0x0600005B RID: 91 RVA: 0x00006E54 File Offset: 0x00005054
		public bool Exists(string EntryNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_entry");
			stringBuilder.Append(" where EntryNo=@EntryNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EntryNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = EntryNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00006EB0 File Offset: 0x000050B0
		public bool Add(wpsl_entry model)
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
					string text = "RK" + DateTime.Now.ToString("yyyyMMdd");
					stringBuilder.Append("SELECT max(EntryNo) FROM wpsl_entry WHERE EntryTime BETWEEN @BeginTime AND @EndTime");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@BeginTime", SqlDbType.DateTime),
						new SqlParameter("@EndTime", SqlDbType.DateTime)
					};
					array[0].Value = DateTime.Now.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59");
					array[1].Value = DateTime.Now.ToString("yyyy-MM-dd 23:59:59");
					wpsl_entry.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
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
					model.EntryNo = text;
					stringBuilder.Clear();
					stringBuilder.Append("insert into wpsl_entry(");
					stringBuilder.Append("EntryNo,PurchaseNos,TotalPrice,EntryTime,EntryUser,IsPrint,ColumnId,ColumnPath)");
					stringBuilder.Append(" values (");
					stringBuilder.Append("@EntryNo,@PurchaseNos,@TotalPrice,@EntryTime,@EntryUser,@IsPrint,@ColumnId,@ColumnPath)");
					SqlParameter[] array2 = new SqlParameter[]
					{
						new SqlParameter("@EntryNo", SqlDbType.NVarChar, 50),
						new SqlParameter("@PurchaseNos", SqlDbType.NVarChar, -1),
						new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
						new SqlParameter("@EntryTime", SqlDbType.DateTime),
						new SqlParameter("@EntryUser", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@IsPrint", SqlDbType.Bit, 1),
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
					};
					array2[0].Value = model.EntryNo;
					array2[1].Value = model.PurchaseNos;
					array2[2].Value = model.TotalPrice;
					array2[3].Value = model.EntryTime;
					array2[4].Value = model.EntryUser;
					array2[5].Value = model.IsPrint;
					array2[6].Value = model.ColumnId;
					array2[7].Value = model.ColumnPath;
					wpsl_entry.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						foreach (wpsl_entry_detail wpsl_entry_detail in model.GoodsList)
						{
							stringBuilder.Clear();
							stringBuilder = new StringBuilder();
							stringBuilder.Append("insert into wpsl_entry_detail(");
							stringBuilder.Append("Id,EntryNo,SerialNo,Num,Price,TotalPrice,ColumnId,ColumnPath)");
							stringBuilder.Append(" values (");
							stringBuilder.Append("@Id,@EntryNo,@SerialNo,@Num,@Price,@TotalPrice,@ColumnId,@ColumnPath)");
							SqlParameter[] array3 = new SqlParameter[]
							{
								new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@EntryNo", SqlDbType.NVarChar, 50),
								new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
								new SqlParameter("@Num", SqlDbType.Int, 4),
								new SqlParameter("@Price", SqlDbType.Decimal, 5),
								new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
								new SqlParameter("@ColumnId", SqlDbType.Int, 4),
								new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
							};
							array3[0].Value = Guid.NewGuid();
							array3[1].Value = model.EntryNo;
							array3[2].Value = wpsl_entry_detail.SerialNo;
							array3[3].Value = wpsl_entry_detail.Num;
							array3[4].Value = wpsl_entry_detail.Price;
							array3[5].Value = wpsl_entry_detail.TotalPrice;
							array3[6].Value = wpsl_entry_detail.ColumnId;
							array3[7].Value = wpsl_entry_detail.ColumnPath;
							wpsl_entry.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
							stringBuilder.Clear();
							stringBuilder = new StringBuilder();
							stringBuilder.Append("update wpsl_goods_stock set ");
							stringBuilder.Append("StockNum+=@StockNum,");
							stringBuilder.Append("PreDeliverStockNum+=@PreDeliverStockNum");
							stringBuilder.Append(" where SerialNo=@SerialNo");
							SqlParameter[] array4 = new SqlParameter[]
							{
								new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
								new SqlParameter("@StockNum", SqlDbType.Int, 4),
								new SqlParameter("@PreDeliverStockNum", SqlDbType.Int, 4)
							};
							array4[0].Value = wpsl_entry_detail.SerialNo;
							array4[1].Value = wpsl_entry_detail.Num;
							array4[2].Value = wpsl_entry_detail.Num;
							wpsl_entry.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array4);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
						if (!string.IsNullOrEmpty(model.PurchaseNos))
						{
							stringBuilder.Clear();
							stringBuilder = new StringBuilder();
							stringBuilder.Append("update wpsl_purchase set ");
							stringBuilder.Append("StatusCode=@StatusCode");
							stringBuilder.Append(" where PurchaseNo in('" + model.PurchaseNos.Replace(",", "','") + "') ");
							SqlParameter[] array5 = new SqlParameter[]
							{
								new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10)
							};
							array5[0].Value = 4.ToString();
							wpsl_entry.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array5);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
							foreach (string value in model.PurchaseNos.Split(new char[]
							{
								','
							}, StringSplitOptions.RemoveEmptyEntries))
							{
								stringBuilder.Clear();
								stringBuilder = new StringBuilder();
								stringBuilder.Append("insert into wpsl_purchase_records(");
								stringBuilder.Append("Id,PurchaseNo,ColumnId,ColumnPath,FlowId,FlowCode,StatusCode,Modifier,ModifTime)");
								stringBuilder.Append("values (");
								stringBuilder.Append("@Id,@PurchaseNo,@ColumnId,@ColumnPath,@FlowId,@FlowCode,@StatusCode,@Modifier,@ModifTime)");
								SqlParameter[] array7 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10),
									new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10),
									new SqlParameter("@Modifier", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ModifTime", SqlDbType.DateTime)
								};
								array7[0].Value = Guid.NewGuid();
								array7[1].Value = value;
								array7[2].Value = model.ColumnId;
								array7[3].Value = model.ColumnPath;
								array7[4].Value = DBNull.Value;
								array7[5].Value = "";
								array7[6].Value = 7.ToString();
								array7[7].Value = model.EntryUser;
								array7[8].Value = DateTime.Now;
								wpsl_entry.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array7);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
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

		// Token: 0x0600005D RID: 93 RVA: 0x00007790 File Offset: 0x00005990
		public bool Update(wpsl_entry model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_entry set ");
			stringBuilder.Append("PurchaseNos=@PurchaseNos,");
			stringBuilder.Append("TotalPrice=@TotalPrice,");
			stringBuilder.Append("EntryTime=@EntryTime,");
			stringBuilder.Append("EntryUser=@EntryUser,");
			stringBuilder.Append("IsPrint=@IsPrint,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where EntryNo=@EntryNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PurchaseNos", SqlDbType.NVarChar, -1),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@EntryTime", SqlDbType.DateTime),
				new SqlParameter("@EntryUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPrint", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@EntryNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.PurchaseNos;
			array[1].Value = model.TotalPrice;
			array[2].Value = model.EntryTime;
			array[3].Value = model.EntryUser;
			array[4].Value = model.IsPrint;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.EntryNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00007938 File Offset: 0x00005B38
		public bool Delete(string EntryNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_entry ");
			stringBuilder.Append(" where EntryNo=@EntryNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EntryNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = EntryNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000799C File Offset: 0x00005B9C
		public bool DeleteList(string EntryNolist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_entry ");
			stringBuilder.Append(" where EntryNo in (" + EntryNolist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000079E8 File Offset: 0x00005BE8
		public wpsl_entry GetModel(string EntryNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 EntryNo,PurchaseNos,TotalPrice,EntryTime,EntryUser,IsPrint,ColumnId,ColumnPath from wpsl_entry ");
			stringBuilder.Append(" where EntryNo=@EntryNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EntryNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = EntryNo;
			new wpsl_entry();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00007A84 File Offset: 0x00005C84
		public wpsl_entry DataRowToModel(DataRow row)
		{
			wpsl_entry wpsl_entry = new wpsl_entry();
			if (row != null)
			{
				if (row["EntryNo"] != null)
				{
					wpsl_entry.EntryNo = row["EntryNo"].ToString();
				}
				if (row["PurchaseNos"] != null)
				{
					wpsl_entry.PurchaseNos = row["PurchaseNos"].ToString();
				}
				if (row["TotalPrice"] != null && row["TotalPrice"].ToString() != "")
				{
					wpsl_entry.TotalPrice = new decimal?(decimal.Parse(row["TotalPrice"].ToString()));
				}
				if (row["EntryTime"] != null && row["EntryTime"].ToString() != "")
				{
					wpsl_entry.EntryTime = new DateTime?(DateTime.Parse(row["EntryTime"].ToString()));
				}
				if (row["EntryUser"] != null && row["EntryUser"].ToString() != "")
				{
					wpsl_entry.EntryUser = new Guid(row["EntryUser"].ToString());
				}
				if (row["IsPrint"] != null && row["IsPrint"].ToString() != "")
				{
					if (row["IsPrint"].ToString() == "1" || row["IsPrint"].ToString().ToLower() == "true")
					{
						wpsl_entry.IsPrint = true;
					}
					else
					{
						wpsl_entry.IsPrint = false;
					}
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_entry.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_entry.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return wpsl_entry;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00007C98 File Offset: 0x00005E98
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select EntryNo,PurchaseNos,TotalPrice,EntryTime,EntryUser,IsPrint,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wpsl_entry ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00007CF4 File Offset: 0x00005EF4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" EntryNo,PurchaseNos,TotalPrice,EntryTime,EntryUser,IsPrint,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wpsl_entry ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00007D8C File Offset: 0x00005F8C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_entry ");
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

		// Token: 0x06000065 RID: 101 RVA: 0x00007DE8 File Offset: 0x00005FE8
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
				stringBuilder.Append("order by T.EntryNo desc");
			}
			stringBuilder.Append(")AS Row, T.*  from wpsl_entry T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00007E9C File Offset: 0x0000609C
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

		// Token: 0x06000067 RID: 103 RVA: 0x00007F24 File Offset: 0x00006124
		public wpsl_entry GetModelBySGNo(string PurchaseNos, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 EntryNo,PurchaseNos,TotalPrice,EntryTime,EntryUser,IsPrint,ColumnId,ColumnPath from wpsl_entry ");
			stringBuilder.Append(" where (CHARINDEX(@PurchaseNos, PurchaseNos)>0) and  ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PurchaseNos", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = PurchaseNos;
			array[1].Value = ColumnId;
			new wpsl_entry();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
