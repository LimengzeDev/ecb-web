using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000015 RID: 21
	public class JC_AwardsAttachment
	{
		// Token: 0x0600013C RID: 316 RVA: 0x0000675C File Offset: 0x0000575C
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000677C File Offset: 0x0000577C
		public bool Add(JC_AwardsAttachment model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000679C File Offset: 0x0000579C
		public bool Update(JC_AwardsAttachment model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000067BC File Offset: 0x000057BC
		public bool Delete(Guid HonorCode, string idlist = "")
		{
			return this.dal.Delete(HonorCode, idlist);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000067DC File Offset: 0x000057DC
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00006804 File Offset: 0x00005804
		public JC_AwardsAttachment GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00006824 File Offset: 0x00005824
		public JC_AwardsAttachment GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_AwardsAttachmentModel-" + ID;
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
			return (JC_AwardsAttachment)obj;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000068C0 File Offset: 0x000058C0
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000068E0 File Offset: 0x000058E0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00006900 File Offset: 0x00005900
		public List<JC_AwardsAttachment> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00006934 File Offset: 0x00005934
		public List<JC_AwardsAttachment> DataTableToList(DataTable dt)
		{
			List<JC_AwardsAttachment> list = new List<JC_AwardsAttachment>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_AwardsAttachment jc_AwardsAttachment = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_AwardsAttachment != null)
					{
						list.Add(jc_AwardsAttachment);
					}
				}
			}
			return list;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000069AC File Offset: 0x000059AC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000069CC File Offset: 0x000059CC
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000069EC File Offset: 0x000059EC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000014 RID: 20
		private readonly IJC_AwardsAttachment dal = DataAccess.CreateJC_AwardsAttachment();
	}
}
