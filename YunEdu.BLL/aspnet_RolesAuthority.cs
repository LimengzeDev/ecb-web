using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000008 RID: 8
	public class aspnet_RolesAuthority
	{
		// Token: 0x0600006D RID: 109 RVA: 0x000032A4 File Offset: 0x000022A4
		public bool Exists(Guid AppId, Guid RoleId)
		{
			return this.dal.Exists(AppId, RoleId);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000032C4 File Offset: 0x000022C4
		public bool Add(aspnet_RolesAuthority model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000032E4 File Offset: 0x000022E4
		public bool Update(aspnet_RolesAuthority model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003304 File Offset: 0x00002304
		public bool Delete(Guid AppId, Guid RoleId, int ColumnId)
		{
			return this.dal.Delete(AppId, RoleId, ColumnId);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003324 File Offset: 0x00002324
		public bool Delete(Guid RoleId, int ColumnId)
		{
			return this.dal.Delete(RoleId, ColumnId);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003344 File Offset: 0x00002344
		public bool DeleteList(Guid AppId, string RoleIdlist)
		{
			return this.dal.DeleteList(AppId, PageValidate.SafeLongFilter(RoleIdlist, 0L, ','));
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000336C File Offset: 0x0000236C
		public aspnet_RolesAuthority GetModel(Guid AppId, Guid RoleId, int ColumnId)
		{
			return this.dal.GetModel(AppId, RoleId, ColumnId);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000338C File Offset: 0x0000238C
		public aspnet_RolesAuthority GetModel(Guid RoleId, int ColumnId)
		{
			return this.dal.GetModel(RoleId, ColumnId);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000033AC File Offset: 0x000023AC
		public aspnet_RolesAuthority GetModelByCache(Guid AppId, Guid RoleId, int ColumnId)
		{
			string cacheKey = "aspnet_RolesAuthorityModel-" + RoleId;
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
			return (aspnet_RolesAuthority)obj;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003448 File Offset: 0x00002448
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003468 File Offset: 0x00002468
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003488 File Offset: 0x00002488
		public List<aspnet_RolesAuthority> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000034BC File Offset: 0x000024BC
		public List<aspnet_RolesAuthority> DataTableToList(DataTable dt)
		{
			List<aspnet_RolesAuthority> list = new List<aspnet_RolesAuthority>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					aspnet_RolesAuthority aspnet_RolesAuthority = this.dal.DataRowToModel(dt.Rows[i]);
					if (aspnet_RolesAuthority != null)
					{
						list.Add(aspnet_RolesAuthority);
					}
				}
			}
			return list;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003534 File Offset: 0x00002534
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003554 File Offset: 0x00002554
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003574 File Offset: 0x00002574
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003598 File Offset: 0x00002598
		public string GetRoleAuthorityByUser(Guid AppId, Guid userId, string ColumnPath)
		{
			return this.dal.GetRoleAuthorityByUser(AppId, userId, ColumnPath);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000035B8 File Offset: 0x000025B8
		public string GetRoleAuthorityByUser(Guid userId, string ColumnPath, int type)
		{
			return this.dal.GetRoleAuthorityByUser(userId, ColumnPath, type);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000035D8 File Offset: 0x000025D8
		public string GetRoleWellcomeByUser(Guid AppId, Guid userId, string ColumnPath, CodeTable.ModuleType ModuleType)
		{
			return this.dal.GetRoleWellcomeByUser(AppId, userId, ColumnPath, ModuleType);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000035FC File Offset: 0x000025FC
		public string GetRoleWellcomeByUser(Guid userId, string ColumnPath, CodeTable.ModuleType ModuleType)
		{
			return this.dal.GetRoleWellcomeByUser(userId, ColumnPath, ModuleType);
		}

		// Token: 0x04000007 RID: 7
		private readonly Iaspnet_RolesAuthority dal = DataAccess.Createaspnet_RolesAuthority();
	}
}
