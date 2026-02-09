using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200007B RID: 123
	public class aspnet_Roles
	{
		// Token: 0x06000819 RID: 2073 RVA: 0x0001E558 File Offset: 0x0001D558
		public bool Exists(Guid RoleId)
		{
			return this.dal.Exists(RoleId);
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0001E578 File Offset: 0x0001D578
		public bool Exists(Guid AppId, string RoleName)
		{
			return this.dal.Exists(AppId, RoleName);
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x0001E598 File Offset: 0x0001D598
		public bool Exists(Guid AppId, string RoleName, int ColumnId)
		{
			return this.dal.Exists(AppId, RoleName, ColumnId);
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x0001E5B8 File Offset: 0x0001D5B8
		public bool Exists(string RoleName, int ColumnId)
		{
			return this.dal.Exists(RoleName, ColumnId);
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x0001E5D8 File Offset: 0x0001D5D8
		public bool Add(YunEdu.Model.aspnet_Roles model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0001E5F8 File Offset: 0x0001D5F8
		public bool Update(YunEdu.Model.aspnet_Roles model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0001E618 File Offset: 0x0001D618
		public bool Delete(Guid AppId, Guid RoleId, int ColumnId)
		{
			return this.dal.Delete(RoleId, ColumnId);
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0001E638 File Offset: 0x0001D638
		public bool Delete(Guid RoleId, int ColumnId)
		{
			return this.dal.Delete(RoleId, ColumnId);
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0001E658 File Offset: 0x0001D658
		public bool DeleteList(string RoleIdlist)
		{
			return this.dal.DeleteList(RoleIdlist);
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0001E678 File Offset: 0x0001D678
		public YunEdu.Model.aspnet_Roles GetModel(Guid RoleId, int ColumnId)
		{
			return this.dal.GetModel(RoleId, ColumnId);
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0001E698 File Offset: 0x0001D698
		public YunEdu.Model.aspnet_Roles GetModel(string RoleName, int ColumnId)
		{
			return this.dal.GetModel(RoleName, ColumnId);
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0001E6B8 File Offset: 0x0001D6B8
		public YunEdu.Model.aspnet_Roles GetModel(Guid ApplicationId, string RoleName, int ColumnId)
		{
			return this.dal.GetModel(RoleName, ColumnId);
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0001E6D8 File Offset: 0x0001D6D8
		public YunEdu.Model.aspnet_Roles GetModelByCache(Guid RoleId, int ColumnId)
		{
			string cacheKey = "aspnet_RolesModel-" + RoleId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(RoleId, ColumnId);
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
			return (YunEdu.Model.aspnet_Roles)obj;
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0001E774 File Offset: 0x0001D774
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0001E794 File Offset: 0x0001D794
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0001E7B4 File Offset: 0x0001D7B4
		public DataSet GetRoleList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetRoleList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x0001E7D4 File Offset: 0x0001D7D4
		public List<YunEdu.Model.aspnet_Roles> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0001E808 File Offset: 0x0001D808
		public List<YunEdu.Model.aspnet_Roles> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_Roles> list = new List<YunEdu.Model.aspnet_Roles>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_Roles aspnet_Roles = new YunEdu.Model.aspnet_Roles();
					if (dt.Rows[i]["ApplicationId"].ToString() != "")
					{
						aspnet_Roles.ApplicationId = new Guid(dt.Rows[i]["ApplicationId"].ToString());
					}
					if (dt.Rows[i]["RoleId"].ToString() != "")
					{
						aspnet_Roles.RoleId = new Guid(dt.Rows[i]["RoleId"].ToString());
					}
					aspnet_Roles.RoleName = dt.Rows[i]["RoleName"].ToString();
					aspnet_Roles.LoweredRoleName = dt.Rows[i]["LoweredRoleName"].ToString();
					aspnet_Roles.Description = dt.Rows[i]["Description"].ToString();
					list.Add(aspnet_Roles);
				}
			}
			return list;
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0001E980 File Offset: 0x0001D980
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0001E9A0 File Offset: 0x0001D9A0
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x0001E9C0 File Offset: 0x0001D9C0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0001E9E4 File Offset: 0x0001D9E4
		public DataSet GetAllRoles(string ApplicationName)
		{
			return this.dal.GetAllRoles(ApplicationName);
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0001EA04 File Offset: 0x0001DA04
		public bool CreateRole(string ApplicationName, string RoleName, string Description)
		{
			return this.dal.CreateRole(ApplicationName, RoleName, Description);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0001EA24 File Offset: 0x0001DA24
		public string GetRoleLevel(string[] RoleNames)
		{
			return this.dal.GetRoleLevel(RoleNames);
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0001EA44 File Offset: 0x0001DA44
		public string GetRoleLevel(Guid AppId, Guid UserId)
		{
			return this.dal.GetRoleLevel(AppId, UserId);
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0001EA64 File Offset: 0x0001DA64
		public string GetRoleLevel(Guid UserId)
		{
			return this.dal.GetRoleLevel(UserId);
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0001EA84 File Offset: 0x0001DA84
		public bool GetUserIsUnder(Guid u_UserId, string o_ColumnPath, Guid o_UserId)
		{
			return this.dal.GetUserIsUnder(u_UserId, o_ColumnPath, o_UserId);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0001EAA4 File Offset: 0x0001DAA4
		public string GetRoleDesciption(Guid AppId, Guid UserId)
		{
			return this.dal.GetRoleDesciption(UserId);
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0001EAC4 File Offset: 0x0001DAC4
		public string GetRoleDesciption(Guid UserId)
		{
			return this.dal.GetRoleDesciption(UserId);
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0001EAE4 File Offset: 0x0001DAE4
		public string GetRoleDesciptionByUserId(string UserId)
		{
			return this.dal.GetRoleDesciptionByUserId(UserId);
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0001EB04 File Offset: 0x0001DB04
		public bool IsAreaRange(string RoleName, string RoleColumnId, string UserColumnPath)
		{
			return this.dal.IsAreaRange(RoleName, RoleColumnId, UserColumnPath);
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x0001EB24 File Offset: 0x0001DB24
		public bool CreateRoleBatch(aspnet_RolesAuthority model, string RoleName, string RoleDescription, bool IsSub)
		{
			return this.dal.CreateRoleBatch(model, RoleName, RoleDescription, IsSub);
		}

		// Token: 0x0400007A RID: 122
		private readonly YunEdu.DAL.aspnet_Roles dal = new YunEdu.DAL.aspnet_Roles();
	}
}
