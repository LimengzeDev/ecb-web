using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using JSSurvey.Model;
using YunEdu.DBUtility;

namespace JSSurvey.BLL
{
	// Token: 0x02000006 RID: 6
	public class jspj_survey_grade
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00004AF8 File Offset: 0x00002CF8
		public bool Exists(Guid Id, string GradeCode)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Id;
			array[1].Value = GradeCode;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_jspj_survey_grade_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004B78 File Offset: 0x00002D78
		public bool Add(jspj_survey_grade model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.Id;
			array[1].Value = model.GradeCode;
			int num;
			DbHelperSQL.RunProcedure("UP_jspj_survey_grade_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00004BFC File Offset: 0x00002DFC
		public bool Update(jspj_survey_grade model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.Id;
			array[1].Value = model.GradeCode;
			DbHelperSQL.RunProcedure("UP_jspj_survey_grade_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00004C84 File Offset: 0x00002E84
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_jspj_survey_grade_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004CE4 File Offset: 0x00002EE4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from jspj_survey_grade ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00004D40 File Offset: 0x00002F40
		public jspj_survey_grade GetModel(Guid Id, string GradeCode)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Id;
			array[1].Value = GradeCode;
			jspj_survey_grade jspj_survey_grade = new jspj_survey_grade();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_jspj_survey_grade_GetModel", array, "ds", null);
			jspj_survey_grade result;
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

		// Token: 0x0600003F RID: 63 RVA: 0x00004DF8 File Offset: 0x00002FF8
		public jspj_survey_grade DataRowToModel(DataRow row)
		{
			jspj_survey_grade jspj_survey_grade = new jspj_survey_grade();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					jspj_survey_grade.Id = new Guid(row["Id"].ToString());
				}
				if (row["GradeCode"] != null)
				{
					jspj_survey_grade.GradeCode = row["GradeCode"].ToString();
				}
			}
			return jspj_survey_grade;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00004E98 File Offset: 0x00003098
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM jspj_survey_grade ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00004F00 File Offset: 0x00003100
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM jspj_survey_grade ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004FAC File Offset: 0x000031AC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM jspj_survey_grade ");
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

		// Token: 0x06000043 RID: 67 RVA: 0x00005020 File Offset: 0x00003220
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
			stringBuilder.Append(")AS Row, T.*  from jspj_survey_grade T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000050E4 File Offset: 0x000032E4
		public string GetGradeName(Guid id, int SchoolColumnId, string SchoolYear)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" SELECT gradename FROM JC_GradeInfos ");
			stringBuilder.AppendLine(" INNER JOIN jspj_survey_grade ");
			stringBuilder.AppendLine(" ON JC_GradeInfos.GradeCode=jspj_survey_grade.gradeCode ");
			stringBuilder.AppendLine(" AND JC_GradeInfos.SchoolColumnId=@SchoolColumnId AND JC_GradeInfos.SchoolYear=@SchoolYear AND jspj_survey_grade.id=@id ORDER BY OrderId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = id;
			array[1].Value = SchoolColumnId;
			array[2].Value = SchoolYear;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (object obj in dataSet.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder2.Append(dataRow["gradename"] + ",");
			}
			if (stringBuilder2.Length > 0)
			{
				stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			}
			return stringBuilder2.ToString();
		}
	}
}
