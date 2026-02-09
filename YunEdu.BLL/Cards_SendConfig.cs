using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200000E RID: 14
	public class Cards_SendConfig
	{
		// Token: 0x060000DA RID: 218 RVA: 0x000045AC File Offset: 0x000035AC
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000045CC File Offset: 0x000035CC
		public bool Add(Cards_SendConfig model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000045EC File Offset: 0x000035EC
		public bool Update(Cards_SendConfig model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000460C File Offset: 0x0000360C
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000462C File Offset: 0x0000362C
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004654 File Offset: 0x00003654
		public Cards_SendConfig GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00004674 File Offset: 0x00003674
		public Cards_SendConfig GetModelByCache(Guid ID)
		{
			string cacheKey = "Cards_SendConfigModel-" + ID;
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
			return (Cards_SendConfig)obj;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00004710 File Offset: 0x00003710
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00004730 File Offset: 0x00003730
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00004750 File Offset: 0x00003750
		public List<Cards_SendConfig> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00004784 File Offset: 0x00003784
		public List<Cards_SendConfig> DataTableToList(DataTable dt)
		{
			List<Cards_SendConfig> list = new List<Cards_SendConfig>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					Cards_SendConfig cards_SendConfig = this.dal.DataRowToModel(dt.Rows[i]);
					if (cards_SendConfig != null)
					{
						list.Add(cards_SendConfig);
					}
				}
			}
			return list;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000047FC File Offset: 0x000037FC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000481C File Offset: 0x0000381C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000483C File Offset: 0x0000383C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00004860 File Offset: 0x00003860
		public bool Delete(string strWhere)
		{
			return this.dal.Delete(strWhere);
		}

		// Token: 0x0400000D RID: 13
		private readonly ICards_SendConfig dal = DataAccess.CreateCards_SendConfig();
	}
}
