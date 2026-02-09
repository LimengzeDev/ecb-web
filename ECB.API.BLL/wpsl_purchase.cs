using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200008A RID: 138
	public class wpsl_purchase
	{
		// Token: 0x060008F5 RID: 2293 RVA: 0x00095F28 File Offset: 0x00094128
		public bool Exists(string PurchaseNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_purchase");
			stringBuilder.Append(" where PurchaseNo=@PurchaseNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = PurchaseNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00095F8C File Offset: 0x0009418C
		public bool Add(wpsl_purchase model)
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
					string text = "SG" + DateTime.Now.ToString("yyyyMMdd");
					stringBuilder.Append("SELECT max(PurchaseNo) FROM dbo.wpsl_purchase WHERE CreateTime BETWEEN @BeginTime AND @EndTime");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@BeginTime", SqlDbType.DateTime),
						new SqlParameter("@EndTime", SqlDbType.DateTime)
					};
					array[0].Value = DateTime.Now.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59");
					array[1].Value = DateTime.Now.ToString("yyyy-MM-dd 23:59:59");
					wpsl_purchase.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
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
					model.PurchaseNo = text;
					stringBuilder.Clear();
					stringBuilder.Append("insert into wpsl_purchase(");
					stringBuilder.Append("PurchaseNo,ColumnId,ColumnPath,Title,Reason,TotalPrice,FlowId,FlowCode,StatusCode,IsPrint,CreateTime,Creator,Purchaser,EstimateTotalPrice)");
					stringBuilder.Append(" values (");
					stringBuilder.Append("@PurchaseNo,@ColumnId,@ColumnPath,@Title,@Reason,@TotalPrice,@FlowId,@FlowCode,@StatusCode,@IsPrint,@CreateTime,@Creator,@Purchaser,@EstimateTotalPrice)");
					SqlParameter[] array2 = new SqlParameter[]
					{
						new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50),
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@Reason", SqlDbType.NVarChar, 2000),
						new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
						new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10),
						new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10),
						new SqlParameter("@IsPrint", SqlDbType.Bit, 1),
						new SqlParameter("@CreateTime", SqlDbType.DateTime),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@Purchaser", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@EstimateTotalPrice", SqlDbType.Decimal, 9)
					};
					array2[0].Value = model.PurchaseNo;
					array2[1].Value = model.ColumnId;
					array2[2].Value = model.ColumnPath;
					array2[3].Value = model.Title;
					array2[4].Value = model.Reason;
					array2[5].Value = model.TotalPrice;
					array2[6].Value = model.FlowId;
					array2[7].Value = model.FlowCode;
					array2[8].Value = model.StatusCode;
					array2[9].Value = model.IsPrint;
					array2[10].Value = model.CreateTime;
					array2[11].Value = model.Creator;
					array2[12].Value = model.Purchaser;
					array2[13].Value = model.EstimateTotalPrice;
					wpsl_purchase.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0 && model.GoodsList.Count > 0)
					{
						foreach (wpsl_purchase_detail wpsl_purchase_detail in model.GoodsList)
						{
							stringBuilder.Clear();
							stringBuilder.Append("insert into wpsl_purchase_detail(");
							stringBuilder.Append("Id,PurchaseNo,ColumnId,ColumnPath,SerialNo,Num,Price,TotalPrice,EstimatePrice,EstimateTotalPrice)");
							stringBuilder.Append(" values (");
							stringBuilder.Append("@Id,@PurchaseNo,@ColumnId,@ColumnPath,@SerialNo,@Num,@Price,@TotalPrice,@EstimatePrice,@EstimateTotalPrice)");
							SqlParameter[] array3 = new SqlParameter[]
							{
								new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50),
								new SqlParameter("@ColumnId", SqlDbType.Int, 4),
								new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
								new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
								new SqlParameter("@Num", SqlDbType.Int, 4),
								new SqlParameter("@Price", SqlDbType.Decimal, 5),
								new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
								new SqlParameter("@EstimatePrice", SqlDbType.Decimal, 5),
								new SqlParameter("@EstimateTotalPrice", SqlDbType.Decimal, 9)
							};
							array3[0].Value = Guid.NewGuid();
							array3[1].Value = model.PurchaseNo;
							array3[2].Value = wpsl_purchase_detail.ColumnId;
							array3[3].Value = wpsl_purchase_detail.ColumnPath;
							array3[4].Value = wpsl_purchase_detail.SerialNo;
							array3[5].Value = wpsl_purchase_detail.Num;
							array3[6].Value = wpsl_purchase_detail.Price;
							array3[7].Value = wpsl_purchase_detail.TotalPrice;
							array3[8].Value = wpsl_purchase_detail.EstimatePrice;
							array3[9].Value = wpsl_purchase_detail.EstimateTotalPrice;
							wpsl_purchase.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
					}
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

		// Token: 0x060008F7 RID: 2295 RVA: 0x000966A8 File Offset: 0x000948A8
		public bool Update(wpsl_purchase model)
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
					stringBuilder.Append("update wpsl_purchase set ");
					stringBuilder.Append("ColumnId=@ColumnId,");
					stringBuilder.Append("ColumnPath=@ColumnPath,");
					stringBuilder.Append("Title=@Title,");
					stringBuilder.Append("Reason=@Reason,");
					stringBuilder.Append("TotalPrice=@TotalPrice,");
					stringBuilder.Append("FlowId=@FlowId,");
					stringBuilder.Append("FlowCode=@FlowCode,");
					stringBuilder.Append("StatusCode=@StatusCode,");
					stringBuilder.Append("IsPrint=@IsPrint,");
					stringBuilder.Append("CreateTime=@CreateTime,");
					stringBuilder.Append("Creator=@Creator,");
					stringBuilder.Append("Purchaser=@Purchaser,");
					stringBuilder.Append("EstimateTotalPrice=@EstimateTotalPrice");
					stringBuilder.Append(" where PurchaseNo=@PurchaseNo ");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@Reason", SqlDbType.NVarChar, 2000),
						new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
						new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10),
						new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10),
						new SqlParameter("@IsPrint", SqlDbType.Bit, 1),
						new SqlParameter("@CreateTime", SqlDbType.DateTime),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@Purchaser", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@EstimateTotalPrice", SqlDbType.Decimal, 9),
						new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50)
					};
					array[0].Value = model.ColumnId;
					array[1].Value = model.ColumnPath;
					array[2].Value = model.Title;
					array[3].Value = model.Reason;
					array[4].Value = model.TotalPrice;
					array[5].Value = model.FlowId;
					array[6].Value = model.FlowCode;
					array[7].Value = model.StatusCode;
					array[8].Value = model.IsPrint;
					array[9].Value = model.CreateTime;
					array[10].Value = model.Creator;
					array[11].Value = model.Purchaser;
					array[12].Value = model.EstimateTotalPrice;
					array[13].Value = model.PurchaseNo;
					wpsl_purchase.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					stringBuilder.Clear();
					stringBuilder.Append("delete from wpsl_purchase_detail where ColumnId=@ColumnId and PurchaseNo=@PurchaseNo");
					SqlParameter[] array2 = new SqlParameter[]
					{
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50)
					};
					array2[0].Value = model.ColumnId;
					array2[1].Value = model.PurchaseNo;
					wpsl_purchase.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0 && model.GoodsList.Count > 0)
					{
						foreach (wpsl_purchase_detail wpsl_purchase_detail in model.GoodsList)
						{
							stringBuilder.Clear();
							stringBuilder.Append("insert into wpsl_purchase_detail(");
							stringBuilder.Append("Id,PurchaseNo,ColumnId,ColumnPath,SerialNo,Num,Price,TotalPrice,EstimatePrice,EstimateTotalPrice)");
							stringBuilder.Append(" values (");
							stringBuilder.Append("@Id,@PurchaseNo,@ColumnId,@ColumnPath,@SerialNo,@Num,@Price,@TotalPrice,@EstimatePrice,@EstimateTotalPrice)");
							SqlParameter[] array3 = new SqlParameter[]
							{
								new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50),
								new SqlParameter("@ColumnId", SqlDbType.Int, 4),
								new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
								new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
								new SqlParameter("@Num", SqlDbType.Int, 4),
								new SqlParameter("@Price", SqlDbType.Decimal, 5),
								new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
								new SqlParameter("@EstimatePrice", SqlDbType.Decimal, 5),
								new SqlParameter("@EstimateTotalPrice", SqlDbType.Decimal, 9)
							};
							array3[0].Value = Guid.NewGuid();
							array3[1].Value = model.PurchaseNo;
							array3[2].Value = wpsl_purchase_detail.ColumnId;
							array3[3].Value = wpsl_purchase_detail.ColumnPath;
							array3[4].Value = wpsl_purchase_detail.SerialNo;
							array3[5].Value = wpsl_purchase_detail.Num;
							array3[6].Value = wpsl_purchase_detail.Price;
							array3[7].Value = wpsl_purchase_detail.TotalPrice;
							array3[8].Value = wpsl_purchase_detail.EstimatePrice;
							array3[9].Value = wpsl_purchase_detail.EstimateTotalPrice;
							wpsl_purchase.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
					}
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

		// Token: 0x060008F8 RID: 2296 RVA: 0x00096DA0 File Offset: 0x00094FA0
		public bool UpdatePurchase(wpsl_purchase model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_purchase set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("Reason=@Reason,");
			stringBuilder.Append("TotalPrice=@TotalPrice,");
			stringBuilder.Append("FlowId=@FlowId,");
			stringBuilder.Append("FlowCode=@FlowCode,");
			stringBuilder.Append("StatusCode=@StatusCode,");
			stringBuilder.Append("IsPrint=@IsPrint,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("Purchaser=@Purchaser,");
			stringBuilder.Append("PurchaserPhone=@PurchaserPhone,");
			stringBuilder.Append("PurchaseTime=@PurchaseTime,");
			stringBuilder.Append("EstimateTotalPrice=@EstimateTotalPrice");
			stringBuilder.Append(" where PurchaseNo=@PurchaseNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Title", SqlDbType.NVarChar, 200),
				new SqlParameter("@Reason", SqlDbType.NVarChar, 2000),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsPrint", SqlDbType.Bit, 1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Purchaser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PurchaserPhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@PurchaseTime", SqlDbType.DateTime),
				new SqlParameter("@EstimateTotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Title;
			array[3].Value = model.Reason;
			array[4].Value = model.TotalPrice;
			array[5].Value = model.FlowId;
			array[6].Value = model.FlowCode;
			array[7].Value = model.StatusCode;
			array[8].Value = model.IsPrint;
			array[9].Value = model.CreateTime;
			array[10].Value = model.Creator;
			array[11].Value = model.Purchaser;
			array[12].Value = model.PurchaserPhone;
			array[13].Value = model.PurchaseTime;
			array[14].Value = model.EstimateTotalPrice;
			array[15].Value = model.PurchaseNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x000970FC File Offset: 0x000952FC
		public bool Delete(string PurchaseNo)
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
						new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50)
					};
					array[0].Value = PurchaseNo;
					stringBuilder.Append("delete from wpsl_check_records ");
					stringBuilder.Append(" where MapNo=@PurchaseNo ");
					wpsl_purchase.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					stringBuilder.Append("delete from wpsl_purchase_records ");
					stringBuilder.Append(" where PurchaseNo=@PurchaseNo ");
					wpsl_purchase.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					stringBuilder.Append("delete from wpsl_purchase_detail ");
					stringBuilder.Append(" where PurchaseNo=@PurchaseNo ");
					wpsl_purchase.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					stringBuilder.Append("delete from wpsl_purchase ");
					stringBuilder.Append(" where PurchaseNo=@PurchaseNo ");
					wpsl_purchase.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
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

		// Token: 0x060008FA RID: 2298 RVA: 0x00097330 File Offset: 0x00095530
		public bool DeleteList(string PurchaseNolist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_purchase ");
			stringBuilder.Append(" where PurchaseNo in (" + PurchaseNolist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0009738C File Offset: 0x0009558C
		public wpsl_purchase GetModel(string PurchaseNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from wpsl_purchase ");
			stringBuilder.Append(" where PurchaseNo=@PurchaseNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = PurchaseNo;
			wpsl_purchase wpsl_purchase = new wpsl_purchase();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_purchase result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x00097440 File Offset: 0x00095640
		public wpsl_purchase DataRowToModel(DataRow row)
		{
			wpsl_purchase wpsl_purchase = new wpsl_purchase();
			if (row != null)
			{
				if (row["PurchaseNo"] != null)
				{
					wpsl_purchase.PurchaseNo = row["PurchaseNo"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_purchase.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_purchase.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Title"] != null)
				{
					wpsl_purchase.Title = row["Title"].ToString();
				}
				if (row["Reason"] != null)
				{
					wpsl_purchase.Reason = row["Reason"].ToString();
				}
				if (row["TotalPrice"] != null && row["TotalPrice"].ToString() != "")
				{
					wpsl_purchase.TotalPrice = new decimal?(decimal.Parse(row["TotalPrice"].ToString()));
				}
				if (row["FlowId"] != null && row["FlowId"].ToString() != "")
				{
					wpsl_purchase.FlowId = new Guid(row["FlowId"].ToString());
				}
				if (row["FlowCode"] != null)
				{
					wpsl_purchase.FlowCode = row["FlowCode"].ToString();
				}
				if (row["StatusCode"] != null)
				{
					wpsl_purchase.StatusCode = row["StatusCode"].ToString();
				}
				if (row["IsPrint"] != null && row["IsPrint"].ToString() != "")
				{
					if (row["IsPrint"].ToString() == "1" || row["IsPrint"].ToString().ToLower() == "true")
					{
						wpsl_purchase.IsPrint = true;
					}
					else
					{
						wpsl_purchase.IsPrint = false;
					}
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					wpsl_purchase.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					wpsl_purchase.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["Purchaser"] != null && row["Purchaser"].ToString() != "")
				{
					wpsl_purchase.Purchaser = new Guid(row["Purchaser"].ToString());
				}
				if (row["PurchaserPhone"] != null)
				{
					wpsl_purchase.PurchaserPhone = row["PurchaserPhone"].ToString();
				}
				if (row["PurchaseTime"] != null && row["PurchaseTime"].ToString() != "")
				{
					wpsl_purchase.PurchaseTime = new DateTime?(DateTime.Parse(row["PurchaseTime"].ToString()));
				}
				if (row["EstimateTotalPrice"] != null && row["EstimateTotalPrice"].ToString() != "")
				{
					wpsl_purchase.EstimateTotalPrice = new decimal?(decimal.Parse(row["EstimateTotalPrice"].ToString()));
				}
			}
			return wpsl_purchase;
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x000978BC File Offset: 0x00095ABC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM wpsl_purchase ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x00097924 File Offset: 0x00095B24
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM wpsl_purchase ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x000979D0 File Offset: 0x00095BD0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_purchase ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00097A44 File Offset: 0x00095C44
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
				stringBuilder.Append("order by T.PurchaseNo desc");
			}
			stringBuilder.Append(")AS Row, T.*  from wpsl_purchase T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00097B08 File Offset: 0x00095D08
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
	}
}
