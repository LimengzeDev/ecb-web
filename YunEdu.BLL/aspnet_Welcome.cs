using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200000C RID: 12
	public class aspnet_Welcome
	{
		// Token: 0x060000B2 RID: 178 RVA: 0x00003EF0 File Offset: 0x00002EF0
		public bool Exists(string ModuleId, int ColumnId, int ModuleType)
		{
			return this.dal.Exists(ModuleId, ColumnId, ModuleType);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00003F10 File Offset: 0x00002F10
		public bool Add(YunEdu.Model.aspnet_Welcome model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003F30 File Offset: 0x00002F30
		public bool Update(YunEdu.Model.aspnet_Welcome model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00003F50 File Offset: 0x00002F50
		public bool Delete(string ModuleId, int ColumnId, int ModuleType)
		{
			return this.dal.Delete(ModuleId, ColumnId, ModuleType);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00003F70 File Offset: 0x00002F70
		public bool DeleteList(string ModuleIdlist, int ColumnId, int ModuleType)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(ModuleIdlist, 0L, ','), ColumnId, ModuleType);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00003F9C File Offset: 0x00002F9C
		public YunEdu.Model.aspnet_Welcome GetModel(string ModuleId, int ColumnId, int ModuleType)
		{
			return this.dal.GetModel(ModuleId, ColumnId, ModuleType);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00003FBC File Offset: 0x00002FBC
		public YunEdu.Model.aspnet_Welcome GetModelByCache(string ModuleId, int ColumnId, int ModuleType)
		{
			string cacheKey = "aspnet_ModulesModel-" + ModuleId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ModuleId, ColumnId, ModuleType);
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
			return (YunEdu.Model.aspnet_Welcome)obj;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00004054 File Offset: 0x00003054
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004074 File Offset: 0x00003074
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004094 File Offset: 0x00003094
		public List<YunEdu.Model.aspnet_Welcome> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000040C8 File Offset: 0x000030C8
		public List<YunEdu.Model.aspnet_Welcome> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_Welcome> list = new List<YunEdu.Model.aspnet_Welcome>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_Welcome aspnet_Welcome = this.dal.DataRowToModel(dt.Rows[i]);
					if (aspnet_Welcome != null)
					{
						list.Add(aspnet_Welcome);
					}
				}
			}
			return list;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00004140 File Offset: 0x00003140
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00004160 File Offset: 0x00003160
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00004180 File Offset: 0x00003180
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000041A4 File Offset: 0x000031A4
		public DataSet GetModuleTree(string strWhere, int Top = 0)
		{
			return this.dal.GetModuleTree(strWhere, Top);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000041C4 File Offset: 0x000031C4
		public DataSet GetModuleTreeNew(string strWhere, int Top = 0)
		{
			return this.dal.GetModuleTreeNew(strWhere, Top);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000041E3 File Offset: 0x000031E3
		public void MoveUp(string ModuleId, int ColumnId, int ModuleType)
		{
			this.dal.MoveUp(ModuleId, ColumnId, ModuleType);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000041F5 File Offset: 0x000031F5
		public void MoveDown(string ModuleId, int ColumnId, int ModuleType)
		{
			this.dal.MoveDown(ModuleId, ColumnId, ModuleType);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004208 File Offset: 0x00003208
		public string GetMaxModuleId(string parentModuleId, int ColumnId, int ModuleType)
		{
			return this.dal.GetMaxModuleId(parentModuleId, ColumnId, ModuleType);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00004228 File Offset: 0x00003228
		public string GetMaxModuleId(string parentModuleId, int ModuleType)
		{
			return this.dal.GetMaxModuleId(parentModuleId, ModuleType);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00004248 File Offset: 0x00003248
		public bool IsHasChild(string parentModuleId, int ColumnId, int ModuleType)
		{
			return this.dal.IsHasChild(parentModuleId, ColumnId, ModuleType);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00004268 File Offset: 0x00003268
		public bool ExistsWelcome(int ModuleType, int ColumnId)
		{
			return this.dal.ExistsWelcome(ModuleType, ColumnId);
		}

		// Token: 0x0400000B RID: 11
		private readonly YunEdu.DAL.aspnet_Welcome dal = new YunEdu.DAL.aspnet_Welcome();
	}
}
