using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000059 RID: 89
	public class Payment_Module
	{
		// Token: 0x060005E8 RID: 1512 RVA: 0x00015530 File Offset: 0x00014530
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00015550 File Offset: 0x00014550
		public bool Add(Payment_Module model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00015570 File Offset: 0x00014570
		public bool Update(Payment_Module model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00015590 File Offset: 0x00014590
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x000155B0 File Offset: 0x000145B0
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x000155D8 File Offset: 0x000145D8
		public Payment_Module GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x000155F8 File Offset: 0x000145F8
		public Payment_Module GetModelByCache(Guid Id)
		{
			string cacheKey = "Payment_ModuleModel-" + Id;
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
			return (Payment_Module)obj;
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00015694 File Offset: 0x00014694
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x000156B4 File Offset: 0x000146B4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x000156D4 File Offset: 0x000146D4
		public List<Payment_Module> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00015708 File Offset: 0x00014708
		public List<Payment_Module> DataTableToList(DataTable dt)
		{
			List<Payment_Module> list = new List<Payment_Module>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					Payment_Module payment_Module = this.dal.DataRowToModel(dt.Rows[i]);
					if (payment_Module != null)
					{
						list.Add(payment_Module);
					}
				}
			}
			return list;
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00015780 File Offset: 0x00014780
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x000157A0 File Offset: 0x000147A0
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x000157C0 File Offset: 0x000147C0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x000157E4 File Offset: 0x000147E4
		public string GetMaxModuleCode()
		{
			return this.dal.GetMaxModuleCode();
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00015804 File Offset: 0x00014804
		public Payment_Module GetModel(string moduleCode)
		{
			return this.dal.GetModel(moduleCode);
		}

		// Token: 0x04000058 RID: 88
		private readonly IPayment_Module dal = DataAccess.CreatePayment_Module();
	}
}
