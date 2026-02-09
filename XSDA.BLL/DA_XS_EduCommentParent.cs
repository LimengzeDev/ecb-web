using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000009 RID: 9
	public class DA_XS_EduCommentParent
	{
		// Token: 0x06000067 RID: 103 RVA: 0x00006D5C File Offset: 0x00004F5C
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentParent_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00006DA8 File Offset: 0x00004FA8
		public bool Add(DA_XS_EduCommentParent model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EduRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CommentValue", SqlDbType.NVarChar, 2),
				new SqlParameter("@Comments", SqlDbType.NVarChar, -1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.EduRecordId;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.StudentId;
			array[8].Value = model.CreateTime;
			array[9].Value = model.CommentValue;
			array[10].Value = model.Comments;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentParent_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00006F4C File Offset: 0x0000514C
		public bool Update(DA_XS_EduCommentParent model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EduRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CommentValue", SqlDbType.NVarChar, 2),
				new SqlParameter("@Comments", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.EduRecordId;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.StudentId;
			array[8].Value = model.CreateTime;
			array[9].Value = model.CommentValue;
			array[10].Value = model.Comments;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentParent_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000070F0 File Offset: 0x000052F0
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentParent_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00007140 File Offset: 0x00005340
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_EduCommentParent ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000718C File Offset: 0x0000538C
		public DA_XS_EduCommentParent GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_XS_EduCommentParent();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentParent_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00007214 File Offset: 0x00005414
		public DA_XS_EduCommentParent DataRowToModel(DataRow row)
		{
			DA_XS_EduCommentParent da_XS_EduCommentParent = new DA_XS_EduCommentParent();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_XS_EduCommentParent.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_XS_EduCommentParent.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_XS_EduCommentParent.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					da_XS_EduCommentParent.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					da_XS_EduCommentParent.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["EduRecordId"] != null && row["EduRecordId"].ToString() != "")
				{
					da_XS_EduCommentParent.EduRecordId = new Guid(row["EduRecordId"].ToString());
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					da_XS_EduCommentParent.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					da_XS_EduCommentParent.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_XS_EduCommentParent.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CommentValue"] != null)
				{
					da_XS_EduCommentParent.CommentValue = row["CommentValue"].ToString();
				}
				if (row["Comments"] != null)
				{
					da_XS_EduCommentParent.Comments = row["Comments"].ToString();
				}
			}
			return da_XS_EduCommentParent;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000074A0 File Offset: 0x000056A0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,EduRecordId,CreateUserId,StudentId,CreateTime,CommentValue,Comments ");
			stringBuilder.Append(" FROM DA_XS_EduCommentParent ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000074FC File Offset: 0x000056FC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,EduRecordId,CreateUserId,StudentId,CreateTime,CommentValue,Comments ");
			stringBuilder.Append(" FROM DA_XS_EduCommentParent ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00007594 File Offset: 0x00005794
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_EduCommentParent ");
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

		// Token: 0x06000071 RID: 113 RVA: 0x000075F0 File Offset: 0x000057F0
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
			stringBuilder.Append(")AS Row, T.*  from DA_XS_EduCommentParent T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000076A4 File Offset: 0x000058A4
		public DA_XS_EduCommentParent GetModel(Guid EduRecordId, Guid StudentId, Guid CreateUserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EduRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = EduRecordId;
			array[1].Value = StudentId;
			array[2].Value = CreateUserId;
			new DA_XS_EduCommentParent();
			DataSet dataSet = DbHelperSQL.Query("select * from DA_XS_EduCommentParent where EduRecordId=@EduRecordId and StudentId=@StudentId and CreateUserId=@CreateUserId", array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
