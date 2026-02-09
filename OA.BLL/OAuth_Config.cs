using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000034 RID: 52
	public class OAuth_Config
	{
		// Token: 0x060002B3 RID: 691 RVA: 0x00030A04 File Offset: 0x0002EC04
		public bool Exists(Guid ConfigID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OAuth_Config");
			stringBuilder.Append(" where ConfigID=@ConfigID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00030A68 File Offset: 0x0002EC68
		public bool Add(OAuth_Config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OAuth_Config(");
			stringBuilder.Append("ConfigID,IsOpenSSO,SSOServicePath,SSOLoginPath,SSOLogoutPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ConfigID,@IsOpenSSO,@SSOServicePath,@SSOLoginPath,@SSOLogoutPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsOpenSSO", SqlDbType.Bit, 1),
				new SqlParameter("@SSOServicePath", SqlDbType.VarChar, 50),
				new SqlParameter("@SSOLoginPath", SqlDbType.VarChar, 50),
				new SqlParameter("@SSOLogoutPath", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.ConfigID;
			array[1].Value = model.IsOpenSSO;
			array[2].Value = model.SSOServicePath;
			array[3].Value = model.SSOLoginPath;
			array[4].Value = model.SSOLogoutPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00030B70 File Offset: 0x0002ED70
		public bool Update(OAuth_Config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OAuth_Config set ");
			stringBuilder.Append("IsOpenSSO=@IsOpenSSO,");
			stringBuilder.Append("SSOServicePath=@SSOServicePath,");
			stringBuilder.Append("SSOLoginPath=@SSOLoginPath,");
			stringBuilder.Append("SSOLogoutPath=@SSOLogoutPath");
			stringBuilder.Append(" where ConfigID=@ConfigID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@IsOpenSSO", SqlDbType.Bit, 1),
				new SqlParameter("@SSOServicePath", SqlDbType.VarChar, 50),
				new SqlParameter("@SSOLoginPath", SqlDbType.VarChar, 50),
				new SqlParameter("@SSOLogoutPath", SqlDbType.VarChar, 50),
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.IsOpenSSO;
			array[1].Value = model.SSOServicePath;
			array[2].Value = model.SSOLoginPath;
			array[3].Value = model.SSOLogoutPath;
			array[4].Value = model.ConfigID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00030C90 File Offset: 0x0002EE90
		public bool Delete(Guid ConfigID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OAuth_Config ");
			stringBuilder.Append(" where ConfigID=@ConfigID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00030CFC File Offset: 0x0002EEFC
		public bool DeleteList(string ConfigIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OAuth_Config ");
			stringBuilder.Append(" where ConfigID in (" + ConfigIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00030D4C File Offset: 0x0002EF4C
		public OAuth_Config GetModel(Guid ConfigID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ConfigID,IsOpenSSO,SSOServicePath,SSOLoginPath,SSOLogoutPath from OAuth_Config ");
			stringBuilder.Append(" where ConfigID=@ConfigID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigID;
			new OAuth_Config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00030DF0 File Offset: 0x0002EFF0
		public OAuth_Config DataRowToModel(DataRow row)
		{
			OAuth_Config oauth_Config = new OAuth_Config();
			if (row != null)
			{
				if (row["ConfigID"] != null && row["ConfigID"].ToString() != "")
				{
					oauth_Config.ConfigID = new Guid(row["ConfigID"].ToString());
				}
				if (row["IsOpenSSO"] != null && row["IsOpenSSO"].ToString() != "")
				{
					if (row["IsOpenSSO"].ToString() == "1" || row["IsOpenSSO"].ToString().ToLower() == "true")
					{
						oauth_Config.IsOpenSSO = true;
					}
					else
					{
						oauth_Config.IsOpenSSO = false;
					}
				}
				if (row["SSOServicePath"] != null)
				{
					oauth_Config.SSOServicePath = row["SSOServicePath"].ToString();
				}
				if (row["SSOLoginPath"] != null)
				{
					oauth_Config.SSOLoginPath = row["SSOLoginPath"].ToString();
				}
				if (row["SSOLogoutPath"] != null)
				{
					oauth_Config.SSOLogoutPath = row["SSOLogoutPath"].ToString();
				}
			}
			return oauth_Config;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00030F30 File Offset: 0x0002F130
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ConfigID,IsOpenSSO,SSOServicePath,SSOLoginPath,SSOLogoutPath ");
			stringBuilder.Append(" FROM OAuth_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00030F90 File Offset: 0x0002F190
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ConfigID,IsOpenSSO,SSOServicePath,SSOLoginPath,SSOLogoutPath ");
			stringBuilder.Append(" FROM OAuth_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0003102C File Offset: 0x0002F22C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OAuth_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0003108C File Offset: 0x0002F28C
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
				stringBuilder.Append("order by T.ConfigID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OAuth_Config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}
	}
}
