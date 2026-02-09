using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200004E RID: 78
	public class JC_UserTimeTable
	{
		// Token: 0x06000535 RID: 1333 RVA: 0x000131F4 File Offset: 0x000121F4
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00013214 File Offset: 0x00012214
		public bool Add(JC_UserTimeTable model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00013234 File Offset: 0x00012234
		public bool Update(JC_UserTimeTable model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00013254 File Offset: 0x00012254
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00013274 File Offset: 0x00012274
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001329C File Offset: 0x0001229C
		public JC_UserTimeTable GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x000132BC File Offset: 0x000122BC
		public JC_UserTimeTable GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_UserTimeTableModel-" + ID;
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
			return (JC_UserTimeTable)obj;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00013358 File Offset: 0x00012358
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00013378 File Offset: 0x00012378
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00013398 File Offset: 0x00012398
		public List<JC_UserTimeTable> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x000133CC File Offset: 0x000123CC
		public List<JC_UserTimeTable> DataTableToList(DataTable dt)
		{
			List<JC_UserTimeTable> list = new List<JC_UserTimeTable>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_UserTimeTable jc_UserTimeTable = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_UserTimeTable != null)
					{
						list.Add(jc_UserTimeTable);
					}
				}
			}
			return list;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00013444 File Offset: 0x00012444
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00013464 File Offset: 0x00012464
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00013484 File Offset: 0x00012484
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x000134A8 File Offset: 0x000124A8
		public bool Delete(Guid UserID, Guid TermID)
		{
			return this.dal.Delete(UserID, TermID);
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x000134C8 File Offset: 0x000124C8
		public string GetCurrentTermByTableID(string UserID)
		{
			string result = string.Empty;
			JC_StudentInfos model = new JC_StudentInfos().GetModel(new Guid(UserID));
			if (model != null)
			{
				DataSet currentTerm = new JC_TermInfos().GetCurrentTerm(model.ColumnId.ToString());
				if (currentTerm.Tables[0].Rows.Count > 0)
				{
					DataSet list = new JC_UserTimeTable().GetList(string.Concat(new object[]
					{
						"UserID='",
						model.ID,
						"' and TermID='",
						currentTerm.Tables[0].Rows[0]["ID"],
						"'"
					}));
					if (list.Tables[0].Rows.Count > 0)
					{
						result = list.Tables[0].Rows[0]["ID"].ToString();
					}
				}
			}
			return result;
		}

		// Token: 0x0400004D RID: 77
		private readonly IJC_UserTimeTable dal = DataAccess.CreateJC_UserTimeTable();
	}
}
