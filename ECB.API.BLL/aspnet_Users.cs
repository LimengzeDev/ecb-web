using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.Security;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000007 RID: 7
	public class aspnet_Users
	{
		// Token: 0x06000090 RID: 144 RVA: 0x0000BB84 File Offset: 0x00009D84
		public bool Exists(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_Users_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000BBE8 File Offset: 0x00009DE8
		public bool Exists(Guid UserId, string MobileAlias)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MobileAlias", SqlDbType.NVarChar, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MobileAlias;
			array[1].Value = UserId;
			stringBuilder.Append("select count(0) FROM aspnet_Users where MobileAlias=@MobileAlias and UserId<>@UserId");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000BC60 File Offset: 0x00009E60
		public bool Exists(string MobileAlias)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MobileAlias", SqlDbType.NVarChar, 16)
			};
			array[0].Value = MobileAlias;
			stringBuilder.Append("select count(0) FROM aspnet_Users where MobileAlias=@MobileAlias");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000BCB8 File Offset: 0x00009EB8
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
			DbHelperSQL.RunProcedure("aspnet_Users_ADD", array, out num, null);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000BDD4 File Offset: 0x00009FD4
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
			DbHelperSQL.RunProcedure("aspnet_Users_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000BF0C File Offset: 0x0000A10C
		public bool Delete(Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			DbHelperSQL.RunProcedure("UP_aspnet_Users_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000BF6C File Offset: 0x0000A16C
		public bool Delete(string AppName, Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num2 = DbHelperSQL.RunProcedure("UP_aspnet_Users_Delete", array, out num, null);
			return num2 > 0;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000BFD0 File Offset: 0x0000A1D0
		public bool DeleteFamily(Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num2 = DbHelperSQL.RunProcedure("UP_JC_Family_Delete", array, out num, null);
			return num2 > 0;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000C034 File Offset: 0x0000A234
		public bool DeleteFamily(Guid FamilyId, Guid StudentId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FamilyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = FamilyId;
			array[1].Value = StudentId;
			int num2 = DbHelperSQL.RunProcedure("UP_JC_Family_DeleteByStudent", array, out num, null);
			return num2 > 0;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000C0B8 File Offset: 0x0000A2B8
		public bool DeleteStudent(Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num2 = DbHelperSQL.RunProcedure("UP_JC_Student_Delete", array, out num, null);
			return num2 > 0;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000C11C File Offset: 0x0000A31C
		public bool DeleteTeacher(Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num2 = DbHelperSQL.RunProcedure("UP_JC_Teacher_Delete", array, out num, null);
			return num2 > 0;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000C180 File Offset: 0x0000A380
		public bool DeleteList(string UserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_Users ");
			stringBuilder.Append(" where UserId in (" + UserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000C1DC File Offset: 0x0000A3DC
		public aspnet_Users GetModel(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			aspnet_Users aspnet_Users = new aspnet_Users();
			DataSet dataSet = DbHelperSQL.RunProcedure("aspnet_Users_GetModel", array, "ds", null);
			aspnet_Users result;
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
				result = aspnet_Users;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000C4F4 File Offset: 0x0000A6F4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ApplicationId,UserId,UserName,LoweredUserName,MobileAlias,IsAnonymous,LastActivityDate ");
			stringBuilder.Append(" FROM aspnet_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000C55C File Offset: 0x0000A75C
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
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000C608 File Offset: 0x0000A808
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
			return DbHelperSQL.RunProcedure("up_Common_PageView", array, "ds", null);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000C724 File Offset: 0x0000A924
		public int GetListCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT count(*) from aspnet_Users");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return int.Parse(DbHelperSQL.GetSingle(stringBuilder.ToString(), null).ToString());
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000C78C File Offset: 0x0000A98C
		public bool ResetPassword(string username, string newpassword)
		{
			MembershipUser user = Membership.GetUser(username);
			string oldPassword = user.ResetPassword();
			return user.ChangePassword(oldPassword, newpassword);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000C7C2 File Offset: 0x0000A9C2
		public void ExecuteSqlstr(string sql)
		{
			DbHelperSQL.ExecuteSql(sql, null);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000C7D0 File Offset: 0x0000A9D0
		public string GetCName(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_users_getcname", array, "dt", null);
			string result;
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				result = dataSet.Tables[0].Rows[0][0].ToString();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000C870 File Offset: 0x0000AA70
		public string GetUserNameByAliasAccount(string AliasAccount)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AliasAccount", SqlDbType.NVarChar, 50)
			};
			array[0].Value = AliasAccount;
			stringBuilder.Append("select UserName FROM aspnet_Users where UserId in (select UserId from aspnet_Membership where AliasAccount=@AliasAccount)");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			string result;
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				result = dataSet.Tables[0].Rows[0][0].ToString();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000C91C File Offset: 0x0000AB1C
		public string GetUserNameByIdCardNo(string IdCardNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = IdCardNo;
			stringBuilder.Append("select UserName FROM aspnet_Users where UserId in (select UserId from aspnet_Membership where IDCardNo=@IDCardNo) ");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			string result;
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				result = dataSet.Tables[0].Rows[0][0].ToString();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000C9C8 File Offset: 0x0000ABC8
		public string GetUserNameByMobilePhone(string MobilePhone)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50)
			};
			array[0].Value = MobilePhone;
			stringBuilder.Append("select UserName FROM aspnet_Users where UserId in (select UserId from aspnet_Membership where MobilePhone=@MobilePhone)");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			string result;
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				result = dataSet.Tables[0].Rows[0][0].ToString();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000CA74 File Offset: 0x0000AC74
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
			DataSet result = DbHelperSQL.RunProcedure("UP_Users_GetUsersByPage", array, "ds", null);
			pageCount = array[4].Value.ToString();
			return result;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000CB68 File Offset: 0x0000AD68
		public DataSet GetTelphoneByUserName(string username)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = username;
			return DbHelperSQL.RunProcedure("UP_GetTelPhoneByUserName", array, "ds", null);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000CBB4 File Offset: 0x0000ADB4
		public string GetUserId(string userName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = userName;
			stringBuilder.Append("select UserId FROM aspnet_Users where UserName=@UserName");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			string result;
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				result = dataSet.Tables[0].Rows[0][0].ToString();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000CC60 File Offset: 0x0000AE60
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
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000CCE8 File Offset: 0x0000AEE8
		public DataSet GetList(int columnId, Guid roleId)
		{
			string sqlstring = "select a.*,b.MobilePhone,b.ColumnID from aspnet_Users a left join aspnet_Membership b on a.UserId=b.UserId where a.UserId in (select UserId from aspnet_UsersInRoles a where a.RoleId=@RoleId) and b.ColumnID=@ColumnID";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int)
			};
			array[0].Value = roleId;
			array[1].Value = columnId;
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000CD54 File Offset: 0x0000AF54
		public DataSet GetList(int columnId)
		{
			string sqlstring = "select a.*,b.MobilePhone,b.ColumnID from aspnet_Users a left join aspnet_Membership b on a.UserId=b.UserId where b.ColumnID=@ColumnID";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000CDA0 File Offset: 0x0000AFA0
		public string GetUserName(Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			stringBuilder.Append("select UserName FROM aspnet_Users where UserId=@UserId");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			string result;
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				result = dataSet.Tables[0].Rows[0][0].ToString();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000CE50 File Offset: 0x0000B050
		public bool ExistsByUserName(string userName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = userName;
			stringBuilder.Append("select count(0) FROM aspnet_Users where UserName=@UserName");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
