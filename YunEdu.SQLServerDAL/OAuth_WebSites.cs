using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200004A RID: 74
	public class OAuth_WebSites : IOAuth_WebSites
	{
		// Token: 0x0600041E RID: 1054 RVA: 0x000482F4 File Offset: 0x000464F4
		public bool Exists(int WebSiteID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OAuth_WebSites");
			stringBuilder.Append(" where WebSiteID=@WebSiteID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@WebSiteID", SqlDbType.Int, 4)
			};
			array[0].Value = WebSiteID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0004835C File Offset: 0x0004655C
		public int Add(OAuth_WebSites model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OAuth_WebSites(");
			stringBuilder.Append("ConfigID,AppKey,AppSecret,SiteName,ApplicationID,CreateTime,CreateUser,SiteDomain,LogOutUrl,IsUsed,SiteType,SiteImg,SiteSummary,UpdateTime,UpdateUser)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ConfigID,@AppKey,@AppSecret,@SiteName,@ApplicationID,@CreateTime,@CreateUser,@SiteDomain,@LogOutUrl,@IsUsed,@SiteType,@SiteImg,@SiteSummary,@UpdateTime,@UpdateUser)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppKey", SqlDbType.VarChar, 10),
				new SqlParameter("@AppSecret", SqlDbType.VarChar, 50),
				new SqlParameter("@SiteName", SqlDbType.VarChar, 50),
				new SqlParameter("@ApplicationID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SiteDomain", SqlDbType.VarChar, 50),
				new SqlParameter("@LogOutUrl", SqlDbType.VarChar, 100),
				new SqlParameter("@IsUsed", SqlDbType.Bit, 1),
				new SqlParameter("@SiteType", SqlDbType.VarChar, 10),
				new SqlParameter("@SiteImg", SqlDbType.VarChar, 100),
				new SqlParameter("@SiteSummary", SqlDbType.NVarChar, 500),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateUser", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ConfigID;
			array[1].Value = model.AppKey;
			array[2].Value = model.AppSecret;
			array[3].Value = model.SiteName;
			array[4].Value = model.ApplicationID;
			array[5].Value = model.CreateTime;
			array[6].Value = model.CreateUser;
			array[7].Value = model.SiteDomain;
			array[8].Value = model.LogOutUrl;
			array[9].Value = model.IsUsed;
			array[10].Value = model.SiteType;
			array[11].Value = model.SiteImg;
			array[12].Value = model.SiteSummary;
			array[13].Value = model.UpdateTime;
			array[14].Value = model.UpdateUser;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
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

		// Token: 0x06000420 RID: 1056 RVA: 0x00048600 File Offset: 0x00046800
		public bool Update(OAuth_WebSites model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OAuth_WebSites set ");
			stringBuilder.Append("ConfigID=@ConfigID,");
			stringBuilder.Append("AppSecret=@AppSecret,");
			stringBuilder.Append("SiteName=@SiteName,");
			stringBuilder.Append("ApplicationID=@ApplicationID,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("SiteDomain=@SiteDomain,");
			stringBuilder.Append("LogOutUrl=@LogOutUrl,");
			stringBuilder.Append("IsUsed=@IsUsed,");
			stringBuilder.Append("SiteType=@SiteType,");
			stringBuilder.Append("SiteImg=@SiteImg,");
			stringBuilder.Append("SiteSummary=@SiteSummary,");
			stringBuilder.Append("UpdateTime=@UpdateTime,");
			stringBuilder.Append("UpdateUser=@UpdateUser");
			stringBuilder.Append(" where WebSiteID=@WebSiteID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppSecret", SqlDbType.VarChar, 50),
				new SqlParameter("@SiteName", SqlDbType.VarChar, 50),
				new SqlParameter("@ApplicationID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SiteDomain", SqlDbType.VarChar, 50),
				new SqlParameter("@LogOutUrl", SqlDbType.VarChar, 100),
				new SqlParameter("@IsUsed", SqlDbType.Bit, 1),
				new SqlParameter("@SiteType", SqlDbType.VarChar, 10),
				new SqlParameter("@SiteImg", SqlDbType.VarChar, 100),
				new SqlParameter("@SiteSummary", SqlDbType.NVarChar, 500),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WebSiteID", SqlDbType.Int, 4),
				new SqlParameter("@AppKey", SqlDbType.VarChar, 10)
			};
			array[0].Value = model.ConfigID;
			array[1].Value = model.AppSecret;
			array[2].Value = model.SiteName;
			array[3].Value = model.ApplicationID;
			array[4].Value = model.CreateTime;
			array[5].Value = model.CreateUser;
			array[6].Value = model.SiteDomain;
			array[7].Value = model.LogOutUrl;
			array[8].Value = model.IsUsed;
			array[9].Value = model.SiteType;
			array[10].Value = model.SiteImg;
			array[11].Value = model.SiteSummary;
			array[12].Value = model.UpdateTime;
			array[13].Value = model.UpdateUser;
			array[14].Value = model.WebSiteID;
			array[15].Value = model.AppKey;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0004894C File Offset: 0x00046B4C
		public bool Delete(int WebSiteID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OAuth_WebSites ");
			stringBuilder.Append(" where WebSiteID=@WebSiteID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@WebSiteID", SqlDbType.Int, 4)
			};
			array[0].Value = WebSiteID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x000489CC File Offset: 0x00046BCC
		public bool DeleteList(string WebSiteIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OAuth_WebSites ");
			stringBuilder.Append(" where WebSiteID in (" + WebSiteIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00048A2C File Offset: 0x00046C2C
		public OAuth_WebSites GetModel(int WebSiteID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 WebSiteID,ConfigID,AppKey,AppSecret,SiteName,ApplicationID,CreateTime,CreateUser,SiteDomain,LogOutUrl,IsUsed,SiteType,SiteImg,SiteSummary,UpdateTime,UpdateUser from OAuth_WebSites ");
			stringBuilder.Append(" where WebSiteID=@WebSiteID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@WebSiteID", SqlDbType.Int, 4)
			};
			array[0].Value = WebSiteID;
			OAuth_WebSites oauth_WebSites = new OAuth_WebSites();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			OAuth_WebSites result;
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

		// Token: 0x06000424 RID: 1060 RVA: 0x00048AE8 File Offset: 0x00046CE8
		public OAuth_WebSites DataRowToModel(DataRow row)
		{
			OAuth_WebSites oauth_WebSites = new OAuth_WebSites();
			if (row != null)
			{
				if (row["WebSiteID"] != null && row["WebSiteID"].ToString() != "")
				{
					oauth_WebSites.WebSiteID = int.Parse(row["WebSiteID"].ToString());
				}
				if (row["ConfigID"] != null && row["ConfigID"].ToString() != "")
				{
					oauth_WebSites.ConfigID = new Guid(row["ConfigID"].ToString());
				}
				if (row["AppKey"] != null)
				{
					oauth_WebSites.AppKey = row["AppKey"].ToString();
				}
				if (row["AppSecret"] != null)
				{
					oauth_WebSites.AppSecret = row["AppSecret"].ToString();
				}
				if (row["SiteName"] != null)
				{
					oauth_WebSites.SiteName = row["SiteName"].ToString();
				}
				if (row["ApplicationID"] != null && row["ApplicationID"].ToString() != "")
				{
					oauth_WebSites.ApplicationID = new Guid(row["ApplicationID"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oauth_WebSites.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oauth_WebSites.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["SiteDomain"] != null)
				{
					oauth_WebSites.SiteDomain = row["SiteDomain"].ToString();
				}
				if (row["LogOutUrl"] != null)
				{
					oauth_WebSites.LogOutUrl = row["LogOutUrl"].ToString();
				}
				if (row["IsUsed"] != null && row["IsUsed"].ToString() != "")
				{
					if (row["IsUsed"].ToString() == "1" || row["IsUsed"].ToString().ToLower() == "true")
					{
						oauth_WebSites.IsUsed = true;
					}
					else
					{
						oauth_WebSites.IsUsed = false;
					}
				}
				if (row["SiteType"] != null)
				{
					oauth_WebSites.SiteType = row["SiteType"].ToString();
				}
				if (row["SiteImg"] != null)
				{
					oauth_WebSites.SiteImg = row["SiteImg"].ToString();
				}
				if (row["SiteSummary"] != null)
				{
					oauth_WebSites.SiteSummary = row["SiteSummary"].ToString();
				}
				if (row["UpdateTime"] != null && row["UpdateTime"].ToString() != "")
				{
					oauth_WebSites.UpdateTime = new DateTime?(DateTime.Parse(row["UpdateTime"].ToString()));
				}
				if (row["UpdateUser"] != null && row["UpdateUser"].ToString() != "")
				{
					oauth_WebSites.UpdateUser = new Guid(row["UpdateUser"].ToString());
				}
			}
			return oauth_WebSites;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00048F30 File Offset: 0x00047130
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select WebSiteID,ConfigID,AppKey,AppSecret,SiteName,ApplicationID,CreateTime,CreateUser,SiteDomain,LogOutUrl,IsUsed,SiteType,SiteImg,SiteSummary,UpdateTime,UpdateUser ");
			stringBuilder.Append(" FROM OAuth_WebSites ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00048F9C File Offset: 0x0004719C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" WebSiteID,ConfigID,AppKey,AppSecret,SiteName,ApplicationID,CreateTime,CreateUser,SiteDomain,LogOutUrl,IsUsed,SiteType,SiteImg,SiteSummary,UpdateTime,UpdateUser ");
			stringBuilder.Append(" FROM OAuth_WebSites ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0004904C File Offset: 0x0004724C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OAuth_WebSites ");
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

		// Token: 0x06000428 RID: 1064 RVA: 0x000490C4 File Offset: 0x000472C4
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
				stringBuilder.Append("order by T.WebSiteID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OAuth_WebSites T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0004918C File Offset: 0x0004738C
		public OAuth_WebSites GetModelByAppKey(string appkey)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from OAuth_WebSites ");
			stringBuilder.Append(" where AppKey=@AppKey");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppKey", SqlDbType.VarChar, 20)
			};
			array[0].Value = appkey;
			OAuth_WebSites oauth_WebSites = new OAuth_WebSites();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			OAuth_WebSites result;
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

		// Token: 0x0600042A RID: 1066 RVA: 0x00049244 File Offset: 0x00047444
		public OAuth_WebSites GetModelByAppName(string appName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from OAuth_WebSites ");
			stringBuilder.Append(" where SiteName=@SiteName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SiteName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = appName;
			OAuth_WebSites oauth_WebSites = new OAuth_WebSites();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			OAuth_WebSites result;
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
