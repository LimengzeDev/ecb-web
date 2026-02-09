using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200002D RID: 45
	public class JC_Salarys
	{
		// Token: 0x060002E6 RID: 742 RVA: 0x0000C1D4 File Offset: 0x0000B1D4
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000C1F4 File Offset: 0x0000B1F4
		public bool Add(JC_Salarys model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000C214 File Offset: 0x0000B214
		public bool Update(JC_Salarys model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000C234 File Offset: 0x0000B234
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000C254 File Offset: 0x0000B254
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000C27C File Offset: 0x0000B27C
		public JC_Salarys GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000C29C File Offset: 0x0000B29C
		public JC_Salarys GetModelByCache(Guid Id)
		{
			string cacheKey = "JC_SalarysModel-" + Id;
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
			return (JC_Salarys)obj;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000C338 File Offset: 0x0000B338
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000C358 File Offset: 0x0000B358
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000C378 File Offset: 0x0000B378
		public List<JC_Salarys> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000C3AC File Offset: 0x0000B3AC
		public List<JC_Salarys> DataTableToList(DataTable dt)
		{
			List<JC_Salarys> list = new List<JC_Salarys>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_Salarys jc_Salarys = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_Salarys != null)
					{
						list.Add(jc_Salarys);
					}
				}
			}
			return list;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000C424 File Offset: 0x0000B424
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000C444 File Offset: 0x0000B444
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000C464 File Offset: 0x0000B464
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400002C RID: 44
		private readonly IJC_Salarys dal = DataAccess.CreateJC_Salarys();
	}
}
