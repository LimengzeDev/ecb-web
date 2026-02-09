using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000005 RID: 5
	public class aspnet_Feedback
	{
		// Token: 0x0600002F RID: 47 RVA: 0x00002848 File Offset: 0x00001848
		public bool Exists(Guid id)
		{
			return this.dal.Exists(id);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002868 File Offset: 0x00001868
		public bool Add(YunEdu.Model.aspnet_Feedback model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002888 File Offset: 0x00001888
		public bool Update(YunEdu.Model.aspnet_Feedback model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000028A8 File Offset: 0x000018A8
		public bool Delete(Guid id)
		{
			return this.dal.Delete(id);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000028C8 File Offset: 0x000018C8
		public bool DeleteList(string idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(idlist, 0L, ','));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000028F0 File Offset: 0x000018F0
		public YunEdu.Model.aspnet_Feedback GetModel(Guid id)
		{
			return this.dal.GetModel(id);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002910 File Offset: 0x00001910
		public YunEdu.Model.aspnet_Feedback GetModelByCache(Guid id)
		{
			string cacheKey = "aspnet_FeedbackModel-" + id;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(id);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (YunEdu.Model.aspnet_Feedback)obj;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000029AC File Offset: 0x000019AC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000029CC File Offset: 0x000019CC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000029EC File Offset: 0x000019EC
		public List<YunEdu.Model.aspnet_Feedback> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002A20 File Offset: 0x00001A20
		public List<YunEdu.Model.aspnet_Feedback> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_Feedback> list = new List<YunEdu.Model.aspnet_Feedback>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_Feedback aspnet_Feedback = this.dal.DataRowToModel(dt.Rows[i]);
					if (aspnet_Feedback != null)
					{
						list.Add(aspnet_Feedback);
					}
				}
			}
			return list;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002A98 File Offset: 0x00001A98
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002AB8 File Offset: 0x00001AB8
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002AD8 File Offset: 0x00001AD8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000004 RID: 4
		private readonly YunEdu.DAL.aspnet_Feedback dal = new YunEdu.DAL.aspnet_Feedback();
	}
}
