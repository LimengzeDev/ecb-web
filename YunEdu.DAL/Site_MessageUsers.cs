using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000010 RID: 16
	public class Site_MessageUsers
	{
		// Token: 0x060000C7 RID: 199 RVA: 0x00010554 File Offset: 0x0000F554
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("MessageUserId", "Site_MessageUsers");
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00010578 File Offset: 0x0000F578
		public bool Exists(int MessageUserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageUserId", SqlDbType.Int, 4)
			};
			array[0].Value = MessageUserId;
			int num2;
			int num = DbHelperSQL.RunProcedure("Site_MessageUsers_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000105D8 File Offset: 0x0000F5D8
		public int Add(Site_MessageUsers model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageUserId", SqlDbType.Int, 4),
				new SqlParameter("@ToUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsReaded", SqlDbType.Bit, 1),
				new SqlParameter("@LastReadTime", SqlDbType.DateTime),
				new SqlParameter("@IsFinished", SqlDbType.Bit, 1),
				new SqlParameter("@FinishedTime", SqlDbType.DateTime)
			};
			array[0].Direction = ParameterDirection.Output;
			array[1].Value = model.ToUserId;
			array[2].Value = model.MessageId;
			array[3].Value = model.IsReaded;
			array[4].Value = model.LastReadTime;
			array[5].Value = model.IsFinished;
			array[6].Value = model.FinishedTime;
			int num;
			DbHelperSQL.RunProcedure("Site_MessageUsers_ADD", array, out num, null);
			return (int)array[0].Value;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000106FC File Offset: 0x0000F6FC
		public bool Update(Site_MessageUsers model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageUserId", SqlDbType.Int, 4),
				new SqlParameter("@ToUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsReaded", SqlDbType.Bit, 1),
				new SqlParameter("@LastReadTime", SqlDbType.DateTime),
				new SqlParameter("@IsFinished", SqlDbType.Bit, 1),
				new SqlParameter("@FinishedTime", SqlDbType.DateTime)
			};
			array[0].Value = model.MessageUserId;
			array[1].Value = model.ToUserId;
			array[2].Value = model.MessageId;
			array[3].Value = model.IsReaded;
			array[4].Value = model.LastReadTime;
			array[5].Value = model.IsFinished;
			array[6].Value = model.FinishedTime;
			DbHelperSQL.RunProcedure("Site_MessageUsers_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00010834 File Offset: 0x0000F834
		public bool Delete(int MessageUserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageUserId", SqlDbType.Int, 4)
			};
			array[0].Value = MessageUserId;
			DbHelperSQL.RunProcedure("Site_MessageUsers_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00010894 File Offset: 0x0000F894
		public bool DeleteList(string MessageUserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Site_MessageUsers ");
			stringBuilder.Append(" where MessageUserId in (" + MessageUserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000108F0 File Offset: 0x0000F8F0
		public Site_MessageUsers GetModel(Guid UserId, Guid MessageId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ToUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			array[1].Value = MessageId;
			Site_MessageUsers site_MessageUsers = new Site_MessageUsers();
			DataSet dataSet = DbHelperSQL.RunProcedure("Site_MessageUsers_GetModelByUserIdMessageId", array, "ds", null);
			Site_MessageUsers result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["MessageUserId"] != null && dataSet.Tables[0].Rows[0]["MessageUserId"].ToString() != "")
				{
					site_MessageUsers.MessageUserId = int.Parse(dataSet.Tables[0].Rows[0]["MessageUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ToUserId"] != null && dataSet.Tables[0].Rows[0]["ToUserId"].ToString() != "")
				{
					site_MessageUsers.ToUserId = new Guid(dataSet.Tables[0].Rows[0]["ToUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["MessageId"] != null && dataSet.Tables[0].Rows[0]["MessageId"].ToString() != "")
				{
					site_MessageUsers.MessageId = new Guid(dataSet.Tables[0].Rows[0]["MessageId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsReaded"] != null && dataSet.Tables[0].Rows[0]["IsReaded"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsReaded"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsReaded"].ToString().ToLower() == "true")
					{
						site_MessageUsers.IsReaded = true;
					}
					else
					{
						site_MessageUsers.IsReaded = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastReadTime"] != null && dataSet.Tables[0].Rows[0]["LastReadTime"].ToString() != "")
				{
					site_MessageUsers.LastReadTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["LastReadTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsFinished"] != null && dataSet.Tables[0].Rows[0]["IsFinished"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsFinished"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsFinished"].ToString().ToLower() == "true")
					{
						site_MessageUsers.IsFinished = true;
					}
					else
					{
						site_MessageUsers.IsFinished = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["FinishedTime"] != null && dataSet.Tables[0].Rows[0]["FinishedTime"].ToString() != "")
				{
					site_MessageUsers.FinishedTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["FinishedTime"].ToString()));
				}
				result = site_MessageUsers;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00010E60 File Offset: 0x0000FE60
		public Site_MessageUsers GetModel(int MessageUserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageUserId", SqlDbType.Int, 4)
			};
			array[0].Value = MessageUserId;
			Site_MessageUsers site_MessageUsers = new Site_MessageUsers();
			DataSet dataSet = DbHelperSQL.RunProcedure("Site_MessageUsers_GetModel", array, "ds", null);
			Site_MessageUsers result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["MessageUserId"] != null && dataSet.Tables[0].Rows[0]["MessageUserId"].ToString() != "")
				{
					site_MessageUsers.MessageUserId = int.Parse(dataSet.Tables[0].Rows[0]["MessageUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ToUserId"] != null && dataSet.Tables[0].Rows[0]["ToUserId"].ToString() != "")
				{
					site_MessageUsers.ToUserId = new Guid(dataSet.Tables[0].Rows[0]["ToUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["MessageId"] != null && dataSet.Tables[0].Rows[0]["MessageId"].ToString() != "")
				{
					site_MessageUsers.MessageId = new Guid(dataSet.Tables[0].Rows[0]["MessageId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsReaded"] != null && dataSet.Tables[0].Rows[0]["IsReaded"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsReaded"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsReaded"].ToString().ToLower() == "true")
					{
						site_MessageUsers.IsReaded = true;
					}
					else
					{
						site_MessageUsers.IsReaded = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastReadTime"] != null && dataSet.Tables[0].Rows[0]["LastReadTime"].ToString() != "")
				{
					site_MessageUsers.LastReadTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["LastReadTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsFinished"] != null && dataSet.Tables[0].Rows[0]["IsFinished"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsFinished"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsFinished"].ToString().ToLower() == "true")
					{
						site_MessageUsers.IsFinished = true;
					}
					else
					{
						site_MessageUsers.IsFinished = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["FinishedTime"] != null && dataSet.Tables[0].Rows[0]["FinishedTime"].ToString() != "")
				{
					site_MessageUsers.FinishedTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["FinishedTime"].ToString()));
				}
				result = site_MessageUsers;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000113AC File Offset: 0x000103AC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select MessageUserId,ToUserId,MessageId,IsReaded,LastReadTime,IsFinished,FinishedTime ");
			stringBuilder.Append(" FROM Site_MessageUsers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00011414 File Offset: 0x00010414
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" MessageUserId,ToUserId,MessageId,IsReaded,LastReadTime,IsFinished,FinishedTime ");
			stringBuilder.Append(" FROM Site_MessageUsers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000114C0 File Offset: 0x000104C0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Site_MessageUsers ");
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

		// Token: 0x060000D2 RID: 210 RVA: 0x00011534 File Offset: 0x00010534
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
				stringBuilder.Append("order by T.MessageUserId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Site_MessageUsers T ");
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
