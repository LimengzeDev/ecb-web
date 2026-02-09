using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200005C RID: 92
	public class Payment_Price
	{
		// Token: 0x0600061B RID: 1563 RVA: 0x00016188 File Offset: 0x00015188
		public bool Exists(int Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x000161A8 File Offset: 0x000151A8
		public int Add(Payment_Price model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x000161C8 File Offset: 0x000151C8
		public bool Update(Payment_Price model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x000161E8 File Offset: 0x000151E8
		public bool Delete(int Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00016208 File Offset: 0x00015208
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00016230 File Offset: 0x00015230
		public Payment_Price GetModel(int Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00016250 File Offset: 0x00015250
		public Payment_Price GetModelByCache(int Id)
		{
			string cacheKey = "Payment_PriceModel-" + Id;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(Id);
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
			return (Payment_Price)obj;
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x000162EC File Offset: 0x000152EC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0001630C File Offset: 0x0001530C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0001632C File Offset: 0x0001532C
		public List<Payment_Price> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00016360 File Offset: 0x00015360
		public List<Payment_Price> DataTableToList(DataTable dt)
		{
			List<Payment_Price> list = new List<Payment_Price>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					Payment_Price payment_Price = this.dal.DataRowToModel(dt.Rows[i]);
					if (payment_Price != null)
					{
						list.Add(payment_Price);
					}
				}
			}
			return list;
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x000163D8 File Offset: 0x000153D8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x000163F8 File Offset: 0x000153F8
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00016418 File Offset: 0x00015418
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0001643C File Offset: 0x0001543C
		public bool Update(string strSet, string strWhere)
		{
			return this.dal.Update(strSet, strWhere);
		}

		// Token: 0x0400005B RID: 91
		private readonly IPayment_Price dal = DataAccess.CreatePayment_Price();
	}
}
