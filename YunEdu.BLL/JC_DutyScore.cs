using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200001C RID: 28
	public class JC_DutyScore
	{
		// Token: 0x060001B7 RID: 439 RVA: 0x00007D14 File Offset: 0x00006D14
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00007D34 File Offset: 0x00006D34
		public bool Add(JC_DutyScore model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00007D54 File Offset: 0x00006D54
		public bool Update(JC_DutyScore model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00007D74 File Offset: 0x00006D74
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00007D94 File Offset: 0x00006D94
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00007DBC File Offset: 0x00006DBC
		public JC_DutyScore GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00007DDC File Offset: 0x00006DDC
		public JC_DutyScore GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_DutyScoreModel-" + ID;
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
			return (JC_DutyScore)obj;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00007E78 File Offset: 0x00006E78
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00007E98 File Offset: 0x00006E98
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00007EB8 File Offset: 0x00006EB8
		public List<JC_DutyScore> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00007EEC File Offset: 0x00006EEC
		public List<JC_DutyScore> DataTableToList(DataTable dt)
		{
			List<JC_DutyScore> list = new List<JC_DutyScore>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_DutyScore jc_DutyScore = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_DutyScore != null)
					{
						list.Add(jc_DutyScore);
					}
				}
			}
			return list;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00007F64 File Offset: 0x00006F64
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00007F84 File Offset: 0x00006F84
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00007FA4 File Offset: 0x00006FA4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00007FC8 File Offset: 0x00006FC8
		public bool DeleteByWhere(string strWhere)
		{
			return this.dal.DeleteByWhere(strWhere);
		}

		// Token: 0x0400001B RID: 27
		private readonly IJC_DutyScore dal = DataAccess.CreateJC_DutyScore();
	}
}
