using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000087 RID: 135
	public class Train_Experts
	{
		// Token: 0x06000904 RID: 2308 RVA: 0x000245FC File Offset: 0x000235FC
		public bool Exists(Guid ExpertID)
		{
			return this.dal.Exists(ExpertID);
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0002461A File Offset: 0x0002361A
		public void Add(YunEdu.Model.Train_Experts model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0002462C File Offset: 0x0002362C
		public bool Update(YunEdu.Model.Train_Experts model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0002464C File Offset: 0x0002364C
		public bool Delete(Guid ExpertID)
		{
			return this.dal.Delete(ExpertID);
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0002466C File Offset: 0x0002366C
		public bool DeleteList(string ExpertIDlist)
		{
			return this.dal.DeleteList(ExpertIDlist);
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x0002468C File Offset: 0x0002368C
		public YunEdu.Model.Train_Experts GetModel(Guid ExpertID)
		{
			return this.dal.GetModel(ExpertID);
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x000246AC File Offset: 0x000236AC
		public YunEdu.Model.Train_Experts GetModelByCache(Guid ExpertID)
		{
			string cacheKey = "Train_ExpertsModel-" + ExpertID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ExpertID);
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
			return (YunEdu.Model.Train_Experts)obj;
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00024748 File Offset: 0x00023748
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00024768 File Offset: 0x00023768
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x00024788 File Offset: 0x00023788
		public List<YunEdu.Model.Train_Experts> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x000247BC File Offset: 0x000237BC
		public List<YunEdu.Model.Train_Experts> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Train_Experts> list = new List<YunEdu.Model.Train_Experts>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Train_Experts train_Experts = new YunEdu.Model.Train_Experts();
					if (dt.Rows[i]["ExpertID"] != null && dt.Rows[i]["ExpertID"].ToString() != "")
					{
						train_Experts.ExpertID = new Guid(dt.Rows[i]["ExpertID"].ToString());
					}
					if (dt.Rows[i]["ExpertName"] != null && dt.Rows[i]["ExpertName"].ToString() != "")
					{
						train_Experts.ExpertName = dt.Rows[i]["ExpertName"].ToString();
					}
					if (dt.Rows[i]["ExpertNo"] != null && dt.Rows[i]["ExpertNo"].ToString() != "")
					{
						train_Experts.ExpertNo = dt.Rows[i]["ExpertNo"].ToString();
					}
					if (dt.Rows[i]["ExpertPwd"] != null && dt.Rows[i]["ExpertPwd"].ToString() != "")
					{
						train_Experts.ExpertPwd = dt.Rows[i]["ExpertPwd"].ToString();
					}
					if (dt.Rows[i]["UserId"] != null && dt.Rows[i]["UserId"].ToString() != "")
					{
						train_Experts.UserId = new Guid(dt.Rows[i]["UserId"].ToString());
					}
					if (dt.Rows[i]["Sex"] != null && dt.Rows[i]["Sex"].ToString() != "")
					{
						train_Experts.Sex = dt.Rows[i]["Sex"].ToString();
					}
					if (dt.Rows[i]["ExperSummary"] != null && dt.Rows[i]["ExperSummary"].ToString() != "")
					{
						train_Experts.ExperSummary = dt.Rows[i]["ExperSummary"].ToString();
					}
					if (dt.Rows[i]["IdCard"] != null && dt.Rows[i]["IdCard"].ToString() != "")
					{
						train_Experts.IdCard = dt.Rows[i]["IdCard"].ToString();
					}
					if (dt.Rows[i]["ExperPeriod"] != null && dt.Rows[i]["ExperPeriod"].ToString() != "")
					{
						train_Experts.ExperPeriod = dt.Rows[i]["ExperPeriod"].ToString();
					}
					if (dt.Rows[i]["ExperSubject"] != null && dt.Rows[i]["ExperSubject"].ToString() != "")
					{
						train_Experts.ExperSubject = dt.Rows[i]["ExperSubject"].ToString();
					}
					if (dt.Rows[i]["ExperResearch"] != null && dt.Rows[i]["ExperResearch"].ToString() != "")
					{
						train_Experts.ExperResearch = dt.Rows[i]["ExperResearch"].ToString();
					}
					if (dt.Rows[i]["OrgID"] != null && dt.Rows[i]["OrgID"].ToString() != "")
					{
						train_Experts.OrgID = new Guid(dt.Rows[i]["OrgID"].ToString());
					}
					if (dt.Rows[i]["CreateTime"] != null && dt.Rows[i]["CreateTime"].ToString() != "")
					{
						train_Experts.CreateTime = new DateTime?(DateTime.Parse(dt.Rows[i]["CreateTime"].ToString()));
					}
					if (dt.Rows[i]["ColumnPath"] != null && dt.Rows[i]["ColumnPath"].ToString() != "")
					{
						train_Experts.ColumnPath = dt.Rows[i]["ColumnPath"].ToString();
					}
					if (dt.Rows[i]["IsSendCheck"] != null && dt.Rows[i]["IsSendCheck"].ToString() != "")
					{
						if (dt.Rows[i]["IsSendCheck"].ToString() == "1" || dt.Rows[i]["IsSendCheck"].ToString().ToLower() == "true")
						{
							train_Experts.IsSendCheck = new bool?(true);
						}
						else
						{
							train_Experts.IsSendCheck = new bool?(false);
						}
					}
					if (dt.Rows[i]["SendCheckTime"] != null && dt.Rows[i]["SendCheckTime"].ToString() != "")
					{
						train_Experts.SendCheckTime = new DateTime?(DateTime.Parse(dt.Rows[i]["SendCheckTime"].ToString()));
					}
					if (dt.Rows[i]["SendCheckBy"] != null && dt.Rows[i]["SendCheckBy"].ToString() != "")
					{
						train_Experts.SendCheckBy = new Guid(dt.Rows[i]["SendCheckBy"].ToString());
					}
					if (dt.Rows[i]["IsPassed"] != null && dt.Rows[i]["IsPassed"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassed"].ToString() == "1" || dt.Rows[i]["IsPassed"].ToString().ToLower() == "true")
						{
							train_Experts.IsPassed = new bool?(true);
						}
						else
						{
							train_Experts.IsPassed = new bool?(false);
						}
					}
					if (dt.Rows[i]["PassTime"] != null && dt.Rows[i]["PassTime"].ToString() != "")
					{
						train_Experts.PassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["PassTime"].ToString()));
					}
					if (dt.Rows[i]["PassBy"] != null && dt.Rows[i]["PassBy"].ToString() != "")
					{
						train_Experts.PassBy = new Guid(dt.Rows[i]["PassBy"].ToString());
					}
					if (dt.Rows[i]["ColumnId"] != null && dt.Rows[i]["ColumnId"].ToString() != "")
					{
						train_Experts.ColumnId = new int?(int.Parse(dt.Rows[i]["ColumnId"].ToString()));
					}
					if (dt.Rows[i]["Mobile"] != null && dt.Rows[i]["Mobile"].ToString() != "")
					{
						train_Experts.Mobile = dt.Rows[i]["Mobile"].ToString();
					}
					if (dt.Rows[i]["Telephone"] != null && dt.Rows[i]["Telephone"].ToString() != "")
					{
						train_Experts.Telephone = dt.Rows[i]["Telephone"].ToString();
					}
					if (dt.Rows[i]["UserPhoto"] != null && dt.Rows[i]["UserPhoto"].ToString() != "")
					{
						train_Experts.UserPhoto = dt.Rows[i]["UserPhoto"].ToString();
					}
					if (dt.Rows[i]["Address"] != null && dt.Rows[i]["Address"].ToString() != "")
					{
						train_Experts.Address = dt.Rows[i]["Address"].ToString();
					}
					if (dt.Rows[i]["PostCode"] != null && dt.Rows[i]["PostCode"].ToString() != "")
					{
						train_Experts.PostCode = dt.Rows[i]["PostCode"].ToString();
					}
					if (dt.Rows[i]["Version"] != null && dt.Rows[i]["Version"].ToString() != "")
					{
						train_Experts.Version = new int?(int.Parse(dt.Rows[i]["Version"].ToString()));
					}
					if (dt.Rows[i]["Postion"] != null && dt.Rows[i]["Postion"].ToString() != "")
					{
						train_Experts.Postion = dt.Rows[i]["Postion"].ToString();
					}
					if (dt.Rows[i]["Email"] != null && dt.Rows[i]["Email"].ToString() != "")
					{
						train_Experts.Email = dt.Rows[i]["Email"].ToString();
					}
					if (dt.Rows[i]["Birthday"] != null && dt.Rows[i]["Birthday"].ToString() != "")
					{
						train_Experts.Birthday = new DateTime?(DateTime.Parse(dt.Rows[i]["Birthday"].ToString()));
					}
					if (dt.Rows[i]["Degree"] != null && dt.Rows[i]["Degree"].ToString() != "")
					{
						train_Experts.Degree = dt.Rows[i]["Degree"].ToString();
					}
					if (dt.Rows[i]["Major"] != null && dt.Rows[i]["Major"].ToString() != "")
					{
						train_Experts.Major = dt.Rows[i]["Major"].ToString();
					}
					list.Add(train_Experts);
				}
			}
			return list;
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x000256F0 File Offset: 0x000246F0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00025710 File Offset: 0x00024710
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00025730 File Offset: 0x00024730
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000086 RID: 134
		private readonly YunEdu.DAL.Train_Experts dal = new YunEdu.DAL.Train_Experts();
	}
}
