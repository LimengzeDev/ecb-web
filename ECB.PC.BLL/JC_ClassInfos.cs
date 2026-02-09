using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000043 RID: 67
	public class JC_ClassInfos
	{
		// Token: 0x0600038A RID: 906 RVA: 0x00032488 File Offset: 0x00030688
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_ClassInfos");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x000324EC File Offset: 0x000306EC
		public bool Add(JC_ClassInfos model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_ClassInfos(");
			stringBuilder.Append("ID,ClassName,AliasName,ClassTypeCode,ClassPropertyCode,SchoolId,GradeId,HeadTeacherName,ClassDesc,ClassMotto,ClassroomAddress,OrderId,TeacherNo,SchoolColumnPath,Namerule,SchoolYear,NewClassId,PlaceId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ClassName,@AliasName,@ClassTypeCode,@ClassPropertyCode,@SchoolId,@GradeId,@HeadTeacherName,@ClassDesc,@ClassMotto,@ClassroomAddress,@OrderId,@TeacherNo,@SchoolColumnPath,@Namerule,@SchoolYear,@NewClassId,@PlaceId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 20),
				new SqlParameter("@AliasName", SqlDbType.NVarChar, 20),
				new SqlParameter("@ClassTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassPropertyCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolId", SqlDbType.NVarChar, 20),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@HeadTeacherName", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ClassMotto", SqlDbType.NVarChar, -1),
				new SqlParameter("@ClassroomAddress", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Namerule", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@NewClassId", SqlDbType.VarBinary, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ClassName;
			array[2].Value = model.AliasName;
			array[3].Value = model.ClassTypeCode;
			array[4].Value = model.ClassPropertyCode;
			array[5].Value = model.SchoolId;
			array[6].Value = model.GradeId;
			array[7].Value = model.HeadTeacherName;
			array[8].Value = model.ClassDesc;
			array[9].Value = model.ClassMotto;
			array[10].Value = model.ClassroomAddress;
			array[11].Value = model.OrderId;
			array[12].Value = model.TeacherNo;
			array[13].Value = model.SchoolColumnPath;
			array[14].Value = model.Namerule;
			array[15].Value = model.SchoolYear;
			array[16].Value = model.NewClassId;
			array[17].Value = model.PlaceId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x000327C0 File Offset: 0x000309C0
		public bool Update(JC_ClassInfos model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_ClassInfos set ");
			stringBuilder.Append("ClassName=@ClassName,");
			stringBuilder.Append("AliasName=@AliasName,");
			stringBuilder.Append("ClassTypeCode=@ClassTypeCode,");
			stringBuilder.Append("ClassPropertyCode=@ClassPropertyCode,");
			stringBuilder.Append("SchoolId=@SchoolId,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("HeadTeacherName=@HeadTeacherName,");
			stringBuilder.Append("ClassDesc=@ClassDesc,");
			stringBuilder.Append("ClassMotto=@ClassMotto,");
			stringBuilder.Append("ClassroomAddress=@ClassroomAddress,");
			stringBuilder.Append("OrderId=@OrderId,");
			stringBuilder.Append("TeacherNo=@TeacherNo,");
			stringBuilder.Append("SchoolColumnPath=@SchoolColumnPath,");
			stringBuilder.Append("Namerule=@Namerule,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("NewClassId=@NewClassId,");
			stringBuilder.Append("PlaceId=@PlaceId");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 20),
				new SqlParameter("@AliasName", SqlDbType.NVarChar, 20),
				new SqlParameter("@ClassTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassPropertyCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolId", SqlDbType.NVarChar, 20),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@HeadTeacherName", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ClassMotto", SqlDbType.NVarChar, -1),
				new SqlParameter("@ClassroomAddress", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Namerule", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@NewClassId", SqlDbType.VarBinary, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ClassName;
			array[1].Value = model.AliasName;
			array[2].Value = model.ClassTypeCode;
			array[3].Value = model.ClassPropertyCode;
			array[4].Value = model.SchoolId;
			array[5].Value = model.GradeId;
			array[6].Value = model.HeadTeacherName;
			array[7].Value = model.ClassDesc;
			array[8].Value = model.ClassMotto;
			array[9].Value = model.ClassroomAddress;
			array[10].Value = model.OrderId;
			array[11].Value = model.TeacherNo;
			array[12].Value = model.SchoolColumnPath;
			array[13].Value = model.Namerule;
			array[14].Value = model.SchoolYear;
			array[15].Value = model.NewClassId;
			array[16].Value = model.PlaceId;
			array[17].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00032B4C File Offset: 0x00030D4C
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_ClassInfos ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00032BC4 File Offset: 0x00030DC4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_ClassInfos ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00032C1C File Offset: 0x00030E1C
		public JC_ClassInfos GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from JC_ClassInfos ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_ClassInfos jc_ClassInfos = new JC_ClassInfos();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			JC_ClassInfos result;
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

		// Token: 0x06000390 RID: 912 RVA: 0x00032CCC File Offset: 0x00030ECC
		public JC_ClassInfos DataRowToModel(DataRow row)
		{
			JC_ClassInfos jc_ClassInfos = new JC_ClassInfos();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					jc_ClassInfos.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ClassName"] != null;
				if (flag3)
				{
					jc_ClassInfos.ClassName = row["ClassName"].ToString();
				}
				bool flag4 = row["AliasName"] != null;
				if (flag4)
				{
					jc_ClassInfos.AliasName = row["AliasName"].ToString();
				}
				bool flag5 = row["ClassTypeCode"] != null;
				if (flag5)
				{
					jc_ClassInfos.ClassTypeCode = row["ClassTypeCode"].ToString();
				}
				bool flag6 = row["ClassPropertyCode"] != null;
				if (flag6)
				{
					jc_ClassInfos.ClassPropertyCode = row["ClassPropertyCode"].ToString();
				}
				bool flag7 = row["SchoolId"] != null;
				if (flag7)
				{
					jc_ClassInfos.SchoolId = row["SchoolId"].ToString();
				}
				bool flag8 = row["GradeId"] != null && row["GradeId"].ToString() != "";
				if (flag8)
				{
					jc_ClassInfos.GradeId = new Guid(row["GradeId"].ToString());
				}
				bool flag9 = row["HeadTeacherName"] != null;
				if (flag9)
				{
					jc_ClassInfos.HeadTeacherName = row["HeadTeacherName"].ToString();
				}
				bool flag10 = row["ClassDesc"] != null;
				if (flag10)
				{
					jc_ClassInfos.ClassDesc = row["ClassDesc"].ToString();
				}
				bool flag11 = row["ClassMotto"] != null;
				if (flag11)
				{
					jc_ClassInfos.ClassMotto = row["ClassMotto"].ToString();
				}
				bool flag12 = row["ClassroomAddress"] != null;
				if (flag12)
				{
					jc_ClassInfos.ClassroomAddress = row["ClassroomAddress"].ToString();
				}
				bool flag13 = row["OrderId"] != null && row["OrderId"].ToString() != "";
				if (flag13)
				{
					jc_ClassInfos.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				bool flag14 = row["TeacherNo"] != null;
				if (flag14)
				{
					jc_ClassInfos.TeacherNo = row["TeacherNo"].ToString();
				}
				bool flag15 = row["SchoolColumnPath"] != null;
				if (flag15)
				{
					jc_ClassInfos.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				bool flag16 = row["Namerule"] != null;
				if (flag16)
				{
					jc_ClassInfos.Namerule = row["Namerule"].ToString();
				}
				bool flag17 = row["SchoolYear"] != null;
				if (flag17)
				{
					jc_ClassInfos.SchoolYear = row["SchoolYear"].ToString();
				}
				bool flag18 = row["NewClassId"] != null && row["NewClassId"].ToString() != "";
				if (flag18)
				{
					jc_ClassInfos.NewClassId = (byte[])row["NewClassId"];
				}
				bool flag19 = row["PlaceId"] != null && row["PlaceId"].ToString() != "";
				if (flag19)
				{
					jc_ClassInfos.PlaceId = new Guid(row["PlaceId"].ToString());
				}
			}
			return jc_ClassInfos;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x000330C0 File Offset: 0x000312C0
		public bool DeleteAll(Guid ClassID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("DELETE FROM [JC_Subjects] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [JC_ClassNotes] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [JC_Tests] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [JC_TestScores] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [JC_ClassLogs] WHERE ClassID = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [ecb_TimeTable] WHERE ClassId = '{0}';", ClassID);
			stringBuilder.AppendFormat("DELETE FROM [ecb_TimeTable_stu] WHERE ClassId = '{0}';", ClassID);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00033174 File Offset: 0x00031374
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_ClassInfos ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x000331D8 File Offset: 0x000313D8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_ClassInfos ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0003327C File Offset: 0x0003147C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_ClassInfos ");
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

		// Token: 0x06000395 RID: 917 RVA: 0x000332EC File Offset: 0x000314EC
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
			stringBuilder.Append(")AS Row, T.*  from JC_ClassInfos T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x000333B8 File Offset: 0x000315B8
		public JC_ClassInfos GetModel(string className, string schoolId, string schoolYear)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from JC_ClassInfos ");
			stringBuilder.Append(" where ClassName=@ClassName AND SchoolId=@SchoolId and  SchoolYear=@SchoolYear");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 20),
				new SqlParameter("@SchoolId", SqlDbType.NVarChar, 20),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = className;
			array[1].Value = schoolId;
			array[2].Value = schoolYear;
			JC_ClassInfos jc_ClassInfos = new JC_ClassInfos();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			JC_ClassInfos result;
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

		// Token: 0x06000397 RID: 919 RVA: 0x0003349C File Offset: 0x0003169C
		public int GetClassMax(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select MAX(t._count) from (");
			stringBuilder.Append("select count(1) _count FROM JC_ClassInfos ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" ) t");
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

		// Token: 0x06000398 RID: 920 RVA: 0x00033524 File Offset: 0x00031724
		public DataSet GetClassList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,(SELECT TermID FROM dbo.JC_GradeInfos WHERE ID=a.GradeId) termId");
			stringBuilder.Append(" FROM JC_ClassInfos a");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00033588 File Offset: 0x00031788
		public JC_ClassInfos GetClassByStudentId(Guid StudentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*");
			stringBuilder.Append(" FROM JC_ClassInfos a");
			stringBuilder.AppendFormat(" where Id IN(select ClassId FROM jc_studentinfos where Id='{0}')", StudentId);
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			JC_ClassInfos result;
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

		// Token: 0x0600039A RID: 922 RVA: 0x00033618 File Offset: 0x00031818
		public DataSet GetStudentList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select a.StudentName, ");
			stringBuilder.Append(" (select v.Photo from aspnet_Membership v where v.UserId=a.ID) as Photo,(select v.UserName from aspnet_Membership v where v.UserId=a.ID) as UserName,(select v.DPassword from aspnet_Membership v where v.UserId=a.ID) as DPassword, ");
			stringBuilder.Append(" cast((select d.EnterSchoolYear from JC_GradeInfos d where d.ID=a.GradeID) as nvarchar(10))+'级'+substring(b.ClassName,CHARINDEX('（',b.ClassName)+1,CHARINDEX('）',b.ClassName)-CHARINDEX('（',b.ClassName)-1)+'班' as ClassName, ");
			stringBuilder.Append(" c.DictText from JC_StudentInfos a ");
			stringBuilder.Append(" left join JC_ClassInfos b on a.ClassID=b.ID ");
			stringBuilder.Append(" left join JC_GradeInfos d on a.GradeID=d.ID ");
			stringBuilder.Append(" left join Site_Dictionary c on c.DictTypeId=39 and d.EduStageCode=c.DictValue ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x000336B8 File Offset: 0x000318B8
		public DataTable GetClassList(int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolId", SqlDbType.Int)
			};
			array[0].Value = ColumnId;
			string sqlstring = "select * from JC_ClassInfos where  SchoolId=@SchoolId and SchoolYear in(SELECT SchoolYear FROM JC_TermInfos WHERE SchoolColumnId=@SchoolId and IsCurrentTerm=1 )";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			return dataSet.Tables[0];
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0003370C File Offset: 0x0003190C
		public JC_ClassInfos GetModelByPlaceId(Guid PlaceId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from JC_ClassInfos ");
			stringBuilder.Append(" where PlaceId=@PlaceId ");
			stringBuilder.Append(" ORDER BY ClassTypeCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = PlaceId;
			JC_ClassInfos jc_ClassInfos = new JC_ClassInfos();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			JC_ClassInfos result;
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

		// Token: 0x0600039D RID: 925 RVA: 0x000337C8 File Offset: 0x000319C8
		public DataSet GetListForJson(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ClassName ");
			stringBuilder.Append(" FROM JC_ClassInfos ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
