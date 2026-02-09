using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000095 RID: 149
	public class UserInfos_Teacher_History
	{
		// Token: 0x060009E5 RID: 2533 RVA: 0x0002C6C8 File Offset: 0x0002B6C8
		public bool Exists(Guid HistoryUserID)
		{
			return this.dal.Exists(HistoryUserID);
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0002C6E6 File Offset: 0x0002B6E6
		public void Add(YunEdu.Model.UserInfos_Teacher_History model)
		{
			this.dal.Add(model);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0002C6F8 File Offset: 0x0002B6F8
		public bool Update(YunEdu.Model.UserInfos_Teacher_History model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x0002C718 File Offset: 0x0002B718
		public bool Delete(Guid HistoryUserID)
		{
			return this.dal.Delete(HistoryUserID);
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x0002C738 File Offset: 0x0002B738
		public bool DeleteList(string HistoryUserIDlist)
		{
			return this.dal.DeleteList(HistoryUserIDlist);
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0002C758 File Offset: 0x0002B758
		public YunEdu.Model.UserInfos_Teacher_History GetModel(Guid HistoryUserID)
		{
			return this.dal.GetModel(HistoryUserID);
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x0002C778 File Offset: 0x0002B778
		public YunEdu.Model.UserInfos_Teacher_History GetModelByCache(Guid HistoryUserID)
		{
			string cacheKey = "UserInfos_Teacher_HistoryModel-" + HistoryUserID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(HistoryUserID);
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
			return (YunEdu.Model.UserInfos_Teacher_History)obj;
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x0002C814 File Offset: 0x0002B814
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x0002C834 File Offset: 0x0002B834
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0002C854 File Offset: 0x0002B854
		public List<YunEdu.Model.UserInfos_Teacher_History> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x0002C888 File Offset: 0x0002B888
		public List<YunEdu.Model.UserInfos_Teacher_History> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.UserInfos_Teacher_History> list = new List<YunEdu.Model.UserInfos_Teacher_History>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.UserInfos_Teacher_History userInfos_Teacher_History = new YunEdu.Model.UserInfos_Teacher_History();
					if (dt.Rows[i]["HistoryUserID"].ToString() != "")
					{
						userInfos_Teacher_History.HistoryUserID = new Guid(dt.Rows[i]["HistoryUserID"].ToString());
					}
					if (dt.Rows[i]["IsGetZGZ"].ToString() != "")
					{
						if (dt.Rows[i]["IsGetZGZ"].ToString() == "1" || dt.Rows[i]["IsGetZGZ"].ToString().ToLower() == "true")
						{
							userInfos_Teacher_History.IsGetZGZ = true;
						}
						else
						{
							userInfos_Teacher_History.IsGetZGZ = false;
						}
					}
					if (dt.Rows[i]["GetZGZTime"].ToString() != "")
					{
						userInfos_Teacher_History.GetZGZTime = dt.Rows[i]["GetZGZTime"].ToString();
					}
					userInfos_Teacher_History.ZGZNo = dt.Rows[i]["ZGZNo"].ToString();
					if (dt.Rows[i]["IsHeadteacher"].ToString() != "")
					{
						if (dt.Rows[i]["IsHeadteacher"].ToString() == "1" || dt.Rows[i]["IsHeadteacher"].ToString().ToLower() == "true")
						{
							userInfos_Teacher_History.IsHeadteacher = true;
						}
						else
						{
							userInfos_Teacher_History.IsHeadteacher = false;
						}
					}
					if (dt.Rows[i]["AsHeadteacherTime"].ToString() != "")
					{
						userInfos_Teacher_History.AsHeadteacherTime = new DateTime?(DateTime.Parse(dt.Rows[i]["AsHeadteacherTime"].ToString()));
					}
					if (dt.Rows[i]["IsSuperTeacher"].ToString() != "")
					{
						if (dt.Rows[i]["IsSuperTeacher"].ToString() == "1" || dt.Rows[i]["IsSuperTeacher"].ToString().ToLower() == "true")
						{
							userInfos_Teacher_History.IsSuperTeacher = true;
						}
						else
						{
							userInfos_Teacher_History.IsSuperTeacher = false;
						}
					}
					if (dt.Rows[i]["AsSuperTeacherTime"].ToString() != "")
					{
						userInfos_Teacher_History.AsSuperTeacherTime = new DateTime?(DateTime.Parse(dt.Rows[i]["AsSuperTeacherTime"].ToString()));
					}
					userInfos_Teacher_History.CurrentTeachingPeriod = dt.Rows[i]["CurrentTeachingPeriod"].ToString();
					userInfos_Teacher_History.MainTeachingSubject = dt.Rows[i]["MainTeachingSubject"].ToString();
					userInfos_Teacher_History.OtherTeachingSubject = dt.Rows[i]["OtherTeachingSubject"].ToString();
					if (dt.Rows[i]["JobTitleID"].ToString() != "")
					{
						userInfos_Teacher_History.JobTitleID = int.Parse(dt.Rows[i]["JobTitleID"].ToString());
					}
					if (dt.Rows[i]["JobEmployTime"].ToString() != "")
					{
						userInfos_Teacher_History.JobEmployTime = DateTime.Parse(dt.Rows[i]["JobEmployTime"].ToString());
					}
					userInfos_Teacher_History.ComputerRank = dt.Rows[i]["ComputerRank"].ToString();
					if (dt.Rows[i]["IsDelete"].ToString() != "")
					{
						if (dt.Rows[i]["IsDelete"].ToString() == "1" || dt.Rows[i]["IsDelete"].ToString().ToLower() == "true")
						{
							userInfos_Teacher_History.IsDelete = true;
						}
						else
						{
							userInfos_Teacher_History.IsDelete = false;
						}
					}
					if (dt.Rows[i]["LastEditBy"].ToString() != "")
					{
						userInfos_Teacher_History.LastEditBy = new Guid(dt.Rows[i]["LastEditBy"].ToString());
					}
					if (dt.Rows[i]["LastEditDate"].ToString() != "")
					{
						userInfos_Teacher_History.LastEditDate = DateTime.Parse(dt.Rows[i]["LastEditDate"].ToString());
					}
					if (dt.Rows[i]["PinJobTtileId"].ToString() != "")
					{
						userInfos_Teacher_History.PinJobTtileId = new int?(int.Parse(dt.Rows[i]["PinJobTtileId"].ToString()));
					}
					if (dt.Rows[i]["JobTitleTime"].ToString() != "")
					{
						userInfos_Teacher_History.JobTitleTime = new DateTime?(DateTime.Parse(dt.Rows[i]["JobTitleTime"].ToString()));
					}
					if (dt.Rows[i]["PinJobTitleTime"].ToString() != "")
					{
						userInfos_Teacher_History.PinJobTitleTime = new DateTime?(DateTime.Parse(dt.Rows[i]["PinJobTitleTime"].ToString()));
					}
					list.Add(userInfos_Teacher_History);
				}
			}
			return list;
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x0002CFF4 File Offset: 0x0002BFF4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x04000094 RID: 148
		private readonly YunEdu.DAL.UserInfos_Teacher_History dal = new YunEdu.DAL.UserInfos_Teacher_History();
	}
}
