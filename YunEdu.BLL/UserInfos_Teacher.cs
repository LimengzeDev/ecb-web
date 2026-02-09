using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200009F RID: 159
	public class UserInfos_Teacher
	{
		// Token: 0x06000A83 RID: 2691 RVA: 0x00032A30 File Offset: 0x00031A30
		public bool Exists(Guid UserID)
		{
			return this.dal.Exists(UserID);
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00032A4E File Offset: 0x00031A4E
		public void Add(YunEdu.Model.UserInfos_Teacher model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00032A60 File Offset: 0x00031A60
		public bool Update(YunEdu.Model.UserInfos_Teacher model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x00032A80 File Offset: 0x00031A80
		public bool Delete(Guid UserID)
		{
			return this.dal.Delete(UserID);
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00032AA0 File Offset: 0x00031AA0
		public bool DeleteList(string UserIDlist)
		{
			return this.dal.DeleteList(UserIDlist);
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00032AC0 File Offset: 0x00031AC0
		public YunEdu.Model.UserInfos_Teacher GetModel(Guid UserID)
		{
			return this.dal.GetModel(UserID);
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00032AE0 File Offset: 0x00031AE0
		public YunEdu.Model.UserInfos_Teacher GetModelByCache(Guid UserID)
		{
			string cacheKey = "UserInfos_TeacherModel-" + UserID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(UserID);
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
			return (YunEdu.Model.UserInfos_Teacher)obj;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00032B7C File Offset: 0x00031B7C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00032B9C File Offset: 0x00031B9C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00032BBC File Offset: 0x00031BBC
		public List<YunEdu.Model.UserInfos_Teacher> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00032BF0 File Offset: 0x00031BF0
		public List<YunEdu.Model.UserInfos_Teacher> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.UserInfos_Teacher> list = new List<YunEdu.Model.UserInfos_Teacher>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.UserInfos_Teacher userInfos_Teacher = new YunEdu.Model.UserInfos_Teacher();
					if (dt.Rows[i]["UserID"].ToString() != "")
					{
						userInfos_Teacher.UserID = new Guid(dt.Rows[i]["UserID"].ToString());
					}
					if (dt.Rows[i]["IsGetZGZ"].ToString() != "")
					{
						if (dt.Rows[i]["IsGetZGZ"].ToString() == "1" || dt.Rows[i]["IsGetZGZ"].ToString().ToLower() == "true")
						{
							userInfos_Teacher.IsGetZGZ = true;
						}
						else
						{
							userInfos_Teacher.IsGetZGZ = false;
						}
					}
					if (dt.Rows[i]["GetZGZTime"].ToString() != "")
					{
						userInfos_Teacher.GetZGZTime = dt.Rows[i]["GetZGZTime"].ToString();
					}
					userInfos_Teacher.ZGZNo = dt.Rows[i]["ZGZNo"].ToString();
					if (dt.Rows[i]["IsHeadteacher"].ToString() != "")
					{
						if (dt.Rows[i]["IsHeadteacher"].ToString() == "1" || dt.Rows[i]["IsHeadteacher"].ToString().ToLower() == "true")
						{
							userInfos_Teacher.IsHeadteacher = true;
						}
						else
						{
							userInfos_Teacher.IsHeadteacher = false;
						}
					}
					if (dt.Rows[i]["AsHeadteacherTime"].ToString() != "")
					{
						userInfos_Teacher.AsHeadteacherTime = new DateTime?(DateTime.Parse(dt.Rows[i]["AsHeadteacherTime"].ToString()));
					}
					if (dt.Rows[i]["IsSuperTeacher"].ToString() != "")
					{
						if (dt.Rows[i]["IsSuperTeacher"].ToString() == "1" || dt.Rows[i]["IsSuperTeacher"].ToString().ToLower() == "true")
						{
							userInfos_Teacher.IsSuperTeacher = true;
						}
						else
						{
							userInfos_Teacher.IsSuperTeacher = false;
						}
					}
					if (dt.Rows[i]["AsSuperTeacherTime"].ToString() != "")
					{
						userInfos_Teacher.AsSuperTeacherTime = new DateTime?(DateTime.Parse(dt.Rows[i]["AsSuperTeacherTime"].ToString()));
					}
					userInfos_Teacher.CurrentTeachingPeriod = dt.Rows[i]["CurrentTeachingPeriod"].ToString();
					userInfos_Teacher.MainTeachingSubject = dt.Rows[i]["MainTeachingSubject"].ToString();
					userInfos_Teacher.OtherTeachingSubject = dt.Rows[i]["OtherTeachingSubject"].ToString();
					if (dt.Rows[i]["JobTitleID"].ToString() != "")
					{
						userInfos_Teacher.JobTitleID = int.Parse(dt.Rows[i]["JobTitleID"].ToString());
					}
					if (dt.Rows[i]["JobEmployTime"].ToString() != "")
					{
						userInfos_Teacher.JobEmployTime = new DateTime?(DateTime.Parse(dt.Rows[i]["JobEmployTime"].ToString()));
					}
					userInfos_Teacher.ComputerRank = dt.Rows[i]["ComputerRank"].ToString();
					if (dt.Rows[i]["IsDelete"].ToString() != "")
					{
						if (dt.Rows[i]["IsDelete"].ToString() == "1" || dt.Rows[i]["IsDelete"].ToString().ToLower() == "true")
						{
							userInfos_Teacher.IsDelete = true;
						}
						else
						{
							userInfos_Teacher.IsDelete = false;
						}
					}
					if (dt.Rows[i]["LastEditBy"].ToString() != "")
					{
						userInfos_Teacher.LastEditBy = new Guid(dt.Rows[i]["LastEditBy"].ToString());
					}
					if (dt.Rows[i]["LastEditDate"].ToString() != "")
					{
						userInfos_Teacher.LastEditDate = DateTime.Parse(dt.Rows[i]["LastEditDate"].ToString());
					}
					if (dt.Rows[i]["PinJobTtileId"].ToString() != "")
					{
						userInfos_Teacher.PinJobTtileId = new int?(int.Parse(dt.Rows[i]["PinJobTtileId"].ToString()));
					}
					if (dt.Rows[i]["PinJobTitleTime"].ToString() != "")
					{
						userInfos_Teacher.PinJobTitleTime = new DateTime?(DateTime.Parse(dt.Rows[i]["PinJobTitleTime"].ToString()));
					}
					if (dt.Rows[i]["JobTitleTime"].ToString() != "")
					{
						userInfos_Teacher.JobTitleTime = new DateTime?(DateTime.Parse(dt.Rows[i]["JobTitleTime"].ToString()));
					}
					list.Add(userInfos_Teacher);
				}
			}
			return list;
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00033364 File Offset: 0x00032364
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0400009E RID: 158
		private readonly YunEdu.DAL.UserInfos_Teacher dal = new YunEdu.DAL.UserInfos_Teacher();
	}
}
