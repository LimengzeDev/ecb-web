using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000045 RID: 69
	public class JC_Homeworks
	{
		// Token: 0x060003AD RID: 941 RVA: 0x00034120 File Offset: 0x00032320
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

		// Token: 0x060003AE RID: 942 RVA: 0x00034184 File Offset: 0x00032384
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

		// Token: 0x060003AF RID: 943 RVA: 0x000343E0 File Offset: 0x000325E0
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
				new SqlParameter("@IsFinished", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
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
			array[12].Value = model.IsFinished;
			array[13].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x000346C0 File Offset: 0x000328C0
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

		// Token: 0x060003B1 RID: 945 RVA: 0x00034738 File Offset: 0x00032938
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Homeworks ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00034790 File Offset: 0x00032990
		public JC_Homeworks GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,SubjectCode,Contents,NoteDate,UserID,FinishDate,SchoolYear,Pictures,IsFinished from JC_Homeworks ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_Homeworks jc_Homeworks = new JC_Homeworks();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			JC_Homeworks result;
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

		// Token: 0x060003B3 RID: 947 RVA: 0x00034840 File Offset: 0x00032A40
		public JC_Homeworks DataRowToModel(DataRow row)
		{
			JC_Homeworks jc_Homeworks = new JC_Homeworks();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					jc_Homeworks.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "";
				if (flag3)
				{
					jc_Homeworks.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				bool flag4 = row["SchoolColumnPath"] != null;
				if (flag4)
				{
					jc_Homeworks.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				bool flag5 = row["GradeID"] != null && row["GradeID"].ToString() != "";
				if (flag5)
				{
					jc_Homeworks.GradeID = new Guid(row["GradeID"].ToString());
				}
				bool flag6 = row["ClassID"] != null && row["ClassID"].ToString() != "";
				if (flag6)
				{
					jc_Homeworks.ClassID = new Guid(row["ClassID"].ToString());
				}
				bool flag7 = row["TermID"] != null && row["TermID"].ToString() != "";
				if (flag7)
				{
					jc_Homeworks.TermID = new Guid(row["TermID"].ToString());
				}
				bool flag8 = row["SubjectCode"] != null;
				if (flag8)
				{
					jc_Homeworks.SubjectCode = row["SubjectCode"].ToString();
				}
				bool flag9 = row["Contents"] != null;
				if (flag9)
				{
					jc_Homeworks.Contents = row["Contents"].ToString();
				}
				bool flag10 = row["NoteDate"] != null && row["NoteDate"].ToString() != "";
				if (flag10)
				{
					jc_Homeworks.NoteDate = new DateTime?(DateTime.Parse(row["NoteDate"].ToString()));
				}
				bool flag11 = row["UserID"] != null && row["UserID"].ToString() != "";
				if (flag11)
				{
					jc_Homeworks.UserID = new Guid(row["UserID"].ToString());
				}
				bool flag12 = row["FinishDate"] != null && row["FinishDate"].ToString() != "";
				if (flag12)
				{
					jc_Homeworks.FinishDate = new DateTime?(DateTime.Parse(row["FinishDate"].ToString()));
				}
				bool flag13 = row["SchoolYear"] != null;
				if (flag13)
				{
					jc_Homeworks.SchoolYear = row["SchoolYear"].ToString();
				}
				bool flag14 = row["Pictures"] != null;
				if (flag14)
				{
					jc_Homeworks.Pictures = row["Pictures"].ToString();
				}
				bool flag15 = row["IsFinished"] != null && row["IsFinished"].ToString() != "";
				if (flag15)
				{
					jc_Homeworks.IsFinished = new int?(int.Parse(row["IsFinished"].ToString()));
				}
			}
			return jc_Homeworks;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00034C18 File Offset: 0x00032E18
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,SubjectCode,Contents,NoteDate,UserID,FinishDate,SchoolYear,Pictures,IsFinished ");
			stringBuilder.Append(" FROM JC_Homeworks ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00034C7C File Offset: 0x00032E7C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,SubjectCode,Contents,NoteDate,UserID,FinishDate,SchoolYear,Pictures,IsFinished ");
			stringBuilder.Append(" FROM JC_Homeworks ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00034D20 File Offset: 0x00032F20
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Homeworks ");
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

		// Token: 0x060003B7 RID: 951 RVA: 0x00034D90 File Offset: 0x00032F90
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
			stringBuilder.Append(")AS Row, T.*  from JC_Homeworks T ");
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
