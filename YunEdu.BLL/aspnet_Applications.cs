using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000075 RID: 117
	public class aspnet_Applications
	{
		// Token: 0x060007B5 RID: 1973 RVA: 0x0001C478 File Offset: 0x0001B478
		public bool Exists(Guid ApplicationId)
		{
			return this.dal.Exists(ApplicationId);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0001C498 File Offset: 0x0001B498
		public bool Exists(string ApplicationName)
		{
			return this.dal.Exists(ApplicationName);
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0001C4B8 File Offset: 0x0001B4B8
		public bool Exists(string oldAppCode, string newAppCode)
		{
			return this.dal.Exists(oldAppCode, newAppCode);
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x0001C4D8 File Offset: 0x0001B4D8
		public bool Add(YunEdu.Model.aspnet_Applications model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0001C4F8 File Offset: 0x0001B4F8
		public bool Update(YunEdu.Model.aspnet_Applications model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0001C518 File Offset: 0x0001B518
		public bool Delete(Guid ApplicationId)
		{
			return this.dal.Delete(ApplicationId);
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0001C538 File Offset: 0x0001B538
		public bool DeleteList(string ApplicationIdlist)
		{
			return this.dal.DeleteList(ApplicationIdlist);
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0001C558 File Offset: 0x0001B558
		public YunEdu.Model.aspnet_Applications GetModel(Guid ApplicationId)
		{
			return this.dal.GetModel(ApplicationId);
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x0001C578 File Offset: 0x0001B578
		public YunEdu.Model.aspnet_Applications GetModel(string ApplicationName)
		{
			return this.dal.GetModel(ApplicationName);
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0001C598 File Offset: 0x0001B598
		public YunEdu.Model.aspnet_Applications GetModelByCache(Guid ApplicationId)
		{
			string cacheKey = "aspnet_ApplicationsModel-" + ApplicationId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ApplicationId);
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
			return (YunEdu.Model.aspnet_Applications)obj;
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0001C634 File Offset: 0x0001B634
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0001C654 File Offset: 0x0001B654
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0001C674 File Offset: 0x0001B674
		public DataSet GetListNew(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetListNew(Top, strWhere, filedOrder);
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0001C694 File Offset: 0x0001B694
		public List<YunEdu.Model.aspnet_Applications> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0001C6C8 File Offset: 0x0001B6C8
		public List<YunEdu.Model.aspnet_Applications> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_Applications> list = new List<YunEdu.Model.aspnet_Applications>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_Applications aspnet_Applications = new YunEdu.Model.aspnet_Applications();
					aspnet_Applications.ApplicationName = dt.Rows[i]["ApplicationName"].ToString();
					aspnet_Applications.LoweredApplicationName = dt.Rows[i]["LoweredApplicationName"].ToString();
					if (dt.Rows[i]["ApplicationId"].ToString() != "")
					{
						aspnet_Applications.ApplicationId = new Guid(dt.Rows[i]["ApplicationId"].ToString());
					}
					aspnet_Applications.Description = dt.Rows[i]["Description"].ToString();
					if (dt.Rows[i]["SortId"] != null && dt.Rows[i]["SortId"].ToString() != "")
					{
						aspnet_Applications.SortId = int.Parse(dt.Rows[i]["SortId"].ToString());
					}
					if (dt.Rows[i]["ParentId"].ToString() != "")
					{
						aspnet_Applications.ParentId = new Guid(dt.Rows[i]["ParentId"].ToString());
					}
					if (dt.Rows[i]["Depth"] != null && dt.Rows[i]["Depth"].ToString() != "")
					{
						aspnet_Applications.Depth = int.Parse(dt.Rows[i]["Depth"].ToString());
					}
					if (dt.Rows[i]["AppCode"] != null)
					{
						aspnet_Applications.AppCode = dt.Rows[i]["AppCode"].ToString();
					}
					if (dt.Rows[i]["IsSystem"] != null && dt.Rows[i]["IsSystem"].ToString() != "")
					{
						if (dt.Rows[i]["IsSystem"].ToString() == "1" || dt.Rows[i]["IsSystem"].ToString().ToLower() == "true")
						{
							aspnet_Applications.IsSystem = true;
						}
						else
						{
							aspnet_Applications.IsSystem = false;
						}
					}
					if (dt.Rows[i]["IsEnable"] != null && dt.Rows[i]["IsEnable"].ToString() != "")
					{
						if (dt.Rows[i]["IsEnable"].ToString() == "1" || dt.Rows[i]["IsEnable"].ToString().ToLower() == "true")
						{
							aspnet_Applications.IsEnable = true;
						}
						else
						{
							aspnet_Applications.IsEnable = false;
						}
					}
					if (dt.Rows[i]["AppIcon"] != null)
					{
						aspnet_Applications.AppIcon = dt.Rows[i]["AppIcon"].ToString();
					}
					if (dt.Rows[i]["AppUrl"] != null)
					{
						aspnet_Applications.AppUrl = dt.Rows[i]["AppUrl"].ToString();
					}
					list.Add(aspnet_Applications);
				}
			}
			return list;
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0001CB6C File Offset: 0x0001BB6C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x0001CB8C File Offset: 0x0001BB8C
		public Guid GetApplicationId()
		{
			return this.dal.GetApplicationId();
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0001CBAC File Offset: 0x0001BBAC
		public Guid GetApplicationId(string appName)
		{
			return this.dal.GetApplicationId(appName);
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0001CBCC File Offset: 0x0001BBCC
		public string GetApplicationName()
		{
			return this.dal.GetApplicationName();
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x0001CBEC File Offset: 0x0001BBEC
		public DataSet GetTreeList(string strWhere)
		{
			return this.dal.GetTreeList(strWhere);
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0001CC0C File Offset: 0x0001BC0C
		public string GetNewAppCode()
		{
			return this.dal.GetNewAppCode();
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0001CC2C File Offset: 0x0001BC2C
		public bool IsHasChild(string ParentId)
		{
			return this.dal.IsHasChild(ParentId);
		}

		// Token: 0x04000074 RID: 116
		private readonly YunEdu.DAL.aspnet_Applications dal = new YunEdu.DAL.aspnet_Applications();
	}
}
