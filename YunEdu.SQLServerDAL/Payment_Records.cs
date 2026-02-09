using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200004E RID: 78
	public class Payment_Records : IPayment_Records
	{
		// Token: 0x06000456 RID: 1110 RVA: 0x0004BE8C File Offset: 0x0004A08C
		public bool Exists(string OrderNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Payment_Records");
			stringBuilder.Append(" where OrderNo=@OrderNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = OrderNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0004BEF0 File Offset: 0x0004A0F0
		public bool Add(Payment_Records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Payment_Records(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,CostTime,UserId,UserName,amount,PayType,PayAccount,PayStatus,PayTime,IsCharge,OrderNo)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@CostTime,@UserId,@UserName,@amount,@PayType,@PayAccount,@PayStatus,@PayTime,@IsCharge,@OrderNo)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@CostTime", SqlDbType.DateTime),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@amount", SqlDbType.Decimal, 9),
				new SqlParameter("@PayType", SqlDbType.NVarChar, 10),
				new SqlParameter("@PayAccount", SqlDbType.NVarChar, 100),
				new SqlParameter("@PayStatus", SqlDbType.NVarChar, 20),
				new SqlParameter("@PayTime", SqlDbType.DateTime),
				new SqlParameter("@IsCharge", SqlDbType.Bit, 1),
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.CostTime;
			array[4].Value = model.UserId;
			array[5].Value = model.UserName;
			array[6].Value = model.amount;
			array[7].Value = model.PayType;
			array[8].Value = model.PayAccount;
			array[9].Value = model.PayStatus;
			array[10].Value = model.PayTime;
			array[11].Value = model.IsCharge;
			array[12].Value = model.OrderNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0004C134 File Offset: 0x0004A334
		public bool Update(Payment_Records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update Payment_Records set ");
			stringBuilder.Append("Id=@Id,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("CostTime=@CostTime,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("UserName=@UserName,");
			stringBuilder.Append("amount=@amount,");
			stringBuilder.Append("PayType=@PayType,");
			stringBuilder.Append("PayAccount=@PayAccount,");
			stringBuilder.Append("PayStatus=@PayStatus,");
			stringBuilder.Append("PayTime=@PayTime,");
			stringBuilder.Append("IsCharge=@IsCharge");
			stringBuilder.Append(" where OrderNo=@OrderNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@CostTime", SqlDbType.DateTime),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@amount", SqlDbType.Decimal, 9),
				new SqlParameter("@PayType", SqlDbType.NVarChar, 10),
				new SqlParameter("@PayAccount", SqlDbType.NVarChar, 100),
				new SqlParameter("@PayStatus", SqlDbType.NVarChar, 20),
				new SqlParameter("@PayTime", SqlDbType.DateTime),
				new SqlParameter("@IsCharge", SqlDbType.Bit, 1),
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.CostTime;
			array[4].Value = model.UserId;
			array[5].Value = model.UserName;
			array[6].Value = model.amount;
			array[7].Value = model.PayType;
			array[8].Value = model.PayAccount;
			array[9].Value = model.PayStatus;
			array[10].Value = model.PayTime;
			array[11].Value = model.IsCharge;
			array[12].Value = model.OrderNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0004C3F0 File Offset: 0x0004A5F0
		public bool Delete(string OrderNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Payment_Records ");
			stringBuilder.Append(" where OrderNo=@OrderNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = OrderNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0004C46C File Offset: 0x0004A66C
		public bool DeleteList(string OrderNolist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Payment_Records ");
			stringBuilder.Append(" where OrderNo in (" + OrderNolist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0004C4C8 File Offset: 0x0004A6C8
		public Payment_Records GetModel(string OrderNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,CostTime,UserId,UserName,amount,PayType,PayAccount,PayStatus,PayTime,IsCharge,OrderNo from Payment_Records ");
			stringBuilder.Append(" where OrderNo=@OrderNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = OrderNo;
			Payment_Records payment_Records = new Payment_Records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Payment_Records result;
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

		// Token: 0x0600045C RID: 1116 RVA: 0x0004C57C File Offset: 0x0004A77C
		public Payment_Records DataRowToModel(DataRow row)
		{
			Payment_Records payment_Records = new Payment_Records();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					payment_Records.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					payment_Records.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					payment_Records.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CostTime"] != null && row["CostTime"].ToString() != "")
				{
					payment_Records.CostTime = new DateTime?(DateTime.Parse(row["CostTime"].ToString()));
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					payment_Records.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["UserName"] != null)
				{
					payment_Records.UserName = row["UserName"].ToString();
				}
				if (row["amount"] != null && row["amount"].ToString() != "")
				{
					payment_Records.amount = new decimal?(decimal.Parse(row["amount"].ToString()));
				}
				if (row["PayType"] != null)
				{
					payment_Records.PayType = row["PayType"].ToString();
				}
				if (row["PayAccount"] != null)
				{
					payment_Records.PayAccount = row["PayAccount"].ToString();
				}
				if (row["PayStatus"] != null)
				{
					payment_Records.PayStatus = row["PayStatus"].ToString();
				}
				if (row["PayTime"] != null && row["PayTime"].ToString() != "")
				{
					payment_Records.PayTime = new DateTime?(DateTime.Parse(row["PayTime"].ToString()));
				}
				if (row["IsCharge"] != null && row["IsCharge"].ToString() != "")
				{
					if (row["IsCharge"].ToString() == "1" || row["IsCharge"].ToString().ToLower() == "true")
					{
						payment_Records.IsCharge = true;
					}
					else
					{
						payment_Records.IsCharge = false;
					}
				}
				if (row["OrderNo"] != null)
				{
					payment_Records.OrderNo = row["OrderNo"].ToString();
				}
			}
			return payment_Records;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0004C928 File Offset: 0x0004AB28
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,CostTime,UserId,UserName,amount,PayType,PayAccount,PayStatus,PayTime,IsCharge,OrderNo ");
			stringBuilder.Append(" FROM Payment_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0004C990 File Offset: 0x0004AB90
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,CostTime,UserId,UserName,amount,PayType,PayAccount,PayStatus,PayTime,IsCharge,OrderNo ");
			stringBuilder.Append(" FROM Payment_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0004CA3C File Offset: 0x0004AC3C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Payment_Records ");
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

		// Token: 0x06000460 RID: 1120 RVA: 0x0004CAB0 File Offset: 0x0004ACB0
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
				stringBuilder.Append("order by T.OrderNo desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Payment_Records T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
