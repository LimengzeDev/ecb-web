using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000058 RID: 88
	public class rt_report_data : Irt_report_data
	{
		// Token: 0x060004CB RID: 1227 RVA: 0x000552BC File Offset: 0x000534BC
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ColumnId", "rt_report_data");
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x000552E0 File Offset: 0x000534E0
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
			int num = DbHelperSQL.RunProcedure("UP_rt_report_data_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00055380 File Offset: 0x00053580
		public bool Add(rt_report_data model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ReportCode", SqlDbType.Int, 4),
				new SqlParameter("@ReportName", SqlDbType.NVarChar, 255),
				new SqlParameter("@ReportSql", SqlDbType.NVarChar, -1),
				new SqlParameter("@ReportTemplate", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.AppId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.ReportCode;
			array[5].Value = model.ReportName;
			array[6].Value = model.ReportSql;
			array[7].Value = model.ReportTemplate;
			array[8].Value = model.IsEnabled;
			int num;
			DbHelperSQL.RunProcedure("UP_rt_report_data_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x000554F8 File Offset: 0x000536F8
		public bool Update(rt_report_data model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ReportCode", SqlDbType.Int, 4),
				new SqlParameter("@ReportName", SqlDbType.NVarChar, 255),
				new SqlParameter("@ReportSql", SqlDbType.NVarChar, -1),
				new SqlParameter("@ReportTemplate", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1)
			};
			array[0].Value = model.ID;
			array[1].Value = model.AppId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.ReportCode;
			array[5].Value = model.ReportName;
			array[6].Value = model.ReportSql;
			array[7].Value = model.ReportTemplate;
			array[8].Value = model.IsEnabled;
			DbHelperSQL.RunProcedure("UP_rt_report_data_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00055670 File Offset: 0x00053870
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
			DbHelperSQL.RunProcedure("UP_rt_report_data_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0005570C File Offset: 0x0005390C
		public rt_report_data GetModel(Guid AppId, int ColumnId, int ReportCode)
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
			rt_report_data rt_report_data = new rt_report_data();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_rt_report_data_GetModel", array, "ds", null);
			rt_report_data result;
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

		// Token: 0x060004D1 RID: 1233 RVA: 0x000557E8 File Offset: 0x000539E8
		public rt_report_data DataRowToModel(DataRow row)
		{
			rt_report_data rt_report_data = new rt_report_data();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					rt_report_data.ID = new Guid(row["ID"].ToString());
				}
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					rt_report_data.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					rt_report_data.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					rt_report_data.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ReportCode"] != null && row["ReportCode"].ToString() != "")
				{
					rt_report_data.ReportCode = int.Parse(row["ReportCode"].ToString());
				}
				if (row["ReportName"] != null)
				{
					rt_report_data.ReportName = row["ReportName"].ToString();
				}
				if (row["ReportSql"] != null)
				{
					rt_report_data.ReportSql = row["ReportSql"].ToString();
				}
				if (row["ReportTemplate"] != null)
				{
					rt_report_data.ReportTemplate = row["ReportTemplate"].ToString();
				}
				if (row["IsEnabled"] != null && row["IsEnabled"].ToString() != "")
				{
					if (row["IsEnabled"].ToString() == "1" || row["IsEnabled"].ToString().ToLower() == "true")
					{
						rt_report_data.IsEnabled = true;
					}
					else
					{
						rt_report_data.IsEnabled = false;
					}
				}
			}
			return rt_report_data;
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00055A8C File Offset: 0x00053C8C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,AppId,ColumnId,ColumnPath,ReportCode,ReportName,ReportSql,ReportTemplate,IsEnabled ");
			stringBuilder.Append(" FROM rt_report_data ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00055AF4 File Offset: 0x00053CF4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,AppId,ColumnId,ColumnPath,ReportCode,ReportName,ReportSql,ReportTemplate,IsEnabled ");
			stringBuilder.Append(" FROM rt_report_data ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00055BA0 File Offset: 0x00053DA0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM rt_report_data ");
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

		// Token: 0x060004D5 RID: 1237 RVA: 0x00055C14 File Offset: 0x00053E14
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
			stringBuilder.Append(")AS Row, T.*  from rt_report_data T ");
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
