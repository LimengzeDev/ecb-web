using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000017 RID: 23
	public class ecb_classSubjectRepresent
	{
		// Token: 0x060001A1 RID: 417 RVA: 0x0001C380 File Offset: 0x0001A580
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_classSubjectRepresent");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0001C3E8 File Offset: 0x0001A5E8
		public bool Add(ecb_classSubjectRepresent model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_classSubjectRepresent(");
			stringBuilder.Append("ID,SubjectCode,ClassId,StudentId,CreatDate,CreatUserId,ColumnId,ColumnPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@SubjectCode,@ClassId,@StudentId,@CreatDate,@CreatUserId,@ColumnId,@ColumnPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatDate", SqlDbType.DateTime),
				new SqlParameter("@CreatUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SubjectCode;
			array[2].Value = model.ClassId;
			array[3].Value = model.StudentId;
			array[4].Value = model.CreatDate;
			array[5].Value = model.CreatUserId;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0001C580 File Offset: 0x0001A780
		public bool Update(ecb_classSubjectRepresent model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_classSubjectRepresent set ");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("CreatDate=@CreatDate,");
			stringBuilder.Append("CreatUserId=@CreatUserId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatDate", SqlDbType.DateTime),
				new SqlParameter("@CreatUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.SubjectCode;
			array[1].Value = model.ClassId;
			array[2].Value = model.StudentId;
			array[3].Value = model.CreatDate;
			array[4].Value = model.CreatUserId;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0001C754 File Offset: 0x0001A954
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_classSubjectRepresent ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0001C7D4 File Offset: 0x0001A9D4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_classSubjectRepresent ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0001C830 File Offset: 0x0001AA30
		public ecb_classSubjectRepresent GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,SubjectCode,ClassId,StudentId,CreatDate,CreatUserId,ColumnId,ColumnPath from ecb_classSubjectRepresent ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_classSubjectRepresent ecb_classSubjectRepresent = new ecb_classSubjectRepresent();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_classSubjectRepresent result;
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

		// Token: 0x060001A7 RID: 423 RVA: 0x0001C8E8 File Offset: 0x0001AAE8
		public ecb_classSubjectRepresent DataRowToModel(DataRow row)
		{
			ecb_classSubjectRepresent ecb_classSubjectRepresent = new ecb_classSubjectRepresent();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_classSubjectRepresent.ID = new Guid(row["ID"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					ecb_classSubjectRepresent.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_classSubjectRepresent.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					ecb_classSubjectRepresent.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["CreatDate"] != null && row["CreatDate"].ToString() != "")
				{
					ecb_classSubjectRepresent.CreatDate = new DateTime?(DateTime.Parse(row["CreatDate"].ToString()));
				}
				if (row["CreatUserId"] != null && row["CreatUserId"].ToString() != "")
				{
					ecb_classSubjectRepresent.CreatUserId = new Guid(row["CreatUserId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_classSubjectRepresent.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_classSubjectRepresent.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return ecb_classSubjectRepresent;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0001CB50 File Offset: 0x0001AD50
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SubjectCode,ClassId,StudentId,CreatDate,CreatUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_classSubjectRepresent ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0001CBB8 File Offset: 0x0001ADB8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SubjectCode,ClassId,StudentId,CreatDate,CreatUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_classSubjectRepresent ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0001CC64 File Offset: 0x0001AE64
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_classSubjectRepresent ");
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

		// Token: 0x060001AB RID: 427 RVA: 0x0001CCD8 File Offset: 0x0001AED8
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
			stringBuilder.Append(")AS Row, T.*  from ecb_classSubjectRepresent T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0001CD9C File Offset: 0x0001AF9C
		public DataSet Getgradesubject(int ColoumnId, string TeacherNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT a.*,b.ID,b.GradeName,s.DictText FROM JC_GradeSubjectConfig a LEFT JOIN JC_GradeInfos b ON a.GradeCode = b.GradeCode LEFT JOIN Site_Dictionary s on a.SubjectCode = s.DictValue ");
			stringBuilder.Append(" where a.ColumnId = @ColoumnId AND b.ID IN (SELECT GradeId FROM JC_ClassInfos WHERE TeacherNo =@TeacherNo) AND b.TermID IN (SELECT ID FROM JC_TermInfos WHERE IsCurrentTerm = 1 AND JC_TermInfos.SchoolColumnId =@ColoumnId) AND s.DictTypeId =28");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColoumnId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18)
			};
			array[0].Value = ColoumnId;
			array[1].Value = TeacherNo;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0001CE1C File Offset: 0x0001B01C
		public DataSet GetSubjects(Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("select a.SubjectCode,a.TeacherNo,b.DictText SubjectName ,(SELECT COUNT(SubjectCode) from ecb_classSubjectRepresent WHERE ClassId=a.ClassID AND SubjectCode =a.SubjectCode) as count from JC_Subjects a left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue where a.SchoolYear IN (SELECT a.SchoolYear FROM JC_TermInfos WHERE IsCurrentTerm =1) AND a.StatusCode =1 and a.ClassID='{0}'", classId);
			stringBuilder.Append(" order by count desc,a.SubjectCode");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0001CE60 File Offset: 0x0001B060
		public DataSet getsubresprent(Guid ClassId, string SubjectCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("SELECT b.* FROM ecb_classSubjectRepresent a LEFT JOIN JC_StudentInfos b ON a.StudentId = b.ID where a.SubjectCode ='{0}' AND a.ClassId ='{1}'", SubjectCode, ClassId);
			stringBuilder.Append(" order by SubjectCode");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0001CEA4 File Offset: 0x0001B0A4
		public ecb_classSubjectRepresent Getmodelbysidwithcode(string subjectCode, Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1 * from ecb_classSubjectRepresent ");
			stringBuilder.Append(" where SubjectCode =@SubjectCode and ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = subjectCode;
			array[1].Value = classId;
			ecb_classSubjectRepresent ecb_classSubjectRepresent = new ecb_classSubjectRepresent();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_classSubjectRepresent result;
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

		// Token: 0x060001B0 RID: 432 RVA: 0x0001CF78 File Offset: 0x0001B178
		public bool Delete(string subjectCode, Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_classSubjectRepresent ");
			stringBuilder.Append(" where SubjectCode =@SubjectCode and ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = subjectCode;
			array[1].Value = classId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
