using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200004D RID: 77
	public class Payment_Orders : IPayment_Orders
	{
		// Token: 0x06000447 RID: 1095 RVA: 0x0004AD90 File Offset: 0x00048F90
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Payment_Orders");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0004ADF8 File Offset: 0x00048FF8
		public bool Add(Payment_Orders model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Payment_Orders(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,OrderNo,Out_trade_no,UserId,OrderTime,ModuleId,Count,Price,Total,PayPriceId,Status)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@OrderNo,@Out_trade_no,@UserId,@OrderTime,@ModuleId,@Count,@Price,@Total,@PayPriceId,@Status)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Out_trade_no", SqlDbType.NVarChar, 150),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrderTime", SqlDbType.DateTime),
				new SqlParameter("@ModuleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Count", SqlDbType.Int, 4),
				new SqlParameter("@Price", SqlDbType.Decimal, 9),
				new SqlParameter("@Total", SqlDbType.Decimal, 9),
				new SqlParameter("@PayPriceId", SqlDbType.Int, 4),
				new SqlParameter("@Status", SqlDbType.NVarChar, 1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.OrderNo;
			array[4].Value = model.Out_trade_no;
			array[5].Value = model.UserId;
			array[6].Value = model.OrderTime;
			array[7].Value = model.ModuleId;
			array[8].Value = model.Count;
			array[9].Value = model.Price;
			array[10].Value = model.Total;
			array[11].Value = model.PayPriceId;
			array[12].Value = model.Status;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0004B048 File Offset: 0x00049248
		public bool Update(Payment_Orders model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update Payment_Orders set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("OrderNo=@OrderNo,");
			stringBuilder.Append("Out_trade_no=@Out_trade_no,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("OrderTime=@OrderTime,");
			stringBuilder.Append("ModuleId=@ModuleId,");
			stringBuilder.Append("Count=@Count,");
			stringBuilder.Append("Price=@Price,");
			stringBuilder.Append("Total=@Total,");
			stringBuilder.Append("PayPriceId=@PayPriceId,");
			stringBuilder.Append("Status=@Status");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Out_trade_no", SqlDbType.NVarChar, 150),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrderTime", SqlDbType.DateTime),
				new SqlParameter("@ModuleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Count", SqlDbType.Int, 4),
				new SqlParameter("@Price", SqlDbType.Decimal, 9),
				new SqlParameter("@Total", SqlDbType.Decimal, 9),
				new SqlParameter("@PayPriceId", SqlDbType.Int, 4),
				new SqlParameter("@Status", SqlDbType.NVarChar, 1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.OrderNo;
			array[3].Value = model.Out_trade_no;
			array[4].Value = model.UserId;
			array[5].Value = model.OrderTime;
			array[6].Value = model.ModuleId;
			array[7].Value = model.Count;
			array[8].Value = model.Price;
			array[9].Value = model.Total;
			array[10].Value = model.PayPriceId;
			array[11].Value = model.Status;
			array[12].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0004B310 File Offset: 0x00049510
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Payment_Orders ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0004B390 File Offset: 0x00049590
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Payment_Orders ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0004B3EC File Offset: 0x000495EC
		public Payment_Orders GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,OrderNo,Out_trade_no,UserId,OrderTime,ModuleId,Count,Price,Total,PayPriceId,Status from Payment_Orders ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			Payment_Orders payment_Orders = new Payment_Orders();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Payment_Orders result;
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

		// Token: 0x0600044D RID: 1101 RVA: 0x0004B4A4 File Offset: 0x000496A4
		public Payment_Orders DataRowToModel(DataRow row)
		{
			Payment_Orders payment_Orders = new Payment_Orders();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					payment_Orders.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					payment_Orders.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					payment_Orders.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["OrderNo"] != null)
				{
					payment_Orders.OrderNo = row["OrderNo"].ToString();
				}
				if (row["Out_trade_no"] != null)
				{
					payment_Orders.Out_trade_no = row["Out_trade_no"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					payment_Orders.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["OrderTime"] != null && row["OrderTime"].ToString() != "")
				{
					payment_Orders.OrderTime = DateTime.Parse(row["OrderTime"].ToString());
				}
				if (row["ModuleId"] != null && row["ModuleId"].ToString() != "")
				{
					payment_Orders.ModuleId = new Guid(row["ModuleId"].ToString());
				}
				if (row["Count"] != null && row["Count"].ToString() != "")
				{
					payment_Orders.Count = new int?(int.Parse(row["Count"].ToString()));
				}
				if (row["Price"] != null && row["Price"].ToString() != "")
				{
					payment_Orders.Price = decimal.Parse(row["Price"].ToString());
				}
				if (row["Total"] != null && row["Total"].ToString() != "")
				{
					payment_Orders.Total = decimal.Parse(row["Total"].ToString());
				}
				if (row["PayPriceId"] != null && row["PayPriceId"].ToString() != "")
				{
					payment_Orders.PayPriceId = int.Parse(row["PayPriceId"].ToString());
				}
				if (row["Status"] != null)
				{
					payment_Orders.Status = row["Status"].ToString();
				}
			}
			return payment_Orders;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0004B850 File Offset: 0x00049A50
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,OrderNo,Out_trade_no,UserId,OrderTime,ModuleId,Count,Price,Total,PayPriceId,Status ");
			stringBuilder.Append(" FROM Payment_Orders ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0004B8B8 File Offset: 0x00049AB8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,OrderNo,Out_trade_no,UserId,OrderTime,ModuleId,Count,Price,Total,PayPriceId,Status ");
			stringBuilder.Append(" FROM Payment_Orders ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0004B964 File Offset: 0x00049B64
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Payment_Orders ");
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

		// Token: 0x06000451 RID: 1105 RVA: 0x0004B9D8 File Offset: 0x00049BD8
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
			stringBuilder.Append(")AS Row, T.*  from Payment_Orders T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0004BA9C File Offset: 0x00049C9C
		public Payment_Orders GetModel(string orderNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,OrderNo,Out_trade_no,UserId,OrderTime,ModuleId,Count,Price,Total,PayPriceId,Status from Payment_Orders ");
			stringBuilder.Append(" where OrderNo=@OrderNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = orderNo;
			Payment_Orders payment_Orders = new Payment_Orders();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Payment_Orders result;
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

		// Token: 0x06000453 RID: 1107 RVA: 0x0004BB50 File Offset: 0x00049D50
		public DataSet GetMyOrders(Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,case when isnull(b.GroupName,'')<>'' then b.GroupName else c.Description end as ModuleName,d.Name as BuyType from Payment_Orders a ");
			stringBuilder.Append(" left join Payment_GroupModule b on a.ModuleId=b.Id ");
			stringBuilder.Append(" left join Payment_Module c on a.ModuleId=c.Id ");
			stringBuilder.Append(" left join Payment_Price d on a.PayPriceId=d.Id ");
			stringBuilder.Append(" where UserId=@UserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = userId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0004BBDC File Offset: 0x00049DDC
		public void SetOrderEnd(Dictionary<string, object> data)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrderId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Out_trade_no", SqlDbType.NVarChar, 150),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@CostTime", SqlDbType.DateTime),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Amount", SqlDbType.Decimal, 9),
				new SqlParameter("@PayType", SqlDbType.NVarChar, 1),
				new SqlParameter("@PayAccount", SqlDbType.NVarChar, 100),
				new SqlParameter("@PayStatus", SqlDbType.NVarChar, 20),
				new SqlParameter("@PayTime", SqlDbType.DateTime),
				new SqlParameter("@IsCharge", SqlDbType.Bit, 1),
				new SqlParameter("@Status", SqlDbType.NVarChar, 1),
				new SqlParameter("@Phone", SqlDbType.NVarChar, 13)
			};
			array[0].Value = data["OrderId"];
			array[1].Value = data["ModuleId"];
			array[2].Value = data["Out_trade_no"];
			array[3].Value = data["ColumnId"];
			array[4].Value = data["ColumnPath"];
			array[5].Value = data["OrderNo"];
			array[6].Value = data["CostTime"];
			array[7].Value = data["UserId"];
			array[8].Value = data["UserName"];
			array[9].Value = data["Amount"];
			array[10].Value = data["PayType"];
			array[11].Value = data["PayAccount"];
			array[12].Value = data["PayStatus"];
			array[13].Value = data["PayTime"];
			array[14].Value = data["IsCharge"];
			array[15].Value = data["Status"];
			array[16].Value = data["Phone"];
			int num;
			DbHelperSQL.RunProcedure("UP_ProcessOrder", array, out num, null);
		}
	}
}
