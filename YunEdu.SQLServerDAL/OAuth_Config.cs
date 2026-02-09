using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000048 RID: 72
	public class OAuth_Config : IOAuth_Config
	{
		// Token: 0x06000405 RID: 1029 RVA: 0x00046FD8 File Offset: 0x000451D8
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

		// Token: 0x06000406 RID: 1030 RVA: 0x00047044 File Offset: 0x00045244
		public bool Add(OAuth_Config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OAuth_Config(");
			stringBuilder.Append("ConfigID,JC_ID,AreaID,AreaPath,IsOpenSSO,SSOServicePath,SSOLoginPath,SSOLogoutPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ConfigID,@JC_ID,@AreaID,@AreaPath,@IsOpenSSO,@SSOServicePath,@SSOLoginPath,@SSOLogoutPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@JC_ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AreaID", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@IsOpenSSO", SqlDbType.Bit, 1),
				new SqlParameter("@SSOServicePath", SqlDbType.VarChar, 50),
				new SqlParameter("@SSOLoginPath", SqlDbType.VarChar, 50),
				new SqlParameter("@SSOLogoutPath", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.ConfigID;
			array[1].Value = model.JC_ID;
			array[2].Value = model.AreaID;
			array[3].Value = model.AreaPath;
			array[4].Value = model.IsOpenSSO;
			array[5].Value = model.SSOServicePath;
			array[6].Value = model.SSOLoginPath;
			array[7].Value = model.SSOLogoutPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x000471D8 File Offset: 0x000453D8
		public bool Update(OAuth_Config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OAuth_Config set ");
			stringBuilder.Append("JC_ID=@JC_ID,");
			stringBuilder.Append("AreaID=@AreaID,");
			stringBuilder.Append("AreaPath=@AreaPath,");
			stringBuilder.Append("IsOpenSSO=@IsOpenSSO,");
			stringBuilder.Append("SSOServicePath=@SSOServicePath,");
			stringBuilder.Append("SSOLoginPath=@SSOLoginPath,");
			stringBuilder.Append("SSOLogoutPath=@SSOLogoutPath");
			stringBuilder.Append(" where ConfigID=@ConfigID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@JC_ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AreaID", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@IsOpenSSO", SqlDbType.Bit, 1),
				new SqlParameter("@SSOServicePath", SqlDbType.VarChar, 50),
				new SqlParameter("@SSOLoginPath", SqlDbType.VarChar, 50),
				new SqlParameter("@SSOLogoutPath", SqlDbType.VarChar, 50),
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.JC_ID;
			array[1].Value = model.AreaID;
			array[2].Value = model.AreaPath;
			array[3].Value = model.IsOpenSSO;
			array[4].Value = model.SSOServicePath;
			array[5].Value = model.SSOLoginPath;
			array[6].Value = model.SSOLogoutPath;
			array[7].Value = model.ConfigID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x000473A8 File Offset: 0x000455A8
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

		// Token: 0x06000409 RID: 1033 RVA: 0x0004742C File Offset: 0x0004562C
		public bool DeleteList(string ConfigIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OAuth_Config ");
			stringBuilder.Append(" where ConfigID in (" + ConfigIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0004748C File Offset: 0x0004568C
		public OAuth_Config GetModel(Guid ConfigID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ConfigID,JC_ID,AreaID,AreaPath,IsOpenSSO,SSOServicePath,SSOLoginPath,SSOLogoutPath from OAuth_Config ");
			stringBuilder.Append(" where ConfigID=@ConfigID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigID;
			OAuth_Config oauth_Config = new OAuth_Config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			OAuth_Config result;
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

		// Token: 0x0600040B RID: 1035 RVA: 0x00047548 File Offset: 0x00045748
		public OAuth_Config DataRowToModel(DataRow row)
		{
			OAuth_Config oauth_Config = new OAuth_Config();
			if (row != null)
			{
				if (row["ConfigID"] != null && row["ConfigID"].ToString() != "")
				{
					oauth_Config.ConfigID = new Guid(row["ConfigID"].ToString());
				}
				if (row["JC_ID"] != null && row["JC_ID"].ToString() != "")
				{
					oauth_Config.JC_ID = new Guid(row["JC_ID"].ToString());
				}
				if (row["AreaID"] != null && row["AreaID"].ToString() != "")
				{
					oauth_Config.AreaID = new int?(int.Parse(row["AreaID"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oauth_Config.AreaPath = row["AreaPath"].ToString();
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

		// Token: 0x0600040C RID: 1036 RVA: 0x000477A0 File Offset: 0x000459A0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ConfigID,JC_ID,AreaID,AreaPath,IsOpenSSO,SSOServicePath,SSOLoginPath,SSOLogoutPath ");
			stringBuilder.Append(" FROM OAuth_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0004780C File Offset: 0x00045A0C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ConfigID,JC_ID,AreaID,AreaPath,IsOpenSSO,SSOServicePath,SSOLoginPath,SSOLogoutPath ");
			stringBuilder.Append(" FROM OAuth_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x000478BC File Offset: 0x00045ABC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OAuth_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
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

		// Token: 0x0600040F RID: 1039 RVA: 0x00047934 File Offset: 0x00045B34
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

		// Token: 0x06000410 RID: 1040 RVA: 0x000479FC File Offset: 0x00045BFC
		public OAuth_Config GetModelBySiteConfigId(Guid configId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ConfigID,JC_ID,AreaID,AreaPath,IsOpenSSO,SSOServicePath,SSOLoginPath,SSOLogoutPath from OAuth_Config ");
			stringBuilder.Append(" where JC_ID=@JC_ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@JC_ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = configId;
			OAuth_Config oauth_Config = new OAuth_Config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			OAuth_Config result;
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
	}
}
