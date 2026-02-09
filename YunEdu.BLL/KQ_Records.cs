using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000053 RID: 83
	public class KQ_Records
	{
		// Token: 0x06000583 RID: 1411 RVA: 0x00014154 File Offset: 0x00013154
		public bool Exists(Guid KQ_ID)
		{
			return this.dal.Exists(KQ_ID);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00014174 File Offset: 0x00013174
		public bool Add(KQ_Records model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00014194 File Offset: 0x00013194
		public bool Update(KQ_Records model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x000141B4 File Offset: 0x000131B4
		public bool Delete(Guid KQ_ID)
		{
			return this.dal.Delete(KQ_ID);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x000141D4 File Offset: 0x000131D4
		public bool DeleteList(string KQ_IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(KQ_IDlist, 0L, ','));
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x000141FC File Offset: 0x000131FC
		public KQ_Records GetModel(Guid KQ_ID)
		{
			return this.dal.GetModel(KQ_ID);
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001421C File Offset: 0x0001321C
		public KQ_Records GetModelByCache(Guid KQ_ID)
		{
			string cacheKey = "KQ_RecordsModel-" + KQ_ID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(KQ_ID);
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
			return (KQ_Records)obj;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x000142B8 File Offset: 0x000132B8
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x000142D8 File Offset: 0x000132D8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x000142F8 File Offset: 0x000132F8
		public List<KQ_Records> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0001432C File Offset: 0x0001332C
		public List<KQ_Records> DataTableToList(DataTable dt)
		{
			List<KQ_Records> list = new List<KQ_Records>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					KQ_Records kq_Records = this.dal.DataRowToModel(dt.Rows[i]);
					if (kq_Records != null)
					{
						list.Add(kq_Records);
					}
				}
			}
			return list;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x000143A4 File Offset: 0x000133A4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x000143C4 File Offset: 0x000133C4
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x000143E4 File Offset: 0x000133E4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00014408 File Offset: 0x00013408
		public List<KQ_Records> GetModelList(string strWhere, string orderby)
		{
			DataSet list = this.dal.GetList(0, strWhere, orderby);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x04000052 RID: 82
		private readonly IKQ_Records dal = DataAccess.CreateKQ_Records();
	}
}
