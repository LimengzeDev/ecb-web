using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200004F RID: 79
	public class JC_Homeworks
	{
		// Token: 0x0600053A RID: 1338 RVA: 0x0004D064 File Offset: 0x0004B264
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_Homeworks");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0004D0CC File Offset: 0x0004B2CC
		public bool Add(JC_Homeworks model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_Homeworks(");
			stringBuilder.Append("ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,SubjectCode,Contents,NoteDate,UserID,FinishDate,SchoolYear,Pictures,IsFinished)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@SchoolColumnID,@SchoolColumnPath,@GradeID,@ClassID,@TermID,@SubjectCode,@Contents,@NoteDate,@UserID,@FinishDate,@SchoolYear,@Pictures,@IsFinished)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Contents", SqlDbType.NVarChar, -1),
				new SqlParameter("@NoteDate", SqlDbType.DateTime),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FinishDate", SqlDbType.DateTime),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@Pictures", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsFinished", SqlDbType.Int, 4)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.GradeID;
			array[4].Value = model.ClassID;
			array[5].Value = model.TermID;
			array[6].Value = model.SubjectCode;
			array[7].Value = model.Contents;
			array[8].Value = model.NoteDate;
			array[9].Value = model.UserID;
			array[10].Value = model.FinishDate;
			array[11].Value = model.SchoolYear;
			array[12].Value = model.Pictures;
			array[13].Value = model.IsFinished;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0004D33C File Offset: 0x0004B53C
		public bool Update(JC_Homeworks model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_Homeworks set ");
			stringBuilder.Append("SchoolColumnID=@SchoolColumnID,");
			stringBuilder.Append("SchoolColumnPath=@SchoolColumnPath,");
			stringBuilder.Append("GradeID=@GradeID,");
			stringBuilder.Append("ClassID=@ClassID,");
			stringBuilder.Append("TermID=@TermID,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("Contents=@Contents,");
			stringBuilder.Append("NoteDate=@NoteDate,");
			stringBuilder.Append("UserID=@UserID,");
			stringBuilder.Append("FinishDate=@FinishDate,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("Pictures=@Pictures,");
			stringBuilder.Append("IsFinished=@IsFinished");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Contents", SqlDbType.NVarChar, -1),
				new SqlParameter("@NoteDate", SqlDbType.DateTime),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FinishDate", SqlDbType.DateTime),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@Pictures", SqlDbType.NVarChar, -1),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsFinished", SqlDbType.Int, 4)
			};
			array[0].Value = model.SchoolColumnID;
			array[1].Value = model.SchoolColumnPath;
			array[2].Value = model.GradeID;
			array[3].Value = model.ClassID;
			array[4].Value = model.TermID;
			array[5].Value = model.SubjectCode;
			array[6].Value = model.Contents;
			array[7].Value = model.NoteDate;
			array[8].Value = model.UserID;
			array[9].Value = model.FinishDate;
			array[10].Value = model.SchoolYear;
			array[11].Value = model.Pictures;
			array[12].Value = model.ID;
			array[13].Value = model.IsFinished;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0004D630 File Offset: 0x0004B830
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Homeworks ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0004D6B0 File Offset: 0x0004B8B0
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Homeworks ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0004D70C File Offset: 0x0004B90C
		public JC_Homeworks GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from JC_Homeworks ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_Homeworks jc_Homeworks = new JC_Homeworks();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_Homeworks result;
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

		// Token: 0x06000540 RID: 1344 RVA: 0x0004D7C4 File Offset: 0x0004B9C4
		public JC_Homeworks DataRowToModel(DataRow row)
		{
			JC_Homeworks jc_Homeworks = new JC_Homeworks();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_Homeworks.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_Homeworks.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_Homeworks.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["GradeID"] != null && row["GradeID"].ToString() != "")
				{
					jc_Homeworks.GradeID = new Guid(row["GradeID"].ToString());
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_Homeworks.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_Homeworks.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					jc_Homeworks.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["Contents"] != null)
				{
					jc_Homeworks.Contents = row["Contents"].ToString();
				}
				if (row["NoteDate"] != null && row["NoteDate"].ToString() != "")
				{
					jc_Homeworks.NoteDate = new DateTime?(DateTime.Parse(row["NoteDate"].ToString()));
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					jc_Homeworks.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["FinishDate"] != null && row["FinishDate"].ToString() != "")
				{
					jc_Homeworks.FinishDate = new DateTime?(DateTime.Parse(row["FinishDate"].ToString()));
				}
				if (row["SchoolYear"] != null)
				{
					jc_Homeworks.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["Pictures"] != null)
				{
					jc_Homeworks.Pictures = row["Pictures"].ToString();
				}
				if (row["IsFinished"] != null && row["IsFinished"].ToString() != "")
				{
					jc_Homeworks.IsFinished = int.Parse(row["IsFinished"].ToString());
				}
			}
			return jc_Homeworks;
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0004DBA0 File Offset: 0x0004BDA0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_Homeworks ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0004DC08 File Offset: 0x0004BE08
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_Homeworks ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0004DCB4 File Offset: 0x0004BEB4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Homeworks ");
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

		// Token: 0x06000544 RID: 1348 RVA: 0x0004DD28 File Offset: 0x0004BF28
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
			stringBuilder.Append(")AS Row, T.*  from JC_Homeworks T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0004DDEC File Offset: 0x0004BFEC
		public DataSet GetWorkListByPage(string strWhere, string orderby, int startIndex, int endIndex)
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
			stringBuilder.Append(")AS Row, T.*  from (select a.*,b.*,c.TName,d.ClassName from JC_Homeworks a left join Site_Dictionary b on b.DictTypeId='28' and a.SubjectCode=b.DictValue ");
			stringBuilder.Append(" left join UserInfos c on a.UserID=c.UserID left join JC_ClassInfos d on a.ClassID=d.ID ) T  ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0004DEBC File Offset: 0x0004C0BC
		public int GetWorkListRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT COUNT(1) FROM JC_Homeworks a left join Site_Dictionary b on b.DictTypeId='28' and a.SubjectCode=b.DictValue ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" WHERE " + strWhere);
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

		// Token: 0x06000547 RID: 1351 RVA: 0x0004DF30 File Offset: 0x0004C130
		public DataSet GetWorkList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.ClassName,c.DictText from JC_Homeworks a left join JC_ClassInfos b on a.ClassID=b.ID left join Site_Dictionary c on c.DictTypeId='28' and a.SubjectCode=c.DictValue ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0004DF8C File Offset: 0x0004C18C
		public DataSet GetWorkNoPostList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.Photo,b.StudentName,(select COUNT(1) from JC_StudentInfos v where v.ClassId=a.ClassId) as stuCount from JC_Homework_NoPost a left join  ");
			stringBuilder.Append("JC_StudentInfos b on a.UserID=b.ID  ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0004DFF4 File Offset: 0x0004C1F4
		public DataSet GetSchoolList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.ID,b.TermName,b.SchoolYear,c.AreaName from aspnet_Membership a ");
			stringBuilder.Append("left join JC_TermInfos b on a.ColumnId=b.SchoolColumnId and b.IsCurrentTerm=1 ");
			stringBuilder.Append("left join BM_Areas c on a.ColumnId=c.ColumnId and c.IsSchool<>0 ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0004E068 File Offset: 0x0004C268
		public DataSet GetWorkStatisticsList(string Id, string startDate, string endDate, string ClassId, string SubjectCode, string columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select CONVERT(char(10),FinishDate,120) as NoteDate,sum(stuCount) as stuCount,sum(NoPostCount) as NoPostCount,COUNT(a.ID) as homeworkCount from ( ");
			stringBuilder.Append("select a.ID,a.FinishDate,b.*,(select COUNT(1) from JC_Homework_NoPost v where v.ClassId=b.ClassId and v.HomeworkID=a.ID) NoPostCount from JC_Homeworks a,( ");
			stringBuilder.Append("select b.ID as ClassId,b.ClassName,c.ID as GradeId,(select COUNT(1) from JC_StudentInfos v where v.ClassId=a.ClassId) as stuCount, ");
			stringBuilder.Append("a.SubjectCode,d.DictText from JC_Subjects a left join JC_ClassInfos b on a.ClassID=b.ID left join JC_GradeInfos c on a.GradeID=c.ID ");
			stringBuilder.Append("left join Site_Dictionary d on a.SubjectCode=d.DictValue and d.DictTypeId='28' ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"where a.StatusCode=1 and a.ColumnId=",
				columnId,
				" and c.SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=",
				columnId,
				" and IsCurrentTerm=1) "
			}));
			if (ClassId.Trim() != "")
			{
				stringBuilder.Append("and b.ID='" + ClassId + "' ");
			}
			if (SubjectCode.Trim() != "")
			{
				stringBuilder.Append("and a.SubjectCode='" + SubjectCode + "' ");
			}
			stringBuilder.Append(") b where a.ClassID=b.ClassId and a.SubjectCode=b.SubjectCode  ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"and CONVERT(char(10),a.FinishDate,120)>='",
				startDate,
				"' and CONVERT(char(10),a.FinishDate,120)<='",
				endDate,
				"' "
			}));
			stringBuilder.Append(") a group by CONVERT(char(10),FinishDate,120) ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0004E1B0 File Offset: 0x0004C3B0
		public DataSet GetWorkStatisticsList_month(string Id, string startDate, string endDate, string ClassId, string SubjectCode, string columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select isnull(sum(stuCount),0) as stuCount,isnull(sum(NoPostCount),0) as NoPostCount,COUNT(a.ID) as homeworkCount from ( ");
			stringBuilder.Append("select a.ID,a.FinishDate,b.*,(select COUNT(1) from JC_Homework_NoPost v where v.ClassId=b.ClassId and v.HomeworkID=a.ID) NoPostCount from JC_Homeworks a,( ");
			stringBuilder.Append("select b.ID as ClassId,b.ClassName,c.ID as GradeId,(select COUNT(1) from JC_StudentInfos v where v.ClassId=a.ClassId) as stuCount, ");
			stringBuilder.Append("a.SubjectCode,d.DictText from JC_Subjects a left join JC_ClassInfos b on a.ClassID=b.ID left join JC_GradeInfos c on a.GradeID=c.ID ");
			stringBuilder.Append("left join Site_Dictionary d on a.SubjectCode=d.DictValue and d.DictTypeId='28' ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"where a.StatusCode=1 and a.ColumnId=",
				columnId,
				" and a.TeacherNo=(select UserNo from UserInfos where UserID='",
				Id,
				"') and c.SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=",
				columnId,
				" and IsCurrentTerm=1) "
			}));
			if (ClassId.Trim() != "")
			{
				stringBuilder.Append("and b.ID='" + ClassId + "' ");
			}
			if (SubjectCode.Trim() != "")
			{
				stringBuilder.Append("and a.SubjectCode='" + SubjectCode + "' ");
			}
			stringBuilder.Append(") b where a.ClassID=b.ClassId and a.SubjectCode=b.SubjectCode and a.UserID='" + Id + "' ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"and CONVERT(char(10),a.FinishDate,120)>='",
				startDate,
				"' and CONVERT(char(10),a.FinishDate,120)<='",
				endDate,
				"' "
			}));
			stringBuilder.Append(") a ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0004E310 File Offset: 0x0004C510
		public DataSet GetWorkListBySearch(string strWhere, string orderby, string startDate, string endDate, string ClassId, string SubjectCode)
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
			stringBuilder.Append(")AS Row, T.*  from (select a.*,b.*,c.TName,d.ClassName from JC_Homeworks a left join Site_Dictionary b on b.DictTypeId='28' and a.SubjectCode=b.DictValue ");
			stringBuilder.Append(" left join UserInfos c on a.UserID=c.UserID left join JC_ClassInfos d on a.ClassID=d.ID ) T  ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT where 1=1");
			if (!string.IsNullOrEmpty(startDate.Trim()))
			{
				stringBuilder.Append(" and TT.NoteDate>='" + startDate + "'");
			}
			if (!string.IsNullOrEmpty(endDate.Trim()))
			{
				stringBuilder.Append(" and TT.NoteDate<='" + endDate + "'");
			}
			if (!string.IsNullOrEmpty(ClassId.Trim()))
			{
				stringBuilder.Append(" and TT.ClassID='" + ClassId + "'");
			}
			if (!string.IsNullOrEmpty(SubjectCode.Trim()))
			{
				stringBuilder.Append(" and TT.SubjectCode='" + SubjectCode + "'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0004E46C File Offset: 0x0004C66C
		public DataTable getPassInfo(Guid ID, Guid ClassId)
		{
			string sqlstring = string.Format("SELECT a.*,b.Photo from(SELECT ID,StudentName,0 'IsPass'\r\n        FROM JC_StudentInfos WHERE ClassID='{1}' AND id IN(SELECT JC_Homework_NoPost.UserID\r\n                                                           FROM JC_Homework_NoPost WHERE HomeworkID='{0}') UNION \r\n        SELECT ID,StudentName,1 'IsPass'\r\n        FROM JC_StudentInfos WHERE ClassID='{1}' AND id NOT IN(SELECT JC_Homework_NoPost.UserID\r\n                                                           FROM JC_Homework_NoPost WHERE HomeworkID='{0}'))a LEFT JOIN aspnet_Membership b ON a.ID=b.UserId   ORDER BY IsPass,a.StudentName", ID, ClassId);
			return DbHelperSQL.Query(sqlstring, null).Tables[0];
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0004E4A8 File Offset: 0x0004C6A8
		public DataSet GetClassByStudent(string StudentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.StudentName,a.ClassID,b.ClassName from JC_StudentInfos a ");
			stringBuilder.Append("left join JC_ClassInfos b on a.ClassID=b.ID ");
			stringBuilder.Append("where a.ID in(" + StudentId + ") ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0004E4FC File Offset: 0x0004C6FC
		public DataSet GetHomeWorkpeople(string ClassId, string SubjectCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select a.*,b.StudentName from JC_Homework_Config a left join JC_StudentInfos b on a.UserId=b.ID ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"where a.ClassId='",
				ClassId,
				"' and SubjectCode=",
				SubjectCode,
				" and Type=1 order by LastEditTime desc "
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0004E560 File Offset: 0x0004C760
		public bool CanPostHomework(Guid ClassId, string SubjectCode, Guid UserId)
		{
			string sqlstring = string.Format("  SELECT UserId FROM [JC_Homework_Config] WHERE  ClassId='{0}' AND SubjectCode='{1}' AND [Type]=1 AND UserId='{2}' UNION\r\n        SELECT b.UserId\r\n         FROM JC_Subjects a LEFT JOIN userinfos b ON a.TeacherNo=b.UserNo WHERE ClassID='{0}' AND a.SubjectCode='{1}' AND a.StatusCode=1  AND UserId='{2}'", ClassId, SubjectCode, UserId);
			return DbHelperSQL.Query(sqlstring, null).Tables[0].Rows.Count > 0;
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0004E5AC File Offset: 0x0004C7AC
		public bool CanPostHomework(Guid ClassId, Guid UserId)
		{
			string sqlstring = string.Format("  SELECT UserId FROM [JC_Homework_Config] WHERE  ClassId='{0}'  AND [Type]=1 AND UserId='{1}' UNION\r\n        SELECT b.UserId\r\n         FROM JC_Subjects a LEFT JOIN userinfos b ON a.TeacherNo=b.UserNo WHERE ClassID='{0}'  AND a.StatusCode=1  AND UserId='{1}'", ClassId, UserId);
			return DbHelperSQL.Query(sqlstring, null).Tables[0].Rows.Count > 0;
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0004E5F4 File Offset: 0x0004C7F4
		public DataTable GetPostSubject(Guid ClassId, Guid UserId)
		{
			string sqlstring = string.Format("SELECT a.*,b.DictText FROM (SELECT SubjectCode FROM [JC_Homework_Config] WHERE  ClassId='{0}' AND [Type]=1 AND UserId='{1}' UNION SELECT SubjectCode\r\n            FROM JC_Subjects a LEFT JOIN userinfos b ON a.TeacherNo=b.UserNo WHERE ClassID='{0}' AND a.StatusCode=1  AND UserId='{1}')a LEFT JOIN Site_Dictionary b ON a.SubjectCode=b.DictValue AND b.DictTypeId=28", ClassId, UserId);
			return DbHelperSQL.Query(sqlstring, null).Tables[0];
		}
	}
}
