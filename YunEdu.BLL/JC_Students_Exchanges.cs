using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200003F RID: 63
	public class JC_Students_Exchanges
	{
		// Token: 0x06000404 RID: 1028 RVA: 0x0000F4DC File Offset: 0x0000E4DC
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0000F4FC File Offset: 0x0000E4FC
		public bool Exists(int ExChangeId)
		{
			return this.dal.Exists(ExChangeId);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0000F51C File Offset: 0x0000E51C
		public int Add(JC_Students_Exchanges model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0000F53C File Offset: 0x0000E53C
		public bool Update(JC_Students_Exchanges model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0000F55C File Offset: 0x0000E55C
		public bool Delete(int ExChangeId)
		{
			return this.dal.Delete(ExChangeId);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0000F57C File Offset: 0x0000E57C
		public bool DeleteList(string ExChangeIdlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(ExChangeIdlist, 0L, ','));
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0000F5A4 File Offset: 0x0000E5A4
		public JC_Students_Exchanges GetModel(int ExChangeId)
		{
			return this.dal.GetModel(ExChangeId);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0000F5C4 File Offset: 0x0000E5C4
		public JC_Students_Exchanges GetModelByCache(int ExChangeId)
		{
			string cacheKey = "JC_Students_ExchangesModel-" + ExChangeId;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ExChangeId);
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
			return (JC_Students_Exchanges)obj;
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0000F660 File Offset: 0x0000E660
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0000F680 File Offset: 0x0000E680
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0000F6A0 File Offset: 0x0000E6A0
		public List<JC_Students_Exchanges> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0000F6D4 File Offset: 0x0000E6D4
		public List<JC_Students_Exchanges> DataTableToList(DataTable dt)
		{
			List<JC_Students_Exchanges> list = new List<JC_Students_Exchanges>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_Students_Exchanges jc_Students_Exchanges = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_Students_Exchanges != null)
					{
						list.Add(jc_Students_Exchanges);
					}
				}
			}
			return list;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0000F74C File Offset: 0x0000E74C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0000F76C File Offset: 0x0000E76C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0000F78C File Offset: 0x0000E78C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0000F7B0 File Offset: 0x0000E7B0
		public bool TransferStudent(int columnid, Guid studentid, Guid gradeId, Guid classId)
		{
			return this.dal.TransferStudent(columnid, studentid, gradeId, classId);
		}

		// Token: 0x0400003E RID: 62
		private readonly IJC_Students_Exchanges dal = DataAccess.CreateJC_Students_Exchanges();
	}
}
