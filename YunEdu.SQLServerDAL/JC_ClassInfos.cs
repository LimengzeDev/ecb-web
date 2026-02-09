using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200000B RID: 11
	public class JC_ClassInfos : IJC_ClassInfos
	{
		// Token: 0x06000089 RID: 137 RVA: 0x0000A0A8 File Offset: 0x000082A8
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

		// Token: 0x0600008A RID: 138 RVA: 0x0000A10C File Offset: 0x0000830C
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

		// Token: 0x0600008B RID: 139 RVA: 0x0000A38C File Offset: 0x0000858C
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

		// Token: 0x0600008C RID: 140 RVA: 0x0000A610 File Offset: 0x00008810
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

		// Token: 0x0600008D RID: 141 RVA: 0x0000A670 File Offset: 0x00008870
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_ClassInfos ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000A6CC File Offset: 0x000088CC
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

		// Token: 0x0600008F RID: 143 RVA: 0x0000A750 File Offset: 0x00008950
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

		// Token: 0x06000090 RID: 144 RVA: 0x0000AAAC File Offset: 0x00008CAC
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

		// Token: 0x06000091 RID: 145 RVA: 0x0000AB2C File Offset: 0x00008D2C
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

		// Token: 0x06000092 RID: 146 RVA: 0x0000ABD8 File Offset: 0x00008DD8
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

		// Token: 0x06000093 RID: 147 RVA: 0x0000AC4C File Offset: 0x00008E4C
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

		// Token: 0x06000094 RID: 148 RVA: 0x0000AD10 File Offset: 0x00008F10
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

		// Token: 0x06000095 RID: 149 RVA: 0x0000ADB8 File Offset: 0x00008FB8
		public bool DeleteAll(Guid ClassID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("DELETE FROM [JC_Subjects] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [JC_Timetable] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [JC_ClassNotes] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [JC_Tests] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [JC_TestScores] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [JC_ClassLogs] WHERE ClassID = '{0}';", ClassID);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000AE5C File Offset: 0x0000905C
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

		// Token: 0x06000097 RID: 151 RVA: 0x0000AF10 File Offset: 0x00009110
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

		// Token: 0x06000098 RID: 152 RVA: 0x0000AFEC File Offset: 0x000091EC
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

		// Token: 0x06000099 RID: 153 RVA: 0x0000B038 File Offset: 0x00009238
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
	}
}
