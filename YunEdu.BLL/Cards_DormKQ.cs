using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200000D RID: 13
	public class Cards_DormKQ
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x000042A0 File Offset: 0x000032A0
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000042C0 File Offset: 0x000032C0
		public bool Add(Cards_DormKQ model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000042E0 File Offset: 0x000032E0
		public bool Update(Cards_DormKQ model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00004300 File Offset: 0x00003300
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00004320 File Offset: 0x00003320
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004348 File Offset: 0x00003348
		public Cards_DormKQ GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00004368 File Offset: 0x00003368
		public Cards_DormKQ GetModelByCache(Guid ID)
		{
			string cacheKey = "Cards_DormKQModel-" + ID;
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
			return (Cards_DormKQ)obj;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004404 File Offset: 0x00003404
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00004424 File Offset: 0x00003424
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00004444 File Offset: 0x00003444
		public List<Cards_DormKQ> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00004478 File Offset: 0x00003478
		public List<Cards_DormKQ> DataTableToList(DataTable dt)
		{
			List<Cards_DormKQ> list = new List<Cards_DormKQ>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					Cards_DormKQ cards_DormKQ = this.dal.DataRowToModel(dt.Rows[i]);
					if (cards_DormKQ != null)
					{
						list.Add(cards_DormKQ);
					}
				}
			}
			return list;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000044F0 File Offset: 0x000034F0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00004510 File Offset: 0x00003510
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00004530 File Offset: 0x00003530
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00004554 File Offset: 0x00003554
		public DataTable GetDaysSendInfos(int ColumnID, DateTime date)
		{
			return this.dal.GetDaysSendInfos(ColumnID, date);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004574 File Offset: 0x00003574
		public DataTable GetDaysSendInfos(int ColumnID, DateTime dtBegin, DateTime dtEnd)
		{
			return this.dal.GetDaysSendInfos(ColumnID, dtBegin, dtEnd);
		}

		// Token: 0x0400000C RID: 12
		private readonly ICards_DormKQ dal = DataAccess.CreateCards_DormKQ();
	}
}
