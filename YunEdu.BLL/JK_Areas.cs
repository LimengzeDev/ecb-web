using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200004F RID: 79
	public class JK_Areas
	{
		// Token: 0x06000546 RID: 1350 RVA: 0x00013614 File Offset: 0x00012614
		public bool Exists(Guid Area_ID)
		{
			return this.dal.Exists(Area_ID);
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00013634 File Offset: 0x00012634
		public bool Add(JK_Areas model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00013654 File Offset: 0x00012654
		public bool Update(JK_Areas model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00013674 File Offset: 0x00012674
		public bool Delete(Guid Area_ID)
		{
			return this.dal.Delete(Area_ID);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00013694 File Offset: 0x00012694
		public bool DeleteList(string Area_IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Area_IDlist, 0L, ','));
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x000136BC File Offset: 0x000126BC
		public JK_Areas GetModel(Guid Area_ID)
		{
			return this.dal.GetModel(Area_ID);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x000136DC File Offset: 0x000126DC
		public JK_Areas GetModelByCache(Guid Area_ID)
		{
			string cacheKey = "JK_AreasModel-" + Area_ID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(Area_ID);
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
			return (JK_Areas)obj;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00013778 File Offset: 0x00012778
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00013798 File Offset: 0x00012798
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x000137B8 File Offset: 0x000127B8
		public List<JK_Areas> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x000137EC File Offset: 0x000127EC
		public List<JK_Areas> DataTableToList(DataTable dt)
		{
			List<JK_Areas> list = new List<JK_Areas>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JK_Areas jk_Areas = this.dal.DataRowToModel(dt.Rows[i]);
					if (jk_Areas != null)
					{
						list.Add(jk_Areas);
					}
				}
			}
			return list;
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00013864 File Offset: 0x00012864
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00013884 File Offset: 0x00012884
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x000138A4 File Offset: 0x000128A4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400004E RID: 78
		private readonly IJK_Areas dal = DataAccess.CreateJK_Areas();
	}
}
