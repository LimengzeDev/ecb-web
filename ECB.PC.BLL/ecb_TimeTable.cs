using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000036 RID: 54
	public class ecb_TimeTable
	{
		// Token: 0x060002CC RID: 716 RVA: 0x00028618 File Offset: 0x00026818
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_TimeTable");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0002867C File Offset: 0x0002687C
		public bool Add(ecb_TimeTable model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_TimeTable(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TermID,GradeId,ClassId,LessonTime,Weekday,Number,SubjectCode,TeacherId,PlaceId,IsCover,WeekType)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TermID,@GradeId,@ClassId,@LessonTime,@Weekday,@Number,@SubjectCode,@TeacherId,@PlaceId,@IsCover,@WeekType)");
			stringBuilder.Append("insert into ecb_TimeTable_stu");
			stringBuilder.Append(" select NEWID(), @ColumnId, @ColumnPath, @TermId, ID, @PlaceId,@ClassId, '1',@SubjectCode, null, @TeacherId, @Weekday,@Number, GETDATE() from JC_StudentInfos ");
			stringBuilder.Append(" where ClassID = @ClassId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LessonTime", SqlDbType.NVarChar, 50),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Number", SqlDbType.Int, 4),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsCover", SqlDbType.Bit, 1),
				new SqlParameter("@WeekType", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermID;
			array[4].Value = model.GradeId;
			array[5].Value = model.ClassId;
			array[6].Value = model.LessonTime;
			array[7].Value = model.Weekday;
			array[8].Value = model.Number;
			array[9].Value = model.SubjectCode;
			array[10].Value = model.TeacherId;
			array[11].Value = model.PlaceId;
			array[12].Value = model.IsCover;
			array[13].Value = model.WeekType;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00028908 File Offset: 0x00026B08
		public bool Update(ecb_TimeTable model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_TimeTable set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermID=@TermID,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("LessonTime=@LessonTime,");
			stringBuilder.Append("Weekday=@Weekday,");
			stringBuilder.Append("Number=@Number,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("TeacherId=@TeacherId,");
			stringBuilder.Append("PlaceId=@PlaceId,");
			stringBuilder.Append("IsCover=@IsCover,");
			stringBuilder.Append("WeekType=@WeekType");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LessonTime", SqlDbType.NVarChar, 50),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Number", SqlDbType.Int, 4),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsCover", SqlDbType.Bit, 1),
				new SqlParameter("@WeekType", SqlDbType.NVarChar, 50),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TermID;
			array[3].Value = model.GradeId;
			array[4].Value = model.ClassId;
			array[5].Value = model.LessonTime;
			array[6].Value = model.Weekday;
			array[7].Value = model.Number;
			array[8].Value = model.SubjectCode;
			array[9].Value = model.TeacherId;
			array[10].Value = model.PlaceId;
			array[11].Value = model.IsCover;
			array[12].Value = model.WeekType;
			array[13].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00028BF4 File Offset: 0x00026DF4
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_TimeTable ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00028C6C File Offset: 0x00026E6C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_TimeTable ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00028CC4 File Offset: 0x00026EC4
		public ecb_TimeTable GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TermID,GradeId,ClassId,LessonTime,Weekday,Number,SubjectCode,TeacherId,PlaceId,IsCover,WeekType from ecb_TimeTable ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_TimeTable ecb_TimeTable = new ecb_TimeTable();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_TimeTable result;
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

		// Token: 0x060002D2 RID: 722 RVA: 0x00028D74 File Offset: 0x00026F74
		public ecb_TimeTable DataRowToModel(DataRow row)
		{
			ecb_TimeTable ecb_TimeTable = new ecb_TimeTable();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_TimeTable.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_TimeTable.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_TimeTable.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["TermID"] != null && row["TermID"].ToString() != "";
				if (flag5)
				{
					ecb_TimeTable.TermID = new Guid(row["TermID"].ToString());
				}
				bool flag6 = row["GradeId"] != null && row["GradeId"].ToString() != "";
				if (flag6)
				{
					ecb_TimeTable.GradeId = new Guid(row["GradeId"].ToString());
				}
				bool flag7 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag7)
				{
					ecb_TimeTable.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag8 = row["LessonTime"] != null;
				if (flag8)
				{
					ecb_TimeTable.LessonTime = row["LessonTime"].ToString();
				}
				bool flag9 = row["Weekday"] != null && row["Weekday"].ToString() != "";
				if (flag9)
				{
					ecb_TimeTable.Weekday = int.Parse(row["Weekday"].ToString());
				}
				bool flag10 = row["Number"] != null && row["Number"].ToString() != "";
				if (flag10)
				{
					ecb_TimeTable.Number = int.Parse(row["Number"].ToString());
				}
				bool flag11 = row["SubjectCode"] != null;
				if (flag11)
				{
					ecb_TimeTable.SubjectCode = row["SubjectCode"].ToString();
				}
				bool flag12 = row["TeacherId"] != null && row["TeacherId"].ToString() != "";
				if (flag12)
				{
					ecb_TimeTable.TeacherId = new Guid(row["TeacherId"].ToString());
				}
				bool flag13 = row["PlaceId"] != null && row["PlaceId"].ToString() != "";
				if (flag13)
				{
					ecb_TimeTable.PlaceId = new Guid(row["PlaceId"].ToString());
				}
				bool flag14 = row["IsCover"] != null && row["IsCover"].ToString() != "";
				if (flag14)
				{
					bool flag15 = row["IsCover"].ToString() == "1" || row["IsCover"].ToString().ToLower() == "true";
					if (flag15)
					{
						ecb_TimeTable.IsCover = true;
					}
					else
					{
						ecb_TimeTable.IsCover = false;
					}
				}
				bool flag16 = row["WeekType"] != null;
				if (flag16)
				{
					ecb_TimeTable.WeekType = row["WeekType"].ToString();
				}
			}
			return ecb_TimeTable;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00029198 File Offset: 0x00027398
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TermID,GradeId,ClassId,LessonTime,Weekday,Number,SubjectCode,TeacherId,PlaceId,IsCover,WeekType ");
			stringBuilder.Append(" FROM ecb_TimeTable ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x000291FC File Offset: 0x000273FC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TermID,GradeId,ClassId,LessonTime,Weekday,Number,SubjectCode,TeacherId,PlaceId,IsCover,WeekType ");
			stringBuilder.Append(" FROM ecb_TimeTable ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x000292A0 File Offset: 0x000274A0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_TimeTable a");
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

		// Token: 0x060002D6 RID: 726 RVA: 0x00029310 File Offset: 0x00027510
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_TimeTable T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000293DC File Offset: 0x000275DC
		public int GetMaxNumber(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select MAX(a.Number) from ecb_TimeTable a LEFT JOIN JC_TimetableConfig e ON a.TermID=e.TermID and a.Weekday=e.Weekday and a.Number=e.Number  ");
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

		// Token: 0x060002D8 RID: 728 RVA: 0x0002944C File Offset: 0x0002764C
		public DataSet GetSubCourseTeacher(string userid, string termId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  a.TeacherId,b.TName FROM ecb_TimeTable a ");
			stringBuilder.Append(" LEFT JOIN  dbo.UserInfos b ON a.TeacherId=b.UserId");
			stringBuilder.Append(string.Concat(new string[]
			{
				" WHERE a.TeacherId<>'",
				userid,
				"' AND  TermID='",
				termId,
				"' GROUP BY  a.TeacherId,b.TName"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x000294BC File Offset: 0x000276BC
		public DataSet GetSubCourseTeacher(int weekday, int classnum, string userid, string termId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  a.TeacherId,b.TName FROM ecb_TimeTable a ");
			stringBuilder.Append(" LEFT JOIN  dbo.UserInfos b ON a.TeacherId=b.UserId");
			stringBuilder.Append(" WHERE EXISTS(SELECT TeacherId FROM dbo.ecb_TimeTable");
			stringBuilder.Append(string.Concat(new string[]
			{
				" WHERE Weekday=",
				weekday.ToString(),
				" AND Number=",
				classnum.ToString(),
				")"
			}));
			stringBuilder.Append(string.Concat(new string[]
			{
				" and TeacherId<>'",
				userid,
				"' AND  TermID='",
				termId,
				"'"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00029578 File Offset: 0x00027778
		public int GetTerRecordCount(int weekday, int classnum, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ( ");
			stringBuilder.Append(" SELECT TeacherNo from ecb_TimeTable a  LEFT JOIN JC_Subjects b ON a.ClassId=b.ClassID and a.SubjectCode=b.SubjectCode ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"WHERE  TeacherNo NOT IN ( SELECT TeacherNo FROM ecb_TimeTable a  LEFT JOIN JC_Subjects b ON a.ClassId=b.ClassID and a.SubjectCode=b.SubjectCode WHERE Weekday=",
				weekday.ToString(),
				" AND Number=",
				classnum.ToString(),
				" and b.TeacherNo is not null  and b.StatusCode=1)"
			}));
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" and " + strWhere);
			}
			stringBuilder.Append(" GROUP BY TeacherNo) tt ");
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

		// Token: 0x060002DB RID: 731 RVA: 0x00029640 File Offset: 0x00027840
		public DataSet GetListByPage(int weekday, int classnum, string strWhere, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select  * from ( select ROW_NUMBER() OVER (order by UserNo desc)AS Row, * FROM (  SELECT ");
			stringBuilder.Append(" b.Telephone,UserNo,TName from (");
			stringBuilder.Append(" SELECT TeacherNo,a.SubjectCode from ecb_TimeTable a  LEFT JOIN JC_Subjects b ON a.ClassId=b.ClassID and a.SubjectCode=b.SubjectCode WHERE ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"  TeacherNo NOT IN ( SELECT TeacherNo FROM ecb_TimeTable a  LEFT JOIN JC_Subjects b ON a.ClassId=b.ClassID and a.SubjectCode=b.SubjectCode and b.StatusCode=1 WHERE Weekday=",
				weekday.ToString(),
				" AND Number=",
				classnum.ToString(),
				" and b.TeacherNo is not null and b.StatusCode=1) "
			}));
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" and StatusCode=1 and " + strWhere);
			}
			stringBuilder.Append(" GROUP BY TeacherNo,a.SubjectCode ) a LEFT JOIN dbo.UserInfos b ON  b.UserNo=a.TeacherNo");
			stringBuilder.Append(" ) TT group by Telephone,UserNo,TName) AA");
			stringBuilder.AppendFormat(" WHERE AA.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00029720 File Offset: 0x00027920
		public DataSet GetList(string tblName, int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField, string[] ConnStr = null)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.NVarChar, -1),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@ShowField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@OrderField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@strWhere", SqlDbType.NVarChar, -1)
			};
			array[0].Value = tblName;
			array[1].Value = PageSize;
			array[2].Value = PageIndex;
			array[3].Value = ShowField;
			array[4].Value = OrderField;
			array[5].Value = strWhere;
			string storedProcName = "UP_GetListByPage_Distinct";
			IDataParameter[] parameters = array;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, tblName, 3600, ConnStr);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x000297FC File Offset: 0x000279FC
		public bool Delete(Guid Id, Guid TermID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_TimeTable ");
			stringBuilder.Append(" where ClassId=@ClassId AND TermID=@TermID");
			stringBuilder.Append(" delete from ecb_TimeTable_stu ");
			stringBuilder.Append(" where ClassId=@ClassId AND TermID=@TermID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			array[1].Value = TermID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x000298AC File Offset: 0x00027AAC
		public bool UpdateCourse(Guid classId, int weekday, int Number, string SubjectCode, Guid teacherId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			string[] array = new string[5];
			array[0] = " UPDATE dbo.ecb_TimeTable SET SubjectCode='";
			array[1] = SubjectCode;
			array[2] = "',TeacherId='";
			int num = 3;
			Guid guid = teacherId;
			array[num] = guid.ToString();
			array[4] = "'";
			stringBuilder2.Append(string.Concat(array));
			StringBuilder stringBuilder3 = stringBuilder;
			string[] array2 = new string[7];
			array2[0] = "  where ClassId = '";
			int num2 = 1;
			guid = classId;
			array2[num2] = guid.ToString();
			array2[2] = "' and Weekday = '";
			array2[3] = weekday.ToString();
			array2[4] = "' and Number = '";
			array2[5] = Number.ToString();
			array2[6] = "' ";
			stringBuilder3.Append(string.Concat(array2));
			StringBuilder stringBuilder4 = stringBuilder;
			string[] array3 = new string[5];
			array3[0] = " UPDATE dbo.ecb_TimeTable_stu SET SubjectNo='";
			array3[1] = SubjectCode;
			array3[2] = "',TeacherId='";
			int num3 = 3;
			guid = teacherId;
			array3[num3] = guid.ToString();
			array3[4] = "'";
			stringBuilder4.Append(string.Concat(array3));
			StringBuilder stringBuilder5 = stringBuilder;
			string[] array4 = new string[7];
			array4[0] = "  where ClassId = '";
			int num4 = 1;
			guid = classId;
			array4[num4] = guid.ToString();
			array4[2] = "' and Weekday = '";
			array4[3] = weekday.ToString();
			array4[4] = "' and Number = '";
			array4[5] = Number.ToString();
			array4[6] = "' ";
			stringBuilder5.Append(string.Concat(array4));
			int num5 = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num5 > 0;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00029A18 File Offset: 0x00027C18
		public bool UpdateTimeTablePlace(Guid classId, int weekday, int Number, Guid PlaceId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			string str = " UPDATE dbo.ecb_TimeTable SET PlaceId='";
			Guid guid = PlaceId;
			stringBuilder2.Append(str + guid.ToString() + "'");
			StringBuilder stringBuilder3 = stringBuilder;
			string[] array = new string[7];
			array[0] = "  where ClassId = '";
			int num = 1;
			guid = classId;
			array[num] = guid.ToString();
			array[2] = "' and Weekday = '";
			array[3] = weekday.ToString();
			array[4] = "' and Number = '";
			array[5] = Number.ToString();
			array[6] = "' ";
			stringBuilder3.Append(string.Concat(array));
			StringBuilder stringBuilder4 = stringBuilder;
			string str2 = " UPDATE dbo.ecb_TimeTable_stu SET PlaceId='";
			guid = PlaceId;
			stringBuilder4.Append(str2 + guid.ToString() + "'");
			StringBuilder stringBuilder5 = stringBuilder;
			string[] array2 = new string[7];
			array2[0] = "  where ClassId = '";
			int num2 = 1;
			guid = classId;
			array2[num2] = guid.ToString();
			array2[2] = "' and Weekday = '";
			array2[3] = weekday.ToString();
			array2[4] = "' and Number = '";
			array2[5] = Number.ToString();
			array2[6] = "' ";
			stringBuilder5.Append(string.Concat(array2));
			int num3 = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num3 > 0;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00029B4C File Offset: 0x00027D4C
		public bool Delete(Guid classId, int weekday, int Number)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_TimeTable ");
			stringBuilder.Append(" where ClassId=@ClassId and Weekday = @weekday  and Number =@Number ");
			stringBuilder.Append(" delete from ecb_TimeTable_stu ");
			stringBuilder.Append(" where ClassId=@ClassId and Weekday = @weekday  and Number =@Number ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Number", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = classId;
			array[1].Value = weekday;
			array[2].Value = Number;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00029C1C File Offset: 0x00027E1C
		public DataSet GetCourseTimeTableList(string strWhere, string OrderId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.ClassName,b.ID 'ClassId',b.GradeId,(SELECT TName FROM dbo.UserInfos WHERE UserID=a.TeacherId) 'TName',c.DictText  ");
			stringBuilder.Append(" FROM ecb_TimeTable a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassID=b.ID ");
			stringBuilder.Append(" left join Site_Dictionary c on DictTypeId=28 AND a.SubjectCode=c.DictValue");
			stringBuilder.Append(" LEFT JOIN JC_TimetableConfig e ON a.TermID=e.TermID and a.Weekday=e.Weekday and a.Number=e.Number");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			bool flag2 = OrderId.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" ORDER BY  " + OrderId);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00029CC0 File Offset: 0x00027EC0
		public DataSet GetTeacherTimeTableList(string TeacherNo, Guid TermId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.GradeId,a.SubjectCode,a.ClassId,ClassName,Weekday,Number,b.TName,e.DictText  ");
			stringBuilder.Append(" FROM dbo.ecb_TimeTable a LEFT JOIN JC_Subjects b ON a.ClassId=b.ClassID  and a.SubjectCode=b.SubjectCode  LEFT JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID LEFT JOIN dbo.UserInfos d ON d.UserNo=b.TeacherNo left join Site_Dictionary e on DictTypeId=28 AND a.SubjectCode=e.DictValue");
			StringBuilder stringBuilder2 = stringBuilder;
			string[] array = new string[5];
			array[0] = " where StatusCode=1 and b.TeacherNo='";
			array[1] = TeacherNo;
			array[2] = "' AND a.TermID='";
			int num = 3;
			Guid guid = TermId;
			array[num] = guid.ToString();
			array[4] = "'  GROUP BY a.GradeId,a.SubjectCode,a.ClassId,ClassName,Weekday,Number,b.TName,e.DictText ORDER  BY Weekday,Number";
			stringBuilder2.Append(string.Concat(array));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00029D3C File Offset: 0x00027F3C
		public int GetTeacherMaxNum(string TeacherNo, Guid TermId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TOP 1 Number  ");
			stringBuilder.Append(" FROM dbo.ecb_TimeTable a  LEFT JOIN JC_Subjects b ON a.ClassId=b.ClassID and a.SubjectCode=b.SubjectCode AND b.StatusCode=1 LEFT JOIN dbo.UserInfos d ON d.UserNo=b.TeacherNo");
			StringBuilder stringBuilder2 = stringBuilder;
			string[] array = new string[5];
			array[0] = " where b.TeacherNo='";
			array[1] = TeacherNo;
			array[2] = "' AND a.TermID='";
			int num = 3;
			Guid guid = TermId;
			array[num] = guid.ToString();
			array[4] = "'  ORDER  BY Number DESC";
			stringBuilder2.Append(string.Concat(array));
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag = single == null;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00029DD0 File Offset: 0x00027FD0
		public DataSet GetTeachingSubject(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DictText FROM  ");
			stringBuilder.Append(" dbo.JC_Subjects a left join Site_Dictionary b on DictTypeId=28 AND a.SubjectCode=b.DictValue");
			stringBuilder.Append(" WHERE StatusCode=1 and " + where);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00029E20 File Offset: 0x00028020
		public DataSet GetTeacherCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT TeacherNo FROM dbo.ecb_TimeTable a LEFT JOIN JC_Subjects b ON a.ClassId=b.ClassID");
			stringBuilder.Append(" and a.SubjectCode=b.SubjectCode and StatusCode=1");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("GROUP BY  b.TeacherNo");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00029E90 File Offset: 0x00028090
		public DataSet GetTimeTableList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.GradeId,a.SubjectCode,a.ClassId,ClassName,a.Weekday,a.Number,d.TName,e.DictText,d.UserNo as TeacherNo");
			stringBuilder.Append(" FROM dbo.ecb_TimeTable a  LEFT JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID  LEFT JOIN dbo.UserInfos d ON d.UserID=a.TeacherId left join Site_Dictionary e on DictTypeId=28 AND a.SubjectCode=e.DictValue LEFT JOIN JC_TimetableConfig f ON a.TermID=f.TermID and a.Weekday=f.Weekday and a.Number=f.Number   ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY a.ClassId,ClassName,a.Weekday,a.Number,a.GradeId,e.DictText ,d.UserNo,a.SubjectCode,d.TName");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00029F00 File Offset: 0x00028100
		public DataSet GetClassCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.ClassId,b.ClassName FROM dbo.ecb_TimeTable a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("GROUP BY  a.ClassId,b.ClassName");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00029F64 File Offset: 0x00028164
		public DataSet GetStudentCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT b.StudentName,b.StudentCode,b.ClassId FROM dbo.ecb_TimeTable a  LEFT JOIN dbo.JC_StudentInfos b ON b.ClassID=a.ClassId");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("GROUP BY b.StudentName,b.StudentCode,b.ClassId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00029FC8 File Offset: 0x000281C8
		public DataSet GetGradeCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT b.ID,b.GradeName,b.OrderId FROM dbo.ecb_TimeTable a  LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY b.ID,b.GradeName,b.OrderId ORDER BY b.OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0002A02C File Offset: 0x0002822C
		public DataSet GetList(string fileName, string strWhere, string tabName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  " + fileName);
			stringBuilder.Append(" FROM  " + tabName);
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0002A09C File Offset: 0x0002829C
		public bool DeleteByWhere(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_TimeTable ");
			stringBuilder.Append(" WHERE  " + where);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0002A0F0 File Offset: 0x000282F0
		public DataSet getStudentTimeTable(Guid studentId, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.Name,(SELECT TName FROM dbo.UserInfos WHERE UserID=a.TeacherId) 'TName',c.DictText  ");
			stringBuilder.Append(" FROM ecb_TimeTable_stu a LEFT JOIN dbo.ecb_place b ON a.PlaceId=b.ID ");
			stringBuilder.Append(" left join Site_Dictionary c on DictTypeId=28 AND a.SubjectNo=c.DictValue");
			stringBuilder.Append(" LEFT JOIN JC_TimetableConfig e ON a.TermID=e.TermID and a.Weekday=e.Weekday and a.Number=e.Number");
			StringBuilder stringBuilder2 = stringBuilder;
			string[] array = new string[5];
			array[0] = " where StudentId='";
			int num = 1;
			Guid guid = studentId;
			array[num] = guid.ToString();
			array[2] = "' and a.TermID=(select  TOP 1 ID from JC_TermInfos where SchoolColumnId='";
			array[3] = ColumnId.ToString();
			array[4] = "' AND IsCurrentTerm=1) ORDER BY Weekday,Number";
			stringBuilder2.Append(string.Concat(array));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0002A18C File Offset: 0x0002838C
		public DataTable GetClassTimetable(int ColumnId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Number Class,a.Weekday,isnull(b.DictText,'') SubjectName,c.ClassName,c.ID as classId,e.StartTime UpTime,e.EndTime DnTime,f.Name,g.CName,a.SubjectCode,a.PlaceId ");
			stringBuilder.Append("  from ecb_TimeTable a");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue ");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassId=c.ID ");
			stringBuilder.Append(" left join JC_Subjects d on a.ClassId=d.ClassID and a.SubjectCode=d.SubjectCode ");
			stringBuilder.Append(" LEFT JOIN JC_TimetableConfig e ON a.TermID=e.TermID and a.Weekday=e.Weekday and a.Number=e.Number ");
			stringBuilder.Append(" left join ecb_Place f on a.PlaceId=f.ID ");
			stringBuilder.Append(" left join aspnet_Membership g on a.TeacherId=g.UserId ");
			stringBuilder.Append(" where a.TermID=(select ID from JC_TermInfos where SchoolColumnId=" + ColumnId.ToString() + " and IsCurrentTerm=1) ");
			StringBuilder stringBuilder2 = stringBuilder;
			string str = " and a.weekday<=7 and a.ClassId='";
			Guid guid = ClassId;
			stringBuilder2.Append(str + guid.ToString() + "' AND StartTime IS NOT NULL ORDER BY a.Weekday, a.Number");
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0002A260 File Offset: 0x00028460
		public DataTable GetPlaceTimetable(int ColumnId, Guid PlaceId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Number Class,a.Weekday,isnull(b.DictText,'') SubjectName,c.ClassName,c.ClassTypeCode,c.ID as classId,e.StartTime UpTime,e.EndTime DnTime,f.Name,CName,a.SubjectCode ");
			stringBuilder.Append("  from ecb_TimeTable a");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue ");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassId=c.ID ");
			stringBuilder.Append(" left join JC_Subjects d on a.ClassId=d.ClassID and a.SubjectCode=d.SubjectCode ");
			stringBuilder.Append(" LEFT JOIN JC_TimetableConfig e ON a.TermID=e.TermID and a.Weekday=e.Weekday and a.Number=e.Number ");
			stringBuilder.Append(" left join ecb_Place f on a.PlaceId=f.ID ");
			stringBuilder.Append(" left join aspnet_Membership g on a.TeacherId=g.UserId ");
			stringBuilder.Append(" where a.TermID=(select ID from JC_TermInfos where SchoolColumnId=" + ColumnId.ToString() + " and IsCurrentTerm=1) ");
			StringBuilder stringBuilder2 = stringBuilder;
			string str = " and a.weekday<=7 and a.PlaceId='";
			Guid guid = PlaceId;
			stringBuilder2.Append(str + guid.ToString() + "' AND StartTime IS NOT NULL ORDER BY a.Weekday, a.Number");
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}
	}
}
