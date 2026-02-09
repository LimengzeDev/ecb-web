using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200005B RID: 91
	public class Payment_Records
	{
		// Token: 0x0600060C RID: 1548 RVA: 0x00015EC4 File Offset: 0x00014EC4
		public bool Exists(string OrderNo)
		{
			return this.dal.Exists(OrderNo);
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00015EE4 File Offset: 0x00014EE4
		public bool Add(Payment_Records model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00015F04 File Offset: 0x00014F04
		public bool Update(Payment_Records model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00015F24 File Offset: 0x00014F24
		public bool Delete(string OrderNo)
		{
			return this.dal.Delete(OrderNo);
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00015F44 File Offset: 0x00014F44
		public bool DeleteList(string OrderNolist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(OrderNolist, 0L, ','));
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00015F6C File Offset: 0x00014F6C
		public Payment_Records GetModel(string OrderNo)
		{
			return this.dal.GetModel(OrderNo);
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00015F8C File Offset: 0x00014F8C
		public Payment_Records GetModelByCache(string OrderNo)
		{
			string cacheKey = "Payment_RecordsModel-" + OrderNo;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(OrderNo);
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
			return (Payment_Records)obj;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00016024 File Offset: 0x00015024
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00016044 File Offset: 0x00015044
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00016064 File Offset: 0x00015064
		public List<Payment_Records> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00016098 File Offset: 0x00015098
		public List<Payment_Records> DataTableToList(DataTable dt)
		{
			List<Payment_Records> list = new List<Payment_Records>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					Payment_Records payment_Records = this.dal.DataRowToModel(dt.Rows[i]);
					if (payment_Records != null)
					{
						list.Add(payment_Records);
					}
				}
			}
			return list;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00016110 File Offset: 0x00015110
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00016130 File Offset: 0x00015130
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00016150 File Offset: 0x00015150
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400005A RID: 90
		private readonly IPayment_Records dal = DataAccess.CreatePayment_Records();
	}
}
