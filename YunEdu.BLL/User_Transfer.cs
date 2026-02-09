using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x020000A0 RID: 160
	public class User_Transfer
	{
		// Token: 0x06000A90 RID: 2704 RVA: 0x00033398 File Offset: 0x00032398
		public bool Exists(Guid TransferID)
		{
			return this.dal.Exists(TransferID);
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x000333B6 File Offset: 0x000323B6
		public void Add(YunEdu.Model.User_Transfer model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x000333C8 File Offset: 0x000323C8
		public bool Update(YunEdu.Model.User_Transfer model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x000333E8 File Offset: 0x000323E8
		public bool Delete(Guid TransferID)
		{
			return this.dal.Delete(TransferID);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00033408 File Offset: 0x00032408
		public bool DeleteList(string TransferIDlist)
		{
			return this.dal.DeleteList(TransferIDlist);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00033428 File Offset: 0x00032428
		public YunEdu.Model.User_Transfer GetModel(Guid TransferID)
		{
			return this.dal.GetModel(TransferID);
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00033448 File Offset: 0x00032448
		public YunEdu.Model.User_Transfer GetModelByCache(Guid TransferID)
		{
			string cacheKey = "User_TransferModel-" + TransferID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(TransferID);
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
			return (YunEdu.Model.User_Transfer)obj;
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x000334E4 File Offset: 0x000324E4
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00033504 File Offset: 0x00032504
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00033524 File Offset: 0x00032524
		public List<YunEdu.Model.User_Transfer> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00033558 File Offset: 0x00032558
		public List<YunEdu.Model.User_Transfer> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.User_Transfer> list = new List<YunEdu.Model.User_Transfer>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.User_Transfer user_Transfer = new YunEdu.Model.User_Transfer();
					if (dt.Rows[i]["TransferID"].ToString() != "")
					{
						user_Transfer.TransferID = new Guid(dt.Rows[i]["TransferID"].ToString());
					}
					if (dt.Rows[i]["UserID"].ToString() != "")
					{
						user_Transfer.UserID = new Guid(dt.Rows[i]["UserID"].ToString());
					}
					user_Transfer.OldColumnPath = dt.Rows[i]["OldColumnPath"].ToString();
					user_Transfer.NewColumnPath = dt.Rows[i]["NewColumnPath"].ToString();
					if (dt.Rows[i]["IsSubmit"].ToString() != "")
					{
						if (dt.Rows[i]["IsSubmit"].ToString() == "1" || dt.Rows[i]["IsSubmit"].ToString().ToLower() == "true")
						{
							user_Transfer.IsSubmit = new bool?(true);
						}
						else
						{
							user_Transfer.IsSubmit = new bool?(false);
						}
					}
					if (dt.Rows[i]["CountySubmitBy"].ToString() != "")
					{
						user_Transfer.CountySubmitBy = new Guid(dt.Rows[i]["CountySubmitBy"].ToString());
					}
					if (dt.Rows[i]["CountySubmitTime"].ToString() != "")
					{
						user_Transfer.CountySubmitTime = new DateTime?(DateTime.Parse(dt.Rows[i]["CountySubmitTime"].ToString()));
					}
					if (dt.Rows[i]["IsPassed"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassed"].ToString() == "1" || dt.Rows[i]["IsPassed"].ToString().ToLower() == "true")
						{
							user_Transfer.IsPassed = new bool?(true);
						}
						else
						{
							user_Transfer.IsPassed = new bool?(false);
						}
					}
					if (dt.Rows[i]["PassBy"].ToString() != "")
					{
						user_Transfer.PassBy = new Guid(dt.Rows[i]["PassBy"].ToString());
					}
					if (dt.Rows[i]["PassTime"].ToString() != "")
					{
						user_Transfer.PassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["PassTime"].ToString()));
					}
					user_Transfer.PassComments = dt.Rows[i]["PassComments"].ToString();
					if (dt.Rows[i]["IsCountyConfirm"].ToString() != "")
					{
						if (dt.Rows[i]["IsCountyConfirm"].ToString() == "1" || dt.Rows[i]["IsCountyConfirm"].ToString().ToLower() == "true")
						{
							user_Transfer.IsCountyConfirm = new bool?(true);
						}
						else
						{
							user_Transfer.IsCountyConfirm = new bool?(false);
						}
					}
					if (dt.Rows[i]["CountyConfirmBy"].ToString() != "")
					{
						user_Transfer.CountyConfirmBy = new Guid(dt.Rows[i]["CountyConfirmBy"].ToString());
					}
					if (dt.Rows[i]["CountyConfirmTime"].ToString() != "")
					{
						user_Transfer.CountyConfirmTime = new DateTime?(DateTime.Parse(dt.Rows[i]["CountyConfirmTime"].ToString()));
					}
					list.Add(user_Transfer);
				}
			}
			return list;
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00033AFC File Offset: 0x00032AFC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0400009F RID: 159
		private readonly YunEdu.DAL.User_Transfer dal = new YunEdu.DAL.User_Transfer();
	}
}
