using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200001A RID: 26
	public class JC_Config
	{
		// Token: 0x0600018D RID: 397 RVA: 0x00007604 File Offset: 0x00006604
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00007624 File Offset: 0x00006624
		public bool Exists(int AreaId, string DomainName)
		{
			return this.dal.Exists(AreaId, DomainName);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00007644 File Offset: 0x00006644
		public bool Add(JC_Config model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00007664 File Offset: 0x00006664
		public bool Update(JC_Config model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00007684 File Offset: 0x00006684
		public bool Delete(int AreaId, string DomainName)
		{
			return this.dal.Delete(AreaId, DomainName);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x000076A4 File Offset: 0x000066A4
		public JC_Config GetModel(int AreaId, string DomainName)
		{
			return this.dal.GetModel(AreaId, DomainName);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000076C4 File Offset: 0x000066C4
		public JC_Config GetModelByCache(int AreaId, string DomainName)
		{
			string cacheKey = "JC_ConfigModel-" + AreaId + DomainName;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(AreaId, DomainName);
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
			return (JC_Config)obj;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00007760 File Offset: 0x00006760
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00007780 File Offset: 0x00006780
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000077A0 File Offset: 0x000067A0
		public List<JC_Config> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x000077D4 File Offset: 0x000067D4
		public List<JC_Config> DataTableToList(DataTable dt)
		{
			List<JC_Config> list = new List<JC_Config>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_Config jc_Config = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_Config != null)
					{
						list.Add(jc_Config);
					}
				}
			}
			return list;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000784C File Offset: 0x0000684C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000786C File Offset: 0x0000686C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000788C File Offset: 0x0000688C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x000078B0 File Offset: 0x000068B0
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x000078D0 File Offset: 0x000068D0
		public JC_Config GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000078F0 File Offset: 0x000068F0
		public bool Exists(string DomainName)
		{
			return this.dal.Exists(DomainName);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00007910 File Offset: 0x00006910
		public JC_Config GetModel(int AreaId)
		{
			return this.dal.GetModel(AreaId);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00007930 File Offset: 0x00006930
		public JC_Config GetModel(string AreaPath)
		{
			return this.dal.GetModel(AreaPath);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00007950 File Offset: 0x00006950
		public JC_Config GetModel(string AreaPath, string DomainName)
		{
			return this.dal.GetModel(AreaPath, DomainName);
		}

		// Token: 0x04000019 RID: 25
		private readonly IJC_Config dal = DataAccess.CreateJC_Config();
	}
}
