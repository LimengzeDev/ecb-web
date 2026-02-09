using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.Security;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000007 RID: 7
	public class aspnet_Users
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00006AB4 File Offset: 0x00004CB4
		public bool Exists(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_Users_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00006B04 File Offset: 0x00004D04
		public void Add(aspnet_Users model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 256),
				new SqlParameter("@LoweredUserName", SqlDbType.NVarChar, 256),
				new SqlParameter("@MobileAlias", SqlDbType.NVarChar, 16),
				new SqlParameter("@IsAnonymous", SqlDbType.Bit, 1),
				new SqlParameter("@LastActivityDate", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = Guid.NewGuid();
			array[2].Value = model.UserName;
			array[3].Value = model.LoweredUserName;
			array[4].Value = model.MobileAlias;
			array[5].Value = model.IsAnonymous;
			array[6].Value = model.LastActivityDate;
			int num;
			DbHelperSQL.RunProcedure("aspnet_Users_ADD", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00006C1C File Offset: 0x00004E1C
		public bool Update(aspnet_Users model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 256),
				new SqlParameter("@LoweredUserName", SqlDbType.NVarChar, 256),
				new SqlParameter("@MobileAlias", SqlDbType.NVarChar, 16),
				new SqlParameter("@IsAnonymous", SqlDbType.Bit, 1),
				new SqlParameter("@LastActivityDate", SqlDbType.DateTime)
			};
			array[0].Value = model.ApplicationId;
			array[1].Value = model.UserId;
			array[2].Value = model.UserName;
			array[3].Value = model.LoweredUserName;
			array[4].Value = model.MobileAlias;
			array[5].Value = model.IsAnonymous;
			array[6].Value = model.LastActivityDate;
			DbHelperSQL.RunProcedure("aspnet_Users_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00006D3C File Offset: 0x00004F3C
		public bool Delete(Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			DbHelperSQL.RunProcedure("aspnet_Users_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00006D90 File Offset: 0x00004F90
		public bool Delete(string AppName, Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationName", SqlDbType.NVarChar, 256),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = AppName;
			array[1].Value = UserId;
			int num2 = DbHelperSQL.RunProcedure("UP_aspnet_Users_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num2 > 0;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00006E00 File Offset: 0x00005000
		public bool DeleteList(string UserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_Users ");
			stringBuilder.Append(" where UserId in (" + UserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00006E50 File Offset: 0x00005050
		public aspnet_Users GetModel(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			aspnet_Users aspnet_Users = new aspnet_Users();
			DataSet dataSet = DbHelperSQL.RunProcedure("aspnet_Users_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["ApplicationId"].ToString() != "")
				{
					aspnet_Users.ApplicationId = new Guid(dataSet.Tables[0].Rows[0]["ApplicationId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					aspnet_Users.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				aspnet_Users.UserName = dataSet.Tables[0].Rows[0]["UserName"].ToString();
				aspnet_Users.LoweredUserName = dataSet.Tables[0].Rows[0]["LoweredUserName"].ToString();
				aspnet_Users.MobileAlias = dataSet.Tables[0].Rows[0]["MobileAlias"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsAnonymous"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsAnonymous"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsAnonymous"].ToString().ToLower() == "true")
					{
						aspnet_Users.IsAnonymous = true;
					}
					else
					{
						aspnet_Users.IsAnonymous = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastActivityDate"].ToString() != "")
				{
					aspnet_Users.LastActivityDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastActivityDate"].ToString());
				}
				return aspnet_Users;
			}
			return null;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00007118 File Offset: 0x00005318
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ApplicationId,UserId,UserName,LoweredUserName,MobileAlias,IsAnonymous,LastActivityDate ");
			stringBuilder.Append(" FROM aspnet_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00007178 File Offset: 0x00005378
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ApplicationId,UserId,UserName,LoweredUserName,MobileAlias,IsAnonymous,LastActivityDate ");
			stringBuilder.Append(" FROM aspnet_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00007214 File Offset: 0x00005414
		public DataSet GetList(string tblName, string pkFieldName, int PageSize, int PageIndex, string strWhere, bool orderType, string orderConditon)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tbName", SqlDbType.VarChar, 255),
				new SqlParameter("@FieldKey", SqlDbType.VarChar, 255),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageCurrent", SqlDbType.Int),
				new SqlParameter("@FieldShow", SqlDbType.VarChar, 1000),
				new SqlParameter("@FieldOrder", SqlDbType.VarChar, 1000),
				new SqlParameter("@PageCount", SqlDbType.Int),
				new SqlParameter("@Where", SqlDbType.VarChar, 1000)
			};
			array[0].Value = tblName;
			array[1].Value = pkFieldName;
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = "";
			array[5].Value = orderConditon;
			array[6].Direction = ParameterDirection.Output;
			array[7].Value = strWhere;
			return DbHelperSQL.RunProcedure("up_Common_PageView", array, "ds", DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00007328 File Offset: 0x00005528
		public int GetListCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT count(*) from vw_aspnet_MembershipUsers");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return int.Parse(DbHelperSQL.GetSingle(stringBuilder.ToString(), DbHelperSQL.CommonConnection).ToString());
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00007388 File Offset: 0x00005588
		public bool ResetPassword(string username, string newpassword)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ApplicationName", Membership.ApplicationName),
				new SqlParameter("@UserName", username),
				new SqlParameter("@NewPassword", "GPYeRkiY78QQCFWTa9+lPLdNW/U="),
				new SqlParameter("@PasswordSalt", "htFoCpehJh2CoScdW/Ho0w=="),
				new SqlParameter("@CurrentTimeUtc", DateTime.Now),
				new SqlParameter("@PasswordFormat", 1)
			};
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_Membership_SetPassword", parameters, out num2, DbHelperSQL.CommonConnection);
			Membership.GetUser(username).ChangePassword("123456", newpassword);
			return num == 0;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00007437 File Offset: 0x00005637
		public void ExecuteSqlstr(string sql)
		{
			DbHelperSQL.ExecuteSql(sql, null);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00007444 File Offset: 0x00005644
		public string GetCName(Guid UserId)
		{
			string[] connStr = new string[]
			{
				ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString
			};
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_users_getcname", array, "dt", connStr);
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				return dataSet.Tables[0].Rows[0][0].ToString();
			}
			return null;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000074F0 File Offset: 0x000056F0
		public DataSet GetListByPage(string pkFieldName, int PageSize, int PageIndex, out string pageCount, string strWhere, string orderConditon, string columnPath)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrderField", SqlDbType.NVarChar, 255),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@strWhere", SqlDbType.NVarChar, 1500),
				new SqlParameter("@totalRecord", SqlDbType.NVarChar, 1500),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255)
			};
			array[0].Value = orderConditon;
			array[1].Value = PageSize;
			array[2].Value = PageIndex;
			array[3].Value = strWhere;
			array[4].Direction = ParameterDirection.Output;
			array[5].Value = columnPath;
			DataSet result = DbHelperSQL.RunProcedure("UP_Users_GetUsersByPage", array, "ds", DbHelperSQL.CommonConnection);
			pageCount = array[4].Value.ToString();
			return result;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000075DC File Offset: 0x000057DC
		public DataSet GetList(Guid applicationId, int columnId, string roleName)
		{
			string sqlstring = "select * from aspnet_Users where UserId in (select UserId from aspnet_UsersInRoles a where a.RoleId=(select RoleId from aspnet_Roles where ColumnID=@ColumnID and ApplicationId=@ApplicationId and RoleName=@RoleName))";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int),
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnId;
			array[1].Value = applicationId;
			array[2].Value = roleName;
			return DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
		}
	}
}
