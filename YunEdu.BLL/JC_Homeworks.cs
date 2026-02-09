using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000027 RID: 39
	public class JC_Homeworks
	{
		// Token: 0x06000279 RID: 633 RVA: 0x0000A91C File Offset: 0x0000991C
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000A93C File Offset: 0x0000993C
		public bool Add(JC_Homeworks model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000A95C File Offset: 0x0000995C
		public bool Update(JC_Homeworks model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000A97C File Offset: 0x0000997C
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000A99C File Offset: 0x0000999C
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000A9C4 File Offset: 0x000099C4
		public JC_Homeworks GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000A9E4 File Offset: 0x000099E4
		public JC_Homeworks GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_HomeworksModel-" + ID;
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
			return (JC_Homeworks)obj;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000AA80 File Offset: 0x00009A80
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000AAA0 File Offset: 0x00009AA0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000AAC0 File Offset: 0x00009AC0
		public List<JC_Homeworks> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000AAF4 File Offset: 0x00009AF4
		public List<JC_Homeworks> DataTableToList(DataTable dt)
		{
			List<JC_Homeworks> list = new List<JC_Homeworks>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_Homeworks jc_Homeworks = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_Homeworks != null)
					{
						list.Add(jc_Homeworks);
					}
				}
			}
			return list;
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000AB6C File Offset: 0x00009B6C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000AB8C File Offset: 0x00009B8C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000ABAC File Offset: 0x00009BAC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000026 RID: 38
		private readonly IJC_Homeworks dal = DataAccess.CreateJC_Homeworks();
	}
}
