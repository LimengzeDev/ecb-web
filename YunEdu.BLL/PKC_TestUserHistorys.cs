using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000062 RID: 98
	public class PKC_TestUserHistorys
	{
		// Token: 0x0600067A RID: 1658 RVA: 0x000172D4 File Offset: 0x000162D4
		public bool Exists(Guid TestUserId)
		{
			return this.dal.Exists(TestUserId);
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x000172F4 File Offset: 0x000162F4
		public bool Add(PKC_TestUserHistorys model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00017314 File Offset: 0x00016314
		public bool Update(PKC_TestUserHistorys model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00017334 File Offset: 0x00016334
		public bool Delete(Guid TestUserId)
		{
			return this.dal.Delete(TestUserId);
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00017354 File Offset: 0x00016354
		public bool DeleteList(string TestUserIdlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(TestUserIdlist, 0L, ','));
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0001737C File Offset: 0x0001637C
		public PKC_TestUserHistorys GetModel(Guid TestUserId)
		{
			return this.dal.GetModel(TestUserId);
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0001739C File Offset: 0x0001639C
		public PKC_TestUserHistorys GetModelByCache(Guid TestUserId)
		{
			string cacheKey = "PKC_TestUserHistorysModel-" + TestUserId;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(TestUserId);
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
			return (PKC_TestUserHistorys)obj;
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00017438 File Offset: 0x00016438
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00017458 File Offset: 0x00016458
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00017478 File Offset: 0x00016478
		public List<PKC_TestUserHistorys> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x000174AC File Offset: 0x000164AC
		public List<PKC_TestUserHistorys> DataTableToList(DataTable dt)
		{
			List<PKC_TestUserHistorys> list = new List<PKC_TestUserHistorys>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					PKC_TestUserHistorys pkc_TestUserHistorys = this.dal.DataRowToModel(dt.Rows[i]);
					if (pkc_TestUserHistorys != null)
					{
						list.Add(pkc_TestUserHistorys);
					}
				}
			}
			return list;
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00017524 File Offset: 0x00016524
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00017544 File Offset: 0x00016544
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00017564 File Offset: 0x00016564
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000061 RID: 97
		private readonly IPKC_TestUserHistorys dal = DataAccess.CreatePKC_TestUserHistorys();
	}
}
