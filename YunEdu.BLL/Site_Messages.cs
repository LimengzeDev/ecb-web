using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000067 RID: 103
	public class Site_Messages
	{
		// Token: 0x060006CB RID: 1739 RVA: 0x000181B8 File Offset: 0x000171B8
		public bool Exists(Guid MessageId)
		{
			return this.dal.Exists(MessageId);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x000181D6 File Offset: 0x000171D6
		public void Add(YunEdu.Model.Site_Messages model)
		{
			this.dal.Add(model);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x000181E8 File Offset: 0x000171E8
		public bool Update(YunEdu.Model.Site_Messages model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00018208 File Offset: 0x00017208
		public bool Delete(Guid MessageId)
		{
			return this.dal.Delete(MessageId);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00018228 File Offset: 0x00017228
		public bool DeleteList(string MessageIdlist)
		{
			return this.dal.DeleteList(MessageIdlist);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00018248 File Offset: 0x00017248
		public YunEdu.Model.Site_Messages GetModel(Guid MessageId)
		{
			return this.dal.GetModel(MessageId);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00018268 File Offset: 0x00017268
		public YunEdu.Model.Site_Messages GetModelByCache(Guid MessageId)
		{
			string cacheKey = "Site_MessagesModel-" + MessageId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(MessageId);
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
			return (YunEdu.Model.Site_Messages)obj;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x00018304 File Offset: 0x00017304
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00018324 File Offset: 0x00017324
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00018344 File Offset: 0x00017344
		public List<YunEdu.Model.Site_Messages> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00018378 File Offset: 0x00017378
		public List<YunEdu.Model.Site_Messages> GetModelList(int topNum, string strWhere, string strOrder)
		{
			DataSet list = this.dal.GetList(topNum, strWhere, strOrder);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x000183AC File Offset: 0x000173AC
		public List<YunEdu.Model.Site_Messages> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Site_Messages> list = new List<YunEdu.Model.Site_Messages>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Site_Messages site_Messages = new YunEdu.Model.Site_Messages();
					if (dt.Rows[i]["MessageId"] != null && dt.Rows[i]["MessageId"].ToString() != "")
					{
						site_Messages.MessageId = new Guid(dt.Rows[i]["MessageId"].ToString());
					}
					if (dt.Rows[i]["MessageTitle"] != null && dt.Rows[i]["MessageTitle"].ToString() != "")
					{
						site_Messages.MessageTitle = dt.Rows[i]["MessageTitle"].ToString();
					}
					if (dt.Rows[i]["MessageContent"] != null && dt.Rows[i]["MessageContent"].ToString() != "")
					{
						site_Messages.MessageContent = dt.Rows[i]["MessageContent"].ToString();
					}
					if (dt.Rows[i]["UserId"] != null && dt.Rows[i]["UserId"].ToString() != "")
					{
						site_Messages.UserId = new Guid(dt.Rows[i]["UserId"].ToString());
					}
					if (dt.Rows[i]["IsShow"] != null && dt.Rows[i]["IsShow"].ToString() != "")
					{
						if (dt.Rows[i]["IsShow"].ToString() == "1" || dt.Rows[i]["IsShow"].ToString().ToLower() == "true")
						{
							site_Messages.IsShow = true;
						}
						else
						{
							site_Messages.IsShow = false;
						}
					}
					if (dt.Rows[i]["IsTop"] != null && dt.Rows[i]["IsTop"].ToString() != "")
					{
						if (dt.Rows[i]["IsTop"].ToString() == "1" || dt.Rows[i]["IsTop"].ToString().ToLower() == "true")
						{
							site_Messages.IsTop = true;
						}
						else
						{
							site_Messages.IsTop = false;
						}
					}
					if (dt.Rows[i]["MessageColor"] != null && dt.Rows[i]["MessageColor"].ToString() != "")
					{
						site_Messages.MessageColor = new int?(int.Parse(dt.Rows[i]["MessageColor"].ToString()));
					}
					if (dt.Rows[i]["MessageTypeId"] != null && dt.Rows[i]["MessageTypeId"].ToString() != "")
					{
						site_Messages.MessageTypeId = new int?(int.Parse(dt.Rows[i]["MessageTypeId"].ToString()));
					}
					if (dt.Rows[i]["MessageModelId"] != null && dt.Rows[i]["MessageModelId"].ToString() != "")
					{
						site_Messages.MessageModelId = new int?(int.Parse(dt.Rows[i]["MessageModelId"].ToString()));
					}
					if (dt.Rows[i]["MessageAddDate"] != null && dt.Rows[i]["MessageAddDate"].ToString() != "")
					{
						site_Messages.MessageAddDate = new DateTime?(DateTime.Parse(dt.Rows[i]["MessageAddDate"].ToString()));
					}
					if (dt.Rows[i]["MessageBold"] != null && dt.Rows[i]["MessageBold"].ToString() != "")
					{
						if (dt.Rows[i]["MessageBold"].ToString() == "1" || dt.Rows[i]["MessageBold"].ToString().ToLower() == "true")
						{
							site_Messages.MessageBold = true;
						}
						else
						{
							site_Messages.MessageBold = false;
						}
					}
					list.Add(site_Messages);
				}
			}
			return list;
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x000189F0 File Offset: 0x000179F0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00018A10 File Offset: 0x00017A10
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00018A30 File Offset: 0x00017A30
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000066 RID: 102
		private readonly YunEdu.DAL.Site_Messages dal = new YunEdu.DAL.Site_Messages();
	}
}
