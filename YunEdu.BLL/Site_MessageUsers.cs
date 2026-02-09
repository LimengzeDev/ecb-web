using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000068 RID: 104
	public class Site_MessageUsers
	{
		// Token: 0x060006DB RID: 1755 RVA: 0x00018A68 File Offset: 0x00017A68
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00018A88 File Offset: 0x00017A88
		public bool Exists(int MessageUserId)
		{
			return this.dal.Exists(MessageUserId);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00018AA8 File Offset: 0x00017AA8
		public int Add(YunEdu.Model.Site_MessageUsers model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00018AC8 File Offset: 0x00017AC8
		public bool Update(YunEdu.Model.Site_MessageUsers model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00018AE8 File Offset: 0x00017AE8
		public bool Delete(int MessageUserId)
		{
			return this.dal.Delete(MessageUserId);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00018B08 File Offset: 0x00017B08
		public bool DeleteList(string MessageUserIdlist)
		{
			return this.dal.DeleteList(MessageUserIdlist);
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00018B28 File Offset: 0x00017B28
		public YunEdu.Model.Site_MessageUsers GetModel(int MessageUserId)
		{
			return this.dal.GetModel(MessageUserId);
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00018B48 File Offset: 0x00017B48
		public YunEdu.Model.Site_MessageUsers GetModel(Guid UserId, Guid MessageId)
		{
			return this.dal.GetModel(UserId, MessageId);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00018B68 File Offset: 0x00017B68
		public YunEdu.Model.Site_MessageUsers GetModelByCache(int MessageUserId)
		{
			string cacheKey = "Site_MessageUsersModel-" + MessageUserId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(MessageUserId);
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
			return (YunEdu.Model.Site_MessageUsers)obj;
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00018C04 File Offset: 0x00017C04
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00018C24 File Offset: 0x00017C24
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00018C44 File Offset: 0x00017C44
		public List<YunEdu.Model.Site_MessageUsers> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00018C78 File Offset: 0x00017C78
		public List<YunEdu.Model.Site_MessageUsers> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Site_MessageUsers> list = new List<YunEdu.Model.Site_MessageUsers>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Site_MessageUsers site_MessageUsers = new YunEdu.Model.Site_MessageUsers();
					if (dt.Rows[i]["MessageUserId"] != null && dt.Rows[i]["MessageUserId"].ToString() != "")
					{
						site_MessageUsers.MessageUserId = int.Parse(dt.Rows[i]["MessageUserId"].ToString());
					}
					if (dt.Rows[i]["ToUserId"] != null && dt.Rows[i]["ToUserId"].ToString() != "")
					{
						site_MessageUsers.ToUserId = new Guid(dt.Rows[i]["ToUserId"].ToString());
					}
					if (dt.Rows[i]["MessageId"] != null && dt.Rows[i]["MessageId"].ToString() != "")
					{
						site_MessageUsers.MessageId = new Guid(dt.Rows[i]["MessageId"].ToString());
					}
					if (dt.Rows[i]["IsReaded"] != null && dt.Rows[i]["IsReaded"].ToString() != "")
					{
						if (dt.Rows[i]["IsReaded"].ToString() == "1" || dt.Rows[i]["IsReaded"].ToString().ToLower() == "true")
						{
							site_MessageUsers.IsReaded = true;
						}
						else
						{
							site_MessageUsers.IsReaded = false;
						}
					}
					if (dt.Rows[i]["LastReadTime"] != null && dt.Rows[i]["LastReadTime"].ToString() != "")
					{
						site_MessageUsers.LastReadTime = new DateTime?(DateTime.Parse(dt.Rows[i]["LastReadTime"].ToString()));
					}
					if (dt.Rows[i]["IsFinished"] != null && dt.Rows[i]["IsFinished"].ToString() != "")
					{
						if (dt.Rows[i]["IsFinished"].ToString() == "1" || dt.Rows[i]["IsFinished"].ToString().ToLower() == "true")
						{
							site_MessageUsers.IsFinished = true;
						}
						else
						{
							site_MessageUsers.IsFinished = false;
						}
					}
					if (dt.Rows[i]["FinishedTime"] != null && dt.Rows[i]["FinishedTime"].ToString() != "")
					{
						site_MessageUsers.FinishedTime = new DateTime?(DateTime.Parse(dt.Rows[i]["FinishedTime"].ToString()));
					}
					list.Add(site_MessageUsers);
				}
			}
			return list;
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x000190A4 File Offset: 0x000180A4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x000190C4 File Offset: 0x000180C4
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x000190E4 File Offset: 0x000180E4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000067 RID: 103
		private readonly YunEdu.DAL.Site_MessageUsers dal = new YunEdu.DAL.Site_MessageUsers();
	}
}
