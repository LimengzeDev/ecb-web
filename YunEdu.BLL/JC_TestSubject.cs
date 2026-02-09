using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000049 RID: 73
	public class JC_TestSubject
	{
		// Token: 0x060004BD RID: 1213 RVA: 0x00011720 File Offset: 0x00010720
		public bool Exists(Guid TestID)
		{
			return this.dal.Exists(TestID);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00011740 File Offset: 0x00010740
		public bool Add(JC_TestSubject model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00011760 File Offset: 0x00010760
		public bool Update(JC_TestSubject model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00011780 File Offset: 0x00010780
		public bool Delete(Guid TestID)
		{
			return this.dal.Delete(TestID);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000117A0 File Offset: 0x000107A0
		public bool Delete(Guid TestID, Guid ClassID)
		{
			return this.dal.Delete(TestID, ClassID);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x000117C0 File Offset: 0x000107C0
		public bool DeleteList(string TestIDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(TestIDlist, 0L, ','));
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x000117E8 File Offset: 0x000107E8
		public JC_TestSubject GetModel(Guid TestID)
		{
			return this.dal.GetModel(TestID);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00011808 File Offset: 0x00010808
		public JC_TestSubject GetModelByCache(Guid TestID)
		{
			string cacheKey = "JC_TestSubjectModel-" + TestID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(TestID);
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
			return (JC_TestSubject)obj;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x000118A4 File Offset: 0x000108A4
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x000118C4 File Offset: 0x000108C4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x000118E4 File Offset: 0x000108E4
		public List<JC_TestSubject> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00011918 File Offset: 0x00010918
		public List<JC_TestSubject> DataTableToList(DataTable dt)
		{
			List<JC_TestSubject> list = new List<JC_TestSubject>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_TestSubject jc_TestSubject = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_TestSubject != null)
					{
						list.Add(jc_TestSubject);
					}
				}
			}
			return list;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00011990 File Offset: 0x00010990
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x000119B0 File Offset: 0x000109B0
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x000119D0 File Offset: 0x000109D0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x000119F4 File Offset: 0x000109F4
		public DataTable GetTestSubject(Guid TestId)
		{
			return this.dal.GetTestSubject(TestId);
		}

		// Token: 0x04000048 RID: 72
		private readonly IJC_TestSubject dal = DataAccess.CreateJC_TestSubject();
	}
}
