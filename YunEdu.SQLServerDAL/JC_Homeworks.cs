using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200001B RID: 27
	public class JC_Homeworks : IJC_Homeworks
	{
		// Token: 0x06000177 RID: 375 RVA: 0x000178CC File Offset: 0x00015ACC
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_Homeworks_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00017930 File Offset: 0x00015B30
		public bool Add(JC_Homeworks model)
		{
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
				new SqlParameter("@Pictures", SqlDbType.NVarChar)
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
			int num;
			DbHelperSQL.RunProcedure("UP_JC_Homeworks_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00017B34 File Offset: 0x00015D34
		public bool Update(JC_Homeworks model)
		{
			int num = 0;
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
				new SqlParameter("@Pictures", SqlDbType.NVarChar)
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
			DbHelperSQL.RunProcedure("UP_JC_Homeworks_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00017D3C File Offset: 0x00015F3C
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_Homeworks_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00017D9C File Offset: 0x00015F9C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Homeworks ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00017DF8 File Offset: 0x00015FF8
		public JC_Homeworks GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_Homeworks jc_Homeworks = new JC_Homeworks();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_Homeworks_GetModel", array, "ds", null);
			JC_Homeworks result;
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

		// Token: 0x0600017D RID: 381 RVA: 0x00017E94 File Offset: 0x00016094
		public JC_Homeworks DataRowToModel(DataRow row)
		{
			JC_Homeworks jc_Homeworks = new JC_Homeworks();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_Homeworks.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_Homeworks.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_Homeworks.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["GradeID"] != null && row["GradeID"].ToString() != "")
				{
					jc_Homeworks.GradeID = new Guid(row["GradeID"].ToString());
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_Homeworks.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_Homeworks.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					jc_Homeworks.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["Contents"] != null)
				{
					jc_Homeworks.Contents = row["Contents"].ToString();
				}
				if (row["NoteDate"] != null && row["NoteDate"].ToString() != "")
				{
					jc_Homeworks.NoteDate = new DateTime?(DateTime.Parse(row["NoteDate"].ToString()));
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					jc_Homeworks.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["FinishDate"] != null && row["FinishDate"].ToString() != "")
				{
					jc_Homeworks.FinishDate = new DateTime?(DateTime.Parse(row["FinishDate"].ToString()));
				}
				if (row["SchoolYear"] != null)
				{
					jc_Homeworks.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["Pictures"] != null)
				{
					jc_Homeworks.Pictures = row["Pictures"].ToString();
				}
			}
			return jc_Homeworks;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00018220 File Offset: 0x00016420
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,SubjectCode,Contents,NoteDate,UserID,FinishDate,SchoolYear,Pictures ");
			stringBuilder.Append(" FROM JC_Homeworks ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00018288 File Offset: 0x00016488
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,SubjectCode,Contents,NoteDate,UserID,FinishDate,SchoolYear,Pictures ");
			stringBuilder.Append(" FROM JC_Homeworks ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00018334 File Offset: 0x00016534
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Homeworks ");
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

		// Token: 0x06000181 RID: 385 RVA: 0x000183A8 File Offset: 0x000165A8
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
			stringBuilder.Append(")AS Row, T.*  from JC_Homeworks T ");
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
