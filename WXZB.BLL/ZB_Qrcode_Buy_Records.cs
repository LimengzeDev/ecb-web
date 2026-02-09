using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000011 RID: 17
	public class ZB_Qrcode_Buy_Records
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x00011624 File Offset: 0x0000F824
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_Qrcode_Buy_Records");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0001168C File Offset: 0x0000F88C
		public bool Add(ZB_Qrcode_Buy_Records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_Qrcode_Buy_Records(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,DeviceId,QRCode,OrderNo)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@DeviceId,@QRCode,@OrderNo)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@DeviceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@QRCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.DeviceId;
			array[4].Value = model.QRCode;
			array[5].Value = model.OrderNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000117D4 File Offset: 0x0000F9D4
		public bool Update(ZB_Qrcode_Buy_Records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_Qrcode_Buy_Records set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("DeviceId=@DeviceId,");
			stringBuilder.Append("QRCode=@QRCode,");
			stringBuilder.Append("OrderNo=@OrderNo");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@DeviceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@QRCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.DeviceId;
			array[3].Value = model.QRCode;
			array[4].Value = model.OrderNo;
			array[5].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00011940 File Offset: 0x0000FB40
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Qrcode_Buy_Records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000119C0 File Offset: 0x0000FBC0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Qrcode_Buy_Records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00011A1C File Offset: 0x0000FC1C
		public ZB_Qrcode_Buy_Records GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,DeviceId,QRCode,OrderNo from ZB_Qrcode_Buy_Records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_Qrcode_Buy_Records zb_Qrcode_Buy_Records = new ZB_Qrcode_Buy_Records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_Qrcode_Buy_Records result;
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

		// Token: 0x060000E6 RID: 230 RVA: 0x00011AD4 File Offset: 0x0000FCD4
		public ZB_Qrcode_Buy_Records DataRowToModel(DataRow row)
		{
			ZB_Qrcode_Buy_Records zb_Qrcode_Buy_Records = new ZB_Qrcode_Buy_Records();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_Qrcode_Buy_Records.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_Qrcode_Buy_Records.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					zb_Qrcode_Buy_Records.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["DeviceId"] != null && row["DeviceId"].ToString() != "")
				{
					zb_Qrcode_Buy_Records.DeviceId = new Guid(row["DeviceId"].ToString());
				}
				if (row["QRCode"] != null)
				{
					zb_Qrcode_Buy_Records.QRCode = row["QRCode"].ToString();
				}
				if (row["OrderNo"] != null)
				{
					zb_Qrcode_Buy_Records.OrderNo = row["OrderNo"].ToString();
				}
			}
			return zb_Qrcode_Buy_Records;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00011C6C File Offset: 0x0000FE6C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,DeviceId,QRCode,OrderNo ");
			stringBuilder.Append(" FROM ZB_Qrcode_Buy_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00011CD4 File Offset: 0x0000FED4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,DeviceId,QRCode,OrderNo ");
			stringBuilder.Append(" FROM ZB_Qrcode_Buy_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00011D80 File Offset: 0x0000FF80
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_Qrcode_Buy_Records ");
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

		// Token: 0x060000EA RID: 234 RVA: 0x00011DF4 File Offset: 0x0000FFF4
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
			stringBuilder.Append(")AS Row, T.*  from ZB_Qrcode_Buy_Records T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00011EB8 File Offset: 0x000100B8
		public void DeleteByOrder(string OrderNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Qrcode_Buy_Records ");
			stringBuilder.Append(" where OrderNo=@OrderNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 16)
			};
			array[0].Value = OrderNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
		}
	}
}
