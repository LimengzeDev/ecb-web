using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x0200000F RID: 15
	public class DA_XS_EvalTeacher
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x0000ACB4 File Offset: 0x00008EB4
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from DA_XS_EvalTeacher");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000AD14 File Offset: 0x00008F14
		public bool Add(DA_XS_EvalTeacher model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into DA_XS_EvalTeacher(");
			stringBuilder.Append("ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,EvalId,CreatorUserId,StudentId,SubjectName,SubjectCode,CreateTime,UsualScore,MidtermScore,FinalScore,TotalScore)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@SchoolColumnId,@SchoolColumnPath,@SchoolYear,@TermId,@EvalId,@CreatorUserId,@StudentId,@SubjectName,@SubjectCode,@CreateTime,@UsualScore,@MidtermScore,@FinalScore,@TotalScore)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EvalId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectName", SqlDbType.NVarChar, 20),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@UsualScore", SqlDbType.Decimal, 5),
				new SqlParameter("@MidtermScore", SqlDbType.Decimal, 5),
				new SqlParameter("@FinalScore", SqlDbType.Decimal, 5),
				new SqlParameter("@TotalScore", SqlDbType.Decimal, 5)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.EvalId;
			array[6].Value = model.CreatorUserId;
			array[7].Value = model.StudentId;
			array[8].Value = model.SubjectName;
			array[9].Value = model.SubjectCode;
			array[10].Value = model.CreateTime;
			array[11].Value = model.UsualScore;
			array[12].Value = model.MidtermScore;
			array[13].Value = model.FinalScore;
			array[14].Value = model.TotalScore;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000AF80 File Offset: 0x00009180
		public bool Update(DA_XS_EvalTeacher model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update DA_XS_EvalTeacher set ");
			stringBuilder.Append("SchoolColumnId=@SchoolColumnId,");
			stringBuilder.Append("SchoolColumnPath=@SchoolColumnPath,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("EvalId=@EvalId,");
			stringBuilder.Append("CreatorUserId=@CreatorUserId,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("SubjectName=@SubjectName,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("UsualScore=@UsualScore,");
			stringBuilder.Append("MidtermScore=@MidtermScore,");
			stringBuilder.Append("FinalScore=@FinalScore,");
			stringBuilder.Append("TotalScore=@TotalScore");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EvalId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectName", SqlDbType.NVarChar, 20),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@UsualScore", SqlDbType.Decimal, 5),
				new SqlParameter("@MidtermScore", SqlDbType.Decimal, 5),
				new SqlParameter("@FinalScore", SqlDbType.Decimal, 5),
				new SqlParameter("@TotalScore", SqlDbType.Decimal, 5),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.SchoolColumnId;
			array[1].Value = model.SchoolColumnPath;
			array[2].Value = model.SchoolYear;
			array[3].Value = model.TermId;
			array[4].Value = model.EvalId;
			array[5].Value = model.CreatorUserId;
			array[6].Value = model.StudentId;
			array[7].Value = model.SubjectName;
			array[8].Value = model.SubjectCode;
			array[9].Value = model.CreateTime;
			array[10].Value = model.UsualScore;
			array[11].Value = model.MidtermScore;
			array[12].Value = model.FinalScore;
			array[13].Value = model.TotalScore;
			array[14].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000B27C File Offset: 0x0000947C
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_EvalTeacher ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000B2E4 File Offset: 0x000094E4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_EvalTeacher ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000B330 File Offset: 0x00009530
		public DA_XS_EvalTeacher GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,EvalId,CreatorUserId,StudentId,SubjectName,SubjectCode,CreateTime,UsualScore,MidtermScore,FinalScore,TotalScore from DA_XS_EvalTeacher ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_XS_EvalTeacher();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000B3D0 File Offset: 0x000095D0
		public DA_XS_EvalTeacher DataRowToModel(DataRow row)
		{
			DA_XS_EvalTeacher da_XS_EvalTeacher = new DA_XS_EvalTeacher();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_XS_EvalTeacher.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_XS_EvalTeacher.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_XS_EvalTeacher.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					da_XS_EvalTeacher.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					da_XS_EvalTeacher.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["EvalId"] != null && row["EvalId"].ToString() != "")
				{
					da_XS_EvalTeacher.EvalId = new Guid(row["EvalId"].ToString());
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					da_XS_EvalTeacher.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					da_XS_EvalTeacher.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["SubjectName"] != null)
				{
					da_XS_EvalTeacher.SubjectName = row["SubjectName"].ToString();
				}
				if (row["SubjectCode"] != null)
				{
					da_XS_EvalTeacher.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_XS_EvalTeacher.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["UsualScore"] != null && row["UsualScore"].ToString() != "")
				{
					da_XS_EvalTeacher.UsualScore = new decimal?(decimal.Parse(row["UsualScore"].ToString()));
				}
				if (row["MidtermScore"] != null && row["MidtermScore"].ToString() != "")
				{
					da_XS_EvalTeacher.MidtermScore = new decimal?(decimal.Parse(row["MidtermScore"].ToString()));
				}
				if (row["FinalScore"] != null && row["FinalScore"].ToString() != "")
				{
					da_XS_EvalTeacher.FinalScore = new decimal?(decimal.Parse(row["FinalScore"].ToString()));
				}
				if (row["TotalScore"] != null && row["TotalScore"].ToString() != "")
				{
					da_XS_EvalTeacher.TotalScore = new decimal?(decimal.Parse(row["TotalScore"].ToString()));
				}
			}
			return da_XS_EvalTeacher;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000B780 File Offset: 0x00009980
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,EvalId,CreatorUserId,StudentId,SubjectName,SubjectCode,CreateTime,UsualScore,MidtermScore,FinalScore,TotalScore ");
			stringBuilder.Append(" FROM DA_XS_EvalTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000B7DC File Offset: 0x000099DC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,EvalId,CreatorUserId,StudentId,SubjectName,SubjectCode,CreateTime,UsualScore,MidtermScore,FinalScore,TotalScore ");
			stringBuilder.Append(" FROM DA_XS_EvalTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000B874 File Offset: 0x00009A74
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_EvalTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000B8D0 File Offset: 0x00009AD0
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
			stringBuilder.Append(")AS Row, T.*  from DA_XS_EvalTeacher T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
