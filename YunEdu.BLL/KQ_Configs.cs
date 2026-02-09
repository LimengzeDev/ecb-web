using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000052 RID: 82
	public class KQ_Configs
	{
		// Token: 0x06000573 RID: 1395 RVA: 0x00013E6C File Offset: 0x00012E6C
		public bool Exists(Guid ConfigID)
		{
			return this.dal.Exists(ConfigID);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00013E8C File Offset: 0x00012E8C
		public bool Add(KQ_Configs model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00013EAC File Offset: 0x00012EAC
		public bool Update(KQ_Configs model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00013ECC File Offset: 0x00012ECC
		public bool Delete(Guid ConfigID)
		{
			return this.dal.Delete(ConfigID);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00013EEC File Offset: 0x00012EEC
		public bool DeleteList(string ConfigIDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(ConfigIDlist, 0L, ','));
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00013F14 File Offset: 0x00012F14
		public KQ_Configs GetModel(Guid ConfigID)
		{
			return this.dal.GetModel(ConfigID);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00013F34 File Offset: 0x00012F34
		public KQ_Configs GetModelByCache(Guid ConfigID)
		{
			string cacheKey = "KQ_ConfigsModel-" + ConfigID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ConfigID);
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
			return (KQ_Configs)obj;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00013FD0 File Offset: 0x00012FD0
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00013FF0 File Offset: 0x00012FF0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00014010 File Offset: 0x00013010
		public List<KQ_Configs> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00014044 File Offset: 0x00013044
		public List<KQ_Configs> DataTableToList(DataTable dt)
		{
			List<KQ_Configs> list = new List<KQ_Configs>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					KQ_Configs kq_Configs = this.dal.DataRowToModel(dt.Rows[i]);
					if (kq_Configs != null)
					{
						list.Add(kq_Configs);
					}
				}
			}
			return list;
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x000140BC File Offset: 0x000130BC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x000140DC File Offset: 0x000130DC
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x000140FC File Offset: 0x000130FC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00014120 File Offset: 0x00013120
		public DataSet GetUsersByDeptId(string deptId)
		{
			return this.dal.GetUsersByDeptId(deptId);
		}

		// Token: 0x04000051 RID: 81
		private readonly IKQ_Configs dal = DataAccess.CreateKQ_Configs();
	}
}
