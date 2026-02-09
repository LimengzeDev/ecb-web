using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000060 RID: 96
	public class PKC_Tests
	{
		// Token: 0x0600065B RID: 1627 RVA: 0x00016D2C File Offset: 0x00015D2C
		public bool Exists(Guid TestId)
		{
			return this.dal.Exists(TestId);
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00016D4C File Offset: 0x00015D4C
		public bool Add(PKC_Tests model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00016D6C File Offset: 0x00015D6C
		public bool Update(PKC_Tests model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00016D8C File Offset: 0x00015D8C
		public bool Delete(Guid TestId)
		{
			return this.dal.Delete(TestId);
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00016DAC File Offset: 0x00015DAC
		public bool DeleteList(string TestIdlist)
		{
			return this.dal.DeleteList(TestIdlist);
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00016DCC File Offset: 0x00015DCC
		public PKC_Tests GetModel(Guid TestId)
		{
			return this.dal.GetModel(TestId);
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00016DEC File Offset: 0x00015DEC
		public PKC_Tests GetModelByCache(Guid TestId)
		{
			string cacheKey = "PKC_TestsModel-" + TestId;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(TestId);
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
			return (PKC_Tests)obj;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00016E88 File Offset: 0x00015E88
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00016EA8 File Offset: 0x00015EA8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00016EC8 File Offset: 0x00015EC8
		public List<PKC_Tests> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00016EFC File Offset: 0x00015EFC
		public List<PKC_Tests> DataTableToList(DataTable dt)
		{
			List<PKC_Tests> list = new List<PKC_Tests>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					PKC_Tests pkc_Tests = this.dal.DataRowToModel(dt.Rows[i]);
					if (pkc_Tests != null)
					{
						list.Add(pkc_Tests);
					}
				}
			}
			return list;
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00016F74 File Offset: 0x00015F74
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00016F94 File Offset: 0x00015F94
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00016FB4 File Offset: 0x00015FB4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400005F RID: 95
		private readonly IPKC_Tests dal = DataAccess.CreatePKC_Tests();
	}
}
