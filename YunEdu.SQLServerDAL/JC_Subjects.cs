using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000034 RID: 52
	public class JC_Subjects : IJC_Subjects
	{
		// Token: 0x060002C3 RID: 707 RVA: 0x0002E744 File Offset: 0x0002C944
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_Subjects_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0002E7A8 File Offset: 0x0002C9A8
		public bool Add(JC_Subjects model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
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
			Guid guid = Guid.NewGuid();
			array[0].Value = guid;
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
			int num;
			DbHelperSQL.RunProcedure("UP_JC_Subjects_ADD", array, out num, null);
			bool result;
			if (num > 0)
			{
				model.ID = guid;
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0002E9EC File Offset: 0x0002CBEC
		public bool Update(JC_Subjects model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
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
			array[0].Value = model.ID;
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
			DbHelperSQL.RunProcedure("UP_JC_Subjects_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0002EC18 File Offset: 0x0002CE18
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_Subjects_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0002EC78 File Offset: 0x0002CE78
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Subjects ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0002ECD4 File Offset: 0x0002CED4
		public JC_Subjects GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_Subjects jc_Subjects = new JC_Subjects();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_Subjects_GetModel", array, "ds", null);
			JC_Subjects result;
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

		// Token: 0x060002C9 RID: 713 RVA: 0x0002ED70 File Offset: 0x0002CF70
		public JC_Subjects DataRowToModel(DataRow row)
		{
			JC_Subjects jc_Subjects = new JC_Subjects();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_Subjects.ID = new Guid(row["ID"].ToString());
				}
				if (row["TeacherNo"] != null)
				{
					jc_Subjects.TeacherNo = row["TeacherNo"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jc_Subjects.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_Subjects.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_Subjects.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["GradeID"] != null && row["GradeID"].ToString() != "")
				{
					jc_Subjects.GradeID = new Guid(row["GradeID"].ToString());
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_Subjects.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					jc_Subjects.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["StatusCode"] != null)
				{
					jc_Subjects.StatusCode = row["StatusCode"].ToString();
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jc_Subjects.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					jc_Subjects.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					jc_Subjects.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["TName"] != null)
				{
					jc_Subjects.TName = row["TName"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_Subjects.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_Subjects;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0002F128 File Offset: 0x0002D328
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,TeacherNo,ColumnId,ColumnPath,TermID,GradeID,ClassID,SubjectCode,StatusCode,CreateDate,LastEditDate,LastEditBy,TName,SchoolYear ");
			stringBuilder.Append(" FROM JC_Subjects ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0002F190 File Offset: 0x0002D390
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,TeacherNo,ColumnId,ColumnPath,TermID,GradeID,ClassID,SubjectCode,StatusCode,CreateDate,LastEditDate,LastEditBy,TName,SchoolYear ");
			stringBuilder.Append(" FROM JC_Subjects ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0002F23C File Offset: 0x0002D43C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Subjects ");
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

		// Token: 0x060002CD RID: 717 RVA: 0x0002F2B0 File Offset: 0x0002D4B0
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
			stringBuilder.Append(")AS Row, T.*  from JC_Subjects T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0002F374 File Offset: 0x0002D574
		public bool DeleteByClassID(Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Subjects ");
			stringBuilder.Append(" where ClassID = '" + ClassId + "'  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0002F3D4 File Offset: 0x0002D5D4
		public DataSet GetSubjectByClassTeacherNo(string ClassID, string TeacherNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select distinct b.DictText,b.DictValue ");
			stringBuilder.Append("from JC_Subjects a left join Site_Dictionary b on a.SubjectCode=b.DictValue and b.DictTypeId=28 ");
			stringBuilder.Append(string.Format("where TeacherNo='{0}' and ClassID='{1}'", TeacherNo, ClassID));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0002F424 File Offset: 0x0002D624
		public DataSet GetTeachGrade(int columnId, string teacherNo)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18)
			};
			array[0].Value = columnId;
			array[1].Value = teacherNo;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("declare @SchoolYear nvarchar(10)");
			stringBuilder.AppendLine("select @SchoolYear=SchoolYear from JC_TermInfos where SchoolColumnId=@ColumnId and IsCurrentTerm=1 ");
			stringBuilder.Append("select distinct GradeId as ID,b.GradeName from JC_Subjects a inner join JC_GradeInfos b on a.GradeID=b.ID where a.StatusCode='1'and b.SchoolYear=@SchoolYear and a.TeacherNo=@TeacherNo and b.SchoolColumnId=@ColumnId");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0002F4B8 File Offset: 0x0002D6B8
		public DataSet GetGradeByTeacher(int columnId, string teacherNo)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18)
			};
			array[0].Value = columnId;
			array[1].Value = teacherNo;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("declare @SchoolYear nvarchar(10)");
			stringBuilder.AppendLine("select @SchoolYear=SchoolYear from JC_TermInfos where SchoolColumnId=@ColumnId and IsCurrentTerm=1 ");
			stringBuilder.Append("select ID,GradeName,GradeCode from JC_GradeInfos WHERE ID IN (SELECT GradeID FROM JC_Subjects a WHERE a.StatusCode='1'and a.SchoolYear=@SchoolYear and a.TeacherNo=@TeacherNo and a.ColumnId=@ColumnId)OR ID IN(SELECT GradeId FROM dbo.JC_ClassInfos WHERE SchoolYear=@SchoolYear and TeacherNo=@TeacherNo and SchoolId=@ColumnId) order by OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0002F54C File Offset: 0x0002D74C
		public DataSet GetTeachClass(int columnId, string teacherNo, string gradeId = "")
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18)
			};
			array[0].Value = columnId;
			array[1].Value = teacherNo;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("declare @SchoolYear nvarchar(10)");
			stringBuilder.AppendLine("select @SchoolYear=SchoolYear from JC_TermInfos where SchoolColumnId=@ColumnId and IsCurrentTerm=1 ");
			stringBuilder.AppendLine("select distinct a.ClassID ID,c.ClassName,b.OrderId GradeOrder,c.OrderId ClassOrder from JC_Subjects a ");
			stringBuilder.Append("inner join JC_GradeInfos b on a.GradeID=b.ID ");
			stringBuilder.Append("inner join JC_ClassInfos c on a.ClassID=c.ID ");
			stringBuilder.Append("where a.StatusCode='1'and b.SchoolYear=@SchoolYear and a.TeacherNo=@TeacherNo and b.SchoolColumnId=@ColumnId");
			Guid guid;
			bool flag = !string.IsNullOrEmpty(gradeId) && Guid.TryParse(gradeId, out guid);
			if (flag)
			{
				stringBuilder.Append(" and b.ID='" + gradeId + "'");
			}
			stringBuilder.AppendLine(" union ");
			stringBuilder.AppendLine("select a.ID,ClassName,b.OrderId GradeOrder,a.OrderId ClassOrder from JC_ClassInfos a inner join JC_GradeInfos b on a.GradeId=b.ID ");
			stringBuilder.Append(" where a.TeacherNo=@TeacherNo and SchoolId=@ColumnId and b.SchoolYear=@SchoolYear ");
			if (flag)
			{
				stringBuilder.Append(" and b.ID='" + gradeId + "'");
			}
			stringBuilder.Append(" order by GradeOrder,ClassOrder ");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0002F690 File Offset: 0x0002D890
		public string GetTeachClassIds(int columnId, string teacherNo, string gradeId = "")
		{
			List<string> list = new List<string>();
			DataSet teachClass = this.GetTeachClass(columnId, teacherNo, gradeId);
			if (teachClass != null && teachClass.Tables.Count > 0 && teachClass.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in teachClass.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add("'" + dataRow["ID"].ToString() + "'");
				}
			}
			string result;
			if (list.Count > 0)
			{
				result = string.Join(",", list);
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0002F7A0 File Offset: 0x0002D9A0
		public DataSet GetSubjects(Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("select a.SubjectCode,a.TeacherNo,b.DictText SubjectName from JC_Subjects a left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue where a.ClassID='{0}'", classId);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0002F7D8 File Offset: 0x0002D9D8
		public DataSet GetSubjects(int columnId, Guid gradeId, Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.DictText StatusText,c.DictText SubjectName from JC_Subjects a ");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=41 and a.StatusCode=b.DictValue ");
			stringBuilder.Append(" left join Site_Dictionary c on c.DictTypeId=28 and a.SubjectCode=c.DictValue ");
			stringBuilder.AppendFormat(" where a.ColumnId={0} and a.GradeID='{1}' and a.ClassID='{2}' and a.StatusCode='1'and SchoolYear in(select SchoolYear from JC_TermInfos where SchoolColumnId={0} and IsCurrentTerm=1) order by CONVERT(int, a.SubjectCode)", columnId, gradeId, classId);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0002F840 File Offset: 0x0002DA40
		public DataSet GetTeachGrade(int columnId, string teacherNo, string schoolYear)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = columnId;
			array[1].Value = teacherNo;
			array[2].Value = schoolYear;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select distinct GradeId as ID,b.GradeName,b.OrderId from JC_Subjects a ");
			stringBuilder.AppendLine("inner join JC_GradeInfos b on a.GradeID=b.ID and b.SchoolYear=@SchoolYear ");
			stringBuilder.AppendLine("where a.StatusCode='1' and a.TeacherNo=@TeacherNo and b.SchoolColumnId=@ColumnId ");
			stringBuilder.AppendLine("UNION ");
			stringBuilder.AppendLine("select b.ID,b.GradeName,b.OrderId from JC_ClassInfos a  ");
			stringBuilder.AppendLine("inner join JC_GradeInfos b on a.GradeId=b.ID and b.SchoolYear=@SchoolYear ");
			stringBuilder.AppendLine("where a.TeacherNo=@TeacherNo and SchoolId=@ColumnId ");
			stringBuilder.AppendLine("ORDER BY b.OrderId,GradeName desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0002F92C File Offset: 0x0002DB2C
		public DataSet GetSubjects(int top, int columnId, Guid gradeId, Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top " + top + " TeacherNo,TName,DPassword,UserId from (select distinct a.TeacherNo,a.TName,c.DPassword,c.UserId from JC_Subjects a left join aspnet_Membership c on a.TeacherNo=c.UserName ");
			stringBuilder.AppendFormat(" where a.ColumnId={0} and a.GradeID='{1}' and a.ClassID='{2}' and a.StatusCode='1' and c.UserId is not null and SchoolYear in(select SchoolYear from JC_TermInfos where SchoolColumnId={0} and IsCurrentTerm=1)) b", columnId, gradeId, classId);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0002F98C File Offset: 0x0002DB8C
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
