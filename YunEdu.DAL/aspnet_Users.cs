using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.Security;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200001F RID: 31
	public class aspnet_Users
	{
		// Token: 0x06000194 RID: 404 RVA: 0x0001E8C0 File Offset: 0x0001D8C0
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

		// Token: 0x06000195 RID: 405 RVA: 0x0001E928 File Offset: 0x0001D928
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
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0001E9A4 File Offset: 0x0001D9A4
		public bool Exists(string MobileAlias)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MobileAlias", SqlDbType.NVarChar, 16)
			};
			array[0].Value = MobileAlias;
			stringBuilder.Append("select count(0) FROM aspnet_Users where MobileAlias=@MobileAlias");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0001EA00 File Offset: 0x0001DA00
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

		// Token: 0x06000198 RID: 408 RVA: 0x0001EB20 File Offset: 0x0001DB20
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

		// Token: 0x06000199 RID: 409 RVA: 0x0001EC5C File Offset: 0x0001DC5C
		public bool Delete(Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			DbHelperSQL.RunProcedure("UP_aspnet_Users_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0001ECC0 File Offset: 0x0001DCC0
		public bool Delete(string AppName, Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num2 = DbHelperSQL.RunProcedure("UP_aspnet_Users_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num2 > 0;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0001ED28 File Offset: 0x0001DD28
		public bool DeleteFamily(Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num2 = DbHelperSQL.RunProcedure("UP_JC_Family_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num2 > 0;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0001ED90 File Offset: 0x0001DD90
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
			int num2 = DbHelperSQL.RunProcedure("UP_JC_Family_DeleteByStudent", array, out num, DbHelperSQL.CommonConnection);
			return num2 > 0;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0001EE18 File Offset: 0x0001DE18
		public bool DeleteStudent(Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num2 = DbHelperSQL.RunProcedure("UP_JC_Student_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num2 > 0;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0001EE80 File Offset: 0x0001DE80
		public bool DeleteTeacher(Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num2 = DbHelperSQL.RunProcedure("UP_JC_Teacher_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num2 > 0;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0001EEE8 File Offset: 0x0001DEE8
		public bool DeleteList(string UserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_Users ");
			stringBuilder.Append(" where UserId in (" + UserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0001EF48 File Offset: 0x0001DF48
		public aspnet_Users GetModel(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			aspnet_Users aspnet_Users = new aspnet_Users();
			DataSet dataSet = DbHelperSQL.RunProcedure("aspnet_Users_GetModel", array, "ds", DbHelperSQL.CommonConnection);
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

		// Token: 0x060001A1 RID: 417 RVA: 0x0001F264 File Offset: 0x0001E264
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

		// Token: 0x060001A2 RID: 418 RVA: 0x0001F2D0 File Offset: 0x0001E2D0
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

		// Token: 0x060001A3 RID: 419 RVA: 0x0001F380 File Offset: 0x0001E380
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

		// Token: 0x060001A4 RID: 420 RVA: 0x0001F4A0 File Offset: 0x0001E4A0
		public int GetListCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT count(*) from aspnet_Users");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return int.Parse(DbHelperSQL.GetSingle(stringBuilder.ToString(), DbHelperSQL.CommonConnection).ToString());
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0001F50C File Offset: 0x0001E50C
		public bool ResetPassword(string username, string newpassword)
		{
			MembershipUser user = Membership.GetUser(username);
			string oldPassword = user.ResetPassword();
			return user.ChangePassword(oldPassword, newpassword);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0001F542 File Offset: 0x0001E542
		public void ExecuteSqlstr(string sql)
		{
			DbHelperSQL.ExecuteSql(sql, null);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0001F550 File Offset: 0x0001E550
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

		// Token: 0x060001A8 RID: 424 RVA: 0x0001F5F0 File Offset: 0x0001E5F0
		public string GetUserNameByAliasAccount(string AliasAccount)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AliasAccount", SqlDbType.NVarChar, 50)
			};
			array[0].Value = AliasAccount;
			stringBuilder.Append("select UserName FROM aspnet_Users where UserId in (select UserId from aspnet_Membership where AliasAccount=@AliasAccount)");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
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

		// Token: 0x060001A9 RID: 425 RVA: 0x0001F6A0 File Offset: 0x0001E6A0
		public string GetUserNameByIdCardNo(string IdCardNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = IdCardNo;
			stringBuilder.Append("select UserName FROM aspnet_Users where UserId in (select UserId from aspnet_Membership where IDCardNo=@IDCardNo) ");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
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

		// Token: 0x060001AA RID: 426 RVA: 0x0001F750 File Offset: 0x0001E750
		public string GetUserNameByMobilePhone(string MobilePhone)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50)
			};
			array[0].Value = MobilePhone;
			stringBuilder.Append("select UserName FROM aspnet_Users where UserId in (select UserId from aspnet_Membership where MobilePhone=@MobilePhone)");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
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

		// Token: 0x060001AB RID: 427 RVA: 0x0001F800 File Offset: 0x0001E800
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

		// Token: 0x060001AC RID: 428 RVA: 0x0001F8F8 File Offset: 0x0001E8F8
		public DataSet GetTelphoneByUserName(string username)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = username;
			return DbHelperSQL.RunProcedure("UP_GetTelPhoneByUserName", array, "ds", null);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0001F944 File Offset: 0x0001E944
		public string GetUserId(string userName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = userName;
			stringBuilder.Append("select UserId FROM aspnet_Users where UserName=@UserName");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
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

		// Token: 0x060001AE RID: 430 RVA: 0x0001F9F4 File Offset: 0x0001E9F4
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

		// Token: 0x060001AF RID: 431 RVA: 0x0001FA80 File Offset: 0x0001EA80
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
			return DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0001FAF0 File Offset: 0x0001EAF0
		public DataSet GetList(int columnId)
		{
			string sqlstring = "select a.*,b.MobilePhone,b.ColumnID from aspnet_Users a left join aspnet_Membership b on a.UserId=b.UserId where b.ColumnID=@ColumnID";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0001FB40 File Offset: 0x0001EB40
		public string GetUserName(Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			stringBuilder.Append("select UserName FROM aspnet_Users where UserId=@UserId");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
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

		// Token: 0x060001B2 RID: 434 RVA: 0x0001FBF4 File Offset: 0x0001EBF4
		public bool ExistsByUserName(string userName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = userName;
			stringBuilder.Append("select count(0) FROM aspnet_Users where UserName=@UserName");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}
	}
}
