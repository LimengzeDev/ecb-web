using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000058 RID: 88
	public class Payment_GroupModule
	{
		// Token: 0x060005D8 RID: 1496 RVA: 0x00015244 File Offset: 0x00014244
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00015264 File Offset: 0x00014264
		public bool Add(Payment_GroupModule model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00015284 File Offset: 0x00014284
		public bool Update(Payment_GroupModule model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x000152A4 File Offset: 0x000142A4
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x000152C4 File Offset: 0x000142C4
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x000152EC File Offset: 0x000142EC
		public Payment_GroupModule GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0001530C File Offset: 0x0001430C
		public Payment_GroupModule GetModelByCache(Guid Id)
		{
			string cacheKey = "Payment_GroupModuleModel-" + Id;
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
			return (Payment_GroupModule)obj;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x000153A8 File Offset: 0x000143A8
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x000153C8 File Offset: 0x000143C8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x000153E8 File Offset: 0x000143E8
		public List<Payment_GroupModule> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001541C File Offset: 0x0001441C
		public List<Payment_GroupModule> DataTableToList(DataTable dt)
		{
			List<Payment_GroupModule> list = new List<Payment_GroupModule>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					Payment_GroupModule payment_GroupModule = this.dal.DataRowToModel(dt.Rows[i]);
					if (payment_GroupModule != null)
					{
						list.Add(payment_GroupModule);
					}
				}
			}
			return list;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00015494 File Offset: 0x00014494
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x000154B4 File Offset: 0x000144B4
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x000154D4 File Offset: 0x000144D4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x000154F8 File Offset: 0x000144F8
		public bool Update(string strSet, string strWhere)
		{
			return this.dal.Update(strSet, strWhere);
		}

		// Token: 0x04000057 RID: 87
		private readonly IPayment_GroupModule dal = DataAccess.CreatePayment_GroupModule();
	}
}
