using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200005A RID: 90
	public class rt_report_subsys : Irt_report_subsys
	{
		// Token: 0x060004E4 RID: 1252 RVA: 0x00056B40 File Offset: 0x00054D40
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ColumnId", "rt_report_subsys");
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00056B64 File Offset: 0x00054D64
		public bool Exists(Guid AppId, int ColumnId, int ReportCode)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ReportCode", SqlDbType.Int, 4)
			};
			array[0].Value = AppId;
			array[1].Value = ColumnId;
			array[2].Value = ReportCode;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_rt_report_subsys_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00056C08 File Offset: 0x00054E08
		public bool Add(rt_report_subsys model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ReportCode", SqlDbType.Int, 4),
				new SqlParameter("@ReportName", SqlDbType.NVarChar, 255),
				new SqlParameter("@SortId", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.AppId;
			array[2].Value = model.ModuleId;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.ReportCode;
			array[6].Value = model.ReportName;
			array[7].Value = model.SortId;
			int num;
			DbHelperSQL.RunProcedure("UP_rt_report_subsys_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00056D64 File Offset: 0x00054F64
		public bool Update(rt_report_subsys model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ReportCode", SqlDbType.Int, 4),
				new SqlParameter("@ReportName", SqlDbType.NVarChar, 255),
				new SqlParameter("@SortId", SqlDbType.Int, 4)
			};
			array[0].Value = model.ID;
			array[1].Value = model.AppId;
			array[2].Value = model.ModuleId;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.ReportCode;
			array[6].Value = model.ReportName;
			array[7].Value = model.SortId;
			DbHelperSQL.RunProcedure("UP_rt_report_subsys_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00056EC4 File Offset: 0x000550C4
		public bool Delete(Guid AppId, int ColumnId, int ReportCode)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ReportCode", SqlDbType.Int, 4)
			};
			array[0].Value = AppId;
			array[1].Value = ColumnId;
			array[2].Value = ReportCode;
			DbHelperSQL.RunProcedure("UP_rt_report_subsys_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00056F64 File Offset: 0x00055164
		public rt_report_subsys GetModel(Guid AppId, int ColumnId, int ReportCode)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ReportCode", SqlDbType.Int, 4)
			};
			array[0].Value = AppId;
			array[1].Value = ColumnId;
			array[2].Value = ReportCode;
			rt_report_subsys rt_report_subsys = new rt_report_subsys();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_rt_report_subsys_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			rt_report_subsys result;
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

		// Token: 0x060004EA RID: 1258 RVA: 0x00057044 File Offset: 0x00055244
		public rt_report_subsys DataRowToModel(DataRow row)
		{
			rt_report_subsys rt_report_subsys = new rt_report_subsys();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					rt_report_subsys.ID = new Guid(row["ID"].ToString());
				}
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					rt_report_subsys.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["ModuleId"] != null)
				{
					rt_report_subsys.ModuleId = row["ModuleId"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					rt_report_subsys.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					rt_report_subsys.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ReportCode"] != null && row["ReportCode"].ToString() != "")
				{
					rt_report_subsys.ReportCode = int.Parse(row["ReportCode"].ToString());
				}
				if (row["ReportName"] != null)
				{
					rt_report_subsys.ReportName = row["ReportName"].ToString();
				}
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					rt_report_subsys.SortId = new int?(int.Parse(row["SortId"].ToString()));
				}
			}
			return rt_report_subsys;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00057280 File Offset: 0x00055480
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,AppId,ModuleId,ColumnId,ColumnPath,ReportCode,ReportName,SortId ");
			stringBuilder.Append(" FROM rt_report_subsys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x000572EC File Offset: 0x000554EC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,AppId,ModuleId,ColumnId,ColumnPath,ReportCode,ReportName,SortId ");
			stringBuilder.Append(" FROM rt_report_subsys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0005739C File Offset: 0x0005559C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM rt_report_subsys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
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

		// Token: 0x060004EE RID: 1262 RVA: 0x00057414 File Offset: 0x00055614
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
				stringBuilder.Append("order by T.ReportCode desc");
			}
			stringBuilder.Append(")AS Row, T.*,b.AreaName  from rt_report_subsys T left join BM_Areas b on T.ColumnId=b.ColumnId ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x000574DC File Offset: 0x000556DC
		public void MoveUp(Guid AppId, int ColumnId, int ReportCode)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ReportCode", SqlDbType.Int, 4)
			};
			array[0].Value = AppId;
			array[1].Value = ColumnId;
			array[2].Value = ReportCode;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_report_moveup", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00057564 File Offset: 0x00055764
		public void MoveDown(Guid AppId, int ColumnId, int ReportCode)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ReportCode", SqlDbType.Int, 4)
			};
			array[0].Value = AppId;
			array[1].Value = ColumnId;
			array[2].Value = ReportCode;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_report_movedown", array, out num, DbHelperSQL.CommonConnection);
		}
	}
}
