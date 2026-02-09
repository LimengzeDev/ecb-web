using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x0200000F RID: 15
	public class wpsl_goods_stock
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x0000C304 File Offset: 0x0000A504
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_goods_stock");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000C364 File Offset: 0x0000A564
		public bool Add(wpsl_goods_stock model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_goods_stock(");
			stringBuilder.Append("Id,SerialNo,ColumnId,ColumnPath,StockNum,PreDeliverStockNum)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@SerialNo,@ColumnId,@ColumnPath,@StockNum,@PreDeliverStockNum)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@StockNum", SqlDbType.Int, 4),
				new SqlParameter("@PreDeliverStockNum", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SerialNo;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.StockNum;
			array[5].Value = model.PreDeliverStockNum;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000C490 File Offset: 0x0000A690
		public bool Update(wpsl_goods_stock model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_goods_stock set ");
			stringBuilder.Append("SerialNo=@SerialNo,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("StockNum=@StockNum,");
			stringBuilder.Append("PreDeliverStockNum=@PreDeliverStockNum");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@StockNum", SqlDbType.Int, 4),
				new SqlParameter("@PreDeliverStockNum", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.SerialNo;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.StockNum;
			array[4].Value = model.PreDeliverStockNum;
			array[5].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000C5E0 File Offset: 0x0000A7E0
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_goods_stock ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000C648 File Offset: 0x0000A848
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_goods_stock ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000C694 File Offset: 0x0000A894
		public wpsl_goods_stock GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,SerialNo,ColumnId,ColumnPath,StockNum,PreDeliverStockNum from wpsl_goods_stock ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new wpsl_goods_stock();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000C734 File Offset: 0x0000A934
		public wpsl_goods_stock DataRowToModel(DataRow row)
		{
			wpsl_goods_stock wpsl_goods_stock = new wpsl_goods_stock();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wpsl_goods_stock.Id = new Guid(row["Id"].ToString());
				}
				if (row["SerialNo"] != null)
				{
					wpsl_goods_stock.SerialNo = row["SerialNo"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_goods_stock.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_goods_stock.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["StockNum"] != null && row["StockNum"].ToString() != "")
				{
					wpsl_goods_stock.StockNum = new int?(int.Parse(row["StockNum"].ToString()));
				}
				if (row["PreDeliverStockNum"] != null && row["PreDeliverStockNum"].ToString() != "")
				{
					wpsl_goods_stock.PreDeliverStockNum = new int?(int.Parse(row["PreDeliverStockNum"].ToString()));
				}
			}
			return wpsl_goods_stock;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000C8B4 File Offset: 0x0000AAB4
		public DataSet GetList(string strWhere, string filed = "*")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select " + filed);
			stringBuilder.Append(" FROM wpsl_goods_stock ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000C918 File Offset: 0x0000AB18
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,SerialNo,ColumnId,ColumnPath,StockNum,PreDeliverStockNum ");
			stringBuilder.Append(" FROM wpsl_goods_stock ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000C9B0 File Offset: 0x0000ABB0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_goods_stock ");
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

		// Token: 0x060000D0 RID: 208 RVA: 0x0000CA0C File Offset: 0x0000AC0C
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from wpsl_goods_stock T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000CAC0 File Offset: 0x0000ACC0
		public bool PreDeliverStockNum(Dictionary<string, int> AddSerialList, Dictionary<string, int> MinusSerialList, SqlCommand cmd)
		{
			int num = 0;
			if (AddSerialList != null)
			{
				foreach (string text in AddSerialList.Keys)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("update wpsl_goods_stock set ");
					stringBuilder.Append("PreDeliverStockNum+=@PreDeliverStockNum ");
					stringBuilder.Append("where SerialNo=@SerialNo");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
						new SqlParameter("@PreDeliverStockNum", SqlDbType.Int, 4)
					};
					array[0].Value = text;
					array[1].Value = AddSerialList[text];
					wpsl_goods_stock.PrepareCommand(cmd, cmd.Connection, null, stringBuilder.ToString(), array);
					num += cmd.ExecuteNonQuery();
					cmd.Parameters.Clear();
				}
			}
			if (MinusSerialList != null)
			{
				foreach (string text2 in MinusSerialList.Keys)
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder2.Append("update wpsl_goods_stock set ");
					stringBuilder2.Append("PreDeliverStockNum-=@PreDeliverStockNum ");
					stringBuilder2.Append("where SerialNo=@SerialNo");
					SqlParameter[] array2 = new SqlParameter[]
					{
						new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
						new SqlParameter("@PreDeliverStockNum", SqlDbType.Int, 4)
					};
					array2[0].Value = text2;
					array2[1].Value = MinusSerialList[text2];
					wpsl_goods_stock.PrepareCommand(cmd, cmd.Connection, null, stringBuilder2.ToString(), array2);
					num += cmd.ExecuteNonQuery();
					cmd.Parameters.Clear();
				}
			}
			return num > 0;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
		public bool StockNum(Dictionary<string, int> SerialNoList)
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
					foreach (string text in SerialNoList.Keys)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("update wpsl_goods_stock set ");
						stringBuilder.Append("StockNum-=@StockNum ");
						stringBuilder.Append("where SerialNo=@SerialNo");
						SqlParameter[] array = new SqlParameter[]
						{
							new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
							new SqlParameter("@StockNum", SqlDbType.Int, 4)
						};
						array[0].Value = text;
						array[1].Value = SerialNoList[text];
						wpsl_goods_stock.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
						num += sqlCommand.ExecuteNonQuery();
						sqlCommand.Parameters.Clear();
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

		// Token: 0x060000D3 RID: 211 RVA: 0x0000CE70 File Offset: 0x0000B070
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

		// Token: 0x060000D4 RID: 212 RVA: 0x0000CEF8 File Offset: 0x0000B0F8
		public wpsl_goods_stock GetModelbySerialNo(string SerialNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,SerialNo,ColumnId,ColumnPath,StockNum,PreDeliverStockNum from wpsl_goods_stock ");
			stringBuilder.Append(" where SerialNo=@SerialNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = SerialNo;
			new wpsl_goods_stock();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000CF94 File Offset: 0x0000B194
		public bool StockNumSend(Dictionary<string, int> PreDeliver, Dictionary<string, int> PreAdd, Dictionary<string, int> PraDeliver)
		{
			bool flag = true;
			bool result;
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction(IsolationLevel.Serializable);
				sqlCommand.Transaction = sqlTransaction;
				foreach (string text in PraDeliver.Keys)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("select  (StockNum - @StockNum) as Pre from wpsl_goods_stock");
					stringBuilder.Append(" where SerialNo=@SerialNo and StockNum-@StockNum>=0");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
						new SqlParameter("@StockNum", SqlDbType.Int, 4)
					};
					array[0].Value = text;
					array[1].Value = PraDeliver[text];
					wpsl_goods_stock.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
					if (!sqlDataReader.Read())
					{
						sqlCommand.Parameters.Clear();
						flag = false;
						return flag;
					}
					flag = true;
					sqlCommand.Parameters.Clear();
					sqlDataReader.Close();
				}
				try
				{
					foreach (string text2 in PreDeliver.Keys)
					{
						StringBuilder stringBuilder2 = new StringBuilder();
						stringBuilder2.Append("update wpsl_goods_stock set");
						stringBuilder2.Append(" PreDeliverStockNum-=@PreDeliverStockNum");
						stringBuilder2.Append(" where SerialNo=@SerialNo and PreDeliverStockNum-@PreDeliverStockNum>=0");
						SqlParameter[] array2 = new SqlParameter[]
						{
							new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
							new SqlParameter("@PreDeliverStockNum", SqlDbType.Int, 4)
						};
						array2[0].Value = text2;
						array2[1].Value = PreDeliver[text2];
						wpsl_goods_stock.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder2.ToString(), array2);
						if (sqlCommand.ExecuteNonQuery() < 0)
						{
							sqlCommand.Parameters.Clear();
							flag = false;
							return flag;
						}
						flag = true;
						sqlCommand.Parameters.Clear();
					}
					foreach (string text3 in PreAdd.Keys)
					{
						StringBuilder stringBuilder3 = new StringBuilder();
						stringBuilder3.Append("update wpsl_goods_stock set");
						stringBuilder3.Append(" PreDeliverStockNum+=@PreDeliverStockNum");
						stringBuilder3.Append(" where SerialNo=@SerialNo ");
						SqlParameter[] array3 = new SqlParameter[]
						{
							new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
							new SqlParameter("@PreDeliverStockNum", SqlDbType.Int, 4)
						};
						array3[0].Value = text3;
						array3[1].Value = PreAdd[text3];
						wpsl_goods_stock.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder3.ToString(), array3);
						if (sqlCommand.ExecuteNonQuery() < 0)
						{
							sqlCommand.Parameters.Clear();
							flag = false;
							return flag;
						}
						flag = true;
						sqlCommand.Parameters.Clear();
					}
					foreach (string text4 in PraDeliver.Keys)
					{
						StringBuilder stringBuilder4 = new StringBuilder();
						stringBuilder4.Append("update wpsl_goods_stock set");
						stringBuilder4.Append(" StockNum-=@PreDeliverStockNum");
						stringBuilder4.Append(" where SerialNo=@SerialNo ");
						SqlParameter[] array4 = new SqlParameter[]
						{
							new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
							new SqlParameter("@PreDeliverStockNum", SqlDbType.Int, 4)
						};
						array4[0].Value = text4;
						array4[1].Value = PraDeliver[text4];
						wpsl_goods_stock.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder4.ToString(), array4);
						if (sqlCommand.ExecuteNonQuery() == 0)
						{
							sqlCommand.Parameters.Clear();
							flag = false;
							return flag;
						}
						flag = true;
						sqlCommand.Parameters.Clear();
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
				result = flag;
			}
			return result;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000D488 File Offset: 0x0000B688
		public bool Delete(string SerialNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_goods_stock ");
			stringBuilder.Append(" where SerialNo=@SerialNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = SerialNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000D4EC File Offset: 0x0000B6EC
		public DataSet GetStockList(int columnId)
		{
			string text = "select b.Name '物品名称',b.Unit '单位',a.StockNum '库存数量' from wpsl_goods_stock a LEFT JOIN wpsl_goods b ON b.SerialNo=a.SerialNo where a.ColumnId=@ColumnId order by a.SerialNo desc";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(text.ToString(), array, null);
		}
	}
}
