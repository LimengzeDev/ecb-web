using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200004B RID: 75
	public class JC_Subjects
	{
		// Token: 0x060003FE RID: 1022 RVA: 0x000395E4 File Offset: 0x000377E4
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_Subjects");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00039648 File Offset: 0x00037848
		public bool Add(JC_Subjects model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_Subjects(");
			stringBuilder.Append("ID,TeacherNo,ColumnId,ColumnPath,TermID,GradeID,ClassID,SubjectCode,StatusCode,CreateDate,LastEditDate,LastEditBy,TName,SchoolYear)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@TeacherNo,@ColumnId,@ColumnPath,@TermID,@GradeID,@ClassID,@SubjectCode,@StatusCode,@CreateDate,@LastEditDate,@LastEditBy,@TName,@SchoolYear)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TName", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.TeacherNo;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.TermID;
			array[5].Value = model.GradeID;
			array[6].Value = model.ClassID;
			array[7].Value = model.SubjectCode;
			array[8].Value = model.StatusCode;
			array[9].Value = model.CreateDate;
			array[10].Value = model.LastEditDate;
			array[11].Value = model.LastEditBy;
			array[12].Value = model.TName;
			array[13].Value = model.SchoolYear;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x000398A4 File Offset: 0x00037AA4
		public bool Update(JC_Subjects model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_Subjects set ");
			stringBuilder.Append("TeacherNo=@TeacherNo,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermID=@TermID,");
			stringBuilder.Append("GradeID=@GradeID,");
			stringBuilder.Append("ClassID=@ClassID,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("StatusCode=@StatusCode,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("LastEditDate=@LastEditDate,");
			stringBuilder.Append("LastEditBy=@LastEditBy,");
			stringBuilder.Append("TName=@TName,");
			stringBuilder.Append("SchoolYear=@SchoolYear");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TName", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.TeacherNo;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermID;
			array[4].Value = model.GradeID;
			array[5].Value = model.ClassID;
			array[6].Value = model.SubjectCode;
			array[7].Value = model.StatusCode;
			array[8].Value = model.CreateDate;
			array[9].Value = model.LastEditDate;
			array[10].Value = model.LastEditBy;
			array[11].Value = model.TName;
			array[12].Value = model.SchoolYear;
			array[13].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00039B88 File Offset: 0x00037D88
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Subjects ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00039C00 File Offset: 0x00037E00
		public bool DeleteByClassID(Guid ClassID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Subjects ");
			stringBuilder.Append(" where ClassID=@ClassID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00039C78 File Offset: 0x00037E78
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Subjects ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00039CD0 File Offset: 0x00037ED0
		public JC_Subjects GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,TeacherNo,ColumnId,ColumnPath,TermID,GradeID,ClassID,SubjectCode,StatusCode,CreateDate,LastEditDate,LastEditBy,TName,SchoolYear from JC_Subjects ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_Subjects jc_Subjects = new JC_Subjects();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			JC_Subjects result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00039D80 File Offset: 0x00037F80
		public JC_Subjects DataRowToModel(DataRow row)
		{
			JC_Subjects jc_Subjects = new JC_Subjects();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					jc_Subjects.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["TeacherNo"] != null;
				if (flag3)
				{
					jc_Subjects.TeacherNo = row["TeacherNo"].ToString();
				}
				bool flag4 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag4)
				{
					jc_Subjects.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag5 = row["ColumnPath"] != null;
				if (flag5)
				{
					jc_Subjects.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag6 = row["TermID"] != null && row["TermID"].ToString() != "";
				if (flag6)
				{
					jc_Subjects.TermID = new Guid(row["TermID"].ToString());
				}
				bool flag7 = row["GradeID"] != null && row["GradeID"].ToString() != "";
				if (flag7)
				{
					jc_Subjects.GradeID = new Guid(row["GradeID"].ToString());
				}
				bool flag8 = row["ClassID"] != null && row["ClassID"].ToString() != "";
				if (flag8)
				{
					jc_Subjects.ClassID = new Guid(row["ClassID"].ToString());
				}
				bool flag9 = row["SubjectCode"] != null;
				if (flag9)
				{
					jc_Subjects.SubjectCode = row["SubjectCode"].ToString();
				}
				bool flag10 = row["StatusCode"] != null;
				if (flag10)
				{
					jc_Subjects.StatusCode = row["StatusCode"].ToString();
				}
				bool flag11 = row["CreateDate"] != null && row["CreateDate"].ToString() != "";
				if (flag11)
				{
					jc_Subjects.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				bool flag12 = row["LastEditDate"] != null && row["LastEditDate"].ToString() != "";
				if (flag12)
				{
					jc_Subjects.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				bool flag13 = row["LastEditBy"] != null && row["LastEditBy"].ToString() != "";
				if (flag13)
				{
					jc_Subjects.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				bool flag14 = row["TName"] != null;
				if (flag14)
				{
					jc_Subjects.TName = row["TName"].ToString();
				}
				bool flag15 = row["SchoolYear"] != null;
				if (flag15)
				{
					jc_Subjects.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_Subjects;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0003A134 File Offset: 0x00038334
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,TeacherNo,ColumnId,ColumnPath,TermID,GradeID,ClassID,SubjectCode,StatusCode,CreateDate,LastEditDate,LastEditBy,TName,SchoolYear ");
			stringBuilder.Append(" FROM JC_Subjects ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0003A198 File Offset: 0x00038398
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,TeacherNo,ColumnId,ColumnPath,TermID,GradeID,ClassID,SubjectCode,StatusCode,CreateDate,LastEditDate,LastEditBy,TName,SchoolYear ");
			stringBuilder.Append(" FROM JC_Subjects ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0003A23C File Offset: 0x0003843C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Subjects ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0003A2AC File Offset: 0x000384AC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_Subjects T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0003A378 File Offset: 0x00038578
		public DataSet GetTeacher(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.TeacherNo,b.UserID FROM dbo.JC_Subjects a");
			stringBuilder.Append(" LEFT JOIN dbo.UserInfos b ON a.TeacherNo=b.UserNo");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where StatusCode=1 and " + strWhere);
			}
			stringBuilder.Append(" GROUP BY a.TeacherNo,b.UserID");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0003A3E8 File Offset: 0x000385E8
		public DataSet GetGradeList(string SchoolYear, string TeacherNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select t.*,a.GradeName from (  ");
			stringBuilder.Append(" SELECT GradeId 'ID',TeacherNo FROM dbo.JC_ClassInfos UNION ");
			stringBuilder.Append(" SELECT GradeID 'ID',TeacherNo FROM dbo.JC_Subjects WHERE StatusCode=1");
			stringBuilder.Append(" ) t LEFT JOIN dbo.JC_GradeInfos a ON t.ID=a.ID ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"WHERE TeacherNo='",
				TeacherNo,
				"' AND SchoolYear='",
				SchoolYear,
				"'"
			}));
			stringBuilder.Append(" ORDER BY a.OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0003A47C File Offset: 0x0003867C
		public DataSet GetClassList(string GradeId, string TeacherNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT t.* from ( ");
			stringBuilder.Append(" SELECT ID ,TeacherNo,ClassName,GradeId FROM dbo.JC_ClassInfos ");
			stringBuilder.Append(" UNION SELECT ClassID 'ID',a.TeacherNo,b.ClassName,a.GradeID FROM dbo.JC_Subjects a");
			stringBuilder.Append(" LEFT JOIN dbo.JC_ClassInfos b ON a.ClassID=b.ID WHERE  StatusCode=1) t");
			stringBuilder.Append(string.Concat(new string[]
			{
				" where TeacherNo='",
				TeacherNo,
				"' and GradeID='",
				GradeId,
				"'"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0003A504 File Offset: 0x00038704
		public DataSet GetSubject(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DictText,SubjectCode FROM JC_Subjects a LEFT JOIN dbo.Site_Dictionary b ON a.SubjectCode=b.DictValue AND DictTypeId=28");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where  " + strWhere);
			}
			stringBuilder.Append(" GROUP BY DictText, SubjectCode,DictTextOrder ORDER BY DictTextOrder");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0003A568 File Offset: 0x00038768
		public DataSet GetClassTeacher(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.TeacherNo,b.UserID,a.TName,SubjectCode,ClassID,DictText FROM dbo.JC_Subjects a");
			stringBuilder.Append(" LEFT JOIN dbo.UserInfos b ON a.TeacherNo=b.UserNo LEFT JOIN dbo.Site_Dictionary c ON a.SubjectCode=c.DictValue AND DictTypeId=28");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where StatusCode=1 and " + strWhere);
			}
			stringBuilder.Append(" GROUP BY a.TeacherNo,b.UserID,a.TName,SubjectCode,ClassID,DictText,c.DictTextOrder ORDER BY c.DictTextOrder");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0003A5D8 File Offset: 0x000387D8
		public JC_Subjects GetModel(Guid ClassID, string SubjectCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,TeacherNo,ColumnId,ColumnPath,TermID,GradeID,ClassID,SubjectCode,StatusCode,CreateDate,LastEditDate,LastEditBy,TName,SchoolYear from JC_Subjects ");
			stringBuilder.Append(" where ClassID=@ClassID AND SubjectCode=@SubjectCode and StatusCode=1");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2)
			};
			array[0].Value = ClassID;
			array[1].Value = SubjectCode;
			JC_Subjects jc_Subjects = new JC_Subjects();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			JC_Subjects result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0003A6A4 File Offset: 0x000388A4
		public bool UpdateSubjectTeacher(Guid classId, string subjectCode, Guid teacherId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_TimeTable set TeacherId=@TeacherId where ClassId=@ClassId and SubjectCode=@SubjectCode;");
			stringBuilder.Append("update ecb_TimeTable_stu set TeacherId=@TeacherId where ClassId=@ClassId and SubjectNo=@SubjectCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = teacherId;
			array[1].Value = classId;
			array[2].Value = subjectCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
