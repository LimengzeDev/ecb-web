using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000088 RID: 136
	public class wpsl_goods_stock
	{
		// Token: 0x060008D1 RID: 2257 RVA: 0x00093F58 File Offset: 0x00092158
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

		// Token: 0x060008D2 RID: 2258 RVA: 0x00093FC0 File Offset: 0x000921C0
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

		// Token: 0x060008D3 RID: 2259 RVA: 0x0009410C File Offset: 0x0009230C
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

		// Token: 0x060008D4 RID: 2260 RVA: 0x0009427C File Offset: 0x0009247C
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

		// Token: 0x060008D5 RID: 2261 RVA: 0x000942FC File Offset: 0x000924FC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_goods_stock ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x00094358 File Offset: 0x00092558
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
			wpsl_goods_stock wpsl_goods_stock = new wpsl_goods_stock();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_goods_stock result;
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

		// Token: 0x060008D7 RID: 2263 RVA: 0x00094410 File Offset: 0x00092610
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

		// Token: 0x060008D8 RID: 2264 RVA: 0x000945DC File Offset: 0x000927DC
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

		// Token: 0x060008D9 RID: 2265 RVA: 0x0009464C File Offset: 0x0009284C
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

		// Token: 0x060008DA RID: 2266 RVA: 0x000946F8 File Offset: 0x000928F8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_goods_stock ");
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

		// Token: 0x060008DB RID: 2267 RVA: 0x0009476C File Offset: 0x0009296C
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

		// Token: 0x060008DC RID: 2268 RVA: 0x00094830 File Offset: 0x00092A30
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
				foreach (string text in MinusSerialList.Keys)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("update wpsl_goods_stock set ");
					stringBuilder.Append("PreDeliverStockNum-=@PreDeliverStockNum ");
					stringBuilder.Append("where SerialNo=@SerialNo");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
						new SqlParameter("@PreDeliverStockNum", SqlDbType.Int, 4)
					};
					array[0].Value = text;
					array[1].Value = MinusSerialList[text];
					wpsl_goods_stock.PrepareCommand(cmd, cmd.Connection, null, stringBuilder.ToString(), array);
					num += cmd.ExecuteNonQuery();
					cmd.Parameters.Clear();
				}
			}
			return num > 0;
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00094A54 File Offset: 0x00092C54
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

		// Token: 0x060008DE RID: 2270 RVA: 0x00094C50 File Offset: 0x00092E50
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

		// Token: 0x060008DF RID: 2271 RVA: 0x00094D04 File Offset: 0x00092F04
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
			wpsl_goods_stock wpsl_goods_stock = new wpsl_goods_stock();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_goods_stock result;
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

		// Token: 0x060008E0 RID: 2272 RVA: 0x00094DB8 File Offset: 0x00092FB8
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
					foreach (string text in PreDeliver.Keys)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("update wpsl_goods_stock set");
						stringBuilder.Append(" PreDeliverStockNum-=@PreDeliverStockNum");
						stringBuilder.Append(" where SerialNo=@SerialNo and PreDeliverStockNum-@PreDeliverStockNum>=0");
						SqlParameter[] array = new SqlParameter[]
						{
							new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
							new SqlParameter("@PreDeliverStockNum", SqlDbType.Int, 4)
						};
						array[0].Value = text;
						array[1].Value = PreDeliver[text];
						wpsl_goods_stock.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
						if (sqlCommand.ExecuteNonQuery() < 0)
						{
							sqlCommand.Parameters.Clear();
							flag = false;
							return flag;
						}
						flag = true;
						sqlCommand.Parameters.Clear();
					}
					foreach (string text in PreAdd.Keys)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("update wpsl_goods_stock set");
						stringBuilder.Append(" PreDeliverStockNum+=@PreDeliverStockNum");
						stringBuilder.Append(" where SerialNo=@SerialNo ");
						SqlParameter[] array = new SqlParameter[]
						{
							new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
							new SqlParameter("@PreDeliverStockNum", SqlDbType.Int, 4)
						};
						array[0].Value = text;
						array[1].Value = PreAdd[text];
						wpsl_goods_stock.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
						if (sqlCommand.ExecuteNonQuery() < 0)
						{
							sqlCommand.Parameters.Clear();
							flag = false;
							return flag;
						}
						flag = true;
						sqlCommand.Parameters.Clear();
					}
					foreach (string text in PraDeliver.Keys)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("update wpsl_goods_stock set");
						stringBuilder.Append(" StockNum-=@PreDeliverStockNum");
						stringBuilder.Append(" where SerialNo=@SerialNo ");
						SqlParameter[] array = new SqlParameter[]
						{
							new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
							new SqlParameter("@PreDeliverStockNum", SqlDbType.Int, 4)
						};
						array[0].Value = text;
						array[1].Value = PraDeliver[text];
						wpsl_goods_stock.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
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

		// Token: 0x060008E1 RID: 2273 RVA: 0x00095324 File Offset: 0x00093524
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
	}
}
