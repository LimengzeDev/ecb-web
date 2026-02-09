using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x02000006 RID: 6
	public class wpsl_delivery
	{
		// Token: 0x06000040 RID: 64 RVA: 0x00005BF0 File Offset: 0x00003DF0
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

		// Token: 0x06000041 RID: 65 RVA: 0x00005C4C File Offset: 0x00003E4C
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

		// Token: 0x06000042 RID: 66 RVA: 0x00005D98 File Offset: 0x00003F98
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

		// Token: 0x06000043 RID: 67 RVA: 0x00005F14 File Offset: 0x00004114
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

		// Token: 0x06000044 RID: 68 RVA: 0x00005F78 File Offset: 0x00004178
		public bool DeleteList(string DeliveryNolist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_delivery ");
			stringBuilder.Append(" where DeliveryNo in (" + DeliveryNolist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00005FC4 File Offset: 0x000041C4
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
			new wpsl_delivery();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00006060 File Offset: 0x00004260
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

		// Token: 0x06000047 RID: 71 RVA: 0x0000622C File Offset: 0x0000442C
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

		// Token: 0x06000048 RID: 72 RVA: 0x00006288 File Offset: 0x00004488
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

		// Token: 0x06000049 RID: 73 RVA: 0x00006320 File Offset: 0x00004520
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_delivery ");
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

		// Token: 0x0600004A RID: 74 RVA: 0x0000637C File Offset: 0x0000457C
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

		// Token: 0x0600004B RID: 75 RVA: 0x00006430 File Offset: 0x00004630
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

		// Token: 0x0600004C RID: 76 RVA: 0x0000649C File Offset: 0x0000469C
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
			new wpsl_delivery();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
