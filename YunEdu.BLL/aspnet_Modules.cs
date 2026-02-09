using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000006 RID: 6
	public class aspnet_Modules
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00002B10 File Offset: 0x00001B10
		public bool Exists(Guid AppId, string ModuleId, int ColumnId, int ModuleType)
		{
			return this.dal.Exists(AppId, ModuleId, ColumnId, ModuleType);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002B34 File Offset: 0x00001B34
		public bool Add(aspnet_Modules model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002B54 File Offset: 0x00001B54
		public bool Update(aspnet_Modules model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002B74 File Offset: 0x00001B74
		public bool Delete(Guid AppId, string ModuleId, int ColumnId, int ModuleType)
		{
			return this.dal.Delete(AppId, ModuleId, ColumnId, ModuleType);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002B98 File Offset: 0x00001B98
		public bool DeleteList(Guid AppId, string ModuleIdlist, int ColumnId, int ModuleType)
		{
			return this.dal.DeleteList(AppId, PageValidate.SafeLongFilter(ModuleIdlist, 0L, ','), ColumnId, ModuleType);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002BC4 File Offset: 0x00001BC4
		public aspnet_Modules GetModel(Guid AppId, string ModuleId, int ColumnId, int ModuleType)
		{
			return this.dal.GetModel(AppId, ModuleId, ColumnId, ModuleType);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002BE8 File Offset: 0x00001BE8
		public aspnet_Modules GetModel(Guid AppId, string ModuleId)
		{
			return this.dal.GetModel(AppId, ModuleId);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002C08 File Offset: 0x00001C08
		public aspnet_Modules GetModelByCache(Guid AppId, string ModuleId, int ColumnId, int ModuleType)
		{
			string cacheKey = "aspnet_ModulesModel-" + ModuleId;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(AppId, ModuleId, ColumnId, ModuleType);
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
			return (aspnet_Modules)obj;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002CA4 File Offset: 0x00001CA4
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002CC4 File Offset: 0x00001CC4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002CE4 File Offset: 0x00001CE4
		public DataSet GetListNew(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetListNew(Top, strWhere, filedOrder);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002D04 File Offset: 0x00001D04
		public List<aspnet_Modules> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002D38 File Offset: 0x00001D38
		public List<aspnet_Modules> DataTableToList(DataTable dt)
		{
			List<aspnet_Modules> list = new List<aspnet_Modules>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					aspnet_Modules aspnet_Modules = this.dal.DataRowToModel(dt.Rows[i]);
					if (aspnet_Modules != null)
					{
						list.Add(aspnet_Modules);
					}
				}
			}
			return list;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002DB0 File Offset: 0x00001DB0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002DD0 File Offset: 0x00001DD0
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002DF0 File Offset: 0x00001DF0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002E14 File Offset: 0x00001E14
		public DataSet GetModuleTree(string strWhere, int Top = 0)
		{
			return this.dal.GetModuleTree(strWhere, Top);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002E34 File Offset: 0x00001E34
		public DataSet GetModuleTreeNew(string strWhere, int Top = 0)
		{
			return this.dal.GetModuleTreeNew(strWhere, Top);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002E53 File Offset: 0x00001E53
		public void MoveUp(Guid AppId, string ModuleId, int ColumnId, int ModuleType)
		{
			this.dal.MoveUp(AppId, ModuleId, ColumnId, ModuleType);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002E67 File Offset: 0x00001E67
		public void MoveDown(Guid AppId, string ModuleId, int ColumnId, int ModuleType)
		{
			this.dal.MoveDown(AppId, ModuleId, ColumnId, ModuleType);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002E7C File Offset: 0x00001E7C
		public string GetMaxModuleId(Guid AppId, string parentModuleId, int ColumnId, int ModuleType)
		{
			return this.dal.GetMaxModuleId(AppId, parentModuleId, ColumnId, ModuleType);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002EA0 File Offset: 0x00001EA0
		public bool IsHasChild(Guid AppId, string parentModuleId, int ColumnId, int ModuleType)
		{
			return this.dal.IsHasChild(AppId, parentModuleId, ColumnId, ModuleType);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002EC4 File Offset: 0x00001EC4
		public bool IsHasChild(string parentModuleId, int ColumnId, int ModuleType)
		{
			return this.dal.IsHasChild(parentModuleId, ColumnId, ModuleType);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002EE4 File Offset: 0x00001EE4
		public bool ExistsWelcome(Guid AppId, int ModuleType, int ColumnId)
		{
			return this.dal.ExistsWelcome(AppId, ModuleType, ColumnId);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002F04 File Offset: 0x00001F04
		public bool ExistsWelcome(int ModuleType, int ColumnId)
		{
			return this.dal.ExistsWelcome(ModuleType, ColumnId);
		}

		// Token: 0x04000005 RID: 5
		private readonly Iaspnet_Modules dal = DataAccess.Createaspnet_Modules();
	}
}
