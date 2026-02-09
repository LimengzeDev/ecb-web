using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200000A RID: 10
	public class aspnet_RolesAuthority_m
	{
		// Token: 0x06000093 RID: 147 RVA: 0x0000393C File Offset: 0x0000293C
		public bool Exists(Guid AppId, Guid RoleId)
		{
			return this.dal.Exists(AppId, RoleId);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000395C File Offset: 0x0000295C
		public bool Add(aspnet_RolesAuthority_m model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000397C File Offset: 0x0000297C
		public bool Update(aspnet_RolesAuthority_m model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000399C File Offset: 0x0000299C
		public bool Delete(Guid AppId, Guid RoleId, int ColumnId)
		{
			return this.dal.Delete(AppId, RoleId, ColumnId);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000039BC File Offset: 0x000029BC
		public bool DeleteList(Guid AppId, string RoleIdlist)
		{
			return this.dal.DeleteList(AppId, PageValidate.SafeLongFilter(RoleIdlist, 0L, ','));
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000039E4 File Offset: 0x000029E4
		public aspnet_RolesAuthority_m GetModel(Guid AppId, Guid RoleId, int ColumnId)
		{
			return this.dal.GetModel(AppId, RoleId, ColumnId);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00003A04 File Offset: 0x00002A04
		public aspnet_RolesAuthority_m GetModelByCache(Guid AppId, Guid RoleId, int ColumnId)
		{
			string cacheKey = "aspnet_RolesAuthority_mModel-" + RoleId;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(AppId, RoleId, ColumnId);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						YunEdu.Common.DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (aspnet_RolesAuthority_m)obj;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00003AA0 File Offset: 0x00002AA0
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00003AC0 File Offset: 0x00002AC0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003AE0 File Offset: 0x00002AE0
		public List<aspnet_RolesAuthority_m> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00003B14 File Offset: 0x00002B14
		public List<aspnet_RolesAuthority_m> DataTableToList(DataTable dt)
		{
			List<aspnet_RolesAuthority_m> list = new List<aspnet_RolesAuthority_m>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					aspnet_RolesAuthority_m aspnet_RolesAuthority_m = this.dal.DataRowToModel(dt.Rows[i]);
					if (aspnet_RolesAuthority_m != null)
					{
						list.Add(aspnet_RolesAuthority_m);
					}
				}
			}
			return list;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00003B8C File Offset: 0x00002B8C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00003BAC File Offset: 0x00002BAC
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00003BCC File Offset: 0x00002BCC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00003BF0 File Offset: 0x00002BF0
		public string GetRoleAuthorityByUser(Guid AppId, Guid userId, string ColumnPath)
		{
			return this.dal.GetRoleAuthorityByUser(AppId, userId, ColumnPath);
		}

		// Token: 0x04000009 RID: 9
		private readonly Iaspnet_RolesAuthority_m dal = DataAccess.Createaspnet_RolesAuthority_m();
	}
}
