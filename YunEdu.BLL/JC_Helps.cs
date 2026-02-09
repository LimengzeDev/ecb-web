using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000024 RID: 36
	public class JC_Helps
	{
		// Token: 0x06000243 RID: 579 RVA: 0x00009F98 File Offset: 0x00008F98
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00009FB8 File Offset: 0x00008FB8
		public bool Add(JC_Helps model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00009FD8 File Offset: 0x00008FD8
		public bool Update(JC_Helps model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00009FF8 File Offset: 0x00008FF8
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000A018 File Offset: 0x00009018
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000A040 File Offset: 0x00009040
		public JC_Helps GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000A060 File Offset: 0x00009060
		public JC_Helps GetModelByCache(Guid Id)
		{
			string cacheKey = "JC_HelpsModel-" + Id;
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
			return (JC_Helps)obj;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000A0FC File Offset: 0x000090FC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000A11C File Offset: 0x0000911C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000A13C File Offset: 0x0000913C
		public List<JC_Helps> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000A170 File Offset: 0x00009170
		public List<JC_Helps> DataTableToList(DataTable dt)
		{
			List<JC_Helps> list = new List<JC_Helps>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_Helps jc_Helps = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_Helps != null)
					{
						list.Add(jc_Helps);
					}
				}
			}
			return list;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000A1E8 File Offset: 0x000091E8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000A208 File Offset: 0x00009208
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000A228 File Offset: 0x00009228
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000A24C File Offset: 0x0000924C
		public bool Exists(string ModuleId)
		{
			return this.dal.Exists(ModuleId);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000A26C File Offset: 0x0000926C
		public bool Exists(string ModuleId, Guid RoleId)
		{
			return this.dal.Exists(ModuleId, RoleId);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000A28C File Offset: 0x0000928C
		public JC_Helps GetModel(string ModuleId)
		{
			return this.dal.GetModel(ModuleId);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000A2AC File Offset: 0x000092AC
		public JC_Helps GetModel(string ModuleId, Guid RoleId)
		{
			return this.dal.GetModel(ModuleId, RoleId);
		}

		// Token: 0x04000023 RID: 35
		private readonly IJC_Helps dal = DataAccess.CreateJC_Helps();
	}
}
