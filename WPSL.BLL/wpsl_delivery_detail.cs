using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x02000007 RID: 7
	public class wpsl_delivery_detail
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00006540 File Offset: 0x00004740
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_delivery_detail");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000065A0 File Offset: 0x000047A0
		public bool Add(wpsl_delivery_detail model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_delivery_detail(");
			stringBuilder.Append("Id,DeliveryNo,SerialNo,Num,Price,TotalPrice,ColumnId,ColumnPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@DeliveryNo,@SerialNo,@Num,@Price,@TotalPrice,@ColumnId,@ColumnPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeliveryNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Num", SqlDbType.Int, 4),
				new SqlParameter("@Price", SqlDbType.Decimal, 5),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.DeliveryNo;
			array[2].Value = model.SerialNo;
			array[3].Value = model.Num;
			array[4].Value = model.Price;
			array[5].Value = model.TotalPrice;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00006710 File Offset: 0x00004910
		public bool Update(wpsl_delivery_detail model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_delivery_detail set ");
			stringBuilder.Append("DeliveryNo=@DeliveryNo,");
			stringBuilder.Append("SerialNo=@SerialNo,");
			stringBuilder.Append("Num=@Num,");
			stringBuilder.Append("Price=@Price,");
			stringBuilder.Append("TotalPrice=@TotalPrice,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeliveryNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Num", SqlDbType.Int, 4),
				new SqlParameter("@Price", SqlDbType.Decimal, 5),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.DeliveryNo;
			array[1].Value = model.SerialNo;
			array[2].Value = model.Num;
			array[3].Value = model.Price;
			array[4].Value = model.TotalPrice;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000068BC File Offset: 0x00004ABC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_delivery_detail ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00006924 File Offset: 0x00004B24
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_delivery_detail ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00006970 File Offset: 0x00004B70
		public wpsl_delivery_detail GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,DeliveryNo,SerialNo,Num,Price,TotalPrice,ColumnId,ColumnPath from wpsl_delivery_detail ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new wpsl_delivery_detail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00006A10 File Offset: 0x00004C10
		public wpsl_delivery_detail DataRowToModel(DataRow row)
		{
			wpsl_delivery_detail wpsl_delivery_detail = new wpsl_delivery_detail();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wpsl_delivery_detail.Id = new Guid(row["Id"].ToString());
				}
				if (row["DeliveryNo"] != null)
				{
					wpsl_delivery_detail.DeliveryNo = row["DeliveryNo"].ToString();
				}
				if (row["SerialNo"] != null)
				{
					wpsl_delivery_detail.SerialNo = row["SerialNo"].ToString();
				}
				if (row["Num"] != null && row["Num"].ToString() != "")
				{
					wpsl_delivery_detail.Num = new int?(int.Parse(row["Num"].ToString()));
				}
				if (row["Price"] != null && row["Price"].ToString() != "")
				{
					wpsl_delivery_detail.Price = new decimal?(decimal.Parse(row["Price"].ToString()));
				}
				if (row["TotalPrice"] != null && row["TotalPrice"].ToString() != "")
				{
					wpsl_delivery_detail.TotalPrice = new decimal?(decimal.Parse(row["TotalPrice"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_delivery_detail.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_delivery_detail.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return wpsl_delivery_detail;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00006BF8 File Offset: 0x00004DF8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,DeliveryNo,SerialNo,Num,Price,TotalPrice,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wpsl_delivery_detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00006C54 File Offset: 0x00004E54
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,DeliveryNo,SerialNo,Num,Price,TotalPrice,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wpsl_delivery_detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00006CEC File Offset: 0x00004EEC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_delivery_detail ");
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

		// Token: 0x06000058 RID: 88 RVA: 0x00006D48 File Offset: 0x00004F48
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
			stringBuilder.Append(")AS Row, T.*  from wpsl_delivery_detail T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00006DFC File Offset: 0x00004FFC
		public DataSet GetListbyDeliveryNo(string DeliveryNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Id , ROW_NUMBER() OVER(ORDER BY a.SerialNo  ) as No ,b.Name,b.Unit,b.Name,b.SerialNo,a.Num  from wpsl_delivery_detail a left join wpsl_goods b on a.SerialNo = b.SerialNo ");
			if (DeliveryNo != "")
			{
				stringBuilder.Append("  where DeliveryNo= '" + DeliveryNo + "'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
