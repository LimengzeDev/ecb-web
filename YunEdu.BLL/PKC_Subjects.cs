using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200005E RID: 94
	public class PKC_Subjects
	{
		// Token: 0x0600063A RID: 1594 RVA: 0x0001673C File Offset: 0x0001573C
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0001675C File Offset: 0x0001575C
		public bool Add(PKC_Subjects model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0001677C File Offset: 0x0001577C
		public bool Update(PKC_Subjects model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001679C File Offset: 0x0001579C
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x000167BC File Offset: 0x000157BC
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x000167E4 File Offset: 0x000157E4
		public PKC_Subjects GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00016804 File Offset: 0x00015804
		public PKC_Subjects GetModelByCache(Guid ID)
		{
			string cacheKey = "PKC_SubjectsModel-" + ID;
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
			return (PKC_Subjects)obj;
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x000168A0 File Offset: 0x000158A0
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x000168C0 File Offset: 0x000158C0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x000168E0 File Offset: 0x000158E0
		public List<PKC_Subjects> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00016914 File Offset: 0x00015914
		public List<PKC_Subjects> DataTableToList(DataTable dt)
		{
			List<PKC_Subjects> list = new List<PKC_Subjects>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					PKC_Subjects pkc_Subjects = this.dal.DataRowToModel(dt.Rows[i]);
					if (pkc_Subjects != null)
					{
						list.Add(pkc_Subjects);
					}
				}
			}
			return list;
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0001698C File Offset: 0x0001598C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000169AC File Offset: 0x000159AC
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x000169CC File Offset: 0x000159CC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400005D RID: 93
		private readonly IPKC_Subjects dal = DataAccess.CreatePKC_Subjects();
	}
}
