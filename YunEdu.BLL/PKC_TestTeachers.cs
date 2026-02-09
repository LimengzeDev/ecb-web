using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000061 RID: 97
	public class PKC_TestTeachers
	{
		// Token: 0x0600066A RID: 1642 RVA: 0x00016FEC File Offset: 0x00015FEC
		public bool Exists(Guid TestTeacherId)
		{
			return this.dal.Exists(TestTeacherId);
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0001700C File Offset: 0x0001600C
		public bool Add(PKC_TestTeachers model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0001702C File Offset: 0x0001602C
		public bool Update(PKC_TestTeachers model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0001704C File Offset: 0x0001604C
		public bool Delete(Guid TestTeacherId)
		{
			return this.dal.Delete(TestTeacherId);
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0001706C File Offset: 0x0001606C
		public bool DeleteList(string TestTeacherIdlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(TestTeacherIdlist, 0L, ','));
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00017094 File Offset: 0x00016094
		public PKC_TestTeachers GetModel(Guid TestTeacherId)
		{
			return this.dal.GetModel(TestTeacherId);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x000170B4 File Offset: 0x000160B4
		public PKC_TestTeachers GetModelByCache(Guid TestTeacherId)
		{
			string cacheKey = "PKC_TestTeachersModel-" + TestTeacherId;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(TestTeacherId);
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
			return (PKC_TestTeachers)obj;
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00017150 File Offset: 0x00016150
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00017170 File Offset: 0x00016170
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00017190 File Offset: 0x00016190
		public List<PKC_TestTeachers> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x000171C4 File Offset: 0x000161C4
		public List<PKC_TestTeachers> DataTableToList(DataTable dt)
		{
			List<PKC_TestTeachers> list = new List<PKC_TestTeachers>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					PKC_TestTeachers pkc_TestTeachers = this.dal.DataRowToModel(dt.Rows[i]);
					if (pkc_TestTeachers != null)
					{
						list.Add(pkc_TestTeachers);
					}
				}
			}
			return list;
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0001723C File Offset: 0x0001623C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0001725C File Offset: 0x0001625C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0001727C File Offset: 0x0001627C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x000172A0 File Offset: 0x000162A0
		public bool DeleteAll(Guid TestId)
		{
			return this.dal.DeleteAll(TestId);
		}

		// Token: 0x04000060 RID: 96
		private readonly IPKC_TestTeachers dal = DataAccess.CreatePKC_TestTeachers();
	}
}
