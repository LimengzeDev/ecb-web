using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000003 RID: 3
	public class aspnet_AccessRecords
	{
		// Token: 0x0600000F RID: 15 RVA: 0x0000226C File Offset: 0x0000126C
		public bool Exists(Guid id)
		{
			return this.dal.Exists(id);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000228C File Offset: 0x0000128C
		public bool Add(YunEdu.Model.aspnet_AccessRecords model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000022AC File Offset: 0x000012AC
		public bool Update(YunEdu.Model.aspnet_AccessRecords model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000022CC File Offset: 0x000012CC
		public bool Delete(Guid id)
		{
			return this.dal.Delete(id);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000022EC File Offset: 0x000012EC
		public bool DeleteList(string idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(idlist, 0L, ','));
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002314 File Offset: 0x00001314
		public YunEdu.Model.aspnet_AccessRecords GetModel(Guid id)
		{
			return this.dal.GetModel(id);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002334 File Offset: 0x00001334
		public YunEdu.Model.aspnet_AccessRecords GetModelByCache(Guid id)
		{
			string cacheKey = "aspnet_AccessRecordsModel-" + id;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(id);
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
			return (YunEdu.Model.aspnet_AccessRecords)obj;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000023D0 File Offset: 0x000013D0
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000023F0 File Offset: 0x000013F0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002410 File Offset: 0x00001410
		public List<YunEdu.Model.aspnet_AccessRecords> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002444 File Offset: 0x00001444
		public List<YunEdu.Model.aspnet_AccessRecords> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_AccessRecords> list = new List<YunEdu.Model.aspnet_AccessRecords>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_AccessRecords aspnet_AccessRecords = this.dal.DataRowToModel(dt.Rows[i]);
					if (aspnet_AccessRecords != null)
					{
						list.Add(aspnet_AccessRecords);
					}
				}
			}
			return list;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000024BC File Offset: 0x000014BC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000024DC File Offset: 0x000014DC
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000024FC File Offset: 0x000014FC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002520 File Offset: 0x00001520
		public DataSet GetSystemUsage(string columnPath, bool selfOnly, string beginDate, string endDate)
		{
			return this.dal.GetSystemUsage(columnPath, selfOnly, beginDate, endDate);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002544 File Offset: 0x00001544
		public DataSet GetModuleUsage(Guid appId, string columnPath, bool selfOnly, string beginDate, string endDate)
		{
			return this.dal.GetModuleUsage(appId, columnPath, selfOnly, beginDate, endDate);
		}

		// Token: 0x04000002 RID: 2
		private readonly YunEdu.DAL.aspnet_AccessRecords dal = new YunEdu.DAL.aspnet_AccessRecords();
	}
}
