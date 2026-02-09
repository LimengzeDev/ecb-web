using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200004C RID: 76
	public class JC_TeacherTimetable
	{
		// Token: 0x06000412 RID: 1042 RVA: 0x0003A748 File Offset: 0x00038948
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

		// Token: 0x06000413 RID: 1043 RVA: 0x0003A7AC File Offset: 0x000389AC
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

		// Token: 0x06000414 RID: 1044 RVA: 0x0003A978 File Offset: 0x00038B78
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

		// Token: 0x06000415 RID: 1045 RVA: 0x0003AB98 File Offset: 0x00038D98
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

		// Token: 0x06000416 RID: 1046 RVA: 0x0003AC10 File Offset: 0x00038E10
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TeacherTimetable ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0003AC68 File Offset: 0x00038E68
		public JC_TeacherTimetable GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnID,ColumnPath,TeacherNo,ClassID,SchoolYear,TermID,Weekday,Class,SubjectCode from JC_TeacherTimetable ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_TeacherTimetable jc_TeacherTimetable = new JC_TeacherTimetable();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			JC_TeacherTimetable result;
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

		// Token: 0x06000418 RID: 1048 RVA: 0x0003AD18 File Offset: 0x00038F18
		public JC_TeacherTimetable DataRowToModel(DataRow row)
		{
			JC_TeacherTimetable jc_TeacherTimetable = new JC_TeacherTimetable();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					jc_TeacherTimetable.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnID"] != null && row["ColumnID"].ToString() != "";
				if (flag3)
				{
					jc_TeacherTimetable.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					jc_TeacherTimetable.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["TeacherNo"] != null;
				if (flag5)
				{
					jc_TeacherTimetable.TeacherNo = row["TeacherNo"].ToString();
				}
				bool flag6 = row["ClassID"] != null && row["ClassID"].ToString() != "";
				if (flag6)
				{
					jc_TeacherTimetable.ClassID = new Guid(row["ClassID"].ToString());
				}
				bool flag7 = row["SchoolYear"] != null;
				if (flag7)
				{
					jc_TeacherTimetable.SchoolYear = row["SchoolYear"].ToString();
				}
				bool flag8 = row["TermID"] != null && row["TermID"].ToString() != "";
				if (flag8)
				{
					jc_TeacherTimetable.TermID = new Guid(row["TermID"].ToString());
				}
				bool flag9 = row["Weekday"] != null && row["Weekday"].ToString() != "";
				if (flag9)
				{
					jc_TeacherTimetable.Weekday = new int?(int.Parse(row["Weekday"].ToString()));
				}
				bool flag10 = row["Class"] != null && row["Class"].ToString() != "";
				if (flag10)
				{
					jc_TeacherTimetable.Class = new int?(int.Parse(row["Class"].ToString()));
				}
				bool flag11 = row["SubjectCode"] != null;
				if (flag11)
				{
					jc_TeacherTimetable.SubjectCode = row["SubjectCode"].ToString();
				}
			}
			return jc_TeacherTimetable;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0003AFD4 File Offset: 0x000391D4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnID,ColumnPath,TeacherNo,ClassID,SchoolYear,TermID,Weekday,Class,SubjectCode ");
			stringBuilder.Append(" FROM JC_TeacherTimetable ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0003B038 File Offset: 0x00039238
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnID,ColumnPath,TeacherNo,ClassID,SchoolYear,TermID,Weekday,Class,SubjectCode ");
			stringBuilder.Append(" FROM JC_TeacherTimetable ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0003B0DC File Offset: 0x000392DC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TeacherTimetable ");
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

		// Token: 0x0600041C RID: 1052 RVA: 0x0003B14C File Offset: 0x0003934C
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
			stringBuilder.Append(")AS Row, T.*  from JC_TeacherTimetable T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
