using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000022 RID: 34
	public class JC_GradeLeader
	{
		// Token: 0x06000223 RID: 547 RVA: 0x000099D4 File Offset: 0x000089D4
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x000099F4 File Offset: 0x000089F4
		public bool Add(JC_GradeLeader model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00009A14 File Offset: 0x00008A14
		public bool Update(JC_GradeLeader model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00009A34 File Offset: 0x00008A34
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00009A54 File Offset: 0x00008A54
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(IDlist);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00009A74 File Offset: 0x00008A74
		public JC_GradeLeader GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00009A94 File Offset: 0x00008A94
		public JC_GradeLeader GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_GradeLeaderModel-" + ID;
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
			return (JC_GradeLeader)obj;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00009B30 File Offset: 0x00008B30
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00009B50 File Offset: 0x00008B50
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00009B70 File Offset: 0x00008B70
		public List<JC_GradeLeader> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00009BA4 File Offset: 0x00008BA4
		public List<JC_GradeLeader> DataTableToList(DataTable dt)
		{
			List<JC_GradeLeader> list = new List<JC_GradeLeader>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_GradeLeader jc_GradeLeader = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_GradeLeader != null)
					{
						list.Add(jc_GradeLeader);
					}
				}
			}
			return list;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00009C1C File Offset: 0x00008C1C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00009C3C File Offset: 0x00008C3C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00009C5C File Offset: 0x00008C5C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000021 RID: 33
		private readonly IJC_GradeLeader dal = DataAccess.CreateJC_GradeLeader();
	}
}
