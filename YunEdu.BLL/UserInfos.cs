using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200009E RID: 158
	public class UserInfos
	{
		// Token: 0x06000A64 RID: 2660 RVA: 0x0002F278 File Offset: 0x0002E278
		public bool Exists(Guid UserInfoID)
		{
			return this.dal.Exists(UserInfoID);
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0002F296 File Offset: 0x0002E296
		public void Add(YunEdu.Model.UserInfos model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x0002F2A8 File Offset: 0x0002E2A8
		public bool Update(YunEdu.Model.UserInfos model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x0002F2C8 File Offset: 0x0002E2C8
		public bool UpdateUnique(YunEdu.Model.UserInfos model)
		{
			return this.dal.UpdateUnique(model);
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x0002F2E8 File Offset: 0x0002E2E8
		public bool Delete(Guid UserInfoID)
		{
			return this.dal.Delete(UserInfoID);
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x0002F308 File Offset: 0x0002E308
		public bool DeleteList(string UserInfoIDlist)
		{
			return this.dal.DeleteList(UserInfoIDlist);
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x0002F328 File Offset: 0x0002E328
		public YunEdu.Model.UserInfos GetModelByIdCard(string IdCard)
		{
			return this.dal.GetModelByIdCard(IdCard);
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x0002F348 File Offset: 0x0002E348
		public YunEdu.Model.UserInfos GetModelByNewCardId(string NewCardId)
		{
			return this.dal.GetModelByNewCardId(NewCardId);
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x0002F368 File Offset: 0x0002E368
		public YunEdu.Model.UserInfos GetModelByUserNo(string UserNo)
		{
			return this.dal.GetModelByUserNo(UserNo);
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x0002F388 File Offset: 0x0002E388
		public YunEdu.Model.UserInfos GetModelByUserId(Guid UserID)
		{
			return this.dal.GetModelByUserId(UserID);
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x0002F3A8 File Offset: 0x0002E3A8
		public YunEdu.Model.UserInfos GetModel(Guid UserInfoID)
		{
			return this.dal.GetModel(UserInfoID);
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x0002F3C8 File Offset: 0x0002E3C8
		public YunEdu.Model.UserInfos GetModelByCache(Guid UserInfoID)
		{
			string cacheKey = "UserInfosModel-" + UserInfoID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(UserInfoID);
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
			return (YunEdu.Model.UserInfos)obj;
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x0002F464 File Offset: 0x0002E464
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0002F484 File Offset: 0x0002E484
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x0002F4A4 File Offset: 0x0002E4A4
		public List<YunEdu.Model.UserInfos> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0002F4D8 File Offset: 0x0002E4D8
		public List<YunEdu.Model.UserInfos> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.UserInfos> list = new List<YunEdu.Model.UserInfos>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.UserInfos userInfos = new YunEdu.Model.UserInfos();
					if (dt.Rows[i]["UserInfoID"].ToString() != "")
					{
						userInfos.UserInfoID = new Guid(dt.Rows[i]["UserInfoID"].ToString());
					}
					if (dt.Rows[i]["UserID"].ToString() != "")
					{
						userInfos.UserID = new Guid(dt.Rows[i]["UserID"].ToString());
					}
					userInfos.UserNo = dt.Rows[i]["UserNo"].ToString();
					userInfos.ColumnPath = dt.Rows[i]["ColumnPath"].ToString();
					userInfos.TName = dt.Rows[i]["TName"].ToString();
					userInfos.CengYongMing = dt.Rows[i]["CengYongMing"].ToString();
					userInfos.NameQuanPin = dt.Rows[i]["NameQuanPin"].ToString();
					userInfos.Sex = dt.Rows[i]["Sex"].ToString();
					userInfos.Birthday = dt.Rows[i]["Birthday"].ToString();
					if (dt.Rows[i]["NationalID"].ToString() != "")
					{
						userInfos.NationalID = int.Parse(dt.Rows[i]["NationalID"].ToString());
					}
					if (dt.Rows[i]["PoliticalID"].ToString() != "")
					{
						userInfos.PoliticalID = int.Parse(dt.Rows[i]["PoliticalID"].ToString());
					}
					userInfos.NativeID = dt.Rows[i]["NativeID"].ToString();
					userInfos.UserPhoto = dt.Rows[i]["UserPhoto"].ToString();
					userInfos.IdCard = dt.Rows[i]["IdCard"].ToString();
					userInfos.Telephone = dt.Rows[i]["Telephone"].ToString();
					userInfos.Email = dt.Rows[i]["Email"].ToString();
					if (dt.Rows[i]["WorkingTime"].ToString() != "")
					{
						userInfos.WorkingTime = new DateTime?(DateTime.Parse(dt.Rows[i]["WorkingTime"].ToString()));
					}
					if (dt.Rows[i]["QualificationID"].ToString() != "")
					{
						userInfos.QualificationID = int.Parse(dt.Rows[i]["QualificationID"].ToString());
					}
					userInfos.GraduateSchool = dt.Rows[i]["GraduateSchool"].ToString();
					if (dt.Rows[i]["GraduateTime"].ToString() != "")
					{
						userInfos.GraduateTime = new DateTime?(DateTime.Parse(dt.Rows[i]["GraduateTime"].ToString()));
					}
					userInfos.MajorName = dt.Rows[i]["MajorName"].ToString();
					if (dt.Rows[i]["OtherQualificationID"].ToString() != "")
					{
						userInfos.OtherQualificationID = new int?(int.Parse(dt.Rows[i]["OtherQualificationID"].ToString()));
					}
					if (dt.Rows[i]["OtherQualificationGetWay"].ToString() != "")
					{
						userInfos.OtherQualificationGetWay = new int?(int.Parse(dt.Rows[i]["OtherQualificationGetWay"].ToString()));
					}
					if (dt.Rows[i]["DegreeID"].ToString() != "")
					{
						userInfos.DegreeID = int.Parse(dt.Rows[i]["DegreeID"].ToString());
					}
					if (dt.Rows[i]["UserTypeID"].ToString() != "")
					{
						userInfos.UserTypeID = int.Parse(dt.Rows[i]["UserTypeID"].ToString());
					}
					userInfos.UserTypeName = dt.Rows[i]["UserTypeName"].ToString();
					if (dt.Rows[i]["AsCurrentJobTime"].ToString() != "")
					{
						userInfos.AsCurrentJobTime = new DateTime?(DateTime.Parse(dt.Rows[i]["AsCurrentJobTime"].ToString()));
					}
					if (dt.Rows[i]["IsGetHeadmasterZGZ"].ToString() != "")
					{
						if (dt.Rows[i]["IsGetHeadmasterZGZ"].ToString() == "1" || dt.Rows[i]["IsGetHeadmasterZGZ"].ToString().ToLower() == "true")
						{
							userInfos.IsGetHeadmasterZGZ = new bool?(true);
						}
						else
						{
							userInfos.IsGetHeadmasterZGZ = new bool?(false);
						}
					}
					if (dt.Rows[i]["GetHeadmasterZGZTime"].ToString() != "")
					{
						userInfos.GetHeadmasterZGZTime = new DateTime?(DateTime.Parse(dt.Rows[i]["GetHeadmasterZGZTime"].ToString()));
					}
					userInfos.HeadmasterCultivateCollege = dt.Rows[i]["HeadmasterCultivateCollege"].ToString();
					if (dt.Rows[i]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() != "")
					{
						if (dt.Rows[i]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() == "1" || dt.Rows[i]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString().ToLower() == "true")
						{
							userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(true);
						}
						else
						{
							userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(false);
						}
					}
					if (dt.Rows[i]["GetHeadmasterAdvanceCultivateHGZTime"].ToString() != "")
					{
						userInfos.GetHeadmasterAdvanceCultivateHGZTime = new DateTime?(DateTime.Parse(dt.Rows[i]["GetHeadmasterAdvanceCultivateHGZTime"].ToString()));
					}
					userInfos.HeadmasterAdvanceCultivateCollege = dt.Rows[i]["HeadmasterAdvanceCultivateCollege"].ToString();
					if (dt.Rows[i]["IsPassSchool"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassSchool"].ToString() == "1" || dt.Rows[i]["IsPassSchool"].ToString().ToLower() == "true")
						{
							userInfos.IsPassSchool = true;
						}
						else
						{
							userInfos.IsPassSchool = false;
						}
					}
					if (dt.Rows[i]["SchoolPassBy"].ToString() != "")
					{
						userInfos.SchoolPassBy = new Guid(dt.Rows[i]["SchoolPassBy"].ToString());
					}
					if (dt.Rows[i]["SchoolPassTime"].ToString() != "")
					{
						userInfos.SchoolPassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["SchoolPassTime"].ToString()));
					}
					userInfos.SchoolPassComments = dt.Rows[i]["SchoolPassComments"].ToString();
					if (dt.Rows[i]["IsPassCounty"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassCounty"].ToString() == "1" || dt.Rows[i]["IsPassCounty"].ToString().ToLower() == "true")
						{
							userInfos.IsPassCounty = true;
						}
						else
						{
							userInfos.IsPassCounty = false;
						}
					}
					if (dt.Rows[i]["CountyPassBy"].ToString() != "")
					{
						userInfos.CountyPassBy = new Guid(dt.Rows[i]["CountyPassBy"].ToString());
					}
					if (dt.Rows[i]["CountyPassTime"].ToString() != "")
					{
						userInfos.CountyPassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["CountyPassTime"].ToString()));
					}
					userInfos.CountyPassComments = dt.Rows[i]["CountyPassComments"].ToString();
					if (dt.Rows[i]["IsPassCity"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassCity"].ToString() == "1" || dt.Rows[i]["IsPassCity"].ToString().ToLower() == "true")
						{
							userInfos.IsPassCity = true;
						}
						else
						{
							userInfos.IsPassCity = false;
						}
					}
					if (dt.Rows[i]["CitylPassTime"].ToString() != "")
					{
						userInfos.CitylPassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["CitylPassTime"].ToString()));
					}
					if (dt.Rows[i]["CityPassBy"].ToString() != "")
					{
						userInfos.CityPassBy = new Guid(dt.Rows[i]["CityPassBy"].ToString());
					}
					userInfos.CityPassComments = dt.Rows[i]["CityPassComments"].ToString();
					if (dt.Rows[i]["IsPassProvince"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassProvince"].ToString() == "1" || dt.Rows[i]["IsPassProvince"].ToString().ToLower() == "true")
						{
							userInfos.IsPassProvince = true;
						}
						else
						{
							userInfos.IsPassProvince = false;
						}
					}
					if (dt.Rows[i]["ProvincePassBy"].ToString() != "")
					{
						userInfos.ProvincePassBy = new Guid(dt.Rows[i]["ProvincePassBy"].ToString());
					}
					if (dt.Rows[i]["ProvincePassTime"].ToString() != "")
					{
						userInfos.ProvincePassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["ProvincePassTime"].ToString()));
					}
					userInfos.ProvincePassComments = dt.Rows[i]["ProvincePassComments"].ToString();
					if (dt.Rows[i]["IsDelete"].ToString() != "")
					{
						if (dt.Rows[i]["IsDelete"].ToString() == "1" || dt.Rows[i]["IsDelete"].ToString().ToLower() == "true")
						{
							userInfos.IsDelete = true;
						}
						else
						{
							userInfos.IsDelete = false;
						}
					}
					if (dt.Rows[i]["LastEditBy"].ToString() != "")
					{
						userInfos.LastEditBy = new Guid(dt.Rows[i]["LastEditBy"].ToString());
					}
					if (dt.Rows[i]["LastEditDate"].ToString() != "")
					{
						userInfos.LastEditDate = DateTime.Parse(dt.Rows[i]["LastEditDate"].ToString());
					}
					userInfos.UserPwd = dt.Rows[i]["UserPwd"].ToString();
					userInfos.MobilePhone = dt.Rows[i]["MobilePhone"].ToString();
					if (dt.Rows[i]["StudyDegreeID"].ToString() != "")
					{
						userInfos.StudyDegreeID = new int?(int.Parse(dt.Rows[i]["StudyDegreeID"].ToString()));
					}
					if (dt.Rows[i]["StudyQualificationID"].ToString() != "")
					{
						userInfos.StudyQualificationID = new int?(int.Parse(dt.Rows[i]["StudyQualificationID"].ToString()));
					}
					userInfos.TeachingSubject = dt.Rows[i]["TeachingSubject"].ToString();
					if (dt.Rows[i]["SubjectHeader"].ToString() != "")
					{
						userInfos.SubjectHeader = dt.Rows[i]["SubjectHeader"].ToString();
					}
					if (dt.Rows[i]["EliteTeacher"].ToString() != "")
					{
						userInfos.EliteTeacher = dt.Rows[i]["EliteTeacher"].ToString();
					}
					if (dt.Rows[i]["GPNCTeacher"].ToString() != "")
					{
						if (dt.Rows[i]["GPNCTeacher"].ToString() == "1" || dt.Rows[i]["GPNCTeacher"].ToString().ToLower() == "true")
						{
							userInfos.GPNCTeacher = true;
						}
						else
						{
							userInfos.GPNCTeacher = false;
						}
					}
					if (dt.Rows[i]["MBZZTeacher"].ToString() != "")
					{
						if (dt.Rows[i]["MBZZTeacher"].ToString() == "1" || dt.Rows[i]["MBZZTeacher"].ToString().ToLower() == "true")
						{
							userInfos.MBZZTeacher = true;
						}
						else
						{
							userInfos.MBZZTeacher = false;
						}
					}
					if (dt.Rows[i]["TGTeacher"].ToString() != "")
					{
						if (dt.Rows[i]["TGTeacher"].ToString() == "1" || dt.Rows[i]["TGTeacher"].ToString().ToLower() == "true")
						{
							userInfos.TGTeacher = true;
						}
						else
						{
							userInfos.TGTeacher = false;
						}
					}
					if (dt.Rows[i]["IsEnabledEdit"].ToString() != "")
					{
						if (dt.Rows[i]["IsEnabledEdit"].ToString() == "1" || dt.Rows[i]["IsEnabledEdit"].ToString().ToLower() == "true")
						{
							userInfos.IsEnabledEdit = new bool?(true);
						}
						else
						{
							userInfos.IsEnabledEdit = new bool?(false);
						}
					}
					userInfos.LastGraduateSchool = dt.Rows[i]["LastGraduateSchool"].ToString();
					if (dt.Rows[i]["LastGraduateTime"].ToString() != "")
					{
						userInfos.LastGraduateTime = new DateTime?(DateTime.Parse(dt.Rows[i]["LastGraduateTime"].ToString()));
					}
					userInfos.LastMajorName = dt.Rows[i]["LastMajorName"].ToString();
					if (dt.Rows[i]["ZGZType"].ToString() != "")
					{
						userInfos.ZGZType = dt.Rows[i]["ZGZType"].ToString();
					}
					if (dt.Rows[i]["FirstDegreeID"].ToString() != "")
					{
						userInfos.FirstDegreeID = new int?(int.Parse(dt.Rows[i]["FirstDegreeID"].ToString()));
					}
					if (dt.Rows[i]["UserStatus"].ToString() != "")
					{
						userInfos.UserStatus = new int?(int.Parse(dt.Rows[i]["UserStatus"].ToString()));
					}
					if (dt.Rows[i]["ColumnId"].ToString() != "")
					{
						userInfos.ColumnId = int.Parse(dt.Rows[i]["ColumnId"].ToString());
					}
					if (dt.Rows[i]["NewCardId"].ToString() != "")
					{
						userInfos.NewCardId = dt.Rows[i]["NewCardId"].ToString();
					}
					if (dt.Rows[i]["IsMinBan"].ToString() != "")
					{
						if (dt.Rows[i]["IsMinBan"].ToString() == "1" || dt.Rows[i]["IsMinBan"].ToString().ToLower() == "true")
						{
							userInfos.IsMinBan = true;
						}
						else
						{
							userInfos.IsMinBan = false;
						}
					}
					if (dt.Rows[i]["IsDeleted"].ToString() != "")
					{
						if (dt.Rows[i]["IsDeleted"].ToString() == "1" || dt.Rows[i]["IsDeleted"].ToString().ToLower() == "true")
						{
							userInfos.IsDeleted = true;
						}
						else
						{
							userInfos.IsDeleted = false;
						}
					}
					userInfos.UserQQ = dt.Rows[i]["UserQQ"].ToString();
					if (dt.Rows[i]["StatusTime"].ToString() != "")
					{
						userInfos.StatusTime = new DateTime?(DateTime.Parse(dt.Rows[i]["StatusTime"].ToString()));
					}
					userInfos.isOrg = dt.Rows[i]["IsOrg"].ToString();
					list.Add(userInfos);
				}
			}
			return list;
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00030D94 File Offset: 0x0002FD94
		public List<YunEdu.Model.UserInfos> GetModelListProfile(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToListProfile(list.Tables[0]);
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00030DC8 File Offset: 0x0002FDC8
		public List<YunEdu.Model.UserInfos> DataTableToListProfile(DataTable dt)
		{
			List<YunEdu.Model.UserInfos> list = new List<YunEdu.Model.UserInfos>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.UserInfos userInfos = new YunEdu.Model.UserInfos();
					if (dt.Rows[i]["UserInfoID"].ToString() != "")
					{
						userInfos.UserInfoID = new Guid(dt.Rows[i]["UserInfoID"].ToString());
					}
					if (dt.Rows[i]["UserID"].ToString() != "")
					{
						userInfos.UserID = new Guid(dt.Rows[i]["UserID"].ToString());
					}
					userInfos.UserNo = dt.Rows[i]["UserNo"].ToString();
					userInfos.ColumnPath = dt.Rows[i]["ColumnPath"].ToString();
					userInfos.TName = dt.Rows[i]["TName"].ToString();
					userInfos.CengYongMing = dt.Rows[i]["CengYongMing"].ToString();
					userInfos.NameQuanPin = dt.Rows[i]["NameQuanPin"].ToString();
					userInfos.Sex = dt.Rows[i]["Sex"].ToString();
					userInfos.Birthday = dt.Rows[i]["Birthday"].ToString();
					if (dt.Rows[i]["NationalID"].ToString() != "")
					{
						userInfos.NationalID = int.Parse(dt.Rows[i]["NationalID"].ToString());
					}
					if (dt.Rows[i]["PoliticalID"].ToString() != "")
					{
						userInfos.PoliticalID = int.Parse(dt.Rows[i]["PoliticalID"].ToString());
					}
					userInfos.NativeID = dt.Rows[i]["NativeID"].ToString();
					userInfos.UserPhoto = dt.Rows[i]["UserPhoto"].ToString();
					userInfos.IdCard = dt.Rows[i]["IdCard"].ToString();
					userInfos.Telephone = dt.Rows[i]["Telephone"].ToString();
					userInfos.Email = dt.Rows[i]["Email"].ToString();
					if (dt.Rows[i]["WorkingTime"].ToString() != "")
					{
						userInfos.WorkingTime = new DateTime?(DateTime.Parse(dt.Rows[i]["WorkingTime"].ToString()));
					}
					if (dt.Rows[i]["QualificationID"].ToString() != "")
					{
						userInfos.QualificationID = int.Parse(dt.Rows[i]["QualificationID"].ToString());
					}
					userInfos.GraduateSchool = dt.Rows[i]["GraduateSchool"].ToString();
					if (dt.Rows[i]["GraduateTime"].ToString() != "")
					{
						userInfos.GraduateTime = new DateTime?(DateTime.Parse(dt.Rows[i]["GraduateTime"].ToString()));
					}
					userInfos.MajorName = dt.Rows[i]["MajorName"].ToString();
					if (dt.Rows[i]["OtherQualificationID"].ToString() != "")
					{
						userInfos.OtherQualificationID = new int?(int.Parse(dt.Rows[i]["OtherQualificationID"].ToString()));
					}
					if (dt.Rows[i]["OtherQualificationGetWay"].ToString() != "")
					{
						userInfos.OtherQualificationGetWay = new int?(int.Parse(dt.Rows[i]["OtherQualificationGetWay"].ToString()));
					}
					if (dt.Rows[i]["DegreeID"].ToString() != "")
					{
						userInfos.DegreeID = int.Parse(dt.Rows[i]["DegreeID"].ToString());
					}
					if (dt.Rows[i]["UserTypeID"].ToString() != "")
					{
						userInfos.UserTypeID = int.Parse(dt.Rows[i]["UserTypeID"].ToString());
					}
					userInfos.UserTypeName = dt.Rows[i]["UserTypeName"].ToString();
					if (dt.Rows[i]["AsCurrentJobTime"].ToString() != "")
					{
						userInfos.AsCurrentJobTime = new DateTime?(DateTime.Parse(dt.Rows[i]["AsCurrentJobTime"].ToString()));
					}
					if (dt.Rows[i]["IsGetHeadmasterZGZ"].ToString() != "")
					{
						if (dt.Rows[i]["IsGetHeadmasterZGZ"].ToString() == "1" || dt.Rows[i]["IsGetHeadmasterZGZ"].ToString().ToLower() == "true")
						{
							userInfos.IsGetHeadmasterZGZ = new bool?(true);
						}
						else
						{
							userInfos.IsGetHeadmasterZGZ = new bool?(false);
						}
					}
					if (dt.Rows[i]["GetHeadmasterZGZTime"].ToString() != "")
					{
						userInfos.GetHeadmasterZGZTime = new DateTime?(DateTime.Parse(dt.Rows[i]["GetHeadmasterZGZTime"].ToString()));
					}
					userInfos.HeadmasterCultivateCollege = dt.Rows[i]["HeadmasterCultivateCollege"].ToString();
					if (dt.Rows[i]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() != "")
					{
						if (dt.Rows[i]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() == "1" || dt.Rows[i]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString().ToLower() == "true")
						{
							userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(true);
						}
						else
						{
							userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(false);
						}
					}
					if (dt.Rows[i]["GetHeadmasterAdvanceCultivateHGZTime"].ToString() != "")
					{
						userInfos.GetHeadmasterAdvanceCultivateHGZTime = new DateTime?(DateTime.Parse(dt.Rows[i]["GetHeadmasterAdvanceCultivateHGZTime"].ToString()));
					}
					userInfos.HeadmasterAdvanceCultivateCollege = dt.Rows[i]["HeadmasterAdvanceCultivateCollege"].ToString();
					if (dt.Rows[i]["IsPassSchool"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassSchool"].ToString() == "1" || dt.Rows[i]["IsPassSchool"].ToString().ToLower() == "true")
						{
							userInfos.IsPassSchool = true;
						}
						else
						{
							userInfos.IsPassSchool = false;
						}
					}
					if (dt.Rows[i]["SchoolPassBy"].ToString() != "")
					{
						userInfos.SchoolPassBy = new Guid(dt.Rows[i]["SchoolPassBy"].ToString());
					}
					if (dt.Rows[i]["SchoolPassTime"].ToString() != "")
					{
						userInfos.SchoolPassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["SchoolPassTime"].ToString()));
					}
					userInfos.SchoolPassComments = dt.Rows[i]["SchoolPassComments"].ToString();
					if (dt.Rows[i]["IsPassCounty"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassCounty"].ToString() == "1" || dt.Rows[i]["IsPassCounty"].ToString().ToLower() == "true")
						{
							userInfos.IsPassCounty = true;
						}
						else
						{
							userInfos.IsPassCounty = false;
						}
					}
					if (dt.Rows[i]["CountyPassBy"].ToString() != "")
					{
						userInfos.CountyPassBy = new Guid(dt.Rows[i]["CountyPassBy"].ToString());
					}
					if (dt.Rows[i]["CountyPassTime"].ToString() != "")
					{
						userInfos.CountyPassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["CountyPassTime"].ToString()));
					}
					userInfos.CountyPassComments = dt.Rows[i]["CountyPassComments"].ToString();
					if (dt.Rows[i]["IsPassCity"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassCity"].ToString() == "1" || dt.Rows[i]["IsPassCity"].ToString().ToLower() == "true")
						{
							userInfos.IsPassCity = true;
						}
						else
						{
							userInfos.IsPassCity = false;
						}
					}
					if (dt.Rows[i]["CitylPassTime"].ToString() != "")
					{
						userInfos.CitylPassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["CitylPassTime"].ToString()));
					}
					if (dt.Rows[i]["CityPassBy"].ToString() != "")
					{
						userInfos.CityPassBy = new Guid(dt.Rows[i]["CityPassBy"].ToString());
					}
					userInfos.CityPassComments = dt.Rows[i]["CityPassComments"].ToString();
					if (dt.Rows[i]["IsPassProvince"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassProvince"].ToString() == "1" || dt.Rows[i]["IsPassProvince"].ToString().ToLower() == "true")
						{
							userInfos.IsPassProvince = true;
						}
						else
						{
							userInfos.IsPassProvince = false;
						}
					}
					if (dt.Rows[i]["ProvincePassBy"].ToString() != "")
					{
						userInfos.ProvincePassBy = new Guid(dt.Rows[i]["ProvincePassBy"].ToString());
					}
					if (dt.Rows[i]["ProvincePassTime"].ToString() != "")
					{
						userInfos.ProvincePassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["ProvincePassTime"].ToString()));
					}
					userInfos.ProvincePassComments = dt.Rows[i]["ProvincePassComments"].ToString();
					if (dt.Rows[i]["IsDelete"].ToString() != "")
					{
						if (dt.Rows[i]["IsDelete"].ToString() == "1" || dt.Rows[i]["IsDelete"].ToString().ToLower() == "true")
						{
							userInfos.IsDelete = true;
						}
						else
						{
							userInfos.IsDelete = false;
						}
					}
					if (dt.Rows[i]["LastEditBy"].ToString() != "")
					{
						userInfos.LastEditBy = new Guid(dt.Rows[i]["LastEditBy"].ToString());
					}
					if (dt.Rows[i]["LastEditDate"].ToString() != "")
					{
						userInfos.LastEditDate = DateTime.Parse(dt.Rows[i]["LastEditDate"].ToString());
					}
					userInfos.UserPwd = dt.Rows[i]["UserPwd"].ToString();
					userInfos.MobilePhone = dt.Rows[i]["MobilePhone"].ToString();
					if (dt.Rows[i]["StudyDegreeID"].ToString() != "")
					{
						userInfos.StudyDegreeID = new int?(int.Parse(dt.Rows[i]["StudyDegreeID"].ToString()));
					}
					if (dt.Rows[i]["StudyQualificationID"].ToString() != "")
					{
						userInfos.StudyQualificationID = new int?(int.Parse(dt.Rows[i]["StudyQualificationID"].ToString()));
					}
					userInfos.TeachingSubject = dt.Rows[i]["TeachingSubject"].ToString();
					if (dt.Rows[i]["SubjectHeader"].ToString() != "")
					{
						userInfos.SubjectHeader = dt.Rows[i]["SubjectHeader"].ToString();
					}
					if (dt.Rows[i]["EliteTeacher"].ToString() != "")
					{
						userInfos.EliteTeacher = dt.Rows[i]["EliteTeacher"].ToString();
					}
					if (dt.Rows[i]["GPNCTeacher"].ToString() != "")
					{
						if (dt.Rows[i]["GPNCTeacher"].ToString() == "1" || dt.Rows[i]["GPNCTeacher"].ToString().ToLower() == "true")
						{
							userInfos.GPNCTeacher = true;
						}
						else
						{
							userInfos.GPNCTeacher = false;
						}
					}
					if (dt.Rows[i]["MBZZTeacher"].ToString() != "")
					{
						if (dt.Rows[i]["MBZZTeacher"].ToString() == "1" || dt.Rows[i]["MBZZTeacher"].ToString().ToLower() == "true")
						{
							userInfos.MBZZTeacher = true;
						}
						else
						{
							userInfos.MBZZTeacher = false;
						}
					}
					if (dt.Rows[i]["TGTeacher"].ToString() != "")
					{
						if (dt.Rows[i]["TGTeacher"].ToString() == "1" || dt.Rows[i]["TGTeacher"].ToString().ToLower() == "true")
						{
							userInfos.TGTeacher = true;
						}
						else
						{
							userInfos.TGTeacher = false;
						}
					}
					if (dt.Rows[i]["IsEnabledEdit"].ToString() != "")
					{
						if (dt.Rows[i]["IsEnabledEdit"].ToString() == "1" || dt.Rows[i]["IsEnabledEdit"].ToString().ToLower() == "true")
						{
							userInfos.IsEnabledEdit = new bool?(true);
						}
						else
						{
							userInfos.IsEnabledEdit = new bool?(false);
						}
					}
					userInfos.LastGraduateSchool = dt.Rows[i]["LastGraduateSchool"].ToString();
					if (dt.Rows[i]["LastGraduateTime"].ToString() != "")
					{
						userInfos.LastGraduateTime = new DateTime?(DateTime.Parse(dt.Rows[i]["LastGraduateTime"].ToString()));
					}
					userInfos.LastMajorName = dt.Rows[i]["LastMajorName"].ToString();
					if (dt.Rows[i]["ZGZType"].ToString() != "")
					{
						userInfos.ZGZType = dt.Rows[i]["ZGZType"].ToString();
					}
					if (dt.Rows[i]["FirstDegreeID"].ToString() != "")
					{
						userInfos.FirstDegreeID = new int?(int.Parse(dt.Rows[i]["FirstDegreeID"].ToString()));
					}
					if (dt.Rows[i]["UserStatus"].ToString() != "")
					{
						userInfos.UserStatus = new int?(int.Parse(dt.Rows[i]["UserStatus"].ToString()));
					}
					if (dt.Rows[i]["ColumnId"].ToString() != "")
					{
						userInfos.ColumnId = int.Parse(dt.Rows[i]["ColumnId"].ToString());
					}
					if (dt.Rows[i]["NewCardId"].ToString() != "")
					{
						userInfos.NewCardId = dt.Rows[i]["NewCardId"].ToString();
					}
					if (dt.Rows[i]["IsMinBan"].ToString() != "")
					{
						if (dt.Rows[i]["IsMinBan"].ToString() == "1" || dt.Rows[i]["IsMinBan"].ToString().ToLower() == "true")
						{
							userInfos.IsMinBan = true;
						}
						else
						{
							userInfos.IsMinBan = false;
						}
					}
					if (dt.Rows[i]["IsDeleted"].ToString() != "")
					{
						if (dt.Rows[i]["IsDeleted"].ToString() == "1" || dt.Rows[i]["IsDeleted"].ToString().ToLower() == "true")
						{
							userInfos.IsDeleted = true;
						}
						else
						{
							userInfos.IsDeleted = false;
						}
					}
					if (!string.IsNullOrEmpty(userInfos.MobilePhone))
					{
						userInfos.MobilePhone = DESEncrypt.Decrypt(userInfos.MobilePhone);
					}
					if (!string.IsNullOrEmpty(userInfos.Email))
					{
						userInfos.Email = DESEncrypt.Decrypt(userInfos.Email);
					}
					if (dt.Rows[i]["UserQQ"].ToString() != "")
					{
						userInfos.UserQQ = dt.Rows[i]["UserQQ"].ToString();
					}
					if (dt.Rows[i]["StatusTime"].ToString() != "")
					{
						userInfos.StatusTime = new DateTime?(DateTime.Parse(dt.Rows[i]["StatusTime"].ToString()));
					}
					userInfos.isOrg = dt.Rows[i]["IsOrg"].ToString();
					list.Add(userInfos);
				}
			}
			return list;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x000326FC File Offset: 0x000316FC
		public string GenerateUserNoByColumnId(string teacherName, int columnId)
		{
			return this.dal.GenerateUserNoByColumnId(teacherName, columnId);
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0003271C File Offset: 0x0003171C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x0003273C File Offset: 0x0003173C
		public int GetCountByStr(string strWhere)
		{
			return this.dal.GetCountByStr(strWhere);
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0003275C File Offset: 0x0003175C
		public void DeleteByUserId(Guid _userid, string ip)
		{
			YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
			YunEdu.Model.Site_Logs site_Logs2 = new YunEdu.Model.Site_Logs();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = _userid;
			GetRecordByPageOrder.ExecuteProcedure("Delete_teacher", array, null);
			site_Logs2.TbName = "存储过程Delete_teacher";
			site_Logs2.PrimaryKeyValue = "";
			site_Logs2.OtherKeyValue = "";
			site_Logs2.ModifyFields = "";
			site_Logs2.BeforeValue = "";
			site_Logs2.ModifiedValue = "";
			site_Logs2.UserID = _userid;
			site_Logs2.Module = "删除教师userid=" + _userid.ToString();
			site_Logs2.UserIP = ip;
			site_Logs.Add(site_Logs2);
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0003282C File Offset: 0x0003182C
		public string GetUserStatus(string _userId)
		{
			string result = "在职";
			YunEdu.BLL.UserInfos_History userInfos_History = new YunEdu.BLL.UserInfos_History();
			YunEdu.Model.UserInfos_History userInfos_History2 = new YunEdu.Model.UserInfos_History();
			IList<YunEdu.Model.UserInfos_History> modelList = userInfos_History.GetModelList("UserID='" + _userId + "' and UpdateOver=0");
			if (modelList.Count > 0)
			{
				userInfos_History2 = modelList[0];
				if (!userInfos_History2.IsPassProvince.Value && !userInfos_History2.UpdateOver.Value)
				{
					result = "<label style='color:red'>变更中</label>";
				}
			}
			else
			{
				YunEdu.Model.UserInfos userInfos = this.GetModelList("UserId='" + _userId + "'")[0];
				int valueOrDefault = userInfos.UserStatus.GetValueOrDefault();
				int? num;
				if (num != null)
				{
					switch (valueOrDefault)
					{
					case 0:
						result = "在职";
						break;
					case 1:
						result = "离职";
						break;
					case 2:
						result = "退休";
						break;
					case 3:
						result = "死亡";
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00032930 File Offset: 0x00031930
		public string GetUserNameByIdCard(string IdCard)
		{
			return this.dal.GetUserNameByIdCard(IdCard);
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00032950 File Offset: 0x00031950
		public DataSet GetBirthDay(string month, string columnId)
		{
			return this.dal.GetBirthDay(month, columnId);
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x00032970 File Offset: 0x00031970
		public bool? Transfer_Teacher(Guid UserId, int columnId, string columnpath)
		{
			return this.dal.Transfer_Teacher(UserId, columnId, columnpath);
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x00032990 File Offset: 0x00031990
		public bool TransferTeacher(Guid userId, int oldColumnId, int newColumnId, string newColumnpath, Guid roleId, int roleLevle, int transferType)
		{
			return this.dal.TransferTeacher(userId, oldColumnId, newColumnId, newColumnpath, roleId, roleLevle, transferType);
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x000329B8 File Offset: 0x000319B8
		public DataSet GetListCustom(string strWhere)
		{
			return this.dal.GetListCustom(strWhere);
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x000329D8 File Offset: 0x000319D8
		public DataSet GetListByDept(string strWhere)
		{
			return this.dal.GetListByDept(strWhere);
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x000329F8 File Offset: 0x000319F8
		public bool ChangeOrgTeacher(Guid UserId, int ColumnId)
		{
			return this.dal.ChangeOrgTeacher(UserId, ColumnId);
		}

		// Token: 0x0400009D RID: 157
		private readonly YunEdu.DAL.UserInfos dal = new YunEdu.DAL.UserInfos();
	}
}
