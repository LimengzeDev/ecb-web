using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000093 RID: 147
	public class xy_scan
	{
		// Token: 0x06000996 RID: 2454 RVA: 0x000A0DF0 File Offset: 0x0009EFF0
		public bool Exists(Guid sid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xy_scan");
			stringBuilder.Append(" where ");
			stringBuilder.Append(" sid = @sid  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = sid;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x000A0E64 File Offset: 0x0009F064
		public bool ExistsCheck(Guid sid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xy_scan");
			stringBuilder.Append(" where ");
			stringBuilder.Append(" sid = @sid  and isok<>1");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = sid;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x000A0ED8 File Offset: 0x0009F0D8
		public bool Add(xy_scan model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xy_scan(");
			stringBuilder.Append("sid,user_id,token,stype,s_time,c_time,isok,memo");
			stringBuilder.Append(") values (");
			stringBuilder.Append("@sid,@user_id,@token,@stype,@s_time,@c_time,@isok,@memo");
			stringBuilder.Append(") ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@user_id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@token", SqlDbType.NVarChar, 50),
				new SqlParameter("@stype", SqlDbType.NVarChar, 50),
				new SqlParameter("@s_time", SqlDbType.DateTime),
				new SqlParameter("@c_time", SqlDbType.DateTime),
				new SqlParameter("@isok", SqlDbType.Int, 4),
				new SqlParameter("@memo", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.sid;
			array[1].Value = model.user_id;
			array[2].Value = model.token;
			array[3].Value = model.stype;
			array[4].Value = model.s_time;
			array[5].Value = model.c_time;
			array[6].Value = model.isok;
			array[7].Value = model.memo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x000A1074 File Offset: 0x0009F274
		public bool Update(xy_scan model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xy_scan set ");
			stringBuilder.Append(" sid = @sid , ");
			stringBuilder.Append(" user_id = @user_id , ");
			stringBuilder.Append(" token = @token , ");
			stringBuilder.Append(" stype = @stype , ");
			stringBuilder.Append(" s_time = @s_time , ");
			stringBuilder.Append(" c_time = @c_time , ");
			stringBuilder.Append(" isok = @isok , ");
			stringBuilder.Append(" memo = @memo  ");
			stringBuilder.Append(" where sid=@sid  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@user_id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@token", SqlDbType.NVarChar, 50),
				new SqlParameter("@stype", SqlDbType.NVarChar, 50),
				new SqlParameter("@s_time", SqlDbType.DateTime),
				new SqlParameter("@c_time", SqlDbType.DateTime),
				new SqlParameter("@isok", SqlDbType.Int, 4),
				new SqlParameter("@memo", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.sid;
			array[1].Value = model.user_id;
			array[2].Value = model.token;
			array[3].Value = model.stype;
			array[4].Value = model.s_time;
			array[5].Value = model.c_time;
			array[6].Value = model.isok;
			array[7].Value = model.memo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x000A124C File Offset: 0x0009F44C
		public bool Delete(Guid sid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_scan ");
			stringBuilder.Append(" where sid=@sid ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = sid;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x000A12CC File Offset: 0x0009F4CC
		public bool Delete(Guid sid, int isok)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_scan ");
			stringBuilder.Append(" where sid=@sid and isok=@isok ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@isok", SqlDbType.Int, 4)
			};
			array[0].Value = sid;
			array[1].Value = isok;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x000A136C File Offset: 0x0009F56C
		public xy_scan GetModel(Guid sid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select sid, user_id, token, stype, s_time, c_time, isok, memo  ");
			stringBuilder.Append("  from xy_scan ");
			stringBuilder.Append(" where sid=@sid ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = sid;
			xy_scan xy_scan = new xy_scan();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			xy_scan result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["sid"].ToString() != "")
				{
					xy_scan.sid = new Guid(dataSet.Tables[0].Rows[0]["sid"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["user_id"].ToString() != "")
				{
					xy_scan.user_id = new Guid(dataSet.Tables[0].Rows[0]["user_id"].ToString());
				}
				xy_scan.token = dataSet.Tables[0].Rows[0]["token"].ToString();
				xy_scan.stype = dataSet.Tables[0].Rows[0]["stype"].ToString();
				if (dataSet.Tables[0].Rows[0]["s_time"].ToString() != "")
				{
					xy_scan.s_time = DateTime.Parse(dataSet.Tables[0].Rows[0]["s_time"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["c_time"].ToString() != "")
				{
					xy_scan.c_time = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["c_time"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["isok"].ToString() != "")
				{
					xy_scan.isok = int.Parse(dataSet.Tables[0].Rows[0]["isok"].ToString());
				}
				xy_scan.memo = dataSet.Tables[0].Rows[0]["memo"].ToString();
				result = xy_scan;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x000A16C4 File Offset: 0x0009F8C4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM xy_scan ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x000A172C File Offset: 0x0009F92C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM xy_scan ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (filedOrder.Trim() != "")
			{
				stringBuilder.Append(" order by " + filedOrder);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x000A17F0 File Offset: 0x0009F9F0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x000A1810 File Offset: 0x0009FA10
		public xy_scan GetModelByCache(Guid sid)
		{
			string cacheKey = "xy_scanModel-" + sid;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.GetModel(sid);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (xy_scan)obj;
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x000A18A8 File Offset: 0x0009FAA8
		public List<xy_scan> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x000A18D4 File Offset: 0x0009FAD4
		public List<xy_scan> DataTableToList(DataTable dt)
		{
			List<xy_scan> list = new List<xy_scan>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					xy_scan xy_scan = new xy_scan();
					if (dt.Rows[i]["sid"].ToString() != "")
					{
						xy_scan.sid = new Guid(dt.Rows[i]["sid"].ToString());
					}
					if (dt.Rows[i]["user_id"].ToString() != "")
					{
						xy_scan.user_id = new Guid(dt.Rows[i]["user_id"].ToString());
					}
					xy_scan.token = dt.Rows[i]["token"].ToString();
					xy_scan.stype = dt.Rows[i]["stype"].ToString();
					if (dt.Rows[i]["s_time"].ToString() != "")
					{
						xy_scan.s_time = DateTime.Parse(dt.Rows[i]["s_time"].ToString());
					}
					if (dt.Rows[i]["c_time"].ToString() != "")
					{
						xy_scan.c_time = new DateTime?(DateTime.Parse(dt.Rows[i]["c_time"].ToString()));
					}
					if (dt.Rows[i]["isok"].ToString() != "")
					{
						xy_scan.isok = int.Parse(dt.Rows[i]["isok"].ToString());
					}
					xy_scan.memo = dt.Rows[i]["memo"].ToString();
					list.Add(xy_scan);
				}
			}
			return list;
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x000A1B54 File Offset: 0x0009FD54
		public xy_scan DataRowToModel(DataRow row)
		{
			xy_scan xy_scan = new xy_scan();
			if (row != null)
			{
				if (row["sid"] != null && row["sid"].ToString() != "")
				{
					xy_scan.sid = new Guid(row["sid"].ToString());
				}
				if (row["user_id"] != null && row["user_id"].ToString() != "")
				{
					xy_scan.user_id = new Guid(row["user_id"].ToString());
				}
				xy_scan.token = row["token"].ToString();
				xy_scan.stype = row["stype"].ToString();
				if (row["s_time"] != null && row["s_time"].ToString() != "")
				{
					xy_scan.s_time = DateTime.Parse(row["s_time"].ToString());
				}
				if (row["c_time"] != null && row["c_time"].ToString() != "")
				{
					xy_scan.c_time = new DateTime?(DateTime.Parse(row["c_time"].ToString()));
				}
				if (row["isok"] != null && row["isok"].ToString() != "")
				{
					xy_scan.isok = int.Parse(row["isok"].ToString());
				}
				xy_scan.memo = row["memo"].ToString();
			}
			return xy_scan;
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x000A1D54 File Offset: 0x0009FF54
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_scan ");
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

		// Token: 0x060009A5 RID: 2469 RVA: 0x000A1DC8 File Offset: 0x0009FFC8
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
			stringBuilder.Append(")AS Row, T.*  from xy_scan T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x000A1E8C File Offset: 0x000A008C
		public DataSet GetList(int PageSize, int PageIndex, string strWhere)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.VarChar, 255),
				new SqlParameter("@fldName", SqlDbType.VarChar, 255),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@IsReCount", SqlDbType.Bit),
				new SqlParameter("@OrderType", SqlDbType.Bit),
				new SqlParameter("@strWhere", SqlDbType.VarChar, 1000)
			};
			array[0].Value = "xy_scan";
			array[1].Value = "sid";
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = 0;
			array[5].Value = 0;
			array[6].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetListByPage", array, "ds", null);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x000A1F90 File Offset: 0x000A0190
		public DataSet GetList(int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.NVarChar, 4000),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@ShowField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@OrderField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@strWhere", SqlDbType.NVarChar, 1000)
			};
			array[0].Value = "xy_scan";
			array[1].Value = PageSize;
			array[2].Value = PageIndex;
			array[3].Value = ShowField;
			array[4].Value = OrderField;
			array[5].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetListByPage", array, "xy_scan", 3600, null);
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x000A207C File Offset: 0x000A027C
		public DataSet GetList(string pkFieldName, int PageSize, int PageIndex, string FieldShow, string strWhere, string orderConditon)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tbName", SqlDbType.NVarChar, 255),
				new SqlParameter("@FieldKey", SqlDbType.NVarChar, 1000),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageCurrent", SqlDbType.Int),
				new SqlParameter("@FieldShow", SqlDbType.NVarChar, 1000),
				new SqlParameter("@FieldOrder", SqlDbType.NVarChar, 1000),
				new SqlParameter("@Where", SqlDbType.NVarChar, 1000)
			};
			array[0].Value = "xy_scan";
			array[1].Value = ((pkFieldName == "") ? "sid" : pkFieldName);
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = FieldShow;
			array[5].Value = orderConditon;
			array[6].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetRecordByPageOrder", array, "xy_scan", 3600, null);
		}
	}
}
