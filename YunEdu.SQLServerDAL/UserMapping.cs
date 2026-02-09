using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000063 RID: 99
	public class UserMapping : IUserMapping
	{
		// Token: 0x0600055E RID: 1374 RVA: 0x0005CD8C File Offset: 0x0005AF8C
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

		// Token: 0x0600055F RID: 1375 RVA: 0x0005CEDC File Offset: 0x0005B0DC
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

		// Token: 0x06000560 RID: 1376 RVA: 0x0005D050 File Offset: 0x0005B250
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

		// Token: 0x06000561 RID: 1377 RVA: 0x0005D110 File Offset: 0x0005B310
		public UserMapping GetModelByUserId(Guid UserId, int WebSiteID)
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

		// Token: 0x06000562 RID: 1378 RVA: 0x0005D1EC File Offset: 0x0005B3EC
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

		// Token: 0x06000563 RID: 1379 RVA: 0x0005D2A4 File Offset: 0x0005B4A4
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

		// Token: 0x06000564 RID: 1380 RVA: 0x0005D400 File Offset: 0x0005B600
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

		// Token: 0x06000565 RID: 1381 RVA: 0x0005D468 File Offset: 0x0005B668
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

		// Token: 0x06000566 RID: 1382 RVA: 0x0005D514 File Offset: 0x0005B714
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

		// Token: 0x06000567 RID: 1383 RVA: 0x0005D588 File Offset: 0x0005B788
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

		// Token: 0x06000568 RID: 1384 RVA: 0x0005D64C File Offset: 0x0005B84C
		public UserMapping GetModelByMapUserName(string userName, int websiteId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from UserMapping ");
			stringBuilder.Append(" where MapUserName=@MapUserName and WebSiteID=@WebSiteID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MapUserName", SqlDbType.NVarChar, 250),
				new SqlParameter("@WebSiteID", SqlDbType.Int, 4)
			};
			array[0].Value = userName;
			array[1].Value = websiteId;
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
	}
}
