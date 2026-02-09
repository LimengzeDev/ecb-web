using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000009 RID: 9
	public class aspnet_RolesAuthorityDefault
	{
		// Token: 0x06000082 RID: 130 RVA: 0x00003634 File Offset: 0x00002634
		public bool Exists(Guid RoleId)
		{
			return this.dal.Exists(RoleId);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003654 File Offset: 0x00002654
		public bool Exists(string RoleName, int _roleDepth)
		{
			return this.dal.Exists(RoleName, _roleDepth);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003674 File Offset: 0x00002674
		public bool Add(YunEdu.Model.aspnet_RolesAuthorityDefault model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003694 File Offset: 0x00002694
		public bool Update(YunEdu.Model.aspnet_RolesAuthorityDefault model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000036B4 File Offset: 0x000026B4
		public bool Delete(Guid RoleId)
		{
			return this.dal.Delete(RoleId);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000036D4 File Offset: 0x000026D4
		public bool DeleteList(string RoleIdlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(RoleIdlist, 0L, ','));
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000036FC File Offset: 0x000026FC
		public YunEdu.Model.aspnet_RolesAuthorityDefault GetModel(Guid RoleId)
		{
			return this.dal.GetModel(RoleId);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000371C File Offset: 0x0000271C
		public YunEdu.Model.aspnet_RolesAuthorityDefault GetModelByCache(Guid RoleId)
		{
			string cacheKey = "aspnet_RolesAuthorityDefaultModel-" + RoleId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(RoleId);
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
			return (YunEdu.Model.aspnet_RolesAuthorityDefault)obj;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000037B8 File Offset: 0x000027B8
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000037D8 File Offset: 0x000027D8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000037F8 File Offset: 0x000027F8
		public List<YunEdu.Model.aspnet_RolesAuthorityDefault> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000382C File Offset: 0x0000282C
		public List<YunEdu.Model.aspnet_RolesAuthorityDefault> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_RolesAuthorityDefault> list = new List<YunEdu.Model.aspnet_RolesAuthorityDefault>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_RolesAuthorityDefault aspnet_RolesAuthorityDefault = this.dal.DataRowToModel(dt.Rows[i]);
					if (aspnet_RolesAuthorityDefault != null)
					{
						list.Add(aspnet_RolesAuthorityDefault);
					}
				}
			}
			return list;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000038A4 File Offset: 0x000028A4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000038C4 File Offset: 0x000028C4
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000038E4 File Offset: 0x000028E4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00003908 File Offset: 0x00002908
		public bool CreateSysDefaultRole(Guid AppId)
		{
			return this.dal.CreateSysDefaultRole(AppId);
		}

		// Token: 0x04000008 RID: 8
		private readonly YunEdu.DAL.aspnet_RolesAuthorityDefault dal = new YunEdu.DAL.aspnet_RolesAuthorityDefault();
	}
}
