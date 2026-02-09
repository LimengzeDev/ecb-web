using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x020000A1 RID: 161
	public class wx_config
	{
		// Token: 0x06000A9D RID: 2717 RVA: 0x00033B30 File Offset: 0x00032B30
		public bool Exists(Guid ConfigId)
		{
			return this.dal.Exists(ConfigId);
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00033B50 File Offset: 0x00032B50
		public bool Add(wx_config model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00033B70 File Offset: 0x00032B70
		public bool Update(wx_config model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00033B90 File Offset: 0x00032B90
		public bool Delete(Guid ConfigId)
		{
			return this.dal.Delete(ConfigId);
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00033BB0 File Offset: 0x00032BB0
		public bool DeleteList(string ConfigIdlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(ConfigIdlist, 0L, ','));
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00033BD8 File Offset: 0x00032BD8
		public wx_config GetModel(Guid ConfigId)
		{
			return this.dal.GetModel(ConfigId);
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00033BF8 File Offset: 0x00032BF8
		public wx_config GetModelByCache(Guid ConfigId)
		{
			string cacheKey = "wx_configModel-" + ConfigId;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ConfigId);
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
			return (wx_config)obj;
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00033C94 File Offset: 0x00032C94
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00033CB4 File Offset: 0x00032CB4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00033CD4 File Offset: 0x00032CD4
		public List<wx_config> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00033D08 File Offset: 0x00032D08
		public List<wx_config> DataTableToList(DataTable dt)
		{
			List<wx_config> list = new List<wx_config>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					wx_config wx_config = this.dal.DataRowToModel(dt.Rows[i]);
					if (wx_config != null)
					{
						list.Add(wx_config);
					}
				}
			}
			return list;
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00033D80 File Offset: 0x00032D80
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x00033DA0 File Offset: 0x00032DA0
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x00033DC0 File Offset: 0x00032DC0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00033DE4 File Offset: 0x00032DE4
		public DataSet GetWxList(string strWhere)
		{
			return this.dal.GetWxList(strWhere);
		}

		// Token: 0x040000A0 RID: 160
		private readonly Iwx_config dal = DataAccess.Createwx_config();
	}
}
