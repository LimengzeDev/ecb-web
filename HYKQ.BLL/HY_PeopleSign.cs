using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using HYKQ.Model;
using YunEdu.DBUtility;

namespace HYKQ.BLL
{
	// Token: 0x02000005 RID: 5
	public class HY_PeopleSign
	{
		// Token: 0x0600002A RID: 42 RVA: 0x000059E0 File Offset: 0x00003BE0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from HY_PeopleSign");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00005A48 File Offset: 0x00003C48
		public bool Add(HY_PeopleSign model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into HY_PeopleSign(");
			stringBuilder.Append("Id,MeetingId,UserId,SignIn,SignInTime,SignInStatus,SignOut,SignOutTime,SignOutStatus)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@MeetingId,@UserId,@SignIn,@SignInTime,@SignInStatus,@SignOut,@SignOutTime,@SignOutStatus)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MeetingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignIn", SqlDbType.TinyInt, 1),
				new SqlParameter("@SignInTime", SqlDbType.DateTime),
				new SqlParameter("@SignInStatus", SqlDbType.TinyInt, 1),
				new SqlParameter("@SignOut", SqlDbType.TinyInt, 1),
				new SqlParameter("@SignOutTime", SqlDbType.DateTime),
				new SqlParameter("@SignOutStatus", SqlDbType.TinyInt, 1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.MeetingId;
			array[2].Value = model.UserId;
			array[3].Value = model.SignIn;
			array[4].Value = model.SignInTime;
			array[5].Value = model.SignInStatus;
			array[6].Value = model.SignOut;
			array[7].Value = model.SignOutTime;
			array[8].Value = model.SignOutStatus;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00005C0C File Offset: 0x00003E0C
		public bool Update(HY_PeopleSign model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update HY_PeopleSign set ");
			stringBuilder.Append("MeetingId=@MeetingId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("SignIn=@SignIn,");
			stringBuilder.Append("SignInTime=@SignInTime,");
			stringBuilder.Append("SignInStatus=@SignInStatus,");
			stringBuilder.Append("SignOut=@SignOut,");
			stringBuilder.Append("SignOutTime=@SignOutTime,");
			stringBuilder.Append("SignOutStatus=@SignOutStatus");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MeetingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignIn", SqlDbType.TinyInt, 1),
				new SqlParameter("@SignInTime", SqlDbType.DateTime),
				new SqlParameter("@SignInStatus", SqlDbType.TinyInt, 1),
				new SqlParameter("@SignOut", SqlDbType.TinyInt, 1),
				new SqlParameter("@SignOutTime", SqlDbType.DateTime),
				new SqlParameter("@SignOutStatus", SqlDbType.TinyInt, 1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.MeetingId;
			array[1].Value = model.UserId;
			array[2].Value = model.SignIn;
			array[3].Value = model.SignInTime;
			array[4].Value = model.SignInStatus;
			array[5].Value = model.SignOut;
			array[6].Value = model.SignOutTime;
			array[7].Value = model.SignOutStatus;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00005E18 File Offset: 0x00004018
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from HY_PeopleSign ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00005E98 File Offset: 0x00004098
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from HY_PeopleSign ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00005EF4 File Offset: 0x000040F4
		public HY_PeopleSign GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,MeetingId,UserId,SignIn,SignInTime,SignInStatus,SignOut,SignOutTime,SignOutStatus from HY_PeopleSign ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			HY_PeopleSign hy_PeopleSign = new HY_PeopleSign();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			HY_PeopleSign result;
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

		// Token: 0x06000030 RID: 48 RVA: 0x00005FAC File Offset: 0x000041AC
		public HY_PeopleSign DataRowToModel(DataRow row)
		{
			HY_PeopleSign hy_PeopleSign = new HY_PeopleSign();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					hy_PeopleSign.Id = new Guid(row["Id"].ToString());
				}
				if (row["MeetingId"] != null && row["MeetingId"].ToString() != "")
				{
					hy_PeopleSign.MeetingId = new Guid(row["MeetingId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					hy_PeopleSign.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["SignIn"] != null && row["SignIn"].ToString() != "")
				{
					hy_PeopleSign.SignIn = new int?(int.Parse(row["SignIn"].ToString()));
				}
				if (row["SignInTime"] != null && row["SignInTime"].ToString() != "")
				{
					hy_PeopleSign.SignInTime = new DateTime?(DateTime.Parse(row["SignInTime"].ToString()));
				}
				if (row["SignInStatus"] != null && row["SignInStatus"].ToString() != "")
				{
					hy_PeopleSign.SignInStatus = new int?(int.Parse(row["SignInStatus"].ToString()));
				}
				if (row["SignOut"] != null && row["SignOut"].ToString() != "")
				{
					hy_PeopleSign.SignOut = new int?(int.Parse(row["SignOut"].ToString()));
				}
				if (row["SignOutTime"] != null && row["SignOutTime"].ToString() != "")
				{
					hy_PeopleSign.SignOutTime = new DateTime?(DateTime.Parse(row["SignOutTime"].ToString()));
				}
				if (row["SignOutStatus"] != null && row["SignOutStatus"].ToString() != "")
				{
					hy_PeopleSign.SignOutStatus = new int?(int.Parse(row["SignOutStatus"].ToString()));
				}
			}
			return hy_PeopleSign;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000062C0 File Offset: 0x000044C0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,MeetingId,UserId,SignIn,SignInTime,SignInStatus,SignOut,SignOutTime,SignOutStatus ");
			stringBuilder.Append(" FROM HY_PeopleSign ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00006328 File Offset: 0x00004528
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,MeetingId,UserId,SignIn,SignInTime,SignInStatus,SignOut,SignOutTime,SignOutStatus ");
			stringBuilder.Append(" FROM HY_PeopleSign ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000063D4 File Offset: 0x000045D4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM HY_PeopleSign ");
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

		// Token: 0x06000034 RID: 52 RVA: 0x00006448 File Offset: 0x00004648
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from HY_PeopleSign T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000650C File Offset: 0x0000470C
		public HY_PeopleSign GetModel(Guid MeetingId, Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,MeetingId,UserId,SignIn,SignInTime,SignInStatus,SignOut,SignOutTime,SignOutStatus from HY_PeopleSign ");
			stringBuilder.Append(" where MeetingId=@MeetingId AND  UserId=@UserId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MeetingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MeetingId;
			array[1].Value = UserId;
			HY_PeopleSign hy_PeopleSign = new HY_PeopleSign();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			HY_PeopleSign result;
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

		// Token: 0x06000036 RID: 54 RVA: 0x000065E8 File Offset: 0x000047E8
		public DataTable GetSignCount(Guid MeetingId)
		{
			string sqlstring = string.Format("SELECT x.*,x.AllCount-x.SignIn SignIn_Lack,x.AllCount-x.SignOut SignOut_Lack\r\n                                      FROM (SELECT \r\n                                           (\r\n                                               SELECT COUNT(*)\r\n                                               FROM   HY_PeopleAttend b\r\n                                               WHERE  b.MeetingId = HY_MeetingInfo.Id\r\n                                           ) AllCount,\r\n                                           (\r\n                                               SELECT COUNT(*)\r\n                                               FROM   HY_PeopleSign c\r\n                                               WHERE  c.MeetingId = HY_MeetingInfo.Id\r\n                                                      AND c.SignIn = 1\r\n                                           ) SignIn,\r\n                                           (\r\n                                               SELECT COUNT(*)\r\n                                               FROM   HY_PeopleSign c\r\n                                               WHERE  c.MeetingId = HY_MeetingInfo.Id\r\n                                                      AND c.SignIn = 1\r\n                                                      AND c.SignInStatus = 2\r\n                                           ) SignIn_Later,\r\n                                           (\r\n                                               SELECT COUNT(*)\r\n                                               FROM   HY_PeopleSign c\r\n                                               WHERE  c.MeetingId = HY_MeetingInfo.Id\r\n                                                      AND c.SignOut = 1\r\n                                           ) SignOut,\r\n                                           (\r\n                                               SELECT COUNT(*)\r\n                                               FROM   HY_PeopleSign c\r\n                                               WHERE  c.MeetingId = HY_MeetingInfo.Id\r\n                                                      AND c.SignOut = 1\r\n                                                      AND c.SignOutStatus = 2\r\n                                           ) SignOut_Leave\r\n                                    FROM   HY_MeetingInfo WHERE Id='{0}')x", MeetingId);
			return DbHelperSQL.Query(sqlstring, null).Tables[0];
		}
	}
}
