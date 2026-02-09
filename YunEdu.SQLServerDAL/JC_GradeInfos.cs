using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000015 RID: 21
	public class JC_GradeInfos : IJC_GradeInfos
	{
		// Token: 0x06000120 RID: 288 RVA: 0x00012D38 File Offset: 0x00010F38
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_GradeInfos_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00012D9C File Offset: 0x00010F9C
		public bool Add(JC_GradeInfos model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@GradeName", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EduStageCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@GradeDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@ClassNum", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@EnterSchoolYear", SqlDbType.Int, 4)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.GradeName;
			array[3].Value = model.TermID;
			array[4].Value = model.EduStageCode;
			array[5].Value = model.GradeCode;
			array[6].Value = model.GradeDesc;
			array[7].Value = model.OrderId;
			array[8].Value = model.ClassNum;
			array[9].Value = model.SchoolColumnPath;
			array[10].Value = model.SchoolYear;
			array[11].Value = model.EnterSchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_GradeInfos_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00012F7C File Offset: 0x0001117C
		public bool Update(JC_GradeInfos model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@GradeName", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EduStageCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@GradeDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@ClassNum", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@EnterSchoolYear", SqlDbType.Int, 4)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.GradeName;
			array[3].Value = model.TermID;
			array[4].Value = model.EduStageCode;
			array[5].Value = model.GradeCode;
			array[6].Value = model.GradeDesc;
			array[7].Value = model.OrderId;
			array[8].Value = model.ClassNum;
			array[9].Value = model.SchoolColumnPath;
			array[10].Value = model.SchoolYear;
			array[11].Value = model.EnterSchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_GradeInfos_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0001315C File Offset: 0x0001135C
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_GradeInfos_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000131BC File Offset: 0x000113BC
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_GradeInfos ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00013218 File Offset: 0x00011418
		public JC_GradeInfos GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_GradeInfos jc_GradeInfos = new JC_GradeInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_GradeInfos_GetModel", array, "ds", null);
			JC_GradeInfos result;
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

		// Token: 0x06000126 RID: 294 RVA: 0x000132B4 File Offset: 0x000114B4
		public JC_GradeInfos DataRowToModel(DataRow row)
		{
			JC_GradeInfos jc_GradeInfos = new JC_GradeInfos();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_GradeInfos.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					jc_GradeInfos.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["GradeName"] != null)
				{
					jc_GradeInfos.GradeName = row["GradeName"].ToString();
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_GradeInfos.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["EnterSchoolYear"] != null && row["EnterSchoolYear"].ToString() != "")
				{
					jc_GradeInfos.EnterSchoolYear = int.Parse(row["EnterSchoolYear"].ToString());
				}
				if (row["EduStageCode"] != null)
				{
					jc_GradeInfos.EduStageCode = row["EduStageCode"].ToString();
				}
				if (row["GradeCode"] != null)
				{
					jc_GradeInfos.GradeCode = row["GradeCode"].ToString();
				}
				if (row["GradeDesc"] != null)
				{
					jc_GradeInfos.GradeDesc = row["GradeDesc"].ToString();
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					jc_GradeInfos.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["ClassNum"] != null && row["ClassNum"].ToString() != "")
				{
					jc_GradeInfos.ClassNum = new int?(int.Parse(row["ClassNum"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_GradeInfos.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_GradeInfos.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_GradeInfos;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000135CC File Offset: 0x000117CC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnId,GradeName,TermID,EduStageCode,GradeCode,GradeDesc,OrderId,EnterSchoolYear,ClassNum,SchoolColumnPath,SchoolYear ");
			stringBuilder.Append(" FROM JC_GradeInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00013634 File Offset: 0x00011834
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnId,GradeName,TermID,EduStageCode,GradeCode,GradeDesc,OrderId,EnterSchoolYear,ClassNum,SchoolColumnPath,SchoolYear ");
			stringBuilder.Append(" FROM JC_GradeInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000136E0 File Offset: 0x000118E0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_GradeInfos ");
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

		// Token: 0x0600012A RID: 298 RVA: 0x00013754 File Offset: 0x00011954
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
			stringBuilder.Append(")AS Row, T.*  from JC_GradeInfos T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00013818 File Offset: 0x00011A18
		public bool Update(string strSet, string strWhere)
		{
			bool result = false;
			StringBuilder stringBuilder = new StringBuilder();
			if (strSet.Trim() != string.Empty)
			{
				stringBuilder.Append("UPDATE dbo.JC_GradeInfos ");
				stringBuilder.Append(" SET " + strSet);
				if (strWhere.Trim() != string.Empty)
				{
					stringBuilder.Append(" WHERE " + strWhere);
				}
				int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
				result = (num > 0);
			}
			return result;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000138C0 File Offset: 0x00011AC0
		public DataSet GetGradeBySchoolYear(string Schoolid, string SchoolYear)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_GradeInfos ");
			stringBuilder.Append(string.Format(" where SchoolYear='{0}' and SchoolColumnId={1} order by OrderId", SchoolYear, Schoolid));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00013910 File Offset: 0x00011B10
		public DataSet GetGradeBySchoolId(string schoolId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("SELECT JC_GradeInfos.* FROM JC_GradeInfos");
			stringBuilder.AppendLine("INNER JOIN JC_TermInfos ON JC_GradeInfos.SchoolColumnId=JC_TermInfos.SchoolColumnId AND JC_GradeInfos.SchoolYear=JC_TermInfos.SchoolYear AND JC_TermInfos.IsCurrentTerm=1 ");
			stringBuilder.AppendFormat("WHERE JC_TermInfos.SchoolColumnId={0} ORDER BY JC_GradeInfos.OrderId", schoolId);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0001395C File Offset: 0x00011B5C
		public JC_GradeInfos GetGrade(int columnId, string gradeCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("SELECT a.* FROM JC_GradeInfos a");
			stringBuilder.AppendLine("INNER JOIN JC_TermInfos b ON a.SchoolColumnId=b.SchoolColumnId AND a.SchoolYear=b.SchoolYear AND b.IsCurrentTerm=1 ");
			stringBuilder.AppendFormat("WHERE b.SchoolColumnId=@ColumnId and a.GradeCode=@GradeCode ORDER BY a.OrderId", new object[0]);
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = columnId;
			array[1].Value = gradeCode;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_GradeInfos result;
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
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
