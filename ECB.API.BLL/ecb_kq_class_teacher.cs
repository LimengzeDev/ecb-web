using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000024 RID: 36
	public class ecb_kq_class_teacher
	{
		// Token: 0x0600028F RID: 655 RVA: 0x0002933C File Offset: 0x0002753C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_kq_class_teacher");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x000293A4 File Offset: 0x000275A4
		public bool Add(ecb_kq_class_teacher model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_kq_class_teacher(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,IsSubstitute,ClassNum,Photo,PlaceId,SubstituteUserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@UserId,@SignTime,@ClassId,@SubjectCode,@Status,@IsSubstitute,@ClassNum,@Photo,@PlaceId,@SubstituteUserId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@IsSubstitute", SqlDbType.Int, 4),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 255),
				new SqlParameter("@ClassNum", SqlDbType.Int, 4),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubstituteUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.SignTime;
			array[5].Value = model.ClassId;
			array[6].Value = model.SubjectCode;
			array[7].Value = model.Status;
			array[8].Value = model.IsSubstitute;
			array[9].Value = model.Photo;
			array[10].Value = model.ClassNum;
			array[11].Value = model.PlaceId;
			array[12].Value = model.SubstituteUserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x000295FC File Offset: 0x000277FC
		public bool Update(ecb_kq_class_teacher model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_kq_class_teacher set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("SignTime=@SignTime,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("Status=@Status,");
			stringBuilder.Append("IsSubstitute=@IsSubstitute,");
			stringBuilder.Append("Photo=@Photo,");
			stringBuilder.Append("ClassNum=@ClassNum,");
			stringBuilder.Append("PlaceId=@PlaceId,");
			stringBuilder.Append("SubstituteUserId=@SubstituteUserId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@IsSubstitute", SqlDbType.Int, 4),
				new SqlParameter("@ClassNum", SqlDbType.Int, 4),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 255),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubstituteUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.UserId;
			array[3].Value = model.SignTime;
			array[4].Value = model.ClassId;
			array[5].Value = model.SubjectCode;
			array[6].Value = model.Status;
			array[7].Value = model.IsSubstitute;
			array[8].Value = model.ClassNum;
			array[9].Value = model.Photo;
			array[10].Value = model.PlaceId;
			array[11].Value = model.SubstituteUserId;
			array[12].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x000298CC File Offset: 0x00027ACC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_class_teacher ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0002994C File Offset: 0x00027B4C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_class_teacher ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x000299A8 File Offset: 0x00027BA8
		public ecb_kq_class_teacher GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from ecb_kq_class_teacher ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_kq_class_teacher ecb_kq_class_teacher = new ecb_kq_class_teacher();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_kq_class_teacher result;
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

		// Token: 0x06000295 RID: 661 RVA: 0x00029A60 File Offset: 0x00027C60
		public ecb_kq_class_teacher DataRowToModel(DataRow row)
		{
			ecb_kq_class_teacher ecb_kq_class_teacher = new ecb_kq_class_teacher();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_kq_class_teacher.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_kq_class_teacher.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_kq_class_teacher.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					ecb_kq_class_teacher.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["SignTime"] != null && row["SignTime"].ToString() != "")
				{
					ecb_kq_class_teacher.SignTime = new DateTime?(DateTime.Parse(row["SignTime"].ToString()));
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_kq_class_teacher.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					ecb_kq_class_teacher.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["Status"] != null && row["Status"].ToString() != "")
				{
					ecb_kq_class_teacher.Status = int.Parse(row["Status"].ToString());
				}
				if (row["IsSubstitute"] != null && row["IsSubstitute"].ToString() != "")
				{
					ecb_kq_class_teacher.IsSubstitute = int.Parse(row["IsSubstitute"].ToString());
				}
				if (row["ClassNum"] != null && row["ClassNum"].ToString() != "")
				{
					ecb_kq_class_teacher.ClassNum = int.Parse(row["ClassNum"].ToString());
				}
				if (row["Photo"] != null)
				{
					ecb_kq_class_teacher.Photo = row["Photo"].ToString();
				}
				if (row["PlaceId"] != null && row["PlaceId"].ToString() != "")
				{
					ecb_kq_class_teacher.PlaceId = new Guid(row["PlaceId"].ToString());
				}
				if (row["SubstituteUserId"] != null && row["SubstituteUserId"].ToString() != "")
				{
					ecb_kq_class_teacher.SubstituteUserId = new Guid(row["SubstituteUserId"].ToString());
				}
			}
			return ecb_kq_class_teacher;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00029E2C File Offset: 0x0002802C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM ecb_kq_class_teacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00029E94 File Offset: 0x00028094
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM ecb_kq_class_teacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00029F40 File Offset: 0x00028140
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_kq_class_teacher ");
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

		// Token: 0x06000299 RID: 665 RVA: 0x00029FB4 File Offset: 0x000281B4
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
			stringBuilder.Append(")AS Row, T.*  from ecb_kq_class_teacher T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0002A078 File Offset: 0x00028278
		public DataSet GetDay(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DISTINCT CONVERT(varchar(10),SignTime,120) as day from ecb_kq_class_teacher");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0002A0D4 File Offset: 0x000282D4
		public DataSet GetTeacherKQList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.ClassName,c.DictText,CONVERT(varchar(10),SignTime,120) as day from ecb_kq_class_teacher a ");
			stringBuilder.Append(" left join JC_ClassInfos b on a.ClassId=b.ID ");
			stringBuilder.Append(" left join Site_Dictionary c on c.DictTypeId=28 and a.SubjectCode=c.DictValue ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by a.SignTime desc,a.Status desc ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0002A154 File Offset: 0x00028354
		public DataSet Getusercount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT COUNT(Status) as count,Status  ");
			stringBuilder.Append(" FROM ecb_kq_class_teacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY Status");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0002A1C8 File Offset: 0x000283C8
		public DataSet Getusercount_stu(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT COUNT(Status) as count,Status  ");
			stringBuilder.Append(" FROM ecb_kq_class_student ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY Status");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0002A23C File Offset: 0x0002843C
		public DataSet GetTimeTableList(string TeacherNo, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Weekday,COUNT(1) as WeekdayCount ");
			stringBuilder.Append("FROM dbo.ecb_TimeTable a LEFT JOIN JC_Subjects b ON a.ClassId=b.ClassID  and a.SubjectCode=b.SubjectCode ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"where StatusCode=1 and b.TeacherNo='",
				TeacherNo,
				"' AND a.TermID=(select ID from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=",
				ColumnId,
				") "
			}));
			stringBuilder.Append("GROUP BY Weekday ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0002A2C0 File Offset: 0x000284C0
		public DataSet GetTimeTableList(Guid ClassId, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Weekday,COUNT(1) as WeekdayCount from ( ");
			stringBuilder.Append("select a.*,isnull(b.DictText,'') SubjectName,c.ClassName, ");
			stringBuilder.Append(" (select f.TName from JC_Subjects v left join UserInfos f on v.TeacherNo=f.UserNo  where v.ClassID=a.ClassId ");
			stringBuilder.Append(" and v.SubjectCode=a.SubjectCode and v.StatusCode=1) as TName from ecb_TimeTable a ");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue ");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassId=c.ID ");
			stringBuilder.Append(" where a.ClassId='" + ClassId + "' ");
			stringBuilder.Append(" and a.TermID=(select ID from JC_TermInfos where SchoolColumnId=" + ColumnId + " and IsCurrentTerm=1)) a ");
			stringBuilder.Append("GROUP BY Weekday ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0002A370 File Offset: 0x00028570
		public DataSet GetQueQinList(int Weekday, string StartTime, string UserId, string ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Number,b.Photo,d.ClassName,e.DictText, ");
			stringBuilder.Append("replace(CONVERT(varchar(100),c.StartTime,120),CONVERT(varchar(100),c.StartTime,23),'" + StartTime + "') as StartTime ");
			stringBuilder.Append("from ecb_TimeTable a ");
			stringBuilder.Append("left join ( ");
			stringBuilder.Append("select *," + Weekday + " as Weekday from ecb_kq_class_student a ");
			stringBuilder.Append("where CONVERT(varchar(100),a.SignTime,23)='" + StartTime + "' ");
			stringBuilder.Append("and UserId='" + UserId + "' ");
			stringBuilder.Append(") b on a.Weekday=b.Weekday and a.Number=b.ClassNum and a.ClassId=b.ClassId ");
			stringBuilder.Append("left join JC_TimetableConfig c on a.TermID=c.TermID and a.Weekday=c.Weekday and a.Number=c.Number ");
			stringBuilder.Append("left join JC_ClassInfos d on a.ClassId=d.ID ");
			stringBuilder.Append("left join Site_Dictionary e on e.DictTypeId=28 and a.SubjectCode=e.DictValue ");
			stringBuilder.Append("where a.ClassId='" + ClassId + "' ");
			stringBuilder.Append("and b.Id is null and a.Weekday=" + Weekday + " ");
			stringBuilder.Append("order by a.Number ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0002A48C File Offset: 0x0002868C
		public DataSet GetQueQinList(int Weekday, string StartTime, string UserName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Number,c.Photo,e.ClassName,f.DictText, ");
			stringBuilder.Append("replace(CONVERT(varchar(100),d.StartTime,120),CONVERT(varchar(100),d.StartTime,23),'" + StartTime + "') as StartTime ");
			stringBuilder.Append("from ecb_TimeTable a ");
			stringBuilder.Append("left join JC_Subjects b on a.ClassId=b.ClassID and a.SubjectCode=b.SubjectCode ");
			stringBuilder.Append("left join ( ");
			stringBuilder.Append("select a.*," + Weekday + " as Weekday from  ");
			stringBuilder.Append("ecb_kq_class_teacher a  ");
			stringBuilder.Append("left join JC_Subjects b on a.ClassId=b.ClassID and a.SubjectCode=b.SubjectCode ");
			stringBuilder.Append("where b.StatusCode=1 and b.TeacherNo='" + UserName + "' ");
			stringBuilder.Append("and CONVERT(varchar(100),a.SignTime,23)='" + StartTime + "' ");
			stringBuilder.Append(") c on a.Weekday=c.Weekday and a.Number=c.ClassNum and a.ClassId=c.ClassId ");
			stringBuilder.Append("left join JC_TimetableConfig d on a.TermID=d.TermID and a.Weekday=d.Weekday and a.Number=d.Number ");
			stringBuilder.Append("left join JC_ClassInfos e on a.ClassId=e.ID ");
			stringBuilder.Append("left join Site_Dictionary f on f.DictTypeId=28 and a.SubjectCode=f.DictValue ");
			stringBuilder.Append("where b.StatusCode=1 and b.TeacherNo='" + UserName + "' ");
			stringBuilder.Append("and c.Id is null and a.Weekday=" + Weekday + " ");
			stringBuilder.Append("order by a.Number ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0002A5C8 File Offset: 0x000287C8
		public DataSet GetTeacherClassAttendanceDetail(int columnId, Guid termId, int classNum, int Weekday, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT t.*,tt.Status,tt.SignTime,tt.attendUserId,b.TName sCName,g.Photo sPhoto,e.DictText sDictText FROM ");
			stringBuilder.Append(" (select a.SubjectCode,a.ClassId,ClassName,a.Number,b.TName CName,e.DictText,f.StartTime,f.EndTime,g.UserId,g.Photo,g.MobilePhone from ecb_TimeTable a");
			stringBuilder.Append(" LEFT JOIN JC_Subjects b ON a.ClassId=b.ClassID  and a.SubjectCode=b.SubjectCode  and StatusCode=1");
			stringBuilder.Append(" LEFT JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID LEFT JOIN dbo.UserInfos d ON d.UserNo=b.TeacherNo ");
			stringBuilder.Append(" LEFT JOIN Site_Dictionary e on DictTypeId=28 AND a.SubjectCode=e.DictValue LEFT JOIN dbo.JC_TimetableConfig f ON a.Weekday=f.Weekday AND a.TermID=f.TermID AND a.Number=f.Number");
			stringBuilder.Append(" LEFT JOIN dbo.aspnet_Membership g ON g.UserId=d.UserID");
			stringBuilder.Append(string.Concat(new object[]
			{
				" WHERE a.ColumnId=",
				columnId,
				" AND a.TermID='",
				termId,
				"' AND a.Number=",
				classNum,
				" AND a.Weekday=",
				Weekday
			}));
			stringBuilder.Append(" GROUP BY a.ClassId,ClassName,a.Number,e.DictText ,a.SubjectCode,b.TName,f.StartTime,f.EndTime,g.UserId,g.Photo,g.MobilePhone) t");
			stringBuilder.Append(" LEFT JOIN (SELECT ClassId,ClassNum,SubjectCode,Status,MIN(SignTime) SignTime,UserId attendUserId from dbo.ecb_kq_class_teacher WHERE datediff(day,SignTime,'" + date + "')=0  GROUP BY ClassId,ClassNum,SubjectCode,Status,UserId) tt");
			stringBuilder.Append(" ON t.ClassId=tt.ClassId AND t.Number=tt.ClassNum LEFT JOIN JC_Subjects b ON tt.ClassId=b.ClassId  AND tt.SubjectCode=b.SubjectCode  and StatusCode=1");
			stringBuilder.Append("  LEFT JOIN Site_Dictionary e on DictTypeId=28 AND tt.SubjectCode=e.DictValue  LEFT JOIN dbo.aspnet_Membership g ON g.UserId=tt.attendUserId");
			stringBuilder.Append(" WHERE t.UserId IS NOT null ORDER  BY tt.SignTime ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0002A6DC File Offset: 0x000288DC
		public DataSet GetMyClassAttendByTeacher(int columnId, Guid termId, string TeacherNo, int Weekday, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select t.* ,t1.Status,t1.SignTime,t1.SubjectCode,a.ClassName,");
			stringBuilder.Append(" case when t1.Status is null then (select DictText from Site_Dictionary where DictTypeId=28 and DictValue=t.SubjectCode)");
			stringBuilder.Append(" else (select DictText from Site_Dictionary where DictTypeId=28 and DictValue=t1.SubjectCode) end subjectName");
			stringBuilder.Append("  from (select a.ClassId,a.Number,c.StartTime,c.EndTime,b.SubjectCode from ecb_TimeTable a left join JC_Subjects b on a.ClassId=b.ClassID and a.SubjectCode=b.SubjectCode ");
			stringBuilder.Append(" and StatusCode=1 LEFT JOIN dbo.JC_TimetableConfig c ON a.Weekday=c.Weekday AND a.TermID=c.TermID AND a.Number=c.Number ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where a.ColumnId=",
				columnId,
				" AND a.TermID='",
				termId,
				"'  AND a.Weekday=",
				Weekday,
				" AND TeacherNo='",
				TeacherNo,
				"'"
			}));
			stringBuilder.Append(" group by  a.ClassId,a.Number,c.StartTime,c.EndTime,b.SubjectCode) t");
			stringBuilder.Append(" left join (select ClassId,ClassNum,SubjectCode,Status,MIN(SignTime) SignTime from ecb_kq_class_teacher ");
			stringBuilder.Append(" where datediff(day,SignTime,'" + date + "')=0 GROUP BY ClassId,ClassNum,SubjectCode,Status) t1");
			stringBuilder.Append(" on t.ClassId=t1.ClassId and t.Number=t1.ClassNum left join JC_ClassInfos a on t.ClassId=a.ID left join Site_Dictionary b on ");
			stringBuilder.Append(" DictTypeId=28 AND t1.SubjectCode=b.DictValue order by Number");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0002A7E8 File Offset: 0x000289E8
		public DataSet GetMyAttendSchoolForTeacherDay(int columnId, DateTime date, string teacherNO)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.Date),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnId;
			array[1].Value = date;
			array[2].Value = teacherNO;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_MyAttendClass_ForTeacher_Day", array, null);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0002A868 File Offset: 0x00028A68
		public DataSet GetMyAttendSchoolForTeacher(int columnId, DateTime begin, DateTime end, string teacherNO)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = teacherNO;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_MyAttendClass_ForTeacher_Month", array, null);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0002A904 File Offset: 0x00028B04
		public DataSet getSignInfo(Guid classId, int num, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select top 1 a.SignTime,b.DictText from ecb_kq_class_teacher a left join Site_Dictionary  b");
			stringBuilder.Append(string.Concat(new object[]
			{
				" on a.SubjectCode=b.DictValue and DictTypeId=28 where  ClassId='",
				classId,
				"' and ClassNum=",
				num,
				" and datediff(day,SignTime,'",
				date,
				"')=0 "
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0002A984 File Offset: 0x00028B84
		public DataTable GetMyAttendClassForTeacherStatis(int columnId, DateTime begin, DateTime end, string teacherNO)
		{
			DataTable dataTable = null;
			DataSet myAttendSchoolForTeacher = this.GetMyAttendSchoolForTeacher(columnId, begin, end, teacherNO);
			if (myAttendSchoolForTeacher != null && myAttendSchoolForTeacher.Tables.Count > 0)
			{
				if (myAttendSchoolForTeacher.Tables.Count > 1)
				{
					if (myAttendSchoolForTeacher.Tables[0].Rows.Count > 0 && myAttendSchoolForTeacher.Tables[1].Rows.Count > 0)
					{
						myAttendSchoolForTeacher.Tables[0].Merge(myAttendSchoolForTeacher.Tables[1]);
						dataTable = myAttendSchoolForTeacher.Tables[0].Copy();
					}
					else
					{
						if (myAttendSchoolForTeacher.Tables[1].Rows.Count > 0)
						{
							dataTable = myAttendSchoolForTeacher.Tables[1].Copy();
						}
						if (myAttendSchoolForTeacher.Tables[0].Rows.Count > 0)
						{
							dataTable = myAttendSchoolForTeacher.Tables[0].Copy();
						}
					}
				}
				else
				{
					dataTable = myAttendSchoolForTeacher.Tables[0].Copy();
				}
			}
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				dataTable.DefaultView.Sort = "SignTime desc";
				dataTable = dataTable.DefaultView.ToTable();
			}
			return dataTable;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0002AB0C File Offset: 0x00028D0C
		public DataSet GetMyAttendSchoolForStudent(int columnId, DateTime begin, DateTime end, Guid StudentId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = StudentId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_MyAttendSchool_ForStudent", array, null);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0002ABF4 File Offset: 0x00028DF4
		public DataTable GetMyAttendSchoolForStudentStatis(int columnId, DateTime begin, DateTime end, Guid StudentId)
		{
			DataSet myAttendSchoolForStudent = this.GetMyAttendSchoolForStudent(columnId, begin, end, StudentId);
			DataTable result = null;
			if (myAttendSchoolForStudent != null && myAttendSchoolForStudent.Tables.Count > 0)
			{
				if (myAttendSchoolForStudent.Tables.Count > 1)
				{
					if (myAttendSchoolForStudent.Tables[0].Rows.Count > 0 && myAttendSchoolForStudent.Tables[1].Rows.Count > 0)
					{
						foreach (object obj in myAttendSchoolForStudent.Tables[1].Rows)
						{
							DataRow row = (DataRow)obj;
							int AttendanceType = row.Field("AttendanceType");
							int AttendStage = row.Field("AttendStage");
							int num = row.Field("lack");
							int num2 = row.Field("normal");
							int num3 = row.Field("late");
							int num4 = row.Field("Leave");
							EnumerableRowCollection<DataRow> source = from stat in myAttendSchoolForStudent.Tables[0].AsEnumerable()
							where stat.Field("AttendanceType") == AttendanceType && stat.Field("AttendStage") == AttendStage
							select stat;
							if (source.Count<DataRow>() > 0)
							{
								source.First<DataRow>()["lack"] = source.First<DataRow>().Field("lack") + num;
								source.First<DataRow>()["normal"] = source.First<DataRow>().Field("normal") + num2;
								source.First<DataRow>()["late"] = source.First<DataRow>().Field("late") + num3;
								source.First<DataRow>()["Leave"] = source.First<DataRow>().Field("Leave") + num4;
							}
						}
						result = myAttendSchoolForStudent.Tables[0];
					}
					else
					{
						if (myAttendSchoolForStudent.Tables[1].Rows.Count > 0)
						{
							result = myAttendSchoolForStudent.Tables[1].Copy();
						}
						if (myAttendSchoolForStudent.Tables[0].Rows.Count > 0)
						{
							result = myAttendSchoolForStudent.Tables[0].Copy();
						}
					}
				}
				else
				{
					result = myAttendSchoolForStudent.Tables[0].Copy();
				}
			}
			return result;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0002AEEC File Offset: 0x000290EC
		public DataSet GetMyAttendSchoolForStudent_lack(int columnId, DateTime begin, DateTime end, Guid StudentId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = StudentId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_MyAttendSchool_ForStudent_lack", array, null);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0002AF90 File Offset: 0x00029190
		public DataSet getStudentAnomalyAttend(Guid studentId, string AttendanceType, string AttendStage, string dteFirstDay, string dteLastDay, Guid termID, int Status)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" set datefirst 1");
			stringBuilder.Append(" select  ReadDateTime,t1.AttendanceType,t1.AttendStage,t1.AttendanceStatus,t2.* from (");
			stringBuilder.Append(" (select a.*,  isnull((select top 1 datepart(weekday,EndDate) from ecb_Event where RecordId =(select TOP 1 ID from ecb_Record)");
			stringBuilder.Append(" and StaDate=ReadDateTime and EndDate is not null and Type=2),datepart(weekday,ReadDateTime)) week");
			stringBuilder.Append(" from api_kq_inout a ");
			stringBuilder.Append(" LEFT JOIN (SELECT b.SchoolColumnID,convert(nvarchar(8), MIN(cast(b.StartTime as time)), 114) StartTime,convert(nvarchar(8), MAX(cast(b.EndTime as time)), 114) EndTime FROM dbo.JC_TimetableConfig b where b.LessonType BETWEEN 0 AND 1 AND b.Weekday=(select MIN(Weekday) from JC_TimetableConfig where TermID=b.TermID) GROUP BY b.SchoolColumnID) b ON a.ColumnId=b.SchoolColumnID");
			stringBuilder.Append(" LEFT JOIN (SELECT c.SchoolColumnID,convert(nvarchar(8), MIN(cast(c.StartTime as time)), 114) StartTime,convert(nvarchar(8), MAX(cast(c.EndTime as time)), 114) EndTime FROM dbo.JC_TimetableConfig c where c.LessonType=2 AND c.Weekday=(select MIN(Weekday) from JC_TimetableConfig where TermID=c.TermID) GROUP BY c.SchoolColumnID) c ON a.ColumnId=c.SchoolColumnID");
			stringBuilder.Append(" where Id in (select top 1 Id from api_kq_inout d where a.UserId=d.UserId and CAST(a.ReadDateTime as date)=CAST(d.ReadDateTime as date) and a.AttendanceType=d.AttendanceType and a.AttendStage=d.AttendStage");
			stringBuilder.Append(" and d.ReadDateTime>=(case when d.AttendanceType=1 and d.AttendStage=1 then cast(convert(nvarchar(20),cast (a.ReadDateTime as date))+' 00:00:00' as datetime)");
			stringBuilder.Append(" when d.AttendanceType=2 and d.AttendStage=1 then cast(convert(nvarchar(20),cast (a.ReadDateTime as date))+' '+ b.EndTime as datetime)");
			stringBuilder.Append(" when d.AttendanceType=1 and d.AttendStage=2 then cast(convert(nvarchar(20),cast (a.ReadDateTime as date))+' '+ b.EndTime as datetime)");
			stringBuilder.Append(" when d.AttendanceType=2 and d.AttendStage=2 then  cast(convert(nvarchar(20),cast (a.ReadDateTime as date))+' '+ c.EndTime as datetime)  end)");
			stringBuilder.Append(" AND ReadDateTime<=(case when d.AttendanceType=1 and d.AttendStage=1 then cast(convert(nvarchar(20),cast (a.ReadDateTime as date))+' '+ b.EndTime as datetime)");
			stringBuilder.Append(" when d.AttendanceType=2 and d.AttendStage=1 then cast(convert(nvarchar(20),cast (a.ReadDateTime as date))+' '+ c.StartTime as datetime)");
			stringBuilder.Append(" when d.AttendanceType=1 and d.AttendStage=2 then cast(convert(nvarchar(20),cast (a.ReadDateTime as date))+' '+ c.EndTime as datetime) ");
			stringBuilder.Append(" when d.AttendanceType=2 and d.AttendStage=2 then cast(convert(nvarchar(20),cast (a.ReadDateTime as date))+' 23:59:59' as datetime) ");
			stringBuilder.Append(" end) order by AttendanceStatus desc,ReadDateTime desc)");
			stringBuilder.Append(" ) t1 left join (select min(StartTime) StartTime,max(endtime) endtime,Weekday,LessonType from ");
			stringBuilder.Append(" (select case LessonType when 0 then 1 else LessonType end LessonType,CAST(StartTime as time) StartTime,CAST(endtime  as time) endtime,Weekday from JC_TimetableConfig where TermID='" + termID + "' ) a ");
			stringBuilder.Append("  group by LessonType,Weekday,LessonType ) t2 on t2.LessonType=t1.AttendStage and t2.Weekday=t1.week )");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where  UserId='",
				studentId,
				"' and ReadDateTime between '",
				dteFirstDay,
				"' and '",
				dteLastDay,
				"' and AttendanceStatus=",
				Status,
				" "
			}));
			if (!string.IsNullOrEmpty(AttendanceType) && !string.IsNullOrEmpty(AttendStage))
			{
				stringBuilder.Append("  and AttendanceType=" + AttendanceType + " and AttendStage=" + AttendStage);
			}
			stringBuilder.Append(" order by ReadDateTime  desc,AttendanceType,AttendStage");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0002B14C File Offset: 0x0002934C
		public DataSet getStudentLeaveAttend(Guid studentId, string dteFirstDay, string dteLastDay)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select BeginTime,EndTime from JC_Leaves where UserId='" + studentId + "'");
			stringBuilder.Append(string.Concat(new string[]
			{
				" and  IsPass=1 and ((BeginTime >='",
				dteFirstDay,
				"' and EndTime <='",
				dteLastDay,
				"')"
			}));
			stringBuilder.Append(string.Concat(new string[]
			{
				" or ( BeginTime<'",
				dteFirstDay,
				"' and EndTime>='",
				dteFirstDay,
				"')"
			}));
			stringBuilder.Append(string.Concat(new string[]
			{
				" or ( BeginTime<'",
				dteLastDay,
				"' and EndTime>='",
				dteLastDay,
				"')) order by BeginTime desc"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0002B228 File Offset: 0x00029428
		public DataSet GetStudentAttendSchoolForDay(int columnId, DateTime date)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = date;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendSchool_ForDay", array, null);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0002B28C File Offset: 0x0002948C
		public DataSet GetStudentAttendSchoolForDays(int columnId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendSchool_ForDays", array, null);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0002B350 File Offset: 0x00029550
		public DataTable GetStudentAttendSchoolForDaysStatis(int columnId, DateTime begin, DateTime end)
		{
			DataSet studentAttendSchoolForDays = this.GetStudentAttendSchoolForDays(columnId, begin, end);
			DataTable result = null;
			if (studentAttendSchoolForDays != null && studentAttendSchoolForDays.Tables.Count > 0)
			{
				if (studentAttendSchoolForDays.Tables.Count > 1)
				{
					if (studentAttendSchoolForDays.Tables[0].Rows.Count > 0 && studentAttendSchoolForDays.Tables[1].Rows.Count > 0)
					{
						foreach (object obj in studentAttendSchoolForDays.Tables[1].Rows)
						{
							DataRow row = (DataRow)obj;
							int AttendanceType = row.Field("AttendanceType");
							int AttendStage = row.Field("AttendStage");
							int num = row.Field("lack");
							int num2 = row.Field("normal");
							int num3 = row.Field("late");
							int num4 = row.Field("Leave");
							EnumerableRowCollection<DataRow> source = from stat in studentAttendSchoolForDays.Tables[0].AsEnumerable()
							where stat.Field("AttendanceType") == AttendanceType && stat.Field("AttendStage") == AttendStage
							select stat;
							if (source.Count<DataRow>() > 0)
							{
								source.First<DataRow>()["lack"] = source.First<DataRow>().Field("lack") + num;
								source.First<DataRow>()["normal"] = source.First<DataRow>().Field("normal") + num2;
								source.First<DataRow>()["late"] = source.First<DataRow>().Field("late") + num3;
								source.First<DataRow>()["Leave"] = source.First<DataRow>().Field("Leave") + num4;
							}
						}
						result = studentAttendSchoolForDays.Tables[0];
					}
					else
					{
						if (studentAttendSchoolForDays.Tables[1].Rows.Count > 0)
						{
							result = studentAttendSchoolForDays.Tables[1].Copy();
						}
						if (studentAttendSchoolForDays.Tables[0].Rows.Count > 0)
						{
							result = studentAttendSchoolForDays.Tables[0].Copy();
						}
					}
				}
				else
				{
					result = studentAttendSchoolForDays.Tables[0].Copy();
				}
			}
			return result;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0002B648 File Offset: 0x00029848
		public DataSet GetTeacherPersonalAttendSchoolForDay(int columnId, Guid userId, DateTime day)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@date", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = day;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherPersonalAttendSchool_Day", array, null);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0002B6CC File Offset: 0x000298CC
		public DataSet GetTeacherPersonalAttendSchoolForDays(int columnId, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherPersonalAttendSchool_Days", array, null);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0002B770 File Offset: 0x00029970
		public DataSet GetTeacherPersonalAttendSchoolLackList(int columnId, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherPersonalAttendSchool_LackList", array, null);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0002B814 File Offset: 0x00029A14
		public DataSet GetTeacherPersonalAttendSchoolLateList(int columnId, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherPersonalAttendSchool_LateList", array, null);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0002B8B8 File Offset: 0x00029AB8
		public DataSet GetTeacherPersonalAttendSchoolNormalList(int columnId, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherPersonalAttendSchool_NormalList", array, null);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0002B95C File Offset: 0x00029B5C
		public bool Delete(Guid PlaceId, int ClassNum, DateTime SignTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_class_teacher ");
			stringBuilder.Append(" where PlaceId=@PlaceId and ClassNum=@ClassNum and datediff(day,SignTime,@SignTime)=0 ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassNum", SqlDbType.Int, 4),
				new SqlParameter("@SignTime", SqlDbType.DateTime)
			};
			array[0].Value = PlaceId;
			array[1].Value = ClassNum;
			array[2].Value = SignTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0002BA18 File Offset: 0x00029C18
		public DataSet getTeacherSubjectAttendStatic(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" set datefirst 1 ");
			stringBuilder.Append(" select a.ClassNum,a.Status,e.StartTime,e.EndTime from ecb_kq_class_teacher a ");
			stringBuilder.Append("  left join JC_TimetableConfig e on e.TermID=(select Id from JC_TermInfos where SchoolColumnId=" + columnId + " and IsCurrentTerm=1) and e.Weekday=datepart(weekday,GETDATE()) and e.Number=a.ClassNum");
			stringBuilder.Append(" where ClassNum>0 and DATEDIFF(day,SignTime,getdate())=0 and a.ColumnId=" + columnId);
			stringBuilder.Append(" and GETDATE()>DATEADD(MINUTE,-(select StartPoint from ecb_config where ColumnId=" + columnId + "),cast(convert(nvarchar(20),ISNULL(a.SignTime,GETDATE()),23)+ ' ' + convert(nvarchar(100), e.StartTime, 114) as datetime))");
			stringBuilder.Append(" order by ClassNum desc,Status");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0002BAB0 File Offset: 0x00029CB0
		public DataSet getTeacherSubjectAttendStatic(int columnId, int ClassNum)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" set datefirst 1 ");
			stringBuilder.Append(" select a.ClassNum,a.Status,e.StartTime,e.EndTime,c.CName,a.ClassId, DATEDIFF(MI,CAST(SignTime as time),CAST(e.StartTime as time)) as miCount,ClassName from ecb_kq_class_teacher a ");
			stringBuilder.Append("  left join JC_TimetableConfig e on e.TermID=(select Id from JC_TermInfos where SchoolColumnId=" + columnId + " and IsCurrentTerm=1) and e.Weekday=datepart(weekday,GETDATE()) and e.Number=a.ClassNum");
			stringBuilder.Append(" left join aspnet_Membership c on a.UserId=c.UserId");
			stringBuilder.Append(" left join JC_ClassInfos d on a.ClassId=d.ID");
			stringBuilder.Append(" where ClassNum>0 and DATEDIFF(day,SignTime,getdate())=0 and a.ColumnId=" + columnId);
			if (ClassNum > 0)
			{
				stringBuilder.Append(" AND a.ClassNum='" + ClassNum + "'");
			}
			else
			{
				stringBuilder.Append(" and GETDATE()>DATEADD(MINUTE,-(select StartPoint from ecb_config where ColumnId=" + columnId + "),cast(convert(nvarchar(20),ISNULL(a.SignTime,GETDATE()),23)+ ' ' + convert(nvarchar(100), e.StartTime, 114) as datetime))");
			}
			stringBuilder.Append(" order by ClassNum desc,d.OrderId,Status");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0002BB8C File Offset: 0x00029D8C
		public DataSet getTeacherSubjectAttend(int columnId, Guid gradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" set datefirst 1 ");
			stringBuilder.Append(" select CAST(SignTime as date) date,Status,count(1) count from ecb_kq_class_teacher a left join JC_ClassInfos b on a.ClassId=b.ID ");
			stringBuilder.Append("  left join JC_TimetableConfig e on e.TermID=(select Id from JC_TermInfos where SchoolColumnId=" + columnId + " and IsCurrentTerm=1) and e.Weekday=datepart(weekday,GETDATE()) and e.Number=a.ClassNum");
			stringBuilder.Append(" where ClassNum>0 and ColumnId=" + columnId + " and DATEDIFF(day,SignTime,getdate())<30 ");
			stringBuilder.Append(" and GETDATE()>DATEADD(MINUTE,-(select StartPoint from ecb_config where ColumnId=" + columnId + "),cast(convert(nvarchar(20),ISNULL(a.SignTime,GETDATE()),23)+ ' ' + convert(nvarchar(100), e.StartTime, 114) as datetime))");
			if (gradeId != Guid.Empty)
			{
				stringBuilder.Append(" and GradeId='" + gradeId + "'");
			}
			stringBuilder.Append(" group by CAST(SignTime as date),Status order by CAST(SignTime as date) desc,Status");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0002BC58 File Offset: 0x00029E58
		public DataSet getTeacherSubjectAttendDetail(int columnId, Guid gradeId, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" set datefirst 1 ");
			stringBuilder.Append(" select c.TName,a.ClassNum,d.Name,a.Status,a.ClassId from ecb_kq_class_teacher a ");
			stringBuilder.Append(" left join JC_ClassInfos b on a.ClassId=b.ID left join UserInfos c on a.UserId=c.UserID left join ecb_place d on a.PlaceId=d.Id");
			stringBuilder.Append("  left join JC_TimetableConfig e on e.TermID=(select Id from JC_TermInfos where SchoolColumnId=" + columnId + " and IsCurrentTerm=1) and e.Weekday=datepart(weekday,GETDATE()) and e.Number=a.ClassNum");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where ClassNum>0 and DATEDIFF(day,SignTime,'",
				date,
				"')=0 and a.ColumnId=",
				columnId
			}));
			stringBuilder.Append(" and GETDATE()>cast(convert(nvarchar(20),ISNULL(a.SignTime,GETDATE()),23)+ ' ' + convert(nvarchar(100), e.StartTime, 114) as datetime)");
			if (gradeId != Guid.Empty)
			{
				stringBuilder.Append(" and b.GradeId='" + gradeId + "'");
			}
			stringBuilder.Append(" order by ClassNum,Status,a.ClassId,Name");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0002BD3C File Offset: 0x00029F3C
		public DataSet getInClassAttendByTea(DateTime date, Guid UserId, string TeaWorkTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" declare @staTime DATETIME ");
			stringBuilder.Append(" SET @staTime= CONVERT(varchar(100),'" + date.ToString("yyyy-MM-dd") + "', 23)");
			stringBuilder.Append("  select UserId, CName,  InClassStatus as attendStatus,SignTime");
			stringBuilder.Append(" from (");
			stringBuilder.Append(" SELECT a.UserId,isnull(AttendanceStatus,3) InClassStatus, a.ColumnID, a.ColumnPath, a.CName,SignTime");
			stringBuilder.Append(" FROM aspnet_Membership a");
			stringBuilder.Append(string.Concat(new string[]
			{
				" left join  (SELECT UserId,case when CAST(DATEADD(MI,-1,MIN(SignTime)) as time) >= CAST('",
				TeaWorkTime,
				"' as time) then 2 when CAST(DATEADD(MI,-1,MIN(SignTime)) as time) < CAST('",
				TeaWorkTime,
				"' as time) then 1 end as AttendanceStatus,MIN(SignTime) SignTime   FROM dbo.ecb_kq_class_teacher WHERE datediff(day, SignTime, @staTime) = 0 and Status<>3 GROUP BY UserId ) b on a.UserId = b.UserId  "
			}));
			stringBuilder.Append(" where  a.UserId='" + UserId + "' ");
			stringBuilder.Append(" group by a.UserId,a.ColumnID,a.ColumnPath,a.CName,b.AttendanceStatus,SignTime");
			stringBuilder.Append(" ) tt");
			stringBuilder.Append(" group by InClassStatus,CName,UserId,SignTime");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
