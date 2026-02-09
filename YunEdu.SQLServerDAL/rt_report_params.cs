using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000059 RID: 89
	public class rt_report_params : Irt_report_params
	{
		// Token: 0x060004D7 RID: 1239 RVA: 0x00055CE4 File Offset: 0x00053EE4
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from rt_report_params");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00055D4C File Offset: 0x00053F4C
		public bool Add(rt_report_params model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into rt_report_params(");
			stringBuilder.Append("ID,AppId,ColumnId,ColumnPath,ReportCode,ParamName,ParamLabel,ParamDataType,DefaultValue,logicName,SortId,ParamDisplayType,ParamDataSql,LinkParamId,GlobalVar)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@AppId,@ColumnId,@ColumnPath,@ReportCode,@ParamName,@ParamLabel,@ParamDataType,@DefaultValue,@logicName,@SortId,@ParamDisplayType,@ParamDataSql,@LinkParamId,@GlobalVar)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ReportCode", SqlDbType.Int, 4),
				new SqlParameter("@ParamName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ParamLabel", SqlDbType.NVarChar, 50),
				new SqlParameter("@ParamDataType", SqlDbType.NVarChar, 50),
				new SqlParameter("@DefaultValue", SqlDbType.NVarChar, 255),
				new SqlParameter("@logicName", SqlDbType.NVarChar, 50),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@ParamDisplayType", SqlDbType.NVarChar, 50),
				new SqlParameter("@ParamDataSql", SqlDbType.NVarChar, -1),
				new SqlParameter("@LinkParamId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GlobalVar", SqlDbType.NVarChar, 50)
			};
			array[0].Value = (model.ID = Guid.NewGuid());
			array[1].Value = model.AppId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.ReportCode;
			array[5].Value = model.ParamName;
			array[6].Value = model.ParamLabel;
			array[7].Value = model.ParamDataType;
			array[8].Value = model.DefaultValue;
			array[9].Value = model.logicName;
			array[10].Value = model.SortId;
			array[11].Value = model.ParamDisplayType;
			array[12].Value = model.ParamDataSql;
			array[13].Value = model.LinkParamId;
			array[14].Value = model.GlobalVar;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00055FE8 File Offset: 0x000541E8
		public bool Update(rt_report_params model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update rt_report_params set ");
			stringBuilder.Append("AppId=@AppId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ReportCode=@ReportCode,");
			stringBuilder.Append("ParamName=@ParamName,");
			stringBuilder.Append("ParamLabel=@ParamLabel,");
			stringBuilder.Append("ParamDataType=@ParamDataType,");
			stringBuilder.Append("DefaultValue=@DefaultValue,");
			stringBuilder.Append("logicName=@logicName,");
			stringBuilder.Append("SortId=@SortId,");
			stringBuilder.Append("ParamDisplayType=@ParamDisplayType,");
			stringBuilder.Append("ParamDataSql=@ParamDataSql,");
			stringBuilder.Append("LinkParamId=@LinkParamId,");
			stringBuilder.Append("GlobalVar=@GlobalVar");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ReportCode", SqlDbType.Int, 4),
				new SqlParameter("@ParamName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ParamLabel", SqlDbType.NVarChar, 50),
				new SqlParameter("@ParamDataType", SqlDbType.NVarChar, 50),
				new SqlParameter("@DefaultValue", SqlDbType.NVarChar, 255),
				new SqlParameter("@logicName", SqlDbType.NVarChar, 50),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@ParamDisplayType", SqlDbType.NVarChar, 50),
				new SqlParameter("@ParamDataSql", SqlDbType.NVarChar, -1),
				new SqlParameter("@LinkParamId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GlobalVar", SqlDbType.NVarChar, 50),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ReportCode;
			array[4].Value = model.ParamName;
			array[5].Value = model.ParamLabel;
			array[6].Value = model.ParamDataType;
			array[7].Value = model.DefaultValue;
			array[8].Value = model.logicName;
			array[9].Value = model.SortId;
			array[10].Value = model.ParamDisplayType;
			array[11].Value = model.ParamDataSql;
			array[12].Value = model.LinkParamId;
			array[13].Value = model.GlobalVar;
			array[14].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00056308 File Offset: 0x00054508
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from rt_report_params ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00056388 File Offset: 0x00054588
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from rt_report_params ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x000563E4 File Offset: 0x000545E4
		public rt_report_params GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,AppId,ColumnId,ColumnPath,ReportCode,ParamName,ParamLabel,ParamDataType,DefaultValue,logicName,SortId,ParamDisplayType,ParamDataSql,LinkParamId,GlobalVar from rt_report_params ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			rt_report_params rt_report_params = new rt_report_params();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			rt_report_params result;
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

		// Token: 0x060004DD RID: 1245 RVA: 0x0005649C File Offset: 0x0005469C
		public rt_report_params DataRowToModel(DataRow row)
		{
			rt_report_params rt_report_params = new rt_report_params();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					rt_report_params.ID = new Guid(row["ID"].ToString());
				}
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					rt_report_params.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					rt_report_params.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					rt_report_params.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ReportCode"] != null && row["ReportCode"].ToString() != "")
				{
					rt_report_params.ReportCode = int.Parse(row["ReportCode"].ToString());
				}
				if (row["ParamName"] != null)
				{
					rt_report_params.ParamName = row["ParamName"].ToString();
				}
				if (row["ParamLabel"] != null)
				{
					rt_report_params.ParamLabel = row["ParamLabel"].ToString();
				}
				if (row["ParamDataType"] != null)
				{
					rt_report_params.ParamDataType = row["ParamDataType"].ToString();
				}
				if (row["DefaultValue"] != null)
				{
					rt_report_params.DefaultValue = row["DefaultValue"].ToString();
				}
				if (row["logicName"] != null)
				{
					rt_report_params.logicName = row["logicName"].ToString();
				}
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					rt_report_params.SortId = new int?(int.Parse(row["SortId"].ToString()));
				}
				if (row["ParamDisplayType"] != null)
				{
					rt_report_params.ParamDisplayType = row["ParamDisplayType"].ToString();
				}
				if (row["ParamDataSql"] != null)
				{
					rt_report_params.ParamDataSql = row["ParamDataSql"].ToString();
				}
				if (row["LinkParamId"] != null && row["LinkParamId"].ToString() != "")
				{
					rt_report_params.LinkParamId = new Guid(row["LinkParamId"].ToString());
				}
				if (row["GlobalVar"] != null)
				{
					rt_report_params.GlobalVar = row["GlobalVar"].ToString();
				}
			}
			return rt_report_params;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0005682C File Offset: 0x00054A2C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,AppId,ColumnId,ColumnPath,ReportCode,ParamName,ParamLabel,ParamDataType,DefaultValue,logicName,SortId,ParamDisplayType,ParamDataSql,LinkParamId,GlobalVar ");
			stringBuilder.Append(" FROM rt_report_params ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00056894 File Offset: 0x00054A94
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,AppId,ColumnId,ColumnPath,ReportCode,ParamName,ParamLabel,ParamDataType,DefaultValue,logicName,SortId,ParamDisplayType,ParamDataSql,LinkParamId,GlobalVar ");
			stringBuilder.Append(" FROM rt_report_params ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00056940 File Offset: 0x00054B40
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM rt_report_params ");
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

		// Token: 0x060004E1 RID: 1249 RVA: 0x000569B4 File Offset: 0x00054BB4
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from rt_report_params T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00056A78 File Offset: 0x00054C78
		public bool Delete(Guid appId, int columnId, int repairCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from rt_report_params ");
			stringBuilder.Append(" where AppId=@AppId and ColumnId=@ColumnId and ReportCode=@ReportCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ReportCode", SqlDbType.Int, 4)
			};
			array[0].Value = appId;
			array[1].Value = columnId;
			array[2].Value = repairCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
