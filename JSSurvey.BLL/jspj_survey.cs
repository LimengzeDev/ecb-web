using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using JSSurvey.Model;
using YunEdu.DBUtility;

namespace JSSurvey.BLL
{
	// Token: 0x02000004 RID: 4
	public class jspj_survey
	{
		// Token: 0x0600001B RID: 27 RVA: 0x00002E44 File Offset: 0x00001044
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_jspj_survey_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002EA8 File Offset: 0x000010A8
		public bool Add(jspj_survey model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Title", SqlDbType.NVarChar, 255),
				new SqlParameter("@ModelId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StartDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime),
				new SqlParameter("@Memo", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsOpen", SqlDbType.Bit, 1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@DeptId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.Title;
			array[2].Value = model.ModelId;
			array[3].Value = model.StartDate;
			array[4].Value = model.EndDate;
			array[5].Value = model.Memo;
			array[6].Value = model.IsOpen;
			array[7].Value = model.CreateDate;
			array[8].Value = model.CreateUserId;
			array[9].Value = model.SchoolColumnId;
			array[10].Value = model.SchoolColumnPath;
			array[11].Value = model.DeptId;
			array[12].Value = model.DeptPath;
			array[13].Value = model.TermId;
			int num;
			DbHelperSQL.RunProcedure("UP_jspj_survey_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000030D8 File Offset: 0x000012D8
		public bool Update(jspj_survey model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Title", SqlDbType.NVarChar, 255),
				new SqlParameter("@ModelId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StartDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime),
				new SqlParameter("@Memo", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsOpen", SqlDbType.Bit, 1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@DeptId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.Title;
			array[2].Value = model.ModelId;
			array[3].Value = model.StartDate;
			array[4].Value = model.EndDate;
			array[5].Value = model.Memo;
			array[6].Value = model.IsOpen;
			array[7].Value = model.CreateDate;
			array[8].Value = model.CreateUserId;
			array[9].Value = model.SchoolColumnId;
			array[10].Value = model.SchoolColumnPath;
			array[11].Value = model.DeptId;
			array[12].Value = model.DeptPath;
			array[13].Value = model.TermId;
			DbHelperSQL.RunProcedure("UP_jspj_survey_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003308 File Offset: 0x00001508
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_jspj_survey_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00003368 File Offset: 0x00001568
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from jspj_survey ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000033C4 File Offset: 0x000015C4
		public jspj_survey GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			jspj_survey jspj_survey = new jspj_survey();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_jspj_survey_GetModel", array, "ds", null);
			jspj_survey result;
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

		// Token: 0x06000021 RID: 33 RVA: 0x00003460 File Offset: 0x00001660
		public jspj_survey DataRowToModel(DataRow row)
		{
			jspj_survey jspj_survey = new jspj_survey();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					jspj_survey.Id = new Guid(row["Id"].ToString());
				}
				if (row["Title"] != null)
				{
					jspj_survey.Title = row["Title"].ToString();
				}
				if (row["ModelId"] != null && row["ModelId"].ToString() != "")
				{
					jspj_survey.ModelId = new Guid(row["ModelId"].ToString());
				}
				if (row["StartDate"] != null && row["StartDate"].ToString() != "")
				{
					jspj_survey.StartDate = DateTime.Parse(row["StartDate"].ToString());
				}
				if (row["EndDate"] != null && row["EndDate"].ToString() != "")
				{
					jspj_survey.EndDate = DateTime.Parse(row["EndDate"].ToString());
				}
				if (row["Memo"] != null)
				{
					jspj_survey.Memo = row["Memo"].ToString();
				}
				if (row["IsOpen"] != null && row["IsOpen"].ToString() != "")
				{
					if (row["IsOpen"].ToString() == "1" || row["IsOpen"].ToString().ToLower() == "true")
					{
						jspj_survey.IsOpen = true;
					}
					else
					{
						jspj_survey.IsOpen = false;
					}
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jspj_survey.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					jspj_survey.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					jspj_survey.SchoolColumnId = int.Parse(row["SchoolColumnId"].ToString());
				}
				if (row["SchoolColumnPath"] != null)
				{
					jspj_survey.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["DeptId"] != null && row["DeptId"].ToString() != "")
				{
					jspj_survey.DeptId = int.Parse(row["DeptId"].ToString());
				}
				if (row["DeptPath"] != null)
				{
					jspj_survey.DeptPath = row["DeptPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					jspj_survey.TermId = new Guid(row["TermId"].ToString());
				}
			}
			return jspj_survey;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003894 File Offset: 0x00001A94
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM jspj_survey ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000038FC File Offset: 0x00001AFC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM jspj_survey ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000039A8 File Offset: 0x00001BA8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM jspj_survey ");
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

		// Token: 0x06000025 RID: 37 RVA: 0x00003A1C File Offset: 0x00001C1C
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
			stringBuilder.Append(")AS Row, T.*  from jspj_survey T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003AE0 File Offset: 0x00001CE0
		public DataSet GetList(string fileName, string tabName, string getWhere, string order)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT " + fileName);
			stringBuilder.Append("  FROM " + tabName);
			if (!string.IsNullOrEmpty(getWhere))
			{
				stringBuilder.Append("  WHERE " + getWhere);
			}
			if (!string.IsNullOrEmpty(getWhere))
			{
				stringBuilder.Append("  ORDER BY " + order);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003B68 File Offset: 0x00001D68
		public DataSet GetList(string fileName, string tabName, string getWhere, string order, string group)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT " + fileName);
			stringBuilder.Append("  FROM " + tabName);
			if (!string.IsNullOrEmpty(getWhere))
			{
				stringBuilder.Append("  WHERE " + getWhere);
			}
			if (!string.IsNullOrEmpty(group))
			{
				stringBuilder.Append("  GROUP BY " + group);
			}
			if (!string.IsNullOrEmpty(getWhere))
			{
				stringBuilder.Append("  ORDER BY " + order);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
