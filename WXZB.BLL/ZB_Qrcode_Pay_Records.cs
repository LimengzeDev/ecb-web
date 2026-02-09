using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000013 RID: 19
	public class ZB_Qrcode_Pay_Records
	{
		// Token: 0x060000FD RID: 253 RVA: 0x000131BC File Offset: 0x000113BC
		public bool Exists(string OrderNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_Qrcode_Pay_Records");
			stringBuilder.Append(" where OrderNo=@OrderNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = OrderNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00013220 File Offset: 0x00011420
		public bool Add(ZB_Qrcode_Pay_Records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_Qrcode_Pay_Records(");
			stringBuilder.Append("ColumnId,ColumnPath,OrderNo,Id,UserId,UserCName,Amount,PayType,PayAccount,PayStatus,PayTime,IsCharge)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ColumnId,@ColumnPath,@OrderNo,@Id,@UserId,@UserCName,@Amount,@PayType,@PayAccount,@PayStatus,@PayTime,@IsCharge)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserCName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Amount", SqlDbType.Decimal, 9),
				new SqlParameter("@PayType", SqlDbType.NVarChar, 1),
				new SqlParameter("@PayAccount", SqlDbType.NVarChar, 100),
				new SqlParameter("@PayStatus", SqlDbType.NVarChar, 20),
				new SqlParameter("@PayTime", SqlDbType.DateTime),
				new SqlParameter("@IsCharge", SqlDbType.Bit, 1)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.OrderNo;
			array[3].Value = model.Id;
			array[4].Value = model.UserId;
			array[5].Value = model.UserCName;
			array[6].Value = model.Amount;
			array[7].Value = model.PayType;
			array[8].Value = model.PayAccount;
			array[9].Value = model.PayStatus;
			array[10].Value = model.PayTime;
			array[11].Value = model.IsCharge;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00013440 File Offset: 0x00011640
		public bool Update(ZB_Qrcode_Pay_Records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_Qrcode_Pay_Records set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Id=@Id,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("UserCName=@UserCName,");
			stringBuilder.Append("Amount=@Amount,");
			stringBuilder.Append("PayType=@PayType,");
			stringBuilder.Append("PayAccount=@PayAccount,");
			stringBuilder.Append("PayStatus=@PayStatus,");
			stringBuilder.Append("PayTime=@PayTime,");
			stringBuilder.Append("IsCharge=@IsCharge");
			stringBuilder.Append(" where OrderNo=@OrderNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserCName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Amount", SqlDbType.Decimal, 9),
				new SqlParameter("@PayType", SqlDbType.NVarChar, 1),
				new SqlParameter("@PayAccount", SqlDbType.NVarChar, 100),
				new SqlParameter("@PayStatus", SqlDbType.NVarChar, 20),
				new SqlParameter("@PayTime", SqlDbType.DateTime),
				new SqlParameter("@IsCharge", SqlDbType.Bit, 1),
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Id;
			array[3].Value = model.UserId;
			array[4].Value = model.UserCName;
			array[5].Value = model.Amount;
			array[6].Value = model.PayType;
			array[7].Value = model.PayAccount;
			array[8].Value = model.PayStatus;
			array[9].Value = model.PayTime;
			array[10].Value = model.IsCharge;
			array[11].Value = model.OrderNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000136CC File Offset: 0x000118CC
		public bool Delete(string OrderNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Qrcode_Pay_Records ");
			stringBuilder.Append(" where OrderNo=@OrderNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = OrderNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00013748 File Offset: 0x00011948
		public bool DeleteList(string OrderNolist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Qrcode_Pay_Records ");
			stringBuilder.Append(" where OrderNo in (" + OrderNolist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000137A4 File Offset: 0x000119A4
		public ZB_Qrcode_Pay_Records GetModel(string OrderNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ColumnId,ColumnPath,OrderNo,Id,UserId,UserCName,Amount,PayType,PayAccount,PayStatus,PayTime,IsCharge from ZB_Qrcode_Pay_Records ");
			stringBuilder.Append(" where OrderNo=@OrderNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = OrderNo;
			ZB_Qrcode_Pay_Records zb_Qrcode_Pay_Records = new ZB_Qrcode_Pay_Records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_Qrcode_Pay_Records result;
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

		// Token: 0x06000103 RID: 259 RVA: 0x00013858 File Offset: 0x00011A58
		public ZB_Qrcode_Pay_Records DataRowToModel(DataRow row)
		{
			ZB_Qrcode_Pay_Records zb_Qrcode_Pay_Records = new ZB_Qrcode_Pay_Records();
			if (row != null)
			{
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_Qrcode_Pay_Records.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					zb_Qrcode_Pay_Records.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["OrderNo"] != null)
				{
					zb_Qrcode_Pay_Records.OrderNo = row["OrderNo"].ToString();
				}
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_Qrcode_Pay_Records.Id = new Guid(row["Id"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					zb_Qrcode_Pay_Records.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["UserCName"] != null)
				{
					zb_Qrcode_Pay_Records.UserCName = row["UserCName"].ToString();
				}
				if (row["Amount"] != null && row["Amount"].ToString() != "")
				{
					zb_Qrcode_Pay_Records.Amount = new decimal?(decimal.Parse(row["Amount"].ToString()));
				}
				if (row["PayType"] != null)
				{
					zb_Qrcode_Pay_Records.PayType = row["PayType"].ToString();
				}
				if (row["PayAccount"] != null)
				{
					zb_Qrcode_Pay_Records.PayAccount = row["PayAccount"].ToString();
				}
				if (row["PayStatus"] != null)
				{
					zb_Qrcode_Pay_Records.PayStatus = row["PayStatus"].ToString();
				}
				if (row["PayTime"] != null && row["PayTime"].ToString() != "")
				{
					zb_Qrcode_Pay_Records.PayTime = new DateTime?(DateTime.Parse(row["PayTime"].ToString()));
				}
				if (row["IsCharge"] != null && row["IsCharge"].ToString() != "")
				{
					if (row["IsCharge"].ToString() == "1" || row["IsCharge"].ToString().ToLower() == "true")
					{
						zb_Qrcode_Pay_Records.IsCharge = true;
					}
					else
					{
						zb_Qrcode_Pay_Records.IsCharge = false;
					}
				}
			}
			return zb_Qrcode_Pay_Records;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00013BAC File Offset: 0x00011DAC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ColumnId,ColumnPath,OrderNo,Id,UserId,UserCName,Amount,PayType,PayAccount,PayStatus,PayTime,IsCharge ");
			stringBuilder.Append(" FROM ZB_Qrcode_Pay_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00013C14 File Offset: 0x00011E14
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ColumnId,ColumnPath,OrderNo,Id,UserId,UserCName,Amount,PayType,PayAccount,PayStatus,PayTime,IsCharge ");
			stringBuilder.Append(" FROM ZB_Qrcode_Pay_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00013CC0 File Offset: 0x00011EC0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_Qrcode_Pay_Records ");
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

		// Token: 0x06000107 RID: 263 RVA: 0x00013D34 File Offset: 0x00011F34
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
			stringBuilder.Append(")AS Row, T.*  from ZB_Qrcode_Pay_Records T ");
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
