using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000085 RID: 133
	public class Train_Configs
	{
		// Token: 0x060008E5 RID: 2277 RVA: 0x00022D18 File Offset: 0x00021D18
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00022D38 File Offset: 0x00021D38
		public bool Exists(int TrainConfigId)
		{
			return this.dal.Exists(TrainConfigId);
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00022D58 File Offset: 0x00021D58
		public int Add(YunEdu.Model.Train_Configs model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x00022D78 File Offset: 0x00021D78
		public bool Update(YunEdu.Model.Train_Configs model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00022D98 File Offset: 0x00021D98
		public bool Delete(int TrainConfigId)
		{
			return this.dal.Delete(TrainConfigId);
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x00022DB8 File Offset: 0x00021DB8
		public bool DeleteList(string TrainConfigIdlist)
		{
			return this.dal.DeleteList(TrainConfigIdlist);
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00022DD8 File Offset: 0x00021DD8
		public YunEdu.Model.Train_Configs GetModel(int TrainConfigId)
		{
			return this.dal.GetModel(TrainConfigId);
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00022DF8 File Offset: 0x00021DF8
		public YunEdu.Model.Train_Configs GetModelByCache(int TrainConfigId)
		{
			string cacheKey = "Train_ConfigsModel-" + TrainConfigId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(TrainConfigId);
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
			return (YunEdu.Model.Train_Configs)obj;
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x00022E94 File Offset: 0x00021E94
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00022EB4 File Offset: 0x00021EB4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00022ED4 File Offset: 0x00021ED4
		public List<YunEdu.Model.Train_Configs> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00022F08 File Offset: 0x00021F08
		public List<YunEdu.Model.Train_Configs> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Train_Configs> list = new List<YunEdu.Model.Train_Configs>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Train_Configs train_Configs = new YunEdu.Model.Train_Configs();
					if (dt.Rows[i]["TrainConfigId"] != null && dt.Rows[i]["TrainConfigId"].ToString() != "")
					{
						train_Configs.TrainConfigId = int.Parse(dt.Rows[i]["TrainConfigId"].ToString());
					}
					if (dt.Rows[i]["ColumnId"] != null && dt.Rows[i]["ColumnId"].ToString() != "")
					{
						train_Configs.ColumnId = new int?(int.Parse(dt.Rows[i]["ColumnId"].ToString()));
					}
					if (dt.Rows[i]["ColumnPath"] != null && dt.Rows[i]["ColumnPath"].ToString() != "")
					{
						train_Configs.ColumnPath = dt.Rows[i]["ColumnPath"].ToString();
					}
					if (dt.Rows[i]["CreditNum"] != null && dt.Rows[i]["CreditNum"].ToString() != "")
					{
						train_Configs.CreditNum = new int?(int.Parse(dt.Rows[i]["CreditNum"].ToString()));
					}
					if (dt.Rows[i]["CreditNumOption"] != null && dt.Rows[i]["CreditNumOption"].ToString() != "")
					{
						train_Configs.CreditNumOption = new int?(int.Parse(dt.Rows[i]["CreditNumOption"].ToString()));
					}
					if (dt.Rows[i]["CreateDate"] != null && dt.Rows[i]["CreateDate"].ToString() != "")
					{
						train_Configs.CreateDate = new DateTime?(DateTime.Parse(dt.Rows[i]["CreateDate"].ToString()));
					}
					if (dt.Rows[i]["Year"] != null && dt.Rows[i]["Year"].ToString() != "")
					{
						train_Configs.Year = new int?(int.Parse(dt.Rows[i]["Year"].ToString()));
					}
					if (dt.Rows[i]["IsCheck"] != null && dt.Rows[i]["IsCheck"].ToString() != "")
					{
						if (dt.Rows[i]["IsCheck"].ToString() == "1" || dt.Rows[i]["IsCheck"].ToString().ToLower() == "true")
						{
							train_Configs.IsCheck = new bool?(true);
						}
						else
						{
							train_Configs.IsCheck = new bool?(false);
						}
					}
					if (dt.Rows[i]["IsCheckDate"] != null && dt.Rows[i]["IsCheckDate"].ToString() != "")
					{
						train_Configs.IsCheckDate = new DateTime?(DateTime.Parse(dt.Rows[i]["IsCheckDate"].ToString()));
					}
					list.Add(train_Configs);
				}
			}
			return list;
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x000233E8 File Offset: 0x000223E8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00023408 File Offset: 0x00022408
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00023428 File Offset: 0x00022428
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000084 RID: 132
		private readonly YunEdu.DAL.Train_Configs dal = new YunEdu.DAL.Train_Configs();
	}
}
