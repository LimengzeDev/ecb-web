using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000047 RID: 71
	public class JC_ClassInfos
	{
		// Token: 0x06000498 RID: 1176 RVA: 0x000449C0 File Offset: 0x00042BC0
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_UP_JC_ClassInfos_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00044A24 File Offset: 0x00042C24
		public bool Add(JC_ClassInfos model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 20),
				new SqlParameter("@ClassTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassPropertyCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolId", SqlDbType.NVarChar, 20),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@HeadTeacherName", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassDesc", SqlDbType.NVarChar),
				new SqlParameter("@ClassroomAddress", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Namerule", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@AliasName", SqlDbType.NVarChar, 20),
				new SqlParameter("@ClassMotto", SqlDbType.NVarChar),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ClassName;
			array[2].Value = model.ClassTypeCode;
			array[3].Value = model.ClassPropertyCode;
			array[4].Value = model.SchoolId;
			array[5].Value = model.GradeId;
			array[6].Value = model.HeadTeacherName;
			array[7].Value = model.ClassDesc;
			array[8].Value = model.ClassroomAddress;
			array[9].Value = model.OrderId;
			array[10].Value = model.TeacherNo;
			array[11].Value = model.SchoolColumnPath;
			array[12].Value = model.Namerule;
			array[13].Value = model.SchoolYear;
			array[14].Value = model.AliasName;
			array[15].Value = model.ClassMotto;
			array[16].Value = model.PlaceId;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_ClassInfos_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00044CA4 File Offset: 0x00042EA4
		public bool Update(JC_ClassInfos model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 20),
				new SqlParameter("@ClassTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassPropertyCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolId", SqlDbType.NVarChar, 20),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@HeadTeacherName", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassDesc", SqlDbType.NVarChar),
				new SqlParameter("@ClassroomAddress", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Namerule", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@AliasName", SqlDbType.NVarChar, 20),
				new SqlParameter("@ClassMotto", SqlDbType.NVarChar),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ClassName;
			array[2].Value = model.ClassTypeCode;
			array[3].Value = model.ClassPropertyCode;
			array[4].Value = model.SchoolId;
			array[5].Value = model.GradeId;
			array[6].Value = model.HeadTeacherName;
			array[7].Value = model.ClassDesc;
			array[8].Value = model.ClassroomAddress;
			array[9].Value = model.OrderId;
			array[10].Value = model.TeacherNo;
			array[11].Value = model.SchoolColumnPath;
			array[12].Value = model.Namerule;
			array[13].Value = model.SchoolYear;
			array[14].Value = model.AliasName;
			array[15].Value = model.ClassMotto;
			array[16].Value = model.PlaceId;
			DbHelperSQL.RunProcedure("UP_JC_ClassInfos_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00044F28 File Offset: 0x00043128
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_ClassInfos_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00044F88 File Offset: 0x00043188
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_ClassInfos ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00044FE4 File Offset: 0x000431E4
		public JC_ClassInfos GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("SELECT * FROM JC_ClassInfos WHERE ID='{0}'", ID);
			JC_ClassInfos jc_ClassInfos = new JC_ClassInfos();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			JC_ClassInfos result;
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

		// Token: 0x0600049E RID: 1182 RVA: 0x00045068 File Offset: 0x00043268
		public JC_ClassInfos DataRowToModel(DataRow row)
		{
			JC_ClassInfos jc_ClassInfos = new JC_ClassInfos();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_ClassInfos.ID = new Guid(row["ID"].ToString());
				}
				if (row["ClassName"] != null)
				{
					jc_ClassInfos.ClassName = row["ClassName"].ToString();
				}
				if (row["ClassTypeCode"] != null)
				{
					jc_ClassInfos.ClassTypeCode = row["ClassTypeCode"].ToString();
				}
				if (row["ClassPropertyCode"] != null)
				{
					jc_ClassInfos.ClassPropertyCode = row["ClassPropertyCode"].ToString();
				}
				if (row["SchoolId"] != null)
				{
					jc_ClassInfos.SchoolId = row["SchoolId"].ToString();
				}
				if (row["GradeId"] != null)
				{
					jc_ClassInfos.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["HeadTeacherName"] != null)
				{
					jc_ClassInfos.HeadTeacherName = row["HeadTeacherName"].ToString();
				}
				if (row["ClassDesc"] != null)
				{
					jc_ClassInfos.ClassDesc = row["ClassDesc"].ToString();
				}
				if (row["ClassroomAddress"] != null)
				{
					jc_ClassInfos.ClassroomAddress = row["ClassroomAddress"].ToString();
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					jc_ClassInfos.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["TeacherNo"] != null)
				{
					jc_ClassInfos.TeacherNo = row["TeacherNo"].ToString();
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_ClassInfos.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["Namerule"] != null)
				{
					jc_ClassInfos.Namerule = row["Namerule"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_ClassInfos.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["AliasName"] != null)
				{
					jc_ClassInfos.AliasName = row["AliasName"].ToString();
				}
				if (row["ClassMotto"] != null)
				{
					jc_ClassInfos.ClassMotto = row["ClassMotto"].ToString();
				}
				if (row["PlaceId"] != null)
				{
					jc_ClassInfos.PlaceId = new Guid(row["PlaceId"].ToString());
				}
			}
			return jc_ClassInfos;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x000453C4 File Offset: 0x000435C4
		public DataSet GetList(string strWhere, string Field, string SortOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("select {0}", Field);
			stringBuilder.Append(" FROM JC_ClassInfos ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (!string.IsNullOrEmpty(SortOrder.Trim()))
			{
				stringBuilder.AppendFormat(" order by {0}", SortOrder);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00045444 File Offset: 0x00043644
		public DataSet GetList(string strWhere)
		{
			return this.GetList(strWhere, "*", "OrderId");
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00045468 File Offset: 0x00043668
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_ClassInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00045514 File Offset: 0x00043714
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_ClassInfos ");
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

		// Token: 0x060004A3 RID: 1187 RVA: 0x00045588 File Offset: 0x00043788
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
			stringBuilder.Append(")AS Row, T.*  from JC_ClassInfos T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0004564C File Offset: 0x0004384C
		public bool Update(string strSet, string strWhere)
		{
			bool result = false;
			StringBuilder stringBuilder = new StringBuilder();
			if (strSet.Trim() != string.Empty)
			{
				stringBuilder.Append("UPDATE dbo.JC_ClassInfos ");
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

		// Token: 0x060004A5 RID: 1189 RVA: 0x000456F4 File Offset: 0x000438F4
		public bool DeleteAll(Guid ClassID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("DELETE FROM [JC_Subjects] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [ecb_TimeTable] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [JC_ClassNotes] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [JC_Tests] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [JC_TestScores] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [JC_ClassLogs] WHERE ClassID = '{0}';", ClassID);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00045798 File Offset: 0x00043998
		public JC_ClassInfos GetModel(string className, string schoolId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 20),
				new SqlParameter("@SchoolId", SqlDbType.NVarChar, 20)
			};
			array[0].Value = className;
			array[1].Value = schoolId;
			JC_ClassInfos jc_ClassInfos = new JC_ClassInfos();
			string sqlstring = "select * from JC_ClassInfos where ClassName=@ClassName and SchoolId=@SchoolId and SchoolYear in(SELECT SchoolYear FROM JC_TermInfos WHERE SchoolColumnId=@SchoolId and IsCurrentTerm=1 )";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			JC_ClassInfos result;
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

		// Token: 0x060004A7 RID: 1191 RVA: 0x0004584C File Offset: 0x00043A4C
		public DataSet GetClassByTeacherNo(string TeacherNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(TeacherNo))
			{
				stringBuilder.Append("IF object_id(N'#tempTeacherClass',N'U') IS NOT NULL  DROP TABLE #tempTeacherClass ");
				stringBuilder.Append("SELECT JC_ClassInfos.ID,ClassName Name INTO #tempTeacherClass from JC_ClassInfos ");
				stringBuilder.Append("inner join JC_TermInfos on JC_TermInfos.IsCurrentTerm=1 ");
				stringBuilder.Append("inner join UserInfos on UserInfos.UserNo=JC_ClassInfos.TeacherNo and UserInfos.ColumnId = JC_TermInfos.SchoolColumnId ");
				stringBuilder.Append("where TeacherNo='" + TeacherNo + "'");
				stringBuilder.Append("INSERT INTO #tempTeacherClass SELECT ClassID ID,ClassName Name from JC_Subjects ");
				stringBuilder.Append("inner join JC_TermInfos on JC_TermInfos.ID=JC_Subjects.TermID and IsCurrentTerm=1 ");
				stringBuilder.Append("inner join UserInfos on UserInfos.UserNo=JC_Subjects.TeacherNo and JC_TermInfos.SchoolColumnId=UserInfos.ColumnId ");
				stringBuilder.Append("inner join JC_ClassInfos on ClassID = JC_ClassInfos.ID ");
				stringBuilder.Append("where JC_Subjects.TeacherNo='" + TeacherNo + "'");
				stringBuilder.Append("select distinct * from #tempTeacherClass");
				stringBuilder.Append(" drop table #tempTeacherClass ");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00045928 File Offset: 0x00043B28
		public DataSet GetListByOrder(string ColumnID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataSet result = new DataSet();
			if (!string.IsNullOrEmpty(ColumnID))
			{
				stringBuilder.Append(string.Format("select b.ID GradeId,b.GradeName, a.ID ClassID,A.ClassName from \r\n                    (select * from JC_ClassInfos where SchoolId='{0}') a left join \r\n                    JC_GradeInfos b on a.GradeId=b.ID order by b.OrderId,a.OrderId", ColumnID));
				result = DbHelperSQL.Query(stringBuilder.ToString(), null);
			}
			return result;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00045974 File Offset: 0x00043B74
		public string GetClassName(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ClassName from JC_ClassInfos where ID='" + id + "'");
			DataTable dataTable = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
			string result;
			if (dataTable.Rows.Count > 0)
			{
				result = dataTable.Rows[0][0].ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x000459F8 File Offset: 0x00043BF8
		public DataSet GetGradeList(string TermID, string TeacherNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DISTINCT a.GradeID as ID,b.GradeName,b.OrderId from JC_Subjects a left join JC_GradeInfos b on a.GradeID=b.ID ");
			stringBuilder.Append(" where a.StatusCode=1 and a.GradeID in (select ID from JC_GradeInfos where TermID='" + TermID + "') ");
			stringBuilder.Append(" and a.TeacherNo='" + TeacherNo + "' ");
			stringBuilder.Append(" order by b.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00045A64 File Offset: 0x00043C64
		public DataSet GetMyGradeList(string TermID, string TeacherNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DISTINCT a.GradeID as ID,b.GradeName,b.OrderId from JC_Subjects a left join JC_GradeInfos b on a.GradeID=b.ID ");
			stringBuilder.Append(" where a.StatusCode=1 and a.GradeID in (select ID from JC_GradeInfos where TermID='" + TermID + "') ");
			stringBuilder.Append(" and a.TeacherNo='" + TeacherNo + "' ");
			stringBuilder.Append(" order by b.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00045AD0 File Offset: 0x00043CD0
		public DataSet GetClassList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select distinct b.ID,b.ClassName,b.OrderId,c.ID as GradeId from JC_Subjects a left join JC_ClassInfos b on a.ClassID=b.ID left join JC_GradeInfos c on a.GradeID=c.ID ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where a.StatusCode=1 and " + strWhere);
			}
			stringBuilder.Append(" order by OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00045B38 File Offset: 0x00043D38
		public DataSet GetClassList(int columnId, string teacherNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.* from JC_ClassInfos a where a.TeacherNo=@TeacherNo and a.SchoolId=@SchoolId and a.SchoolYear=(select SchoolYear from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=" + columnId + ") order by OrderId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolId", SqlDbType.Int)
			};
			array[0].Value = teacherNo;
			array[1].Value = columnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00045BBC File Offset: 0x00043DBC
		public DataSet GetClassList(int columnId, string teacherNo, string ids)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new string[]
			{
				"select a.* from JC_ClassInfos a where a.TeacherNo=@TeacherNo and a.SchoolId=@SchoolId and (ID in (",
				ids,
				") or GradeId in (",
				ids,
				")) order by OrderId "
			}));
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolId", SqlDbType.Int)
			};
			array[0].Value = teacherNo;
			array[1].Value = columnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00045C5C File Offset: 0x00043E5C
		public DataSet GetClassList(string SchoolYear, string UserId, string headter = "1")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select distinct a.ClassID ,c.ClassName,a.GradeID,b.GradeName,b.OrderId GradeOrder,c.OrderId ClassOrder,(select ID from JC_ClassInfos v where v.TeacherNo=(select UserNo from UserInfos where UserID='" + UserId + "') AND v.ID = c.ID) as headtea from JC_Subjects a");
			stringBuilder.AppendLine("  inner join JC_GradeInfos b on a.GradeID=b.ID");
			stringBuilder.AppendLine("  inner join JC_ClassInfos c on a.ClassID=c.ID");
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				" where a.StatusCode='1'and b.SchoolYear='",
				SchoolYear,
				"' and a.TeacherNo=(select UserNo from UserInfos where UserID='",
				UserId,
				"')"
			}));
			stringBuilder.AppendLine("  union ");
			stringBuilder.AppendLine("  select a.ID as ClassID,ClassName,b.ID as GradeID,b.GradeName,b.OrderId GradeOrder,a.OrderId ClassOrder,(select ID from JC_ClassInfos v where v.TeacherNo=(select UserNo from UserInfos where UserID='" + UserId + "') AND v.ID = a.ID) as headtea from JC_ClassInfos a inner join JC_GradeInfos b on a.GradeId=b.ID ");
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				" where b.SchoolYear='",
				SchoolYear,
				"' and a.TeacherNo=(select UserNo from UserInfos where UserID='",
				UserId,
				"')"
			}));
			stringBuilder.Append(" order by headtea desc,b.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00045D48 File Offset: 0x00043F48
		public DataSet GetSubjectsList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from JC_Subjects a left join Site_Dictionary b on a.SubjectCode=b.DictValue and b.DictTypeId=28");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where a.StatusCode=1 and " + strWhere);
			}
			stringBuilder.Append(" order by SubjectCode ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00045DB0 File Offset: 0x00043FB0
		public DataSet GetClassBySchoolId(string ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from JC_ClassInfos where GradeId in (");
			stringBuilder.Append("SELECT JC_GradeInfos.ID FROM JC_GradeInfos ");
			stringBuilder.Append("INNER JOIN JC_TermInfos ON JC_GradeInfos.SchoolColumnId=JC_TermInfos.SchoolColumnId ");
			stringBuilder.Append("AND JC_GradeInfos.SchoolYear=JC_TermInfos.SchoolYear AND JC_TermInfos.IsCurrentTerm=1 ");
			stringBuilder.Append("WHERE JC_TermInfos.SchoolColumnId=" + ColumnId + ") ");
			stringBuilder.Append(" order by OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00045E28 File Offset: 0x00044028
		public DataSet GetClassAndGradeBySchoolId(string columnId, int top, string classId = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top " + top + " *,a.ID as GradeId,b.ID as ClassId,a.SchoolYear as schoolyear from JC_GradeInfos a");
			stringBuilder.Append(" left join JC_ClassInfos b on a.ID=b.GradeId ");
			stringBuilder.Append(" where a.SchoolYear=(select SchoolYear from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=" + columnId + ") ");
			if (classId.Trim() != "")
			{
				stringBuilder.Append(classId);
			}
			stringBuilder.Append(" order by a.OrderId,b.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00045EB8 File Offset: 0x000440B8
		public DataSet GetClassAndGradeBySchoolId(string columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.ID as GradeId,a.GradeName,b.ID as ClassId,b.ClassName,a.SchoolYear as schoolyear from JC_GradeInfos a");
			stringBuilder.Append(" left join JC_ClassInfos b on a.ID=b.GradeId ");
			stringBuilder.Append(" where a.SchoolYear=(select SchoolYear from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=" + columnId + ") ");
			stringBuilder.Append(" order by a.OrderId,b.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00045F18 File Offset: 0x00044118
		public DataSet GetClassAndGradeBySchoolId(string columnId, Guid gradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.ID as GradeId,a.GradeName,b.ID as ClassId,b.ClassName,a.SchoolYear as schoolyear from JC_GradeInfos a");
			stringBuilder.Append(" left join JC_ClassInfos b on a.ID=b.GradeId ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where a.SchoolYear=(select SchoolYear from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=",
				columnId,
				") and a.ID='",
				gradeId,
				"' "
			}));
			stringBuilder.Append(" order by a.OrderId,b.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00045F9C File Offset: 0x0004419C
		public DataSet GetGradeClassBySchoolId(Guid UserId, string columnId, int top)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select top ",
				top,
				" a.ID as GradeID,b.ID as ClassID,b.ClassName,a.GradeName,a.SchoolYear as schoolyear, (select ID from JC_ClassInfos v where v.TeacherNo=(select UserNo from UserInfos where UserID='",
				UserId,
				"') AND v.ID = b.ID) as headtea from JC_GradeInfos a"
			}));
			stringBuilder.Append(" left join JC_ClassInfos b on a.ID=b.GradeId ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" where a.SchoolColumnId=",
				columnId,
				" and a.SchoolYear=(select SchoolYear from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=",
				columnId,
				") "
			}));
			stringBuilder.Append(" order by headtea desc, a.OrderId,b.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0004604C File Offset: 0x0004424C
		public DataSet GetClassBySchoolId(string columnId, int top)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top " + top + "  b.ID, b.ClassName  from JC_GradeInfos a");
			stringBuilder.Append(" left join JC_ClassInfos b on a.ID=b.GradeId ");
			stringBuilder.Append(" where a.SchoolYear=(select SchoolYear from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=" + columnId + ") ");
			stringBuilder.Append(" order by a.OrderId,b.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x000460BC File Offset: 0x000442BC
		public DataSet GetHeadtecher(Guid ClassID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT b.UserId,b.CName,b.MobilePhone,b.Photo FROM JC_ClassInfos a LEFT JOIN aspnet_Membership b ON a.TeacherNo = b.TeacherNo");
			stringBuilder.Append(" WHERE a.ID='" + ClassID + "' AND b.UserId IS NOT NULL");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00046108 File Offset: 0x00044308
		public JC_ClassInfos GetClassByStudentId(Guid StudentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*");
			stringBuilder.Append(" FROM JC_ClassInfos a");
			stringBuilder.AppendFormat(" where Id IN(select ClassId FROM jc_studentinfos where Id='{0}')", StudentId);
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			JC_ClassInfos result;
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

		// Token: 0x060004B9 RID: 1209 RVA: 0x0004619C File Offset: 0x0004439C
		public JC_ClassInfos GetClassByPlaceId(Guid placeId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = placeId;
			JC_ClassInfos jc_ClassInfos = new JC_ClassInfos();
			string sqlstring = "select * from JC_ClassInfos where PlaceId=@PlaceId order by ClassTypeCode";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			JC_ClassInfos result;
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
	}
}
