using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000010 RID: 16
	public class Cms_Contents
	{
		// Token: 0x06000101 RID: 257 RVA: 0x00005550 File Offset: 0x00004550
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00005570 File Offset: 0x00004570
		public bool Exists(Guid ContentId)
		{
			return this.dal.Exists(ContentId);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00005590 File Offset: 0x00004590
		public bool Add(YunEdu.Model.Cms_Contents model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000055B0 File Offset: 0x000045B0
		public bool Update(YunEdu.Model.Cms_Contents model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000055D0 File Offset: 0x000045D0
		public bool Delete(Guid ContentId)
		{
			return this.dal.Delete(ContentId);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000055F0 File Offset: 0x000045F0
		public YunEdu.Model.Cms_Contents GetModel(Guid ContentId)
		{
			return this.dal.GetModel(ContentId);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00005610 File Offset: 0x00004610
		public YunEdu.Model.Cms_Contents GetModelByCache(Guid ContentId)
		{
			string cacheKey = "Cms_ContentsModel-" + ContentId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ContentId);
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
			return (YunEdu.Model.Cms_Contents)obj;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x000056AC File Offset: 0x000046AC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000056CC File Offset: 0x000046CC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000056EC File Offset: 0x000046EC
		public List<YunEdu.Model.Cms_Contents> GetModelList(int Top, string strWhere, string filedOrder)
		{
			DataSet list = this.dal.GetList(Top, strWhere, filedOrder);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00005720 File Offset: 0x00004720
		public List<YunEdu.Model.Cms_Contents> GetModelList(int Top, string fieldNames, string strWhere, string filedOrder)
		{
			DataSet list = this.dal.GetList(Top, fieldNames, strWhere, filedOrder);
			return this.DataTableToList1(list.Tables[0]);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00005758 File Offset: 0x00004758
		public List<YunEdu.Model.Cms_Contents> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000578C File Offset: 0x0000478C
		public List<YunEdu.Model.Cms_Contents> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Cms_Contents> list = new List<YunEdu.Model.Cms_Contents>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Cms_Contents cms_Contents = this.dal.DataRowToModel(dt.Rows[i]);
					if (cms_Contents != null)
					{
						list.Add(cms_Contents);
					}
				}
			}
			return list;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00005804 File Offset: 0x00004804
		public List<YunEdu.Model.Cms_Contents> DataTableToList1(DataTable dt)
		{
			List<YunEdu.Model.Cms_Contents> list = new List<YunEdu.Model.Cms_Contents>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Cms_Contents cms_Contents = this.dal.DataRowToModel1(dt.Rows[i]);
					if (cms_Contents != null)
					{
						list.Add(cms_Contents);
					}
				}
			}
			return list;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000587C File Offset: 0x0000487C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000589C File Offset: 0x0000489C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000058BC File Offset: 0x000048BC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400000F RID: 15
		private readonly YunEdu.DAL.Cms_Contents dal = new YunEdu.DAL.Cms_Contents();
	}
}
