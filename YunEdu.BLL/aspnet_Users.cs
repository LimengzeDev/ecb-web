using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Security;
using System.Web.UI.WebControls;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200007D RID: 125
	public class aspnet_Users
	{
		// Token: 0x06000846 RID: 2118 RVA: 0x0001EE78 File Offset: 0x0001DE78
		public bool Exists(Guid UserId)
		{
			return this.dal.Exists(UserId);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x0001EE98 File Offset: 0x0001DE98
		public bool Exists(Guid UserId, string MobileAlias)
		{
			return this.dal.Exists(UserId, MobileAlias);
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x0001EEB8 File Offset: 0x0001DEB8
		public bool Exists(string MobileAlias)
		{
			return this.dal.Exists(MobileAlias);
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x0001EED6 File Offset: 0x0001DED6
		public void Add(YunEdu.Model.aspnet_Users model)
		{
			this.dal.Add(model);
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x0001EEE8 File Offset: 0x0001DEE8
		public bool Update(YunEdu.Model.aspnet_Users model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x0001EF08 File Offset: 0x0001DF08
		public bool Delete(Guid UserId)
		{
			return this.dal.Delete(UserId);
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x0001EF28 File Offset: 0x0001DF28
		public bool Delete(string AppName, Guid UserId)
		{
			return this.dal.Delete(UserId);
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x0001EF48 File Offset: 0x0001DF48
		public bool DeleteFamily(Guid FamilyId, Guid StudentId)
		{
			return this.dal.DeleteFamily(FamilyId, StudentId);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x0001EF68 File Offset: 0x0001DF68
		public bool DeleteFamily(Guid UserId)
		{
			return this.dal.DeleteFamily(UserId);
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x0001EF88 File Offset: 0x0001DF88
		public bool DeleteStudent(Guid UserId)
		{
			return this.dal.DeleteStudent(UserId);
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x0001EFA8 File Offset: 0x0001DFA8
		public bool DeleteTeacher(Guid UserId)
		{
			return this.dal.DeleteTeacher(UserId);
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x0001EFC8 File Offset: 0x0001DFC8
		public bool DeleteList(string UserIdlist)
		{
			return this.dal.DeleteList(UserIdlist);
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x0001EFE8 File Offset: 0x0001DFE8
		public YunEdu.Model.aspnet_Users GetModel(Guid UserId)
		{
			return this.dal.GetModel(UserId);
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x0001F008 File Offset: 0x0001E008
		public YunEdu.Model.aspnet_Users GetModelByCache(Guid UserId)
		{
			string cacheKey = "aspnet_UsersModel-" + UserId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(UserId);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (YunEdu.Model.aspnet_Users)obj;
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x0001F0A4 File Offset: 0x0001E0A4
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x0001F0C4 File Offset: 0x0001E0C4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x0001F0E4 File Offset: 0x0001E0E4
		public List<YunEdu.Model.aspnet_Users> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0001F118 File Offset: 0x0001E118
		public List<YunEdu.Model.aspnet_Users> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_Users> list = new List<YunEdu.Model.aspnet_Users>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_Users aspnet_Users = new YunEdu.Model.aspnet_Users();
					if (dt.Rows[i]["ApplicationId"].ToString() != "")
					{
						aspnet_Users.ApplicationId = new Guid(dt.Rows[i]["ApplicationId"].ToString());
					}
					if (dt.Rows[i]["UserId"].ToString() != "")
					{
						aspnet_Users.UserId = new Guid(dt.Rows[i]["UserId"].ToString());
					}
					aspnet_Users.UserName = dt.Rows[i]["UserName"].ToString();
					aspnet_Users.LoweredUserName = dt.Rows[i]["LoweredUserName"].ToString();
					aspnet_Users.MobileAlias = dt.Rows[i]["MobileAlias"].ToString();
					if (dt.Rows[i]["IsAnonymous"].ToString() != "")
					{
						if (dt.Rows[i]["IsAnonymous"].ToString() == "1" || dt.Rows[i]["IsAnonymous"].ToString().ToLower() == "true")
						{
							aspnet_Users.IsAnonymous = true;
						}
						else
						{
							aspnet_Users.IsAnonymous = false;
						}
					}
					if (dt.Rows[i]["LastActivityDate"].ToString() != "")
					{
						aspnet_Users.LastActivityDate = DateTime.Parse(dt.Rows[i]["LastActivityDate"].ToString());
					}
					list.Add(aspnet_Users);
				}
			}
			return list;
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x0001F388 File Offset: 0x0001E388
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x0001F3A8 File Offset: 0x0001E3A8
		public int GetListCount(string strWhere)
		{
			return this.dal.GetListCount(DataSecurity.FilterSqlKeyword(strWhere));
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x0001F3CC File Offset: 0x0001E3CC
		public DataSet GetList(string tblName, string pkFieldName, int PageSize, int PageIndex, string strWhere, bool orderType, string orderConditon)
		{
			return this.dal.GetList(tblName, pkFieldName, PageSize, PageIndex, DataSecurity.FilterSqlKeyword(strWhere), orderType, orderConditon);
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x0001F3FC File Offset: 0x0001E3FC
		public string GetUserId(string userName, string password)
		{
			string result;
			if (Membership.ValidateUser(userName, password))
			{
				MembershipUser user = Membership.GetUser(userName);
				if (user != null)
				{
					result = user.ProviderUserKey.ToString();
				}
				else
				{
					result = "00000000-0000-0000-0000-000000000000";
				}
			}
			else
			{
				result = "00000000-0000-0000-0000-000000000000";
			}
			return result;
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x0001F448 File Offset: 0x0001E448
		public void BindDropDownList(DropDownList desDropdownlist, bool ShowAll, string selectValue, string strwhere)
		{
			desDropdownlist.Items.Clear();
			desDropdownlist.DataSource = this.dal.GetList(DataSecurity.FilterSqlKeyword(strwhere));
			desDropdownlist.DataTextField = "UserName";
			desDropdownlist.DataValueField = "UserId";
			desDropdownlist.DataBind();
			if (!selectValue.Equals(""))
			{
				desDropdownlist.SelectedValue = selectValue;
			}
			if (ShowAll)
			{
				ListItem listItem = new ListItem();
				listItem.Text = "--选择用户--";
				listItem.Value = "0";
				desDropdownlist.Items.Insert(0, listItem);
			}
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x0001F4EC File Offset: 0x0001E4EC
		public bool ResetPassword(string username, string newpassword)
		{
			return this.dal.ResetPassword(username, newpassword);
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x0001F50B File Offset: 0x0001E50B
		public void ExecuteSqlstr(string sql)
		{
			this.dal.ExecuteSqlstr(sql);
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0001F51C File Offset: 0x0001E51C
		public string GetCName(Guid UserId)
		{
			return this.dal.GetCName(UserId);
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x0001F53C File Offset: 0x0001E53C
		public string GetUserNameByAliasAccount(string AliasAccount)
		{
			return this.dal.GetUserNameByAliasAccount(AliasAccount);
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0001F55C File Offset: 0x0001E55C
		public string GetUserNameByIdCardNo(string IdCardNo)
		{
			return this.dal.GetUserNameByIdCardNo(IdCardNo);
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x0001F57C File Offset: 0x0001E57C
		public string GetUserNameByMobilePhone(string MobilePhone)
		{
			return this.dal.GetUserNameByMobilePhone(MobilePhone);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0001F59C File Offset: 0x0001E59C
		public DataSet GetListByPage(string pkFieldName, int PageSize, int PageIndex, out string PageCount, string strWhere, string orderConditon, string columnPath)
		{
			return this.dal.GetListByPage(pkFieldName, PageSize, PageIndex, out PageCount, strWhere, orderConditon, columnPath);
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x0001F5C4 File Offset: 0x0001E5C4
		public DataSet GetTelphoneByUserName(string username)
		{
			return this.dal.GetTelphoneByUserName(username);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x0001F5E4 File Offset: 0x0001E5E4
		public string GetUserId(string userName)
		{
			return this.dal.GetUserId(userName);
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x0001F604 File Offset: 0x0001E604
		public DataSet GetList(Guid applicationId, int columnId, string roleName)
		{
			return this.dal.GetList(applicationId, columnId, roleName);
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0001F624 File Offset: 0x0001E624
		public DataSet GetList(int columnId, Guid roleId)
		{
			return this.dal.GetList(columnId, roleId);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0001F644 File Offset: 0x0001E644
		public DataSet GetList(int columnId)
		{
			return this.dal.GetList(columnId);
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x0001F664 File Offset: 0x0001E664
		public string GetUserName(Guid UserId)
		{
			return this.dal.GetUserName(UserId);
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0001F684 File Offset: 0x0001E684
		public bool ExistsByUserName(string userName)
		{
			return this.dal.ExistsByUserName(userName);
		}

		// Token: 0x0400007C RID: 124
		private readonly YunEdu.DAL.aspnet_Users dal = new YunEdu.DAL.aspnet_Users();
	}
}
