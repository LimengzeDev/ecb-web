using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000081 RID: 129
	public class Schools
	{
		// Token: 0x060008AC RID: 2220 RVA: 0x000219E0 File Offset: 0x000209E0
		public bool Exists(Guid SchoolID)
		{
			return this.dal.Exists(SchoolID);
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x000219FE File Offset: 0x000209FE
		public void Add(YunEdu.Model.Schools model)
		{
			this.dal.Add(model);
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00021A10 File Offset: 0x00020A10
		public bool Update(YunEdu.Model.Schools model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00021A30 File Offset: 0x00020A30
		public bool Delete(Guid SchoolID)
		{
			return this.dal.Delete(SchoolID);
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00021A50 File Offset: 0x00020A50
		public bool DeleteList(string SchoolIDlist)
		{
			return this.dal.DeleteList(SchoolIDlist);
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x00021A70 File Offset: 0x00020A70
		public YunEdu.Model.Schools GetModel(Guid SchoolID)
		{
			return this.dal.GetModel(SchoolID);
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00021A90 File Offset: 0x00020A90
		public YunEdu.Model.Schools GetModelByCache(Guid SchoolID)
		{
			string cacheKey = "SchoolsModel-" + SchoolID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(SchoolID);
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
			return (YunEdu.Model.Schools)obj;
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00021B2C File Offset: 0x00020B2C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00021B4C File Offset: 0x00020B4C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00021B6C File Offset: 0x00020B6C
		public List<YunEdu.Model.Schools> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00021BA0 File Offset: 0x00020BA0
		public List<YunEdu.Model.Schools> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Schools> list = new List<YunEdu.Model.Schools>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Schools schools = new YunEdu.Model.Schools();
					if (dt.Rows[i]["SchoolID"].ToString() != "")
					{
						schools.SchoolID = new Guid(dt.Rows[i]["SchoolID"].ToString());
					}
					if (dt.Rows[i]["AreaID"].ToString() != "")
					{
						schools.AreaID = int.Parse(dt.Rows[i]["AreaID"].ToString());
					}
					if (dt.Rows[i]["IsSchool"].ToString() != "")
					{
						if (dt.Rows[i]["IsSchool"].ToString() == "1" || dt.Rows[i]["IsSchool"].ToString().ToLower() == "true")
						{
							schools.IsSchool = true;
						}
						else
						{
							schools.IsSchool = false;
						}
					}
					schools.Name = dt.Rows[i]["Name"].ToString();
					schools.HigherDepartments = dt.Rows[i]["HigherDepartments"].ToString();
					if (dt.Rows[i]["IsDirectlyUnder"].ToString() != "")
					{
						if (dt.Rows[i]["IsDirectlyUnder"].ToString() == "1" || dt.Rows[i]["IsDirectlyUnder"].ToString().ToLower() == "true")
						{
							schools.IsDirectlyUnder = true;
						}
						else
						{
							schools.IsDirectlyUnder = false;
						}
					}
					schools.SchoolProperties = dt.Rows[i]["SchoolProperties"].ToString();
					schools.SchoolPeriod = dt.Rows[i]["SchoolPeriod"].ToString();
					schools.Location = dt.Rows[i]["Location"].ToString();
					schools.Address = dt.Rows[i]["Address"].ToString();
					schools.Postcode = dt.Rows[i]["Postcode"].ToString();
					schools.Phone = dt.Rows[i]["Phone"].ToString();
					list.Add(schools);
				}
			}
			return list;
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00021F08 File Offset: 0x00020F08
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x04000080 RID: 128
		private readonly YunEdu.DAL.Schools dal = new YunEdu.DAL.Schools();
	}
}
