using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000011 RID: 17
	public class Cms_Sites_Users
	{
		// Token: 0x06000113 RID: 275 RVA: 0x000058F4 File Offset: 0x000048F4
		public bool Exists(Guid SiteUserId)
		{
			return this.dal.Exists(SiteUserId);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00005914 File Offset: 0x00004914
		public int Add(YunEdu.Model.Cms_Sites_Users model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00005934 File Offset: 0x00004934
		public bool Update(YunEdu.Model.Cms_Sites_Users model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00005954 File Offset: 0x00004954
		public bool Delete(Guid SiteUserId)
		{
			return this.dal.Delete(SiteUserId);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00005974 File Offset: 0x00004974
		public bool DeleteList(string SiteUserIdlist)
		{
			return this.dal.DeleteList(SiteUserIdlist);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00005994 File Offset: 0x00004994
		public YunEdu.Model.Cms_Sites_Users GetModel(Guid SiteUserId)
		{
			return this.dal.GetModel(SiteUserId);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000059B4 File Offset: 0x000049B4
		public YunEdu.Model.Cms_Sites_Users GetModelByCache(Guid SiteUserId)
		{
			string cacheKey = "Cms_Sites_UsersModel-" + SiteUserId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(SiteUserId);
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
			return (YunEdu.Model.Cms_Sites_Users)obj;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00005A50 File Offset: 0x00004A50
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00005A70 File Offset: 0x00004A70
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00005A90 File Offset: 0x00004A90
		public List<YunEdu.Model.Cms_Sites_Users> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00005AC4 File Offset: 0x00004AC4
		public List<YunEdu.Model.Cms_Sites_Users> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Cms_Sites_Users> list = new List<YunEdu.Model.Cms_Sites_Users>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Cms_Sites_Users cms_Sites_Users = new YunEdu.Model.Cms_Sites_Users();
					if (dt.Rows[i]["SiteUserId"] != null && dt.Rows[i]["SiteUserId"].ToString() != "")
					{
						cms_Sites_Users.SiteUserId = new Guid(dt.Rows[i]["SiteUserId"].ToString());
					}
					if (dt.Rows[i]["UserId"] != null && dt.Rows[i]["UserId"].ToString() != "")
					{
						cms_Sites_Users.UserId = new Guid(dt.Rows[i]["UserId"].ToString());
					}
					if (dt.Rows[i]["SiteId"] != null && dt.Rows[i]["SiteId"].ToString() != "")
					{
						cms_Sites_Users.SiteId = new Guid(dt.Rows[i]["SiteId"].ToString());
					}
					if (dt.Rows[i]["CreateDate"] != null && dt.Rows[i]["CreateDate"].ToString() != "")
					{
						cms_Sites_Users.CreateDate = new DateTime?(DateTime.Parse(dt.Rows[i]["CreateDate"].ToString()));
					}
					if (dt.Rows[i]["IsAdmin"] != null && dt.Rows[i]["IsAdmin"].ToString() != "")
					{
						cms_Sites_Users.IsAdmin = new int?(int.Parse(dt.Rows[i]["IsAdmin"].ToString()));
					}
					if (dt.Rows[i]["GroupId"] != null && dt.Rows[i]["GroupId"].ToString() != "")
					{
						cms_Sites_Users.GroupId = new int?(int.Parse(dt.Rows[i]["GroupId"].ToString()));
					}
					if (dt.Rows[i]["PingFen"] != null && dt.Rows[i]["PingFen"].ToString() != "")
					{
						cms_Sites_Users.PingFen = new int?(int.Parse(dt.Rows[i]["PingFen"].ToString()));
					}
					if (dt.Rows[i]["PingFenDate"] != null && dt.Rows[i]["PingFenDate"].ToString() != "")
					{
						cms_Sites_Users.PingFenDate = new DateTime?(DateTime.Parse(dt.Rows[i]["PingFenDate"].ToString()));
					}
					if (dt.Rows[i]["Achievement"] != null && dt.Rows[i]["Achievement"].ToString() != "")
					{
						cms_Sites_Users.Achievement = dt.Rows[i]["Achievement"].ToString();
					}
					if (dt.Rows[i]["UserName"] != null && dt.Rows[i]["UserName"].ToString() != "")
					{
						cms_Sites_Users.UserName = dt.Rows[i]["UserName"].ToString();
					}
					if (dt.Rows[i]["CnName"] != null && dt.Rows[i]["CnName"].ToString() != "")
					{
						cms_Sites_Users.CnName = dt.Rows[i]["CnName"].ToString();
					}
					if (dt.Rows[i]["Email"] != null && dt.Rows[i]["Email"].ToString() != "")
					{
						cms_Sites_Users.Email = dt.Rows[i]["Email"].ToString();
					}
					if (dt.Rows[i]["TelePhone"] != null && dt.Rows[i]["TelePhone"].ToString() != "")
					{
						cms_Sites_Users.TelePhone = dt.Rows[i]["TelePhone"].ToString();
					}
					if (dt.Rows[i]["SchoolName"] != null && dt.Rows[i]["SchoolName"].ToString() != "")
					{
						cms_Sites_Users.SchoolName = dt.Rows[i]["SchoolName"].ToString();
					}
					if (dt.Rows[i]["WenZhangShu"] != null && dt.Rows[i]["WenZhangShu"].ToString() != "")
					{
						cms_Sites_Users.WenZhangShu = new int?(int.Parse(dt.Rows[i]["WenZhangShu"].ToString()));
					}
					if (dt.Rows[i]["PingLunShu"] != null && dt.Rows[i]["PingLunShu"].ToString() != "")
					{
						cms_Sites_Users.PingLunShu = new int?(int.Parse(dt.Rows[i]["PingLunShu"].ToString()));
					}
					if (dt.Rows[i]["BoKeShu"] != null && dt.Rows[i]["BoKeShu"].ToString() != "")
					{
						cms_Sites_Users.BoKeShu = new int?(int.Parse(dt.Rows[i]["BoKeShu"].ToString()));
					}
					if (dt.Rows[i]["BBSNum1"] != null && dt.Rows[i]["BBSNum1"].ToString() != "")
					{
						cms_Sites_Users.BBSNum1 = new int?(int.Parse(dt.Rows[i]["BBSNum1"].ToString()));
					}
					if (dt.Rows[i]["BBSNum2"] != null && dt.Rows[i]["BBSNum2"].ToString() != "")
					{
						cms_Sites_Users.BBSNum2 = new int?(int.Parse(dt.Rows[i]["BBSNum2"].ToString()));
					}
					list.Add(cms_Sites_Users);
				}
			}
			return list;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000063C4 File Offset: 0x000053C4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000063E4 File Offset: 0x000053E4
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00006404 File Offset: 0x00005404
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000010 RID: 16
		private readonly YunEdu.DAL.Cms_Sites_Users dal = new YunEdu.DAL.Cms_Sites_Users();
	}
}
