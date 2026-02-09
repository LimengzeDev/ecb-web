using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200005D RID: 93
	public class PKC_Rooms
	{
		// Token: 0x0600062B RID: 1579 RVA: 0x00016474 File Offset: 0x00015474
		public bool Exists(Guid RoomId)
		{
			return this.dal.Exists(RoomId);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00016494 File Offset: 0x00015494
		public bool Add(PKC_Rooms model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x000164B4 File Offset: 0x000154B4
		public bool Update(PKC_Rooms model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x000164D4 File Offset: 0x000154D4
		public bool Delete(Guid RoomId)
		{
			return this.dal.Delete(RoomId);
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x000164F4 File Offset: 0x000154F4
		public bool DeleteList(string RoomIdlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(RoomIdlist, 0L, ','));
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0001651C File Offset: 0x0001551C
		public PKC_Rooms GetModel(Guid RoomId)
		{
			return this.dal.GetModel(RoomId);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0001653C File Offset: 0x0001553C
		public PKC_Rooms GetModelByCache(Guid RoomId)
		{
			string cacheKey = "PKC_RoomsModel-" + RoomId;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(RoomId);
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
			return (PKC_Rooms)obj;
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x000165D8 File Offset: 0x000155D8
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x000165F8 File Offset: 0x000155F8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00016618 File Offset: 0x00015618
		public List<PKC_Rooms> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001664C File Offset: 0x0001564C
		public List<PKC_Rooms> DataTableToList(DataTable dt)
		{
			List<PKC_Rooms> list = new List<PKC_Rooms>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					PKC_Rooms pkc_Rooms = this.dal.DataRowToModel(dt.Rows[i]);
					if (pkc_Rooms != null)
					{
						list.Add(pkc_Rooms);
					}
				}
			}
			return list;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x000166C4 File Offset: 0x000156C4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x000166E4 File Offset: 0x000156E4
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00016704 File Offset: 0x00015704
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400005C RID: 92
		private readonly IPKC_Rooms dal = DataAccess.CreatePKC_Rooms();
	}
}
