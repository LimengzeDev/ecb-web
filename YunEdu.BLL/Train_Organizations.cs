using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200008B RID: 139
	public class Train_Organizations
	{
		// Token: 0x06000947 RID: 2375 RVA: 0x0002736C File Offset: 0x0002636C
		public bool Exists(Guid OrganizationID)
		{
			return this.dal.Exists(OrganizationID);
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0002738A File Offset: 0x0002638A
		public void Add(YunEdu.Model.Train_Organizations model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0002739C File Offset: 0x0002639C
		public bool Update(YunEdu.Model.Train_Organizations model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x000273BC File Offset: 0x000263BC
		public bool Delete(Guid OrganizationID)
		{
			return this.dal.Delete(OrganizationID);
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x000273DC File Offset: 0x000263DC
		public bool DeleteList(string OrganizationIDlist)
		{
			return this.dal.DeleteList(OrganizationIDlist);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x000273FC File Offset: 0x000263FC
		public YunEdu.Model.Train_Organizations GetModel(Guid OrganizationID)
		{
			return this.dal.GetModel(OrganizationID);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0002741C File Offset: 0x0002641C
		public YunEdu.Model.Train_Organizations GetModel(string OrgNo)
		{
			return this.dal.GetModel(OrgNo);
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0002743C File Offset: 0x0002643C
		public YunEdu.Model.Train_Organizations GetModelByCache(Guid OrganizationID)
		{
			string cacheKey = "Train_OrganizationsModel-" + OrganizationID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(OrganizationID);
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
			return (YunEdu.Model.Train_Organizations)obj;
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x000274D8 File Offset: 0x000264D8
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x000274F8 File Offset: 0x000264F8
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00027518 File Offset: 0x00026518
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x00027538 File Offset: 0x00026538
		public List<YunEdu.Model.Train_Organizations> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0002756C File Offset: 0x0002656C
		public List<YunEdu.Model.Train_Organizations> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Train_Organizations> list = new List<YunEdu.Model.Train_Organizations>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Train_Organizations train_Organizations = new YunEdu.Model.Train_Organizations();
					if (dt.Rows[i]["OrganizationID"].ToString() != "")
					{
						train_Organizations.OrganizationID = new Guid(dt.Rows[i]["OrganizationID"].ToString());
					}
					train_Organizations.OrgName = dt.Rows[i]["OrgName"].ToString();
					if (dt.Rows[i]["UserId"].ToString() != "")
					{
						train_Organizations.UserId = new Guid(dt.Rows[i]["UserId"].ToString());
					}
					train_Organizations.OrgNo = dt.Rows[i]["OrgNo"].ToString();
					train_Organizations.OrgPwd = dt.Rows[i]["OrgPwd"].ToString();
					if (dt.Rows[i]["ParentUser"].ToString() != "")
					{
						train_Organizations.ParentUser = new Guid(dt.Rows[i]["ParentUser"].ToString());
					}
					train_Organizations.OrgDesc = dt.Rows[i]["OrgDesc"].ToString();
					train_Organizations.OrgAddress = dt.Rows[i]["OrgAddress"].ToString();
					train_Organizations.OrgPhone = dt.Rows[i]["OrgPhone"].ToString();
					train_Organizations.OrgPrincipal = dt.Rows[i]["OrgPrincipal"].ToString();
					train_Organizations.OrgPrincipalPhone = dt.Rows[i]["OrgPrincipalPhone"].ToString();
					train_Organizations.OrgWorker = dt.Rows[i]["OrgWorker"].ToString();
					train_Organizations.OrgWorkerPhone = dt.Rows[i]["OrgWorkerPhone"].ToString();
					train_Organizations.OrgEmail = dt.Rows[i]["OrgEmail"].ToString();
					train_Organizations.OrgZipCode = dt.Rows[i]["OrgZipCode"].ToString();
					train_Organizations.OrgHardware = dt.Rows[i]["OrgHardware"].ToString();
					train_Organizations.OrgSoftware = dt.Rows[i]["OrgSoftware"].ToString();
					train_Organizations.OrgTeacharTeam = dt.Rows[i]["OrgTeacharTeam"].ToString();
					if (dt.Rows[i]["IsPassed"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassed"].ToString() == "1" || dt.Rows[i]["IsPassed"].ToString().ToLower() == "true")
						{
							train_Organizations.IsPassed = true;
						}
						else
						{
							train_Organizations.IsPassed = false;
						}
					}
					if (dt.Rows[i]["PassTime"].ToString() != "")
					{
						train_Organizations.PassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["PassTime"].ToString()));
					}
					if (dt.Rows[i]["PassBy"].ToString() != "")
					{
						train_Organizations.PassBy = new Guid(dt.Rows[i]["PassBy"].ToString());
					}
					if (dt.Rows[0]["ColumnId"] != null && dt.Rows[0]["ColumnId"].ToString() != "")
					{
						train_Organizations.ColumnId = new int?(int.Parse(dt.Rows[0]["ColumnId"].ToString()));
					}
					if (dt.Rows[0]["ColumnPath"] != null && dt.Rows[0]["ColumnPath"].ToString() != "")
					{
						train_Organizations.ColumnPath = dt.Rows[0]["ColumnPath"].ToString();
					}
					if (dt.Rows[0]["OrgLegal"] != null && dt.Rows[0]["OrgLegal"].ToString() != "")
					{
						train_Organizations.OrgLegal = dt.Rows[0]["OrgLegal"].ToString();
					}
					if (dt.Rows[0]["OrgLegalPhone"] != null && dt.Rows[0]["OrgLegalPhone"].ToString() != "")
					{
						train_Organizations.OrgLegalPhone = dt.Rows[0]["OrgLegalPhone"].ToString();
					}
					if (dt.Rows[0]["OrgLegalMobile"] != null && dt.Rows[0]["OrgLegalMobile"].ToString() != "")
					{
						train_Organizations.OrgLegalMobile = dt.Rows[0]["OrgLegalMobile"].ToString();
					}
					if (dt.Rows[0]["OrgLegalDoc"] != null && dt.Rows[0]["OrgLegalDoc"].ToString() != "")
					{
						train_Organizations.OrgLegalDoc = dt.Rows[0]["OrgLegalDoc"].ToString();
					}
					list.Add(train_Organizations);
				}
			}
			return list;
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00027CC8 File Offset: 0x00026CC8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x00027CE8 File Offset: 0x00026CE8
		public DataSet GetList(int PageSize, int PageIndex, string strWhere)
		{
			return this.dal.GetList(PageSize, PageIndex, strWhere);
		}

		// Token: 0x0400008A RID: 138
		private readonly YunEdu.DAL.Train_Organizations dal = new YunEdu.DAL.Train_Organizations();
	}
}
