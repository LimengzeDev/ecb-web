using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x020000A2 RID: 162
	public class WX_Users
	{
		// Token: 0x06000AAD RID: 2733 RVA: 0x00033E18 File Offset: 0x00032E18
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00033E38 File Offset: 0x00032E38
		public bool Add(WX_Users model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00033E58 File Offset: 0x00032E58
		public bool Update(WX_Users model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00033E78 File Offset: 0x00032E78
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00033E98 File Offset: 0x00032E98
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00033EC0 File Offset: 0x00032EC0
		public WX_Users GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00033EE0 File Offset: 0x00032EE0
		public WX_Users GetModelByCache(Guid Id)
		{
			string cacheKey = "WX_UsersModel-" + Id;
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
			return (WX_Users)obj;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00033F7C File Offset: 0x00032F7C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00033F9C File Offset: 0x00032F9C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00033FBC File Offset: 0x00032FBC
		public List<WX_Users> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x00033FF0 File Offset: 0x00032FF0
		public List<WX_Users> DataTableToList(DataTable dt)
		{
			List<WX_Users> list = new List<WX_Users>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					WX_Users wx_Users = this.dal.DataRowToModel(dt.Rows[i]);
					if (wx_Users != null)
					{
						list.Add(wx_Users);
					}
				}
			}
			return list;
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00034068 File Offset: 0x00033068
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00034088 File Offset: 0x00033088
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x000340A8 File Offset: 0x000330A8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x000340CC File Offset: 0x000330CC
		public bool SynchroData(WX_Users user)
		{
			return this.dal.SynchroData(user);
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x000340EC File Offset: 0x000330EC
		public bool IsUserConcern(Guid userId)
		{
			return this.dal.IsUserConcern(userId);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0003410C File Offset: 0x0003310C
		public DataSet GetUserConcernStat(int columnId)
		{
			return this.dal.GetUserConcernStat(columnId);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0003412C File Offset: 0x0003312C
		public DataSet GetSchoolsStat(int columnId)
		{
			return this.dal.GetSchoolsStat(columnId);
		}

		// Token: 0x040000A1 RID: 161
		private readonly IWX_Users dal = DataAccess.CreateWX_Users();
	}
}
