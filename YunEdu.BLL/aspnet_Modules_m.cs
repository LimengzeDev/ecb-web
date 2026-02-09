using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000007 RID: 7
	public class aspnet_Modules_m
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00002F3C File Offset: 0x00001F3C
		public bool Exists(Guid AppId, string ModuleId)
		{
			return this.dal.Exists(AppId, ModuleId);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002F5C File Offset: 0x00001F5C
		public bool Add(aspnet_Modules_m model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002F7C File Offset: 0x00001F7C
		public bool Update(aspnet_Modules_m model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002F9C File Offset: 0x00001F9C
		public bool Delete(Guid AppId, string ModuleId)
		{
			return this.dal.Delete(AppId, ModuleId);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002FBC File Offset: 0x00001FBC
		public bool DeleteList(Guid AppId, string ModuleIdlist)
		{
			return this.dal.DeleteList(AppId, PageValidate.SafeLongFilter(ModuleIdlist, 0L, ','));
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002FE4 File Offset: 0x00001FE4
		public aspnet_Modules_m GetModel(Guid AppId, string ModuleId)
		{
			return this.dal.GetModel(AppId, ModuleId);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003004 File Offset: 0x00002004
		public aspnet_Modules_m GetModelByCache(Guid AppId, string ModuleId)
		{
			string cacheKey = "aspnet_Modules_mModel-" + ModuleId;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(AppId, ModuleId);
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
			return (aspnet_Modules_m)obj;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000309C File Offset: 0x0000209C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000030BC File Offset: 0x000020BC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000030DC File Offset: 0x000020DC
		public List<aspnet_Modules_m> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003110 File Offset: 0x00002110
		public List<aspnet_Modules_m> DataTableToList(DataTable dt)
		{
			List<aspnet_Modules_m> list = new List<aspnet_Modules_m>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					aspnet_Modules_m aspnet_Modules_m = this.dal.DataRowToModel(dt.Rows[i]);
					if (aspnet_Modules_m != null)
					{
						list.Add(aspnet_Modules_m);
					}
				}
			}
			return list;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003188 File Offset: 0x00002188
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000031A8 File Offset: 0x000021A8
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000031C8 File Offset: 0x000021C8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000031EC File Offset: 0x000021EC
		public DataSet GetModuleTree(string strWhere)
		{
			return this.dal.GetModuleTree(strWhere);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000320A File Offset: 0x0000220A
		public void MoveUp(Guid AppId, string ModuleId)
		{
			this.dal.MoveUp(AppId, ModuleId);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000321B File Offset: 0x0000221B
		public void MoveDown(Guid AppId, string ModuleId)
		{
			this.dal.MoveDown(AppId, ModuleId);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000322C File Offset: 0x0000222C
		public string GetMaxModuleId(Guid AppId, string parentModuleId)
		{
			return this.dal.GetMaxModuleId(AppId, parentModuleId);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000324C File Offset: 0x0000224C
		public bool IsHasChild(Guid AppId, string parentModuleId)
		{
			return this.dal.IsHasChild(AppId, parentModuleId);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000326C File Offset: 0x0000226C
		public DataSet GetModule(string roleName, int columnId, string strWhere)
		{
			return this.dal.GetModule(roleName, columnId, strWhere);
		}

		// Token: 0x04000006 RID: 6
		private readonly Iaspnet_Modules_m dal = DataAccess.Createaspnet_Modules_m();
	}
}
