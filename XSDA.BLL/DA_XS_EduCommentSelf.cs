using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x0200000A RID: 10
	public class DA_XS_EduCommentSelf
	{
		// Token: 0x06000074 RID: 116 RVA: 0x0000776C File Offset: 0x0000596C
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentSelf_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000077B8 File Offset: 0x000059B8
		public bool Add(DA_XS_EduCommentSelf model)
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
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CommentValue", SqlDbType.NVarChar, 2)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.EduRecordId;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.CreateTime;
			array[8].Value = model.CommentValue;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentSelf_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00007914 File Offset: 0x00005B14
		public bool Update(DA_XS_EduCommentSelf model)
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
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CommentValue", SqlDbType.NVarChar, 2)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.EduRecordId;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.CreateTime;
			array[8].Value = model.CommentValue;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentSelf_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00007A74 File Offset: 0x00005C74
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentSelf_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00007AC4 File Offset: 0x00005CC4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_EduCommentSelf ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00007B10 File Offset: 0x00005D10
		public DA_XS_EduCommentSelf GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_XS_EduCommentSelf();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentSelf_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00007B98 File Offset: 0x00005D98
		public DA_XS_EduCommentSelf DataRowToModel(DataRow row)
		{
			DA_XS_EduCommentSelf da_XS_EduCommentSelf = new DA_XS_EduCommentSelf();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_XS_EduCommentSelf.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_XS_EduCommentSelf.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_XS_EduCommentSelf.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					da_XS_EduCommentSelf.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					da_XS_EduCommentSelf.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["EduRecordId"] != null && row["EduRecordId"].ToString() != "")
				{
					da_XS_EduCommentSelf.EduRecordId = new Guid(row["EduRecordId"].ToString());
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					da_XS_EduCommentSelf.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_XS_EduCommentSelf.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CommentValue"] != null)
				{
					da_XS_EduCommentSelf.CommentValue = row["CommentValue"].ToString();
				}
			}
			return da_XS_EduCommentSelf;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00007DC0 File Offset: 0x00005FC0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,EduRecordId,CreateUserId,CreateTime,CommentValue ");
			stringBuilder.Append(" FROM DA_XS_EduCommentSelf ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00007E1C File Offset: 0x0000601C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,EduRecordId,CreateUserId,CreateTime,CommentValue ");
			stringBuilder.Append(" FROM DA_XS_EduCommentSelf ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00007EB4 File Offset: 0x000060B4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_EduCommentSelf ");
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

		// Token: 0x0600007E RID: 126 RVA: 0x00007F10 File Offset: 0x00006110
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
			stringBuilder.Append(")AS Row, T.*  from DA_XS_EduCommentSelf T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00007FC4 File Offset: 0x000061C4
		public DA_XS_EduCommentSelf GetModel(Guid EduRecordId, Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EduRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = EduRecordId;
			array[1].Value = UserId;
			new DA_XS_EduCommentSelf();
			DataSet dataSet = DbHelperSQL.Query("select * from DA_XS_EduCommentSelf where EduRecordId=@EduRecordId and CreateUserId=@UserId", array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
