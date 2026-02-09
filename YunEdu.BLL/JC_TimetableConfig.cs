using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200004D RID: 77
	public class JC_TimetableConfig
	{
		// Token: 0x06000525 RID: 1317 RVA: 0x00012F08 File Offset: 0x00011F08
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00012F28 File Offset: 0x00011F28
		public bool Add(JC_TimetableConfig model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00012F48 File Offset: 0x00011F48
		public bool Update(JC_TimetableConfig model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00012F68 File Offset: 0x00011F68
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00012F88 File Offset: 0x00011F88
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00012FB0 File Offset: 0x00011FB0
		public JC_TimetableConfig GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00012FD0 File Offset: 0x00011FD0
		public JC_TimetableConfig GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_TimetableConfigModel-" + ID;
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
			return (JC_TimetableConfig)obj;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001306C File Offset: 0x0001206C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0001308C File Offset: 0x0001208C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x000130AC File Offset: 0x000120AC
		public List<JC_TimetableConfig> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x000130E0 File Offset: 0x000120E0
		public List<JC_TimetableConfig> DataTableToList(DataTable dt)
		{
			List<JC_TimetableConfig> list = new List<JC_TimetableConfig>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_TimetableConfig jc_TimetableConfig = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_TimetableConfig != null)
					{
						list.Add(jc_TimetableConfig);
					}
				}
			}
			return list;
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00013158 File Offset: 0x00012158
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00013178 File Offset: 0x00012178
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00013198 File Offset: 0x00012198
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x000131BC File Offset: 0x000121BC
		public DataTable GetGradeAttendceTime(Guid GradeId, int Week)
		{
			return this.dal.GetGradeAttendceTime(GradeId, Week);
		}

		// Token: 0x0400004C RID: 76
		private readonly IJC_TimetableConfig dal = DataAccess.CreateJC_TimetableConfig();
	}
}
