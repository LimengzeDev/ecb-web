using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000086 RID: 134
	public class Train_Credits
	{
		// Token: 0x060008F5 RID: 2293 RVA: 0x00023460 File Offset: 0x00022460
		public bool Exists(Guid CreditID)
		{
			return this.dal.Exists(CreditID);
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00023480 File Offset: 0x00022480
		public int Add(YunEdu.Model.Train_Credits model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x000234A0 File Offset: 0x000224A0
		public bool Update(YunEdu.Model.Train_Credits model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x000234C0 File Offset: 0x000224C0
		public bool Delete(Guid CreditID)
		{
			return this.dal.Delete(CreditID);
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x000234E0 File Offset: 0x000224E0
		public bool DeleteList(string CreditIDlist)
		{
			return this.dal.DeleteList(CreditIDlist);
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x00023500 File Offset: 0x00022500
		public YunEdu.Model.Train_Credits GetModel(Guid CreditID)
		{
			return this.dal.GetModel(CreditID);
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00023520 File Offset: 0x00022520
		public YunEdu.Model.Train_Credits GetModelByCache(Guid CreditID)
		{
			string cacheKey = "Train_CreditsModel-" + CreditID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(CreditID);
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
			return (YunEdu.Model.Train_Credits)obj;
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x000235BC File Offset: 0x000225BC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x000235DC File Offset: 0x000225DC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x000235FC File Offset: 0x000225FC
		public List<YunEdu.Model.Train_Credits> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x00023630 File Offset: 0x00022630
		public List<YunEdu.Model.Train_Credits> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Train_Credits> list = new List<YunEdu.Model.Train_Credits>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Train_Credits train_Credits = new YunEdu.Model.Train_Credits();
					if (dt.Rows[i]["CreditID"] != null && dt.Rows[i]["CreditID"].ToString() != "")
					{
						train_Credits.CreditID = new Guid(dt.Rows[i]["CreditID"].ToString());
					}
					if (dt.Rows[i]["TeacherID"] != null && dt.Rows[i]["TeacherID"].ToString() != "")
					{
						train_Credits.TeacherID = new Guid(dt.Rows[i]["TeacherID"].ToString());
					}
					if (dt.Rows[i]["TeacherIdCard"] != null && dt.Rows[i]["TeacherIdCard"].ToString() != "")
					{
						train_Credits.TeacherIdCard = dt.Rows[i]["TeacherIdCard"].ToString();
					}
					if (dt.Rows[i]["EducationId"] != null && dt.Rows[i]["EducationId"].ToString() != "")
					{
						train_Credits.EducationId = int.Parse(dt.Rows[i]["EducationId"].ToString());
					}
					if (dt.Rows[i]["CreditSummary"] != null && dt.Rows[i]["CreditSummary"].ToString() != "")
					{
						train_Credits.CreditSummary = dt.Rows[i]["CreditSummary"].ToString();
					}
					if (dt.Rows[i]["SchoolProfessional"] != null && dt.Rows[i]["SchoolProfessional"].ToString() != "")
					{
						train_Credits.SchoolProfessional = dt.Rows[i]["SchoolProfessional"].ToString();
					}
					if (dt.Rows[i]["CreditScore"] != null && dt.Rows[i]["CreditScore"].ToString() != "")
					{
						train_Credits.CreditScore = int.Parse(dt.Rows[i]["CreditScore"].ToString());
					}
					if (dt.Rows[i]["PlanID"] != null && dt.Rows[i]["PlanID"].ToString() != "")
					{
						train_Credits.PlanID = int.Parse(dt.Rows[i]["PlanID"].ToString());
					}
					if (dt.Rows[i]["CreateTime"] != null && dt.Rows[i]["CreateTime"].ToString() != "")
					{
						train_Credits.CreateTime = DateTime.Parse(dt.Rows[i]["CreateTime"].ToString());
					}
					if (dt.Rows[i]["IsPassSchool"] != null && dt.Rows[i]["IsPassSchool"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassSchool"].ToString() == "1" || dt.Rows[i]["IsPassSchool"].ToString().ToLower() == "true")
						{
							train_Credits.IsPassSchool = true;
						}
						else
						{
							train_Credits.IsPassSchool = false;
						}
					}
					if (dt.Rows[i]["SchoolPassBy"] != null && dt.Rows[i]["SchoolPassBy"].ToString() != "")
					{
						train_Credits.SchoolPassBy = new Guid(dt.Rows[i]["SchoolPassBy"].ToString());
					}
					if (dt.Rows[i]["ShoolPassTime"] != null && dt.Rows[i]["ShoolPassTime"].ToString() != "")
					{
						train_Credits.ShoolPassTime = DateTime.Parse(dt.Rows[i]["ShoolPassTime"].ToString());
					}
					if (dt.Rows[i]["ShoolPassSummary"] != null && dt.Rows[i]["ShoolPassSummary"].ToString() != "")
					{
						train_Credits.ShoolPassSummary = dt.Rows[i]["ShoolPassSummary"].ToString();
					}
					if (dt.Rows[i]["IsPassCounty"] != null && dt.Rows[i]["IsPassCounty"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassCounty"].ToString() == "1" || dt.Rows[i]["IsPassCounty"].ToString().ToLower() == "true")
						{
							train_Credits.IsPassCounty = true;
						}
						else
						{
							train_Credits.IsPassCounty = false;
						}
					}
					if (dt.Rows[i]["CountyPassBy"] != null && dt.Rows[i]["CountyPassBy"].ToString() != "")
					{
						train_Credits.CountyPassBy = new Guid(dt.Rows[i]["CountyPassBy"].ToString());
					}
					if (dt.Rows[i]["CountyPassTime"] != null && dt.Rows[i]["CountyPassTime"].ToString() != "")
					{
						train_Credits.CountyPassTime = DateTime.Parse(dt.Rows[i]["CountyPassTime"].ToString());
					}
					if (dt.Rows[i]["CountyPassSummary"] != null && dt.Rows[i]["CountyPassSummary"].ToString() != "")
					{
						train_Credits.CountyPassSummary = dt.Rows[i]["CountyPassSummary"].ToString();
					}
					if (dt.Rows[i]["IsOver"] != null && dt.Rows[i]["IsOver"].ToString() != "")
					{
						if (dt.Rows[i]["IsOver"].ToString() == "1" || dt.Rows[i]["IsOver"].ToString().ToLower() == "true")
						{
							train_Credits.IsOver = true;
						}
						else
						{
							train_Credits.IsOver = false;
						}
					}
					if (dt.Rows[i]["ColumnId"] != null && dt.Rows[i]["ColumnId"].ToString() != "")
					{
						train_Credits.ColumnId = int.Parse(dt.Rows[i]["ColumnId"].ToString());
					}
					if (dt.Rows[i]["ColumnPath"] != null && dt.Rows[i]["ColumnPath"].ToString() != "")
					{
						train_Credits.ColumnPath = dt.Rows[i]["ColumnPath"].ToString();
					}
					if (dt.Rows[i]["FilePath1"] != null && dt.Rows[i]["FilePath1"].ToString() != "")
					{
						train_Credits.FilePath1 = dt.Rows[i]["FilePath1"].ToString();
					}
					if (dt.Rows[i]["FilePath2"] != null && dt.Rows[i]["FilePath2"].ToString() != "")
					{
						train_Credits.FilePath2 = dt.Rows[i]["FilePath2"].ToString();
					}
					if (dt.Rows[i]["FilePath3"] != null && dt.Rows[i]["FilePath3"].ToString() != "")
					{
						train_Credits.FilePath3 = dt.Rows[i]["FilePath3"].ToString();
					}
					if (dt.Rows[i]["FilePath4"] != null && dt.Rows[i]["FilePath4"].ToString() != "")
					{
						train_Credits.FilePath4 = dt.Rows[i]["FilePath4"].ToString();
					}
					if (dt.Rows[i]["FilePath5"] != null && dt.Rows[i]["FilePath5"].ToString() != "")
					{
						train_Credits.FilePath5 = dt.Rows[i]["FilePath5"].ToString();
					}
					if (dt.Rows[i]["FilePath6"] != null && dt.Rows[i]["FilePath6"].ToString() != "")
					{
						train_Credits.FilePath6 = dt.Rows[i]["FilePath6"].ToString();
					}
					if (dt.Rows[i]["FilePath7"] != null && dt.Rows[i]["FilePath7"].ToString() != "")
					{
						train_Credits.FilePath7 = dt.Rows[i]["FilePath7"].ToString();
					}
					if (dt.Rows[i]["CreditYear"] != null && dt.Rows[i]["CreditYear"].ToString() != "")
					{
						train_Credits.CreditYear = int.Parse(dt.Rows[i]["CreditYear"].ToString());
					}
					if (dt.Rows[i]["IsPassProvince"] != null && dt.Rows[i]["IsPassProvince"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassProvince"].ToString() == "1" || dt.Rows[i]["IsPassProvince"].ToString().ToLower() == "true")
						{
							train_Credits.IsPassProvince = new bool?(true);
						}
						else
						{
							train_Credits.IsPassProvince = new bool?(false);
						}
					}
					if (dt.Rows[i]["ProvincePassTime"] != null && dt.Rows[i]["ProvincePassTime"].ToString() != "")
					{
						train_Credits.ProvincePassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["ProvincePassTime"].ToString()));
					}
					if (dt.Rows[i]["ProvincePassBy"] != null && dt.Rows[i]["ProvincePassBy"].ToString() != "")
					{
						train_Credits.ProvincePassBy = new Guid(dt.Rows[i]["ProvincePassBy"].ToString());
					}
					list.Add(train_Credits);
				}
			}
			return list;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00024584 File Offset: 0x00023584
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x000245A4 File Offset: 0x000235A4
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x000245C4 File Offset: 0x000235C4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000085 RID: 133
		private readonly YunEdu.DAL.Train_Credits dal = new YunEdu.DAL.Train_Credits();
	}
}
