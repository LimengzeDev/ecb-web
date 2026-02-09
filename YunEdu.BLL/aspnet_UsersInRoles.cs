using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200007E RID: 126
	public class aspnet_UsersInRoles
	{
		// Token: 0x0600086C RID: 2156 RVA: 0x0001F6B8 File Offset: 0x0001E6B8
		public bool Exists(Guid UserId, string RoleName, int ColumnId)
		{
			return this.dal.Exists(UserId, RoleName, ColumnId);
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0001F6D8 File Offset: 0x0001E6D8
		public bool Exists(Guid UserId, Guid RoleId, int ColumnID)
		{
			return this.dal.Exists(UserId, RoleId, ColumnID);
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0001F6F8 File Offset: 0x0001E6F8
		public bool Add(YunEdu.Model.aspnet_UsersInRoles model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0001F718 File Offset: 0x0001E718
		public bool Update(YunEdu.Model.aspnet_UsersInRoles model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x0001F738 File Offset: 0x0001E738
		public bool Delete(Guid RoleId, int ColumnID)
		{
			return this.dal.Delete(RoleId, ColumnID);
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x0001F758 File Offset: 0x0001E758
		public bool Delete(Guid UserId, Guid RoleId, int ColumnID)
		{
			return this.dal.Delete(UserId, RoleId, ColumnID);
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x0001F778 File Offset: 0x0001E778
		public bool Delete(Guid UserId, string RoleName, int ColumnID)
		{
			return this.dal.Delete(UserId, RoleName, ColumnID);
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x0001F798 File Offset: 0x0001E798
		public YunEdu.Model.aspnet_UsersInRoles GetModel(Guid UserId, Guid RoleId, int ColumnID)
		{
			return this.dal.GetModel(UserId, RoleId, ColumnID);
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0001F7B8 File Offset: 0x0001E7B8
		public YunEdu.Model.aspnet_UsersInRoles GetModelByCache(Guid UserId, Guid RoleId, int ColumnID)
		{
			string cacheKey = string.Concat(new object[]
			{
				"aspnet_UsersInRolesModel-",
				UserId,
				RoleId,
				ColumnID
			});
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(UserId, RoleId, ColumnID);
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
			return (YunEdu.Model.aspnet_UsersInRoles)obj;
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0001F87C File Offset: 0x0001E87C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0001F89C File Offset: 0x0001E89C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x0001F8BC File Offset: 0x0001E8BC
		public List<YunEdu.Model.aspnet_UsersInRoles> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0001F8F0 File Offset: 0x0001E8F0
		public List<YunEdu.Model.aspnet_UsersInRoles> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_UsersInRoles> list = new List<YunEdu.Model.aspnet_UsersInRoles>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_UsersInRoles aspnet_UsersInRoles = this.dal.DataRowToModel(dt.Rows[i]);
					if (aspnet_UsersInRoles != null)
					{
						list.Add(aspnet_UsersInRoles);
					}
				}
			}
			return list;
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0001F968 File Offset: 0x0001E968
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0001F988 File Offset: 0x0001E988
		public bool DeleteSchoolRoles(Guid UserId, int ColumnID)
		{
			return this.dal.DeleteSchoolRoles(UserId, ColumnID);
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0001F9A8 File Offset: 0x0001E9A8
		public bool AddUserToRole(string RoleName, int ColumnId, Guid UserId)
		{
			return this.dal.AddUserToRole(RoleName, ColumnId, UserId);
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0001F9C8 File Offset: 0x0001E9C8
		public bool RemoveUserFromRole(string RoleName, int ColumnId, Guid UserId)
		{
			return this.dal.RemoveUserFromRole(RoleName, ColumnId, UserId);
		}

		// Token: 0x0400007D RID: 125
		private readonly YunEdu.DAL.aspnet_UsersInRoles dal = new YunEdu.DAL.aspnet_UsersInRoles();
	}
}
