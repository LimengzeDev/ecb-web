using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000083 RID: 131
	public class wpsl_delivery
	{
		// Token: 0x06000885 RID: 2181 RVA: 0x000901BC File Offset: 0x0008E3BC
		public bool Exists(string DeliveryNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_delivery");
			stringBuilder.Append(" where DeliveryNo=@DeliveryNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeliveryNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = DeliveryNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00090220 File Offset: 0x0008E420
		public bool Add(wpsl_delivery model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_delivery(");
			stringBuilder.Append("DeliveryNo,ApplyNo,DeliverTime,Deliverer,IsPrint,ColumnId,ColumnPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@DeliveryNo,@ApplyNo,@DeliverTime,@Deliverer,@IsPrint,@ColumnId,@ColumnPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeliveryNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@DeliverTime", SqlDbType.DateTime),
				new SqlParameter("@Deliverer", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPrint", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = model.DeliveryNo;
			array[1].Value = model.ApplyNo;
			array[2].Value = model.DeliverTime;
			array[3].Value = model.Deliverer;
			array[4].Value = model.IsPrint;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0009038C File Offset: 0x0008E58C
		public bool Update(wpsl_delivery model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_delivery set ");
			stringBuilder.Append("ApplyNo=@ApplyNo,");
			stringBuilder.Append("DeliverTime=@DeliverTime,");
			stringBuilder.Append("Deliverer=@Deliverer,");
			stringBuilder.Append("IsPrint=@IsPrint,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where DeliveryNo=@DeliveryNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@DeliverTime", SqlDbType.DateTime),
				new SqlParameter("@Deliverer", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPrint", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@DeliveryNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ApplyNo;
			array[1].Value = model.DeliverTime;
			array[2].Value = model.Deliverer;
			array[3].Value = model.IsPrint;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.DeliveryNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00090528 File Offset: 0x0008E728
		public bool Delete(string DeliveryNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_delivery ");
			stringBuilder.Append(" where DeliveryNo=@DeliveryNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeliveryNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = DeliveryNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x000905A4 File Offset: 0x0008E7A4
		public bool DeleteList(string DeliveryNolist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_delivery ");
			stringBuilder.Append(" where DeliveryNo in (" + DeliveryNolist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00090600 File Offset: 0x0008E800
		public wpsl_delivery GetModel(string DeliveryNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 DeliveryNo,ApplyNo,DeliverTime,Deliverer,IsPrint,ColumnId,ColumnPath from wpsl_delivery ");
			stringBuilder.Append(" where DeliveryNo=@DeliveryNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeliveryNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = DeliveryNo;
			wpsl_delivery wpsl_delivery = new wpsl_delivery();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_delivery result;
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

		// Token: 0x0600088B RID: 2187 RVA: 0x000906B4 File Offset: 0x0008E8B4
		public wpsl_delivery DataRowToModel(DataRow row)
		{
			wpsl_delivery wpsl_delivery = new wpsl_delivery();
			if (row != null)
			{
				if (row["DeliveryNo"] != null)
				{
					wpsl_delivery.DeliveryNo = row["DeliveryNo"].ToString();
				}
				if (row["ApplyNo"] != null)
				{
					wpsl_delivery.ApplyNo = row["ApplyNo"].ToString();
				}
				if (row["DeliverTime"] != null && row["DeliverTime"].ToString() != "")
				{
					wpsl_delivery.DeliverTime = new DateTime?(DateTime.Parse(row["DeliverTime"].ToString()));
				}
				if (row["Deliverer"] != null && row["Deliverer"].ToString() != "")
				{
					wpsl_delivery.Deliverer = new Guid(row["Deliverer"].ToString());
				}
				if (row["IsPrint"] != null && row["IsPrint"].ToString() != "")
				{
					if (row["IsPrint"].ToString() == "1" || row["IsPrint"].ToString().ToLower() == "true")
					{
						wpsl_delivery.IsPrint = true;
					}
					else
					{
						wpsl_delivery.IsPrint = false;
					}
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_delivery.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_delivery.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return wpsl_delivery;
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x000908E0 File Offset: 0x0008EAE0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DeliveryNo,ApplyNo,DeliverTime,Deliverer,IsPrint,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wpsl_delivery ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00090948 File Offset: 0x0008EB48
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" DeliveryNo,ApplyNo,DeliverTime,Deliverer,IsPrint,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wpsl_delivery ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x000909F4 File Offset: 0x0008EBF4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_delivery ");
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

		// Token: 0x0600088F RID: 2191 RVA: 0x00090A68 File Offset: 0x0008EC68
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
				stringBuilder.Append("order by T.DeliveryNo desc");
			}
			stringBuilder.Append(")AS Row, T.*  from wpsl_delivery T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00090B2C File Offset: 0x0008ED2C
		public bool ExistsbycoloumnId(string DeliveryNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_delivery");
			stringBuilder.Append(" where DeliveryNo=@DeliveryNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeliveryNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = DeliveryNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00090B9C File Offset: 0x0008ED9C
		public wpsl_delivery GetModelbyDeliveryNo(string ApplyNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 DeliveryNo,ApplyNo,DeliverTime,Deliverer,IsPrint,ColumnId,ColumnPath from wpsl_delivery ");
			stringBuilder.Append(" where ApplyNo=@ApplyNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = ApplyNo;
			wpsl_delivery wpsl_delivery = new wpsl_delivery();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_delivery result;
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
	}
}
