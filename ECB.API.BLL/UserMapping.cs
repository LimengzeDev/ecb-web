using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000079 RID: 121
	public class UserMapping
	{
		// Token: 0x060007F3 RID: 2035 RVA: 0x00086F70 File Offset: 0x00085170
		public bool Add(UserMapping model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into UserMapping(");
			stringBuilder.Append("UserId,MapUserId,MapUserName,MapPassword,WebSiteID,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@UserId,@MapUserId,@MapUserName,@MapPassword,@WebSiteID,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MapUserId", SqlDbType.NVarChar, 250),
				new SqlParameter("@MapUserName", SqlDbType.NVarChar, 250),
				new SqlParameter("@MapPassword", SqlDbType.NVarChar, 500),
				new SqlParameter("@WebSiteID", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.MapUserId;
			array[2].Value = model.MapUserName;
			array[3].Value = model.MapPassword;
			array[4].Value = model.WebSiteID;
			array[5].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x000870C0 File Offset: 0x000852C0
		public bool Update(UserMapping model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update UserMapping set ");
			stringBuilder.Append("MapUserId=@MapUserId,");
			stringBuilder.Append("MapUserName=@MapUserName,");
			stringBuilder.Append("MapPassword=@MapPassword,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where ");
			stringBuilder.Append("UserId=@UserId and WebSiteID=@WebSiteID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MapUserId", SqlDbType.NVarChar, 250),
				new SqlParameter("@MapUserName", SqlDbType.NVarChar, 250),
				new SqlParameter("@MapPassword", SqlDbType.NVarChar, 500),
				new SqlParameter("@WebSiteID", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.MapUserId;
			array[2].Value = model.MapUserName;
			array[3].Value = model.MapPassword;
			array[4].Value = model.WebSiteID;
			array[5].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00087234 File Offset: 0x00085434
		public bool Delete(int WebSiteID, Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserMapping ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WebSiteID", SqlDbType.NVarChar, 4)
			};
			array[0].Value = UserId;
			array[1].Value = WebSiteID;
			if (WebSiteID == -1)
			{
				stringBuilder.Append(" where WebSiteID is null and UserId=@UserId");
			}
			else
			{
				stringBuilder.Append(" where WebSiteID=@WebSiteID and UserId=@UserId");
			}
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x000872F4 File Offset: 0x000854F4
		public UserMapping GetModelByUserId(Guid UserId, int WebSiteID = 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 *from UserMapping ");
			stringBuilder.Append(" where UserId=@UserId");
			if (WebSiteID != 0)
			{
				stringBuilder.Append(" and WebSiteID=" + WebSiteID);
			}
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			UserMapping userMapping = new UserMapping();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			UserMapping result;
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

		// Token: 0x060007F7 RID: 2039 RVA: 0x000873D0 File Offset: 0x000855D0
		public UserMapping GetModelByMapUserName(string userName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from UserMapping ");
			stringBuilder.Append(" where MapUserName=@MapUserName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MapUserName", SqlDbType.NVarChar, 250)
			};
			array[0].Value = userName;
			UserMapping userMapping = new UserMapping();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			UserMapping result;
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

		// Token: 0x060007F8 RID: 2040 RVA: 0x00087488 File Offset: 0x00085688
		public UserMapping DataRowToModel(DataRow row)
		{
			UserMapping userMapping = new UserMapping();
			if (row != null)
			{
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					userMapping.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["MapUserId"] != null)
				{
					userMapping.MapUserId = row["MapUserId"].ToString();
				}
				if (row["MapUserName"] != null)
				{
					userMapping.MapUserName = row["MapUserName"].ToString();
				}
				if (row["MapPassword"] != null)
				{
					userMapping.MapPassword = row["MapPassword"].ToString();
				}
				if (row["CreateTime"] != null)
				{
					userMapping.CreateTime = new DateTime?(Convert.ToDateTime(row["CreateTime"].ToString()));
				}
				if (row["WebSiteID"] != null)
				{
					userMapping.WebSiteID = int.Parse(row["WebSiteID"].ToString());
				}
			}
			return userMapping;
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x000875E4 File Offset: 0x000857E4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM UserMapping ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0008764C File Offset: 0x0008584C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" *");
			stringBuilder.Append(" FROM UserMapping ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x000876F8 File Offset: 0x000858F8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM UserMapping ");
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

		// Token: 0x060007FC RID: 2044 RVA: 0x0008776C File Offset: 0x0008596C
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
				stringBuilder.Append("order by T. desc");
			}
			stringBuilder.Append(")AS Row, T.*  from UserMapping T ");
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
