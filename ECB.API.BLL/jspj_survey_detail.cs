using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000060 RID: 96
	public class jspj_survey_detail
	{
		// Token: 0x0600066C RID: 1644 RVA: 0x00061434 File Offset: 0x0005F634
		public bool Exists(Guid TeacherNo)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TeacherNo", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TeacherNo;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_jspj_survey_detail_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00061498 File Offset: 0x0005F698
		public bool Add(jspj_survey_detail model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SurveyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LevelId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Score", SqlDbType.Int, 4),
				new SqlParameter("@InfoText", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SurveyId;
			array[2].Value = model.ItemId;
			array[3].Value = model.UserId;
			array[4].Value = model.LevelId;
			array[5].Value = model.Score;
			array[6].Value = model.InfoText;
			array[7].Value = model.CreateDate;
			array[8].Value = model.SchoolColumnId;
			array[9].Value = model.SchoolColumnPath;
			array[10].Value = model.GradeId;
			array[11].Value = model.ClassId;
			array[12].Value = model.TeacherUserId;
			array[13].Value = model.SubjectCode;
			int num;
			DbHelperSQL.RunProcedure("UP_jspj_survey_detail_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x000616D0 File Offset: 0x0005F8D0
		public bool Update(jspj_survey_detail model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SurveyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LevelId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Score", SqlDbType.Int, 4),
				new SqlParameter("@InfoText", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.Id;
			array[1].Value = model.SurveyId;
			array[2].Value = model.ItemId;
			array[3].Value = model.UserId;
			array[4].Value = model.LevelId;
			array[5].Value = model.Score;
			array[6].Value = model.InfoText;
			array[7].Value = model.CreateDate;
			array[8].Value = model.SchoolColumnId;
			array[9].Value = model.SchoolColumnPath;
			array[10].Value = model.GradeId;
			array[11].Value = model.ClassId;
			array[12].Value = model.TeacherUserId;
			array[13].Value = model.SubjectCode;
			DbHelperSQL.RunProcedure("UP_jspj_survey_detail_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0006190C File Offset: 0x0005FB0C
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_jspj_survey_detail_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0006196C File Offset: 0x0005FB6C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from jspj_survey_detail ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x000619C8 File Offset: 0x0005FBC8
		public jspj_survey_detail GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			jspj_survey_detail jspj_survey_detail = new jspj_survey_detail();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_jspj_survey_detail_GetModel", array, "ds", null);
			jspj_survey_detail result;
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

		// Token: 0x06000672 RID: 1650 RVA: 0x00061A64 File Offset: 0x0005FC64
		public jspj_survey_detail DataRowToModel(DataRow row)
		{
			jspj_survey_detail jspj_survey_detail = new jspj_survey_detail();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					jspj_survey_detail.Id = new Guid(row["Id"].ToString());
				}
				if (row["SurveyId"] != null && row["SurveyId"].ToString() != "")
				{
					jspj_survey_detail.SurveyId = new Guid(row["SurveyId"].ToString());
				}
				if (row["ItemId"] != null && row["ItemId"].ToString() != "")
				{
					jspj_survey_detail.ItemId = new Guid(row["ItemId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					jspj_survey_detail.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["LevelId"] != null && row["LevelId"].ToString() != "")
				{
					jspj_survey_detail.LevelId = new Guid(row["LevelId"].ToString());
				}
				if (row["Score"] != null && row["Score"].ToString() != "")
				{
					jspj_survey_detail.Score = int.Parse(row["Score"].ToString());
				}
				if (row["InfoText"] != null)
				{
					jspj_survey_detail.InfoText = row["InfoText"].ToString();
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jspj_survey_detail.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					jspj_survey_detail.SchoolColumnId = int.Parse(row["SchoolColumnId"].ToString());
				}
				if (row["SchoolColumnPath"] != null)
				{
					jspj_survey_detail.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					jspj_survey_detail.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					jspj_survey_detail.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["TeacherUserId"] != null && row["TeacherUserId"].ToString() != "")
				{
					jspj_survey_detail.TeacherUserId = new Guid(row["TeacherUserId"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					jspj_survey_detail.SubjectCode = row["SubjectCode"].ToString();
				}
			}
			return jspj_survey_detail;
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00061E7C File Offset: 0x0006007C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,SurveyId,ItemId,UserId,LevelId,Score,InfoText,CreateDate,SchoolColumnId,SchoolColumnPath,GradeId,ClassId,TeacherUserId,SubjectCode ");
			stringBuilder.Append(" FROM jspj_survey_detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00061EE4 File Offset: 0x000600E4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,SurveyId,ItemId,UserId,LevelId,Score,InfoText,CreateDate,SchoolColumnId,SchoolColumnPath,GradeId,ClassId,TeacherUserId,SubjectCode ");
			stringBuilder.Append(" FROM jspj_survey_detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00061F90 File Offset: 0x00060190
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select COUNT(DISTINCT UserId)  ");
			stringBuilder.Append(" from jspj_survey_detail ");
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

		// Token: 0x06000676 RID: 1654 RVA: 0x00062010 File Offset: 0x00060210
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
			stringBuilder.Append(")AS Row, T.*  from jspj_survey_detail T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x000620D4 File Offset: 0x000602D4
		public bool DeleteBySurveyId(Guid SurveyId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from jspj_survey_detail ");
			stringBuilder.Append(" where SurveyId = '" + SurveyId + "'  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00062134 File Offset: 0x00060334
		public DataSet GetList(string filename, string tabname, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  " + filename);
			stringBuilder.Append(" FROM  " + tabname);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x000621A8 File Offset: 0x000603A8
		public bool Exists(string FileName, Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from jspj_survey_detail");
			stringBuilder.Append(" where " + FileName + "=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0006221C File Offset: 0x0006041C
		public DataSet GetTabList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT (SELECT TOP 1 Score FROM dbo.jspj_model_level WHERE ModelId=s.ModelId ORDER BY Score DESC)*(SELECT COUNT(*) FROM dbo.jspj_survey_selectItems WHERE ID=d.SurveyId) _sum,floor(SUM(Score)/(COUNT(u.UserId)/(SELECT COUNT(Id) FROM dbo.jspj_survey_selectItems WHERE Id=d.SurveyId)) ) _count,u.TName,GradeName,ClassName ");
			stringBuilder.Append(" INTO #_AgvCount FROM dbo.jspj_survey_detail d ");
			stringBuilder.Append("  LEFT JOIN UserInfos u ON d.TeacherUserId=u.UserID ");
			stringBuilder.Append("  LEFT JOIN dbo.JC_GradeInfos G ON G.ID=GradeID ");
			stringBuilder.Append("  LEFT JOIN dbo.JC_ClassInfos c ON c.ID=ClassID");
			stringBuilder.Append("  LEFT JOIN dbo.jspj_survey s ON s.Id=d.SurveyId ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("  GROUP BY s.ModelId,d.SurveyId,u.TName,GradeName,ClassName");
			stringBuilder.Append("  SELECT GradeName 年级,ClassName 班级,TName 教师姓名,  CASE");
			stringBuilder.Append("  WHEN _count>=_sum*0.9 THEN '优秀('+convert(varchar,_count)+')'");
			stringBuilder.Append("  WHEN _count>=_sum*0.8 and _count<_sum*0.9 THEN '良好('+convert(varchar,_count)+')'");
			stringBuilder.Append("  WHEN _count>=_sum*0.6 and _count<_sum*0.8 THEN '合格('+convert(varchar,_count)+')'");
			stringBuilder.Append("  WHEN _count<_sum*0.6 THEN '不合格('+convert(varchar,_count)+')'");
			stringBuilder.Append("  END 统计结果 FROM  #_AgvCount drop table  #_AgvCount");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
