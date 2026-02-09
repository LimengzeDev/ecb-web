using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200001D RID: 29
	public class JC_DutyWeekInfos
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x00007FFC File Offset: 0x00006FFC
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000801C File Offset: 0x0000701C
		public bool Add(JC_DutyWeekInfos model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000803C File Offset: 0x0000703C
		public bool Update(JC_DutyWeekInfos model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000805C File Offset: 0x0000705C
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000807C File Offset: 0x0000707C
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000080A4 File Offset: 0x000070A4
		public JC_DutyWeekInfos GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x000080C4 File Offset: 0x000070C4
		public JC_DutyWeekInfos GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_DutyWeekInfosModel-" + ID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ID);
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
			return (JC_DutyWeekInfos)obj;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00008160 File Offset: 0x00007160
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00008180 File Offset: 0x00007180
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x000081A0 File Offset: 0x000071A0
		public List<JC_DutyWeekInfos> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x000081D4 File Offset: 0x000071D4
		public List<JC_DutyWeekInfos> DataTableToList(DataTable dt)
		{
			List<JC_DutyWeekInfos> list = new List<JC_DutyWeekInfos>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_DutyWeekInfos jc_DutyWeekInfos = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_DutyWeekInfos != null)
					{
						list.Add(jc_DutyWeekInfos);
					}
				}
			}
			return list;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000824C File Offset: 0x0000724C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000826C File Offset: 0x0000726C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000828C File Offset: 0x0000728C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x000082B0 File Offset: 0x000072B0
		public bool DeleteByWhere(string strWhere)
		{
			return this.dal.DeleteByWhere(strWhere);
		}

		// Token: 0x0400001C RID: 28
		private readonly IJC_DutyWeekInfos dal = DataAccess.CreateJC_DutyWeekInfos();
	}
}
