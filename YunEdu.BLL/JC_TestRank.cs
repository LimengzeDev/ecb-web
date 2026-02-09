using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000048 RID: 72
	public class JC_TestRank
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x00011414 File Offset: 0x00010414
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00011434 File Offset: 0x00010434
		public bool Add(JC_TestRank model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00011454 File Offset: 0x00010454
		public bool Update(JC_TestRank model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00011474 File Offset: 0x00010474
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00011494 File Offset: 0x00010494
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x000114BC File Offset: 0x000104BC
		public JC_TestRank GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x000114DC File Offset: 0x000104DC
		public JC_TestRank GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_TestRankModel-" + ID;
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
			return (JC_TestRank)obj;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00011578 File Offset: 0x00010578
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00011598 File Offset: 0x00010598
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x000115B8 File Offset: 0x000105B8
		public List<JC_TestRank> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x000115EC File Offset: 0x000105EC
		public List<JC_TestRank> DataTableToList(DataTable dt)
		{
			List<JC_TestRank> list = new List<JC_TestRank>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_TestRank jc_TestRank = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_TestRank != null)
					{
						list.Add(jc_TestRank);
					}
				}
			}
			return list;
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00011664 File Offset: 0x00010664
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00011684 File Offset: 0x00010684
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x000116A4 File Offset: 0x000106A4
		public bool DeleteByTestId(Guid testId)
		{
			return this.dal.DeleteByTestId(testId);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x000116C4 File Offset: 0x000106C4
		public bool SetRank(Guid testId)
		{
			return this.dal.SetRank(testId);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x000116E4 File Offset: 0x000106E4
		public DataTable GetRank(int top, string gradeId, string classId, string testList, out Dictionary<string, string> value)
		{
			return this.dal.GetRank(top, gradeId, classId, testList, out value);
		}

		// Token: 0x04000047 RID: 71
		private readonly IJC_TestRank dal = DataAccess.CreateJC_TestRank();
	}
}
