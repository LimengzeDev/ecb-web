using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200004D RID: 77
	public class JC_GradeInfos
	{
		// Token: 0x06000519 RID: 1305 RVA: 0x0004B7A4 File Offset: 0x000499A4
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

		// Token: 0x0600051A RID: 1306 RVA: 0x0004B808 File Offset: 0x00049A08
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

		// Token: 0x0600051B RID: 1307 RVA: 0x0004B9E8 File Offset: 0x00049BE8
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

		// Token: 0x0600051C RID: 1308 RVA: 0x0004BBC8 File Offset: 0x00049DC8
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

		// Token: 0x0600051D RID: 1309 RVA: 0x0004BC28 File Offset: 0x00049E28
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_GradeInfos ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0004BC84 File Offset: 0x00049E84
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

		// Token: 0x0600051F RID: 1311 RVA: 0x0004BD20 File Offset: 0x00049F20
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

		// Token: 0x06000520 RID: 1312 RVA: 0x0004C038 File Offset: 0x0004A238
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

		// Token: 0x06000521 RID: 1313 RVA: 0x0004C0A0 File Offset: 0x0004A2A0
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

		// Token: 0x06000522 RID: 1314 RVA: 0x0004C14C File Offset: 0x0004A34C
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

		// Token: 0x06000523 RID: 1315 RVA: 0x0004C1C0 File Offset: 0x0004A3C0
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

		// Token: 0x06000524 RID: 1316 RVA: 0x0004C284 File Offset: 0x0004A484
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

		// Token: 0x06000525 RID: 1317 RVA: 0x0004C32C File Offset: 0x0004A52C
		public DataSet GetGradeBySchoolYear(string Schoolid, string SchoolYear)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_GradeInfos ");
			stringBuilder.Append(string.Format(" where SchoolYear='{0}' and SchoolColumnId={1} order by OrderId", SchoolYear, Schoolid));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0004C37C File Offset: 0x0004A57C
		public DataSet GetGradeBySchoolId(string schoolId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("SELECT JC_GradeInfos.* FROM JC_GradeInfos");
			stringBuilder.AppendLine("INNER JOIN JC_TermInfos ON JC_GradeInfos.SchoolColumnId=JC_TermInfos.SchoolColumnId AND JC_GradeInfos.SchoolYear=JC_TermInfos.SchoolYear AND JC_TermInfos.IsCurrentTerm=1 ");
			stringBuilder.AppendFormat("WHERE JC_TermInfos.SchoolColumnId={0} ORDER BY JC_GradeInfos.OrderId", schoolId);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0004C3C8 File Offset: 0x0004A5C8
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

		// Token: 0x06000528 RID: 1320 RVA: 0x0004C4AC File Offset: 0x0004A6AC
		public DataSet GetGradeByHeadTeacher(int schoolId, string userCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM dbo.JC_GradeInfos");
			stringBuilder.Append(" WHERE ID IN(SELECT GradeId FROM dbo.JC_ClassInfos WHERE TeacherNo='" + userCode + "')");
			stringBuilder.Append(" AND SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=" + schoolId + " and IsCurrentTerm=1)");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0004C510 File Offset: 0x0004A710
		public DataSet GetGradeByHeadTeacherWithStudentName(int schoolId, string userCode, string name)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM dbo.JC_GradeInfos");
			stringBuilder.Append(" WHERE ID IN(SELECT GradeId FROM dbo.JC_ClassInfos WHERE TeacherNo='" + userCode + "' ");
			if (name.Trim() != "")
			{
				stringBuilder.Append(" and  ID in(select distinct ClassID from JC_StudentInfos where  charindex('" + name + "',StudentName)>0 )");
			}
			stringBuilder.Append(")");
			stringBuilder.Append(" AND SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=" + schoolId + " and IsCurrentTerm=1)");
			stringBuilder.AppendLine("  ORDER BY JC_GradeInfos.OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0004C5BC File Offset: 0x0004A7BC
		public DataSet GetGradeBySchoolIdWithStudentName(string schoolId, string name)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("SELECT JC_GradeInfos.* FROM JC_GradeInfos");
			stringBuilder.AppendLine("INNER JOIN JC_TermInfos ON JC_GradeInfos.SchoolColumnId=JC_TermInfos.SchoolColumnId AND JC_GradeInfos.SchoolYear=JC_TermInfos.SchoolYear AND JC_TermInfos.IsCurrentTerm=1 ");
			stringBuilder.AppendFormat("WHERE JC_TermInfos.SchoolColumnId={0}", schoolId);
			if (name.Trim() != "")
			{
				stringBuilder.Append(" and JC_GradeInfos.ID IN(SELECT GradeId FROM dbo.JC_ClassInfos WHERE  ID in(select distinct ClassID from JC_StudentInfos where  charindex('" + name + "',StudentName)>0 )) ");
			}
			stringBuilder.AppendLine(" ORDER BY JC_GradeInfos.OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
