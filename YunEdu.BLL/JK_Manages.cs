using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000050 RID: 80
	public class JK_Manages
	{
		// Token: 0x06000555 RID: 1365 RVA: 0x000138DC File Offset: 0x000128DC
		public bool Exists(Guid JK_ID)
		{
			return this.dal.Exists(JK_ID);
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x000138FC File Offset: 0x000128FC
		public bool Add(JK_Manages model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0001391C File Offset: 0x0001291C
		public bool Update(int sortId, string JK_ID)
		{
			return this.dal.Update(sortId, JK_ID);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0001393C File Offset: 0x0001293C
		public bool Update(JK_Manages model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0001395C File Offset: 0x0001295C
		public bool Delete(Guid JK_ID)
		{
			return this.dal.Delete(JK_ID);
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0001397C File Offset: 0x0001297C
		public bool DeleteList(string JK_IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(JK_IDlist, 0L, ','));
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x000139A4 File Offset: 0x000129A4
		public JK_Manages GetModel(Guid JK_ID)
		{
			return this.dal.GetModel(JK_ID);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x000139C4 File Offset: 0x000129C4
		public JK_Manages GetModelByCache(Guid JK_ID)
		{
			string cacheKey = "JK_ManagesModel-" + JK_ID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(JK_ID);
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
			return (JK_Manages)obj;
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00013A60 File Offset: 0x00012A60
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00013A80 File Offset: 0x00012A80
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00013AA0 File Offset: 0x00012AA0
		public List<JK_Manages> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00013AD4 File Offset: 0x00012AD4
		public List<JK_Manages> DataTableToList(DataTable dt)
		{
			List<JK_Manages> list = new List<JK_Manages>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JK_Manages jk_Manages = this.dal.DataRowToModel(dt.Rows[i]);
					if (jk_Manages != null)
					{
						list.Add(jk_Manages);
					}
				}
			}
			return list;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00013B4C File Offset: 0x00012B4C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00013B6C File Offset: 0x00012B6C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00013B8C File Offset: 0x00012B8C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400004F RID: 79
		private readonly IJK_Manages dal = DataAccess.CreateJK_Manages();
	}
}
