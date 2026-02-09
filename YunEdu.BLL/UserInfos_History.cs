using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000093 RID: 147
	public class UserInfos_History
	{
		// Token: 0x060009C8 RID: 2504 RVA: 0x0002AA18 File Offset: 0x00029A18
		public bool Exists(Guid HistoryID)
		{
			return this.dal.Exists(HistoryID);
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0002AA36 File Offset: 0x00029A36
		public void Add(YunEdu.Model.UserInfos_History model)
		{
			this.dal.Add(model);
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0002AA48 File Offset: 0x00029A48
		public bool Update(YunEdu.Model.UserInfos_History model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x0002AA68 File Offset: 0x00029A68
		public bool Delete(Guid HistoryID)
		{
			return this.dal.Delete(HistoryID);
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0002AA88 File Offset: 0x00029A88
		public bool DeleteList(string HistoryIDlist)
		{
			return this.dal.DeleteList(HistoryIDlist);
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0002AAA8 File Offset: 0x00029AA8
		public YunEdu.Model.UserInfos_History GetModelByUserId(Guid UserID, bool UpdateOver)
		{
			return this.dal.GetModelByUserId(UserID, UpdateOver);
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0002AAC8 File Offset: 0x00029AC8
		public YunEdu.Model.UserInfos_History GetModel(Guid HistoryID)
		{
			return this.dal.GetModel(HistoryID);
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0002AAE8 File Offset: 0x00029AE8
		public YunEdu.Model.UserInfos_History GetModelByCache(Guid HistoryID)
		{
			string cacheKey = "UserInfos_HistoryModel-" + HistoryID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(HistoryID);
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
			return (YunEdu.Model.UserInfos_History)obj;
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0002AB84 File Offset: 0x00029B84
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x0002ABA4 File Offset: 0x00029BA4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x0002ABC4 File Offset: 0x00029BC4
		public List<YunEdu.Model.UserInfos_History> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x0002ABF8 File Offset: 0x00029BF8
		public List<YunEdu.Model.UserInfos_History> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.UserInfos_History> list = new List<YunEdu.Model.UserInfos_History>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.UserInfos_History userInfos_History = new YunEdu.Model.UserInfos_History();
					if (dt.Rows[i]["HistoryID"].ToString() != "")
					{
						userInfos_History.HistoryID = new Guid(dt.Rows[i]["HistoryID"].ToString());
					}
					userInfos_History.UpdateType = dt.Rows[i]["UpdateType"].ToString();
					if (dt.Rows[i]["UpdateTime"].ToString() != "")
					{
						userInfos_History.UpdateTime = new DateTime?(DateTime.Parse(dt.Rows[i]["UpdateTime"].ToString()));
					}
					if (dt.Rows[i]["UpdateOver"].ToString() != "")
					{
						if (dt.Rows[i]["UpdateOver"].ToString() == "1" || dt.Rows[i]["UpdateOver"].ToString().ToLower() == "true")
						{
							userInfos_History.UpdateOver = new bool?(true);
						}
						else
						{
							userInfos_History.UpdateOver = new bool?(false);
						}
					}
					if (dt.Rows[i]["UserID"].ToString() != "")
					{
						userInfos_History.UserID = new Guid(dt.Rows[i]["UserID"].ToString());
					}
					userInfos_History.UserNo = dt.Rows[i]["UserNo"].ToString();
					userInfos_History.ColumnPath = dt.Rows[i]["ColumnPath"].ToString();
					userInfos_History.TName = dt.Rows[i]["TName"].ToString();
					userInfos_History.CengYongMing = dt.Rows[i]["CengYongMing"].ToString();
					userInfos_History.NameQuanPin = dt.Rows[i]["NameQuanPin"].ToString();
					userInfos_History.Sex = dt.Rows[i]["Sex"].ToString();
					userInfos_History.Birthday = dt.Rows[i]["Birthday"].ToString();
					if (dt.Rows[i]["NationalID"].ToString() != "")
					{
						userInfos_History.NationalID = new int?(int.Parse(dt.Rows[i]["NationalID"].ToString()));
					}
					if (dt.Rows[i]["PoliticalID"].ToString() != "")
					{
						userInfos_History.PoliticalID = new int?(int.Parse(dt.Rows[i]["PoliticalID"].ToString()));
					}
					userInfos_History.NativeID = dt.Rows[i]["NativeID"].ToString();
					userInfos_History.UserPhoto = dt.Rows[i]["UserPhoto"].ToString();
					userInfos_History.IdCard = dt.Rows[i]["IdCard"].ToString();
					userInfos_History.Telephone = dt.Rows[i]["Telephone"].ToString();
					userInfos_History.Email = dt.Rows[i]["Email"].ToString();
					if (dt.Rows[i]["WorkingTime"].ToString() != "")
					{
						userInfos_History.WorkingTime = new DateTime?(DateTime.Parse(dt.Rows[i]["WorkingTime"].ToString()));
					}
					if (dt.Rows[i]["QualificationID"].ToString() != "")
					{
						userInfos_History.QualificationID = new int?(int.Parse(dt.Rows[i]["QualificationID"].ToString()));
					}
					userInfos_History.GraduateSchool = dt.Rows[i]["GraduateSchool"].ToString();
					if (dt.Rows[i]["GraduateTime"].ToString() != "")
					{
						userInfos_History.GraduateTime = new DateTime?(DateTime.Parse(dt.Rows[i]["GraduateTime"].ToString()));
					}
					userInfos_History.MajorName = dt.Rows[i]["MajorName"].ToString();
					if (dt.Rows[i]["OtherQualificationID"].ToString() != "")
					{
						userInfos_History.OtherQualificationID = new int?(int.Parse(dt.Rows[i]["OtherQualificationID"].ToString()));
					}
					if (dt.Rows[i]["OtherQualificationGetWay"].ToString() != "")
					{
						userInfos_History.OtherQualificationGetWay = new int?(int.Parse(dt.Rows[i]["OtherQualificationGetWay"].ToString()));
					}
					if (dt.Rows[i]["DegreeID"].ToString() != "")
					{
						userInfos_History.DegreeID = new int?(int.Parse(dt.Rows[i]["DegreeID"].ToString()));
					}
					if (dt.Rows[i]["UserTypeID"].ToString() != "")
					{
						userInfos_History.UserTypeID = new int?(int.Parse(dt.Rows[i]["UserTypeID"].ToString()));
					}
					userInfos_History.UserTypeName = dt.Rows[i]["UserTypeName"].ToString();
					if (dt.Rows[i]["AsCurrentJobTime"].ToString() != "")
					{
						userInfos_History.AsCurrentJobTime = new DateTime?(DateTime.Parse(dt.Rows[i]["AsCurrentJobTime"].ToString()));
					}
					if (dt.Rows[i]["IsGetHeadmasterZGZ"].ToString() != "")
					{
						if (dt.Rows[i]["IsGetHeadmasterZGZ"].ToString() == "1" || dt.Rows[i]["IsGetHeadmasterZGZ"].ToString().ToLower() == "true")
						{
							userInfos_History.IsGetHeadmasterZGZ = new bool?(true);
						}
						else
						{
							userInfos_History.IsGetHeadmasterZGZ = new bool?(false);
						}
					}
					if (dt.Rows[i]["GetHeadmasterZGZTime"].ToString() != "")
					{
						userInfos_History.GetHeadmasterZGZTime = new DateTime?(DateTime.Parse(dt.Rows[i]["GetHeadmasterZGZTime"].ToString()));
					}
					userInfos_History.HeadmasterCultivateCollege = dt.Rows[i]["HeadmasterCultivateCollege"].ToString();
					if (dt.Rows[i]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() != "")
					{
						if (dt.Rows[i]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() == "1" || dt.Rows[i]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString().ToLower() == "true")
						{
							userInfos_History.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(true);
						}
						else
						{
							userInfos_History.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(false);
						}
					}
					if (dt.Rows[i]["GetHeadmasterAdvanceCultivateHGZTime"].ToString() != "")
					{
						userInfos_History.GetHeadmasterAdvanceCultivateHGZTime = new DateTime?(DateTime.Parse(dt.Rows[i]["GetHeadmasterAdvanceCultivateHGZTime"].ToString()));
					}
					userInfos_History.HeadmasterAdvanceCultivateCollege = dt.Rows[i]["HeadmasterAdvanceCultivateCollege"].ToString();
					if (dt.Rows[i]["IsPassSchool"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassSchool"].ToString() == "1" || dt.Rows[i]["IsPassSchool"].ToString().ToLower() == "true")
						{
							userInfos_History.IsPassSchool = new bool?(true);
						}
						else
						{
							userInfos_History.IsPassSchool = new bool?(false);
						}
					}
					if (dt.Rows[i]["SchoolPassBy"].ToString() != "")
					{
						userInfos_History.SchoolPassBy = new Guid(dt.Rows[i]["SchoolPassBy"].ToString());
					}
					if (dt.Rows[i]["SchoolPassTime"].ToString() != "")
					{
						userInfos_History.SchoolPassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["SchoolPassTime"].ToString()));
					}
					userInfos_History.SchoolPassComments = dt.Rows[i]["SchoolPassComments"].ToString();
					if (dt.Rows[i]["IsPassCounty"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassCounty"].ToString() == "1" || dt.Rows[i]["IsPassCounty"].ToString().ToLower() == "true")
						{
							userInfos_History.IsPassCounty = new bool?(true);
						}
						else
						{
							userInfos_History.IsPassCounty = new bool?(false);
						}
					}
					if (dt.Rows[i]["CountyPassBy"].ToString() != "")
					{
						userInfos_History.CountyPassBy = new Guid(dt.Rows[i]["CountyPassBy"].ToString());
					}
					if (dt.Rows[i]["CountyPassTime"].ToString() != "")
					{
						userInfos_History.CountyPassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["CountyPassTime"].ToString()));
					}
					userInfos_History.CountyPassComments = dt.Rows[i]["CountyPassComments"].ToString();
					if (dt.Rows[i]["IsPassCity"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassCity"].ToString() == "1" || dt.Rows[i]["IsPassCity"].ToString().ToLower() == "true")
						{
							userInfos_History.IsPassCity = new bool?(true);
						}
						else
						{
							userInfos_History.IsPassCity = new bool?(false);
						}
					}
					if (dt.Rows[i]["CitylPassTime"].ToString() != "")
					{
						userInfos_History.CitylPassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["CitylPassTime"].ToString()));
					}
					if (dt.Rows[i]["CityPassBy"].ToString() != "")
					{
						userInfos_History.CityPassBy = new Guid(dt.Rows[i]["CityPassBy"].ToString());
					}
					userInfos_History.CityPassComments = dt.Rows[i]["CityPassComments"].ToString();
					if (dt.Rows[i]["IsPassProvince"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassProvince"].ToString() == "1" || dt.Rows[i]["IsPassProvince"].ToString().ToLower() == "true")
						{
							userInfos_History.IsPassProvince = new bool?(true);
						}
						else
						{
							userInfos_History.IsPassProvince = new bool?(false);
						}
					}
					if (dt.Rows[i]["ProvincePassBy"].ToString() != "")
					{
						userInfos_History.ProvincePassBy = new Guid(dt.Rows[i]["ProvincePassBy"].ToString());
					}
					if (dt.Rows[i]["ProvincePassTime"].ToString() != "")
					{
						userInfos_History.ProvincePassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["ProvincePassTime"].ToString()));
					}
					userInfos_History.ProvincePassComments = dt.Rows[i]["ProvincePassComments"].ToString();
					if (dt.Rows[i]["IsDelete"].ToString() != "")
					{
						if (dt.Rows[i]["IsDelete"].ToString() == "1" || dt.Rows[i]["IsDelete"].ToString().ToLower() == "true")
						{
							userInfos_History.IsDelete = new bool?(true);
						}
						else
						{
							userInfos_History.IsDelete = new bool?(false);
						}
					}
					if (dt.Rows[i]["LastEditBy"].ToString() != "")
					{
						userInfos_History.LastEditBy = new Guid(dt.Rows[i]["LastEditBy"].ToString());
					}
					if (dt.Rows[i]["LastEditDate"].ToString() != "")
					{
						userInfos_History.LastEditDate = new DateTime?(DateTime.Parse(dt.Rows[i]["LastEditDate"].ToString()));
					}
					userInfos_History.UserPwd = dt.Rows[i]["UserPwd"].ToString();
					userInfos_History.MobilePhone = dt.Rows[i]["MobilePhone"].ToString();
					if (dt.Rows[i]["StudyDegreeID"].ToString() != "")
					{
						userInfos_History.StudyDegreeID = new int?(int.Parse(dt.Rows[i]["StudyDegreeID"].ToString()));
					}
					if (dt.Rows[i]["StudyQualificationID"].ToString() != "")
					{
						userInfos_History.StudyQualificationID = new int?(int.Parse(dt.Rows[i]["StudyQualificationID"].ToString()));
					}
					userInfos_History.TeachingSubject = dt.Rows[i]["TeachingSubject"].ToString();
					userInfos_History.SubjectHeader = dt.Rows[i]["SubjectHeader"].ToString();
					userInfos_History.EliteTeacher = dt.Rows[i]["EliteTeacher"].ToString();
					if (dt.Rows[i]["GPNCTeacher"].ToString() != "")
					{
						if (dt.Rows[i]["GPNCTeacher"].ToString() == "1" || dt.Rows[i]["GPNCTeacher"].ToString().ToLower() == "true")
						{
							userInfos_History.GPNCTeacher = new bool?(true);
						}
						else
						{
							userInfos_History.GPNCTeacher = new bool?(false);
						}
					}
					if (dt.Rows[i]["MBZZTeacher"].ToString() != "")
					{
						if (dt.Rows[i]["MBZZTeacher"].ToString() == "1" || dt.Rows[i]["MBZZTeacher"].ToString().ToLower() == "true")
						{
							userInfos_History.MBZZTeacher = new bool?(true);
						}
						else
						{
							userInfos_History.MBZZTeacher = new bool?(false);
						}
					}
					if (dt.Rows[i]["TGTeacher"].ToString() != "")
					{
						if (dt.Rows[i]["TGTeacher"].ToString() == "1" || dt.Rows[i]["TGTeacher"].ToString().ToLower() == "true")
						{
							userInfos_History.TGTeacher = new bool?(true);
						}
						else
						{
							userInfos_History.TGTeacher = new bool?(false);
						}
					}
					if (dt.Rows[i]["IsEnabledEdit"].ToString() != "")
					{
						if (dt.Rows[i]["IsEnabledEdit"].ToString() == "1" || dt.Rows[i]["IsEnabledEdit"].ToString().ToLower() == "true")
						{
							userInfos_History.IsEnabledEdit = new bool?(true);
						}
						else
						{
							userInfos_History.IsEnabledEdit = new bool?(false);
						}
					}
					userInfos_History.LastGraduateSchool = dt.Rows[i]["LastGraduateSchool"].ToString();
					if (dt.Rows[i]["LastGraduateTime"].ToString() != "")
					{
						userInfos_History.LastGraduateTime = new DateTime?(DateTime.Parse(dt.Rows[i]["LastGraduateTime"].ToString()));
					}
					userInfos_History.LastMajorName = dt.Rows[i]["LastMajorName"].ToString();
					if (dt.Rows[i]["ZGZType"].ToString() != "")
					{
						userInfos_History.ZGZType = dt.Rows[i]["ZGZType"].ToString();
					}
					if (dt.Rows[i]["FirstDegreeID"].ToString() != "")
					{
						userInfos_History.FirstDegreeID = new int?(int.Parse(dt.Rows[i]["FirstDegreeID"].ToString()));
					}
					if (dt.Rows[i]["UserStatus"].ToString() != "")
					{
						userInfos_History.UserStatus = new int?(int.Parse(dt.Rows[i]["UserStatus"].ToString()));
					}
					if (dt.Rows[i]["StatusTime"].ToString() != "")
					{
						userInfos_History.StatusTime = new DateTime?(DateTime.Parse(dt.Rows[i]["StatusTime"].ToString()));
					}
					list.Add(userInfos_History);
				}
			}
			return list;
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x0002C3D4 File Offset: 0x0002B3D4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x04000092 RID: 146
		private readonly YunEdu.DAL.UserInfos_History dal = new YunEdu.DAL.UserInfos_History();
	}
}
