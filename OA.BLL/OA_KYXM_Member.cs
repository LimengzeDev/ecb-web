using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200003D RID: 61
	public class OA_KYXM_Member
	{
		// Token: 0x06000335 RID: 821 RVA: 0x000376BC File Offset: 0x000358BC
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_KYXM_Member");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0003771C File Offset: 0x0003591C
		public bool Add(OA_KYXM_Member model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_KYXM_Member(");
			stringBuilder.Append("ID,ProjectID,UserID)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ProjectID,@UserID)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ProjectID;
			array[2].Value = model.UserID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x000377EC File Offset: 0x000359EC
		public bool Update(OA_KYXM_Member model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_KYXM_Member set ");
			stringBuilder.Append("ProjectID=@ProjectID,");
			stringBuilder.Append("UserID=@UserID");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ProjectID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ProjectID;
			array[1].Value = model.UserID;
			array[2].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x000378BC File Offset: 0x00035ABC
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_KYXM_Member ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00037924 File Offset: 0x00035B24
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_KYXM_Member ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00037970 File Offset: 0x00035B70
		public OA_KYXM_Member GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ProjectID,UserID from OA_KYXM_Member ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new OA_KYXM_Member();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00037A10 File Offset: 0x00035C10
		public OA_KYXM_Member DataRowToModel(DataRow row)
		{
			OA_KYXM_Member oa_KYXM_Member = new OA_KYXM_Member();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					oa_KYXM_Member.ID = new Guid(row["ID"].ToString());
				}
				if (row["ProjectID"] != null && row["ProjectID"].ToString() != "")
				{
					oa_KYXM_Member.ProjectID = new Guid(row["ProjectID"].ToString());
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					oa_KYXM_Member.UserID = new Guid(row["UserID"].ToString());
				}
			}
			return oa_KYXM_Member;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00037AF8 File Offset: 0x00035CF8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ProjectID,UserID ");
			stringBuilder.Append(" FROM OA_KYXM_Member ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00037B54 File Offset: 0x00035D54
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ProjectID,UserID ");
			stringBuilder.Append(" FROM OA_KYXM_Member ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00037BEC File Offset: 0x00035DEC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_KYXM_Member ");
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

		// Token: 0x0600033F RID: 831 RVA: 0x00037C48 File Offset: 0x00035E48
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
			stringBuilder.Append(")AS Row, T.*  from OA_KYXM_Member T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00037CFC File Offset: 0x00035EFC
		public bool DeleteByProject(Guid projectId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DELETE  OA_KYXM_Member WHERE ProjectID =@ProjectID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ProjectID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = projectId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
