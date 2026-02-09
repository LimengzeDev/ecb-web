using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200005A RID: 90
	public class JC_TeacherTimetable
	{
		// Token: 0x06000610 RID: 1552 RVA: 0x0005C068 File Offset: 0x0005A268
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_TeacherTimetable");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0005C0D0 File Offset: 0x0005A2D0
		public bool Add(JC_TeacherTimetable model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_TeacherTimetable(");
			stringBuilder.Append("ID,ColumnID,ColumnPath,TeacherNo,ClassID,SchoolYear,TermID,Weekday,Class,SubjectCode)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnID,@ColumnPath,@TeacherNo,@ClassID,@SchoolYear,@TermID,@Weekday,@Class,@SubjectCode)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Class", SqlDbType.Int, 4),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TeacherNo;
			array[4].Value = model.ClassID;
			array[5].Value = model.SchoolYear;
			array[6].Value = model.TermID;
			array[7].Value = model.Weekday;
			array[8].Value = model.Class;
			array[9].Value = model.SubjectCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0005C2AC File Offset: 0x0005A4AC
		public bool Update(JC_TeacherTimetable model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_TeacherTimetable set ");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TeacherNo=@TeacherNo,");
			stringBuilder.Append("ClassID=@ClassID,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("TermID=@TermID,");
			stringBuilder.Append("Weekday=@Weekday,");
			stringBuilder.Append("Class=@Class,");
			stringBuilder.Append("SubjectCode=@SubjectCode");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Class", SqlDbType.Int, 4),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TeacherNo;
			array[3].Value = model.ClassID;
			array[4].Value = model.SchoolYear;
			array[5].Value = model.TermID;
			array[6].Value = model.Weekday;
			array[7].Value = model.Class;
			array[8].Value = model.SubjectCode;
			array[9].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0005C4DC File Offset: 0x0005A6DC
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TeacherTimetable ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0005C55C File Offset: 0x0005A75C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TeacherTimetable ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0005C5B8 File Offset: 0x0005A7B8
		public JC_TeacherTimetable GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from JC_TeacherTimetable ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_TeacherTimetable jc_TeacherTimetable = new JC_TeacherTimetable();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_TeacherTimetable result;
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

		// Token: 0x06000616 RID: 1558 RVA: 0x0005C670 File Offset: 0x0005A870
		public JC_TeacherTimetable DataRowToModel(DataRow row)
		{
			JC_TeacherTimetable jc_TeacherTimetable = new JC_TeacherTimetable();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_TeacherTimetable.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					jc_TeacherTimetable.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_TeacherTimetable.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TeacherNo"] != null)
				{
					jc_TeacherTimetable.TeacherNo = row["TeacherNo"].ToString();
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_TeacherTimetable.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					jc_TeacherTimetable.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_TeacherTimetable.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["Weekday"] != null && row["Weekday"].ToString() != "")
				{
					jc_TeacherTimetable.Weekday = new int?(int.Parse(row["Weekday"].ToString()));
				}
				if (row["Class"] != null && row["Class"].ToString() != "")
				{
					jc_TeacherTimetable.Class = new int?(int.Parse(row["Class"].ToString()));
				}
				if (row["SubjectCode"] != null)
				{
					jc_TeacherTimetable.SubjectCode = row["SubjectCode"].ToString();
				}
			}
			return jc_TeacherTimetable;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0005C934 File Offset: 0x0005AB34
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_TeacherTimetable ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0005C99C File Offset: 0x0005AB9C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_TeacherTimetable ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0005CA48 File Offset: 0x0005AC48
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TeacherTimetable ");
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

		// Token: 0x0600061A RID: 1562 RVA: 0x0005CABC File Offset: 0x0005ACBC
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
			stringBuilder.Append(")AS Row, T.*  from JC_TeacherTimetable T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0005CB80 File Offset: 0x0005AD80
		public JC_TeacherTimetable GetModel(Guid ClassID, Guid TermID, int Weekday, int Class)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from JC_TeacherTimetable ");
			stringBuilder.Append(" where ClassID=@ClassID AND TermID=@TermID AND Weekday=@Weekday AND Class=@Class ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Class", SqlDbType.Int, 4)
			};
			array[0].Value = ClassID;
			array[1].Value = TermID;
			array[2].Value = Weekday;
			array[3].Value = Class;
			JC_TeacherTimetable jc_TeacherTimetable = new JC_TeacherTimetable();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_TeacherTimetable result;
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

		// Token: 0x0600061C RID: 1564 RVA: 0x0005CC98 File Offset: 0x0005AE98
		public DataTable GetTeacherTimetable(Guid TermID, Guid TeacherId)
		{
			string text = string.Format("SELECT a.Number Class,a.Weekday,b.ClassName,d.DictText SubjectName,c.StartTime UpTime,c.EndTime DnTime FROM (SELECT *\r\n                FROM ecb_TimeTable WHERE TermID='{1}' AND TeacherId='{0}')a LEFT JOIN JC_ClassInfos b ON a.ClassId=b.ID LEFT JOIN JC_TimetableConfig c ON a.TermID=c.TermID LEFT JOIN Site_Dictionary d ON \r\n                a.SubjectCode=d.DictValue AND d.DictTypeId=28  ORDER BY a.Weekday, a.Number", TeacherId, TermID);
			return DbHelperSQL.Query(text.ToString(), null).Tables[0];
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0005CCDC File Offset: 0x0005AEDC
		public DataTable GetTeacherTimetable(int ColumnId, Guid TeacherId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Number Class,a.Weekday,isnull(b.DictText,'') SubjectName,c.ClassName,c.ID as classId,e.StartTime UpTime,e.EndTime DnTime,f.Name,f.Location");
			stringBuilder.Append("  from ecb_TimeTable a");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue ");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassId=c.ID ");
			stringBuilder.Append(" LEFT JOIN JC_TimetableConfig e ON a.TermID=e.TermID and a.Weekday=e.Weekday and a.Number=e.Number ");
			stringBuilder.Append(" left join ecb_Place f on a.PlaceId=f.ID ");
			stringBuilder.Append(" where a.TermID=(select ID from JC_TermInfos where SchoolColumnId=" + ColumnId + " and IsCurrentTerm=1) ");
			stringBuilder.Append(" and a.weekday<=7 and TeacherId='" + TeacherId + "' ORDER BY a.Weekday, a.Number");
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0005CD90 File Offset: 0x0005AF90
		public DataTable GetPlaceTimetable(int ColumnId, string PlaceId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Number Class,a.Weekday,isnull(b.DictText,'') SubjectName,c.ClassName,c.ClassTypeCode,c.ID as classId,e.StartTime UpTime,e.EndTime DnTime,f.Name,CName ");
			stringBuilder.Append("  from ecb_TimeTable a");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue ");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassId=c.ID ");
			stringBuilder.Append(" left join JC_Subjects d on a.ClassId=d.ClassID and a.SubjectCode=d.SubjectCode ");
			stringBuilder.Append(" LEFT JOIN JC_TimetableConfig e ON a.TermID=e.TermID and a.Weekday=e.Weekday and a.Number=e.Number ");
			stringBuilder.Append(" left join ecb_Place f on a.PlaceId=f.ID ");
			stringBuilder.Append(" left join aspnet_Membership g on a.TeacherId=g.UserId ");
			stringBuilder.Append(" where a.TermID=(select ID from JC_TermInfos where SchoolColumnId=" + ColumnId + " and IsCurrentTerm=1) ");
			stringBuilder.Append(" and a.weekday<=7 and a.PlaceId='" + PlaceId + "' AND StartTime IS NOT NULL ORDER BY a.Weekday, a.Number");
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0005CE54 File Offset: 0x0005B054
		public DataTable GetStudentTimetable(int ColumnId, string userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Number Class,a.Weekday,isnull(b.DictText,'') SubjectName,c.ClassName,c.ID as classId,e.StartTime UpTime,e.EndTime DnTime,f.Name,f.Location,e.StartTime,e.EndTime ");
			stringBuilder.Append("  from ecb_TimeTable_stu a");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectNo=b.DictValue ");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassId=c.ID ");
			stringBuilder.Append(" left join JC_Subjects d on a.ClassId=d.ClassID and a.SubjectNo=d.SubjectCode ");
			stringBuilder.Append(" LEFT JOIN JC_TimetableConfig e ON a.TermID=e.TermID and a.Weekday=e.Weekday and a.Number=e.Number ");
			stringBuilder.Append(" left join ecb_Place f on a.PlaceId=f.ID ");
			stringBuilder.Append(" where a.TermID=(select ID from JC_TermInfos where SchoolColumnId=" + ColumnId + " and IsCurrentTerm=1) ");
			stringBuilder.Append(" and a.weekday<=7 and a.StudentId='" + userId + "' AND StartTime IS NOT NULL ORDER BY a.Weekday, a.Number");
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0005CF0C File Offset: 0x0005B10C
		public DataTable GetStudentAttend(int ColumnId, string userId, DateTime staDate, int weekDay, Guid termId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new string[]
			{
				"select a.Number Class,a.Weekday,c.ClassName,c.ID as classId,e.StartTime UpTime,e.EndTime DnTime,ISNULL(f.Status,3) Status,(select COUNT(1) from JC_Leaves where UserId='",
				userId,
				"' and IsPass=1 and BeginTime<=CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'",
				staDate.ToString("yyyy-MM-dd"),
				"'),23)+' '+CONVERT(nvarchar(100),e.StartTime,24)),120) and EndTime>=CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'",
				staDate.ToString("yyyy-MM-dd"),
				"'),23)+' '+CONVERT(nvarchar(100),e.EndTime,24)),120) ) as isleave "
			}));
			stringBuilder.Append("  from ecb_TimeTable_stu a");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassId=c.ID ");
			stringBuilder.Append(" LEFT JOIN JC_TimetableConfig e ON a.TermID=e.TermID and a.Weekday=e.Weekday and a.Number=e.Number ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" LEFT JOIN ecb_kq_class_student f on a.StudentId=f.UserId and a.Number=f.ClassNum and SignTime>='",
				staDate.ToString("yyyy-MM-dd"),
				"' and SignTime<'",
				staDate.AddDays(1.0).ToString("yyyy-MM-dd"),
				"'"
			}));
			stringBuilder.Append(" where a.TermID='" + termId + "' ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" and a.weekday=",
				weekDay,
				" and a.StudentId='",
				userId,
				"' AND StartTime IS NOT NULL ORDER BY a.Weekday, a.Number"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0005D074 File Offset: 0x0005B274
		public DataTable GetTeacherAttend(int ColumnId, string userId, DateTime staDate, int weekDay, Guid termId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  a.ClassId, a.Number Class,a.Weekday,e.StartTime UpTime,e.EndTime DnTime,ISNULL(f.Status,3) Status ");
			stringBuilder.Append("  from ecb_TimeTable a");
			stringBuilder.Append(" LEFT JOIN JC_TimetableConfig e ON a.TermID=e.TermID and a.Weekday=e.Weekday and a.Number=e.Number ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" LEFT JOIN ecb_kq_class_teacher f on a.TeacherId=f.UserId and a.Number=f.ClassNum and SignTime>='",
				staDate.ToString("yyyy-MM-dd"),
				"' and SignTime<'",
				staDate.AddDays(1.0).ToString("yyyy-MM-dd"),
				"'"
			}));
			stringBuilder.Append(" where a.TermID='" + termId + "' ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" and a.weekday=",
				weekDay,
				" and a.TeacherId='",
				userId,
				"' AND StartTime IS NOT NULL ORDER BY a.Weekday, a.Number"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}
	}
}
