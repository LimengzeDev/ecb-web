using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000033 RID: 51
	public class UserInfos_History
	{
		// Token: 0x06000299 RID: 665 RVA: 0x0003A9CC File Offset: 0x000399CC
		public bool Exists(Guid HistoryID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HistoryID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = HistoryID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UserInfos_History_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0003AA30 File Offset: 0x00039A30
		public void Add(UserInfos_History model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HistoryID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UpdateType", SqlDbType.VarChar, 10),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateOver", SqlDbType.Bit, 1),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@TName", SqlDbType.NVarChar, 10),
				new SqlParameter("@CengYongMing", SqlDbType.NVarChar, 10),
				new SqlParameter("@NameQuanPin", SqlDbType.NVarChar, 30),
				new SqlParameter("@Sex", SqlDbType.NVarChar, 1),
				new SqlParameter("@Birthday", SqlDbType.NVarChar, 100),
				new SqlParameter("@NationalID", SqlDbType.Int, 4),
				new SqlParameter("@PoliticalID", SqlDbType.Int, 4),
				new SqlParameter("@NativeID", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserPhoto", SqlDbType.NVarChar, 200),
				new SqlParameter("@IdCard", SqlDbType.NVarChar, 100),
				new SqlParameter("@Telephone", SqlDbType.NVarChar, 100),
				new SqlParameter("@Email", SqlDbType.NVarChar, 100),
				new SqlParameter("@WorkingTime", SqlDbType.DateTime),
				new SqlParameter("@QualificationID", SqlDbType.Int, 4),
				new SqlParameter("@GraduateSchool", SqlDbType.NVarChar, 20),
				new SqlParameter("@GraduateTime", SqlDbType.DateTime),
				new SqlParameter("@MajorName", SqlDbType.NVarChar, 20),
				new SqlParameter("@OtherQualificationID", SqlDbType.Int, 4),
				new SqlParameter("@OtherQualificationGetWay", SqlDbType.Int, 4),
				new SqlParameter("@DegreeID", SqlDbType.Int, 4),
				new SqlParameter("@UserTypeID", SqlDbType.Int, 4),
				new SqlParameter("@UserTypeName", SqlDbType.NVarChar, 10),
				new SqlParameter("@AsCurrentJobTime", SqlDbType.DateTime),
				new SqlParameter("@IsGetHeadmasterZGZ", SqlDbType.Bit, 1),
				new SqlParameter("@GetHeadmasterZGZTime", SqlDbType.DateTime),
				new SqlParameter("@HeadmasterCultivateCollege", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsGetHeadmasterAdvanceCultivateHGZ", SqlDbType.Bit, 1),
				new SqlParameter("@GetHeadmasterAdvanceCultivateHGZTime", SqlDbType.DateTime),
				new SqlParameter("@HeadmasterAdvanceCultivateCollege", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsPassSchool", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolPassTime", SqlDbType.DateTime),
				new SqlParameter("@SchoolPassComments", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsPassCounty", SqlDbType.Bit, 1),
				new SqlParameter("@CountyPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CountyPassTime", SqlDbType.DateTime),
				new SqlParameter("@CountyPassComments", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsPassCity", SqlDbType.Bit, 1),
				new SqlParameter("@CitylPassTime", SqlDbType.DateTime),
				new SqlParameter("@CityPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CityPassComments", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsPassProvince", SqlDbType.Bit, 1),
				new SqlParameter("@ProvincePassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProvincePassTime", SqlDbType.DateTime),
				new SqlParameter("@ProvincePassComments", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@UserPwd", SqlDbType.NVarChar, 500),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@StudyDegreeID", SqlDbType.Int, 4),
				new SqlParameter("@StudyQualificationID", SqlDbType.Int, 4),
				new SqlParameter("@TeachingSubject", SqlDbType.NVarChar, 200),
				new SqlParameter("@SubjectHeader", SqlDbType.VarChar, 20),
				new SqlParameter("@EliteTeacher", SqlDbType.VarChar, 20),
				new SqlParameter("@GPNCTeacher", SqlDbType.Bit, 1),
				new SqlParameter("@MBZZTeacher", SqlDbType.Bit, 1),
				new SqlParameter("@TGTeacher", SqlDbType.Bit, 1),
				new SqlParameter("@IsEnabledEdit", SqlDbType.Bit, 1),
				new SqlParameter("@LastGraduateSchool", SqlDbType.NVarChar, 20),
				new SqlParameter("@LastGraduateTime", SqlDbType.DateTime),
				new SqlParameter("@LastMajorName", SqlDbType.NVarChar, 20),
				new SqlParameter("@ZGZType", SqlDbType.NVarChar, 255),
				new SqlParameter("@FirstDegreeID", SqlDbType.Int, 4),
				new SqlParameter("@UserStatus", SqlDbType.Int, 4),
				new SqlParameter("@StatusTime", SqlDbType.DateTime)
			};
			array[0].Value = model.HistoryID;
			array[1].Value = model.UpdateType;
			array[2].Value = model.UpdateTime;
			array[3].Value = model.UpdateOver;
			array[4].Value = model.UserID;
			array[5].Value = model.UserNo;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.TName;
			array[8].Value = model.CengYongMing;
			array[9].Value = model.NameQuanPin;
			array[10].Value = model.Sex;
			array[11].Value = model.Birthday;
			array[12].Value = model.NationalID;
			array[13].Value = model.PoliticalID;
			array[14].Value = model.NativeID;
			array[15].Value = model.UserPhoto;
			array[16].Value = model.IdCard;
			array[17].Value = model.Telephone;
			array[18].Value = model.Email;
			array[19].Value = model.WorkingTime;
			array[20].Value = model.QualificationID;
			array[21].Value = model.GraduateSchool;
			array[22].Value = model.GraduateTime;
			array[23].Value = model.MajorName;
			array[24].Value = model.OtherQualificationID;
			array[25].Value = model.OtherQualificationGetWay;
			array[26].Value = model.DegreeID;
			array[27].Value = model.UserTypeID;
			array[28].Value = model.UserTypeName;
			array[29].Value = model.AsCurrentJobTime;
			array[30].Value = model.IsGetHeadmasterZGZ;
			array[31].Value = model.GetHeadmasterZGZTime;
			array[32].Value = model.HeadmasterCultivateCollege;
			array[33].Value = model.IsGetHeadmasterAdvanceCultivateHGZ;
			array[34].Value = model.GetHeadmasterAdvanceCultivateHGZTime;
			array[35].Value = model.HeadmasterAdvanceCultivateCollege;
			array[36].Value = model.IsPassSchool;
			array[37].Value = model.SchoolPassBy;
			array[38].Value = model.SchoolPassTime;
			array[39].Value = model.SchoolPassComments;
			array[40].Value = model.IsPassCounty;
			array[41].Value = model.CountyPassBy;
			array[42].Value = model.CountyPassTime;
			array[43].Value = model.CountyPassComments;
			array[44].Value = model.IsPassCity;
			array[45].Value = model.CitylPassTime;
			array[46].Value = model.CityPassBy;
			array[47].Value = model.CityPassComments;
			array[48].Value = model.IsPassProvince;
			array[49].Value = model.ProvincePassBy;
			array[50].Value = model.ProvincePassTime;
			array[51].Value = model.ProvincePassComments;
			array[52].Value = model.IsDelete;
			array[53].Value = model.LastEditBy;
			array[54].Value = model.LastEditDate;
			array[55].Value = model.UserPwd;
			array[56].Value = model.MobilePhone;
			array[57].Value = model.StudyDegreeID;
			array[58].Value = model.StudyQualificationID;
			array[59].Value = model.TeachingSubject;
			array[60].Value = model.SubjectHeader;
			array[61].Value = model.EliteTeacher;
			array[62].Value = model.GPNCTeacher;
			array[63].Value = model.MBZZTeacher;
			array[64].Value = model.TGTeacher;
			array[65].Value = model.IsEnabledEdit;
			array[66].Value = model.LastGraduateSchool;
			array[67].Value = model.LastGraduateTime;
			array[68].Value = model.LastMajorName;
			array[69].Value = model.ZGZType;
			array[70].Value = model.FirstDegreeID;
			array[71].Value = model.UserStatus;
			array[72].Value = model.StatusTime;
			int num;
			DbHelperSQL.RunProcedure("UserInfos_History_ADD", array, out num, null);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0003B494 File Offset: 0x0003A494
		public bool Update(UserInfos_History model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HistoryID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UpdateType", SqlDbType.VarChar, 10),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateOver", SqlDbType.Bit, 1),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@TName", SqlDbType.NVarChar, 10),
				new SqlParameter("@CengYongMing", SqlDbType.NVarChar, 10),
				new SqlParameter("@NameQuanPin", SqlDbType.NVarChar, 30),
				new SqlParameter("@Sex", SqlDbType.NVarChar, 1),
				new SqlParameter("@Birthday", SqlDbType.NVarChar, 100),
				new SqlParameter("@NationalID", SqlDbType.Int, 4),
				new SqlParameter("@PoliticalID", SqlDbType.Int, 4),
				new SqlParameter("@NativeID", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserPhoto", SqlDbType.NVarChar, 200),
				new SqlParameter("@IdCard", SqlDbType.NVarChar, 100),
				new SqlParameter("@Telephone", SqlDbType.NVarChar, 100),
				new SqlParameter("@Email", SqlDbType.NVarChar, 100),
				new SqlParameter("@WorkingTime", SqlDbType.DateTime),
				new SqlParameter("@QualificationID", SqlDbType.Int, 4),
				new SqlParameter("@GraduateSchool", SqlDbType.NVarChar, 20),
				new SqlParameter("@GraduateTime", SqlDbType.DateTime),
				new SqlParameter("@MajorName", SqlDbType.NVarChar, 20),
				new SqlParameter("@OtherQualificationID", SqlDbType.Int, 4),
				new SqlParameter("@OtherQualificationGetWay", SqlDbType.Int, 4),
				new SqlParameter("@DegreeID", SqlDbType.Int, 4),
				new SqlParameter("@UserTypeID", SqlDbType.Int, 4),
				new SqlParameter("@UserTypeName", SqlDbType.NVarChar, 10),
				new SqlParameter("@AsCurrentJobTime", SqlDbType.DateTime),
				new SqlParameter("@IsGetHeadmasterZGZ", SqlDbType.Bit, 1),
				new SqlParameter("@GetHeadmasterZGZTime", SqlDbType.DateTime),
				new SqlParameter("@HeadmasterCultivateCollege", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsGetHeadmasterAdvanceCultivateHGZ", SqlDbType.Bit, 1),
				new SqlParameter("@GetHeadmasterAdvanceCultivateHGZTime", SqlDbType.DateTime),
				new SqlParameter("@HeadmasterAdvanceCultivateCollege", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsPassSchool", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolPassTime", SqlDbType.DateTime),
				new SqlParameter("@SchoolPassComments", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsPassCounty", SqlDbType.Bit, 1),
				new SqlParameter("@CountyPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CountyPassTime", SqlDbType.DateTime),
				new SqlParameter("@CountyPassComments", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsPassCity", SqlDbType.Bit, 1),
				new SqlParameter("@CitylPassTime", SqlDbType.DateTime),
				new SqlParameter("@CityPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CityPassComments", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsPassProvince", SqlDbType.Bit, 1),
				new SqlParameter("@ProvincePassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProvincePassTime", SqlDbType.DateTime),
				new SqlParameter("@ProvincePassComments", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@UserPwd", SqlDbType.NVarChar, 500),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@StudyDegreeID", SqlDbType.Int, 4),
				new SqlParameter("@StudyQualificationID", SqlDbType.Int, 4),
				new SqlParameter("@TeachingSubject", SqlDbType.NVarChar, 200),
				new SqlParameter("@SubjectHeader", SqlDbType.VarChar, 20),
				new SqlParameter("@EliteTeacher", SqlDbType.VarChar, 20),
				new SqlParameter("@GPNCTeacher", SqlDbType.Bit, 1),
				new SqlParameter("@MBZZTeacher", SqlDbType.Bit, 1),
				new SqlParameter("@TGTeacher", SqlDbType.Bit, 1),
				new SqlParameter("@IsEnabledEdit", SqlDbType.Bit, 1),
				new SqlParameter("@LastGraduateSchool", SqlDbType.NVarChar, 20),
				new SqlParameter("@LastGraduateTime", SqlDbType.DateTime),
				new SqlParameter("@LastMajorName", SqlDbType.NVarChar, 20),
				new SqlParameter("@ZGZType", SqlDbType.NVarChar, 255),
				new SqlParameter("@FirstDegreeID", SqlDbType.Int, 4),
				new SqlParameter("@UserStatus", SqlDbType.Int, 4),
				new SqlParameter("@StatusTime", SqlDbType.DateTime)
			};
			array[0].Value = model.HistoryID;
			array[1].Value = model.UpdateType;
			array[2].Value = model.UpdateTime;
			array[3].Value = model.UpdateOver;
			array[4].Value = model.UserID;
			array[5].Value = model.UserNo;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.TName;
			array[8].Value = model.CengYongMing;
			array[9].Value = model.NameQuanPin;
			array[10].Value = model.Sex;
			array[11].Value = model.Birthday;
			array[12].Value = model.NationalID;
			array[13].Value = model.PoliticalID;
			array[14].Value = model.NativeID;
			array[15].Value = model.UserPhoto;
			array[16].Value = model.IdCard;
			array[17].Value = model.Telephone;
			array[18].Value = model.Email;
			array[19].Value = model.WorkingTime;
			array[20].Value = model.QualificationID;
			array[21].Value = model.GraduateSchool;
			array[22].Value = model.GraduateTime;
			array[23].Value = model.MajorName;
			array[24].Value = model.OtherQualificationID;
			array[25].Value = model.OtherQualificationGetWay;
			array[26].Value = model.DegreeID;
			array[27].Value = model.UserTypeID;
			array[28].Value = model.UserTypeName;
			array[29].Value = model.AsCurrentJobTime;
			array[30].Value = model.IsGetHeadmasterZGZ;
			array[31].Value = model.GetHeadmasterZGZTime;
			array[32].Value = model.HeadmasterCultivateCollege;
			array[33].Value = model.IsGetHeadmasterAdvanceCultivateHGZ;
			array[34].Value = model.GetHeadmasterAdvanceCultivateHGZTime;
			array[35].Value = model.HeadmasterAdvanceCultivateCollege;
			array[36].Value = model.IsPassSchool;
			array[37].Value = model.SchoolPassBy;
			array[38].Value = model.SchoolPassTime;
			array[39].Value = model.SchoolPassComments;
			array[40].Value = model.IsPassCounty;
			array[41].Value = model.CountyPassBy;
			array[42].Value = model.CountyPassTime;
			array[43].Value = model.CountyPassComments;
			array[44].Value = model.IsPassCity;
			array[45].Value = model.CitylPassTime;
			array[46].Value = model.CityPassBy;
			array[47].Value = model.CityPassComments;
			array[48].Value = model.IsPassProvince;
			array[49].Value = model.ProvincePassBy;
			array[50].Value = model.ProvincePassTime;
			array[51].Value = model.ProvincePassComments;
			array[52].Value = model.IsDelete;
			array[53].Value = model.LastEditBy;
			array[54].Value = model.LastEditDate;
			array[55].Value = model.UserPwd;
			array[56].Value = model.MobilePhone;
			array[57].Value = model.StudyDegreeID;
			array[58].Value = model.StudyQualificationID;
			array[59].Value = model.TeachingSubject;
			array[60].Value = model.SubjectHeader;
			array[61].Value = model.EliteTeacher;
			array[62].Value = model.GPNCTeacher;
			array[63].Value = model.MBZZTeacher;
			array[64].Value = model.TGTeacher;
			array[65].Value = model.IsEnabledEdit;
			array[66].Value = model.LastGraduateSchool;
			array[67].Value = model.LastGraduateTime;
			array[68].Value = model.LastMajorName;
			array[69].Value = model.ZGZType;
			array[70].Value = model.FirstDegreeID;
			array[71].Value = model.UserStatus;
			array[72].Value = model.StatusTime;
			DbHelperSQL.RunProcedure("UserInfos_History_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0003BF14 File Offset: 0x0003AF14
		public bool Delete(Guid HistoryID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HistoryID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = HistoryID;
			DbHelperSQL.RunProcedure("UserInfos_History_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0003BF74 File Offset: 0x0003AF74
		public bool DeleteList(string HistoryIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserInfos_History ");
			stringBuilder.Append(" where HistoryID in (" + HistoryIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0003BFD0 File Offset: 0x0003AFD0
		public UserInfos_History GetModelByUserId(Guid UserID, bool UpdateOver)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UpdateOver", SqlDbType.Bit, 1)
			};
			array[0].Value = UserID;
			array[1].Value = UpdateOver;
			UserInfos_History userInfos_History = new UserInfos_History();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_History_GetModelByUserId", array, "ds", null);
			UserInfos_History result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["HistoryID"].ToString() != "")
				{
					userInfos_History.HistoryID = new Guid(dataSet.Tables[0].Rows[0]["HistoryID"].ToString());
				}
				userInfos_History.UpdateType = dataSet.Tables[0].Rows[0]["UpdateType"].ToString();
				if (dataSet.Tables[0].Rows[0]["UpdateTime"].ToString() != "")
				{
					userInfos_History.UpdateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["UpdateTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["UpdateOver"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["UpdateOver"].ToString() == "1" || dataSet.Tables[0].Rows[0]["UpdateOver"].ToString().ToLower() == "true")
					{
						userInfos_History.UpdateOver = new bool?(true);
					}
					else
					{
						userInfos_History.UpdateOver = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					userInfos_History.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				userInfos_History.UserNo = dataSet.Tables[0].Rows[0]["UserNo"].ToString();
				userInfos_History.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				userInfos_History.TName = dataSet.Tables[0].Rows[0]["TName"].ToString();
				userInfos_History.CengYongMing = dataSet.Tables[0].Rows[0]["CengYongMing"].ToString();
				userInfos_History.NameQuanPin = dataSet.Tables[0].Rows[0]["NameQuanPin"].ToString();
				userInfos_History.Sex = dataSet.Tables[0].Rows[0]["Sex"].ToString();
				userInfos_History.Birthday = dataSet.Tables[0].Rows[0]["Birthday"].ToString();
				if (dataSet.Tables[0].Rows[0]["NationalID"].ToString() != "")
				{
					userInfos_History.NationalID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["NationalID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["PoliticalID"].ToString() != "")
				{
					userInfos_History.PoliticalID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["PoliticalID"].ToString()));
				}
				userInfos_History.NativeID = dataSet.Tables[0].Rows[0]["NativeID"].ToString();
				userInfos_History.UserPhoto = dataSet.Tables[0].Rows[0]["UserPhoto"].ToString();
				userInfos_History.IdCard = dataSet.Tables[0].Rows[0]["IdCard"].ToString();
				userInfos_History.Telephone = dataSet.Tables[0].Rows[0]["Telephone"].ToString();
				userInfos_History.Email = dataSet.Tables[0].Rows[0]["Email"].ToString();
				if (dataSet.Tables[0].Rows[0]["WorkingTime"].ToString() != "")
				{
					userInfos_History.WorkingTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["WorkingTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["QualificationID"].ToString() != "")
				{
					userInfos_History.QualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["QualificationID"].ToString()));
				}
				userInfos_History.GraduateSchool = dataSet.Tables[0].Rows[0]["GraduateSchool"].ToString();
				if (dataSet.Tables[0].Rows[0]["GraduateTime"].ToString() != "")
				{
					userInfos_History.GraduateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GraduateTime"].ToString()));
				}
				userInfos_History.MajorName = dataSet.Tables[0].Rows[0]["MajorName"].ToString();
				if (dataSet.Tables[0].Rows[0]["OtherQualificationID"].ToString() != "")
				{
					userInfos_History.OtherQualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OtherQualificationID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["OtherQualificationGetWay"].ToString() != "")
				{
					userInfos_History.OtherQualificationGetWay = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OtherQualificationGetWay"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["DegreeID"].ToString() != "")
				{
					userInfos_History.DegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["DegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["UserTypeID"].ToString() != "")
				{
					userInfos_History.UserTypeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["UserTypeID"].ToString()));
				}
				userInfos_History.UserTypeName = dataSet.Tables[0].Rows[0]["UserTypeName"].ToString();
				if (dataSet.Tables[0].Rows[0]["AsCurrentJobTime"].ToString() != "")
				{
					userInfos_History.AsCurrentJobTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["AsCurrentJobTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString().ToLower() == "true")
					{
						userInfos_History.IsGetHeadmasterZGZ = new bool?(true);
					}
					else
					{
						userInfos_History.IsGetHeadmasterZGZ = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["GetHeadmasterZGZTime"].ToString() != "")
				{
					userInfos_History.GetHeadmasterZGZTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GetHeadmasterZGZTime"].ToString()));
				}
				userInfos_History.HeadmasterCultivateCollege = dataSet.Tables[0].Rows[0]["HeadmasterCultivateCollege"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString().ToLower() == "true")
					{
						userInfos_History.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(true);
					}
					else
					{
						userInfos_History.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["GetHeadmasterAdvanceCultivateHGZTime"].ToString() != "")
				{
					userInfos_History.GetHeadmasterAdvanceCultivateHGZTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GetHeadmasterAdvanceCultivateHGZTime"].ToString()));
				}
				userInfos_History.HeadmasterAdvanceCultivateCollege = dataSet.Tables[0].Rows[0]["HeadmasterAdvanceCultivateCollege"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString().ToLower() == "true")
					{
						userInfos_History.IsPassSchool = new bool?(true);
					}
					else
					{
						userInfos_History.IsPassSchool = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString() != "")
				{
					userInfos_History.SchoolPassBy = new Guid(dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString() != "")
				{
					userInfos_History.SchoolPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString()));
				}
				userInfos_History.SchoolPassComments = dataSet.Tables[0].Rows[0]["SchoolPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString().ToLower() == "true")
					{
						userInfos_History.IsPassCounty = new bool?(true);
					}
					else
					{
						userInfos_History.IsPassCounty = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString() != "")
				{
					userInfos_History.CountyPassBy = new Guid(dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString() != "")
				{
					userInfos_History.CountyPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString()));
				}
				userInfos_History.CountyPassComments = dataSet.Tables[0].Rows[0]["CountyPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassCity"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCity"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCity"].ToString().ToLower() == "true")
					{
						userInfos_History.IsPassCity = new bool?(true);
					}
					else
					{
						userInfos_History.IsPassCity = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString() != "")
				{
					userInfos_History.CitylPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CityPassBy"].ToString() != "")
				{
					userInfos_History.CityPassBy = new Guid(dataSet.Tables[0].Rows[0]["CityPassBy"].ToString());
				}
				userInfos_History.CityPassComments = dataSet.Tables[0].Rows[0]["CityPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString().ToLower() == "true")
					{
						userInfos_History.IsPassProvince = new bool?(true);
					}
					else
					{
						userInfos_History.IsPassProvince = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString() != "")
				{
					userInfos_History.ProvincePassBy = new Guid(dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString() != "")
				{
					userInfos_History.ProvincePassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString()));
				}
				userInfos_History.ProvincePassComments = dataSet.Tables[0].Rows[0]["ProvincePassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						userInfos_History.IsDelete = new bool?(true);
					}
					else
					{
						userInfos_History.IsDelete = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastEditBy"].ToString() != "")
				{
					userInfos_History.LastEditBy = new Guid(dataSet.Tables[0].Rows[0]["LastEditBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastEditDate"].ToString() != "")
				{
					userInfos_History.LastEditDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["LastEditDate"].ToString()));
				}
				userInfos_History.UserPwd = dataSet.Tables[0].Rows[0]["UserPwd"].ToString();
				userInfos_History.MobilePhone = dataSet.Tables[0].Rows[0]["MobilePhone"].ToString();
				if (dataSet.Tables[0].Rows[0]["StudyDegreeID"].ToString() != "")
				{
					userInfos_History.StudyDegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StudyDegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StudyQualificationID"].ToString() != "")
				{
					userInfos_History.StudyQualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StudyQualificationID"].ToString()));
				}
				userInfos_History.TeachingSubject = dataSet.Tables[0].Rows[0]["TeachingSubject"].ToString();
				userInfos_History.SubjectHeader = dataSet.Tables[0].Rows[0]["SubjectHeader"].ToString();
				userInfos_History.EliteTeacher = dataSet.Tables[0].Rows[0]["EliteTeacher"].ToString();
				if (dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString().ToLower() == "true")
					{
						userInfos_History.GPNCTeacher = new bool?(true);
					}
					else
					{
						userInfos_History.GPNCTeacher = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString().ToLower() == "true")
					{
						userInfos_History.MBZZTeacher = new bool?(true);
					}
					else
					{
						userInfos_History.MBZZTeacher = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["TGTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["TGTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["TGTeacher"].ToString().ToLower() == "true")
					{
						userInfos_History.TGTeacher = new bool?(true);
					}
					else
					{
						userInfos_History.TGTeacher = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString().ToLower() == "true")
					{
						userInfos_History.IsEnabledEdit = new bool?(true);
					}
					else
					{
						userInfos_History.IsEnabledEdit = new bool?(false);
					}
				}
				userInfos_History.LastGraduateSchool = dataSet.Tables[0].Rows[0]["LastGraduateSchool"].ToString();
				if (dataSet.Tables[0].Rows[0]["LastGraduateTime"].ToString() != "")
				{
					userInfos_History.LastGraduateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["LastGraduateTime"].ToString()));
				}
				userInfos_History.LastMajorName = dataSet.Tables[0].Rows[0]["LastMajorName"].ToString();
				userInfos_History.ZGZType = dataSet.Tables[0].Rows[0]["ZGZType"].ToString();
				if (dataSet.Tables[0].Rows[0]["FirstDegreeID"].ToString() != "")
				{
					userInfos_History.FirstDegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FirstDegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["UserStatus"].ToString() != "")
				{
					userInfos_History.UserStatus = new int?(int.Parse(dataSet.Tables[0].Rows[0]["UserStatus"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatusTime"].ToString() != "")
				{
					userInfos_History.StatusTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["StatusTime"].ToString()));
				}
				result = userInfos_History;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0003DD3C File Offset: 0x0003CD3C
		public UserInfos_History GetModel(Guid HistoryID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HistoryID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = HistoryID;
			UserInfos_History userInfos_History = new UserInfos_History();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_History_GetModel", array, "ds", null);
			UserInfos_History result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["HistoryID"].ToString() != "")
				{
					userInfos_History.HistoryID = new Guid(dataSet.Tables[0].Rows[0]["HistoryID"].ToString());
				}
				userInfos_History.UpdateType = dataSet.Tables[0].Rows[0]["UpdateType"].ToString();
				if (dataSet.Tables[0].Rows[0]["UpdateTime"].ToString() != "")
				{
					userInfos_History.UpdateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["UpdateTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["UpdateOver"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["UpdateOver"].ToString() == "1" || dataSet.Tables[0].Rows[0]["UpdateOver"].ToString().ToLower() == "true")
					{
						userInfos_History.UpdateOver = new bool?(true);
					}
					else
					{
						userInfos_History.UpdateOver = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					userInfos_History.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				userInfos_History.UserNo = dataSet.Tables[0].Rows[0]["UserNo"].ToString();
				userInfos_History.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				userInfos_History.TName = dataSet.Tables[0].Rows[0]["TName"].ToString();
				userInfos_History.CengYongMing = dataSet.Tables[0].Rows[0]["CengYongMing"].ToString();
				userInfos_History.NameQuanPin = dataSet.Tables[0].Rows[0]["NameQuanPin"].ToString();
				userInfos_History.Sex = dataSet.Tables[0].Rows[0]["Sex"].ToString();
				userInfos_History.Birthday = dataSet.Tables[0].Rows[0]["Birthday"].ToString();
				if (dataSet.Tables[0].Rows[0]["NationalID"].ToString() != "")
				{
					userInfos_History.NationalID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["NationalID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["PoliticalID"].ToString() != "")
				{
					userInfos_History.PoliticalID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["PoliticalID"].ToString()));
				}
				userInfos_History.NativeID = dataSet.Tables[0].Rows[0]["NativeID"].ToString();
				userInfos_History.UserPhoto = dataSet.Tables[0].Rows[0]["UserPhoto"].ToString();
				userInfos_History.IdCard = dataSet.Tables[0].Rows[0]["IdCard"].ToString();
				userInfos_History.Telephone = dataSet.Tables[0].Rows[0]["Telephone"].ToString();
				userInfos_History.Email = dataSet.Tables[0].Rows[0]["Email"].ToString();
				if (dataSet.Tables[0].Rows[0]["WorkingTime"].ToString() != "")
				{
					userInfos_History.WorkingTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["WorkingTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["QualificationID"].ToString() != "")
				{
					userInfos_History.QualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["QualificationID"].ToString()));
				}
				userInfos_History.GraduateSchool = dataSet.Tables[0].Rows[0]["GraduateSchool"].ToString();
				if (dataSet.Tables[0].Rows[0]["GraduateTime"].ToString() != "")
				{
					userInfos_History.GraduateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GraduateTime"].ToString()));
				}
				userInfos_History.MajorName = dataSet.Tables[0].Rows[0]["MajorName"].ToString();
				if (dataSet.Tables[0].Rows[0]["OtherQualificationID"].ToString() != "")
				{
					userInfos_History.OtherQualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OtherQualificationID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["OtherQualificationGetWay"].ToString() != "")
				{
					userInfos_History.OtherQualificationGetWay = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OtherQualificationGetWay"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["DegreeID"].ToString() != "")
				{
					userInfos_History.DegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["DegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["UserTypeID"].ToString() != "")
				{
					userInfos_History.UserTypeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["UserTypeID"].ToString()));
				}
				userInfos_History.UserTypeName = dataSet.Tables[0].Rows[0]["UserTypeName"].ToString();
				if (dataSet.Tables[0].Rows[0]["AsCurrentJobTime"].ToString() != "")
				{
					userInfos_History.AsCurrentJobTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["AsCurrentJobTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString().ToLower() == "true")
					{
						userInfos_History.IsGetHeadmasterZGZ = new bool?(true);
					}
					else
					{
						userInfos_History.IsGetHeadmasterZGZ = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["GetHeadmasterZGZTime"].ToString() != "")
				{
					userInfos_History.GetHeadmasterZGZTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GetHeadmasterZGZTime"].ToString()));
				}
				userInfos_History.HeadmasterCultivateCollege = dataSet.Tables[0].Rows[0]["HeadmasterCultivateCollege"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString().ToLower() == "true")
					{
						userInfos_History.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(true);
					}
					else
					{
						userInfos_History.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["GetHeadmasterAdvanceCultivateHGZTime"].ToString() != "")
				{
					userInfos_History.GetHeadmasterAdvanceCultivateHGZTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GetHeadmasterAdvanceCultivateHGZTime"].ToString()));
				}
				userInfos_History.HeadmasterAdvanceCultivateCollege = dataSet.Tables[0].Rows[0]["HeadmasterAdvanceCultivateCollege"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString().ToLower() == "true")
					{
						userInfos_History.IsPassSchool = new bool?(true);
					}
					else
					{
						userInfos_History.IsPassSchool = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString() != "")
				{
					userInfos_History.SchoolPassBy = new Guid(dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString() != "")
				{
					userInfos_History.SchoolPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString()));
				}
				userInfos_History.SchoolPassComments = dataSet.Tables[0].Rows[0]["SchoolPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString().ToLower() == "true")
					{
						userInfos_History.IsPassCounty = new bool?(true);
					}
					else
					{
						userInfos_History.IsPassCounty = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString() != "")
				{
					userInfos_History.CountyPassBy = new Guid(dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString() != "")
				{
					userInfos_History.CountyPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString()));
				}
				userInfos_History.CountyPassComments = dataSet.Tables[0].Rows[0]["CountyPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassCity"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCity"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCity"].ToString().ToLower() == "true")
					{
						userInfos_History.IsPassCity = new bool?(true);
					}
					else
					{
						userInfos_History.IsPassCity = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString() != "")
				{
					userInfos_History.CitylPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CityPassBy"].ToString() != "")
				{
					userInfos_History.CityPassBy = new Guid(dataSet.Tables[0].Rows[0]["CityPassBy"].ToString());
				}
				userInfos_History.CityPassComments = dataSet.Tables[0].Rows[0]["CityPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString().ToLower() == "true")
					{
						userInfos_History.IsPassProvince = new bool?(true);
					}
					else
					{
						userInfos_History.IsPassProvince = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString() != "")
				{
					userInfos_History.ProvincePassBy = new Guid(dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString() != "")
				{
					userInfos_History.ProvincePassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString()));
				}
				userInfos_History.ProvincePassComments = dataSet.Tables[0].Rows[0]["ProvincePassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						userInfos_History.IsDelete = new bool?(true);
					}
					else
					{
						userInfos_History.IsDelete = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastEditBy"].ToString() != "")
				{
					userInfos_History.LastEditBy = new Guid(dataSet.Tables[0].Rows[0]["LastEditBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastEditDate"].ToString() != "")
				{
					userInfos_History.LastEditDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["LastEditDate"].ToString()));
				}
				userInfos_History.UserPwd = dataSet.Tables[0].Rows[0]["UserPwd"].ToString();
				userInfos_History.MobilePhone = dataSet.Tables[0].Rows[0]["MobilePhone"].ToString();
				if (dataSet.Tables[0].Rows[0]["StudyDegreeID"].ToString() != "")
				{
					userInfos_History.StudyDegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StudyDegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StudyQualificationID"].ToString() != "")
				{
					userInfos_History.StudyQualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StudyQualificationID"].ToString()));
				}
				userInfos_History.TeachingSubject = dataSet.Tables[0].Rows[0]["TeachingSubject"].ToString();
				userInfos_History.SubjectHeader = dataSet.Tables[0].Rows[0]["SubjectHeader"].ToString();
				userInfos_History.EliteTeacher = dataSet.Tables[0].Rows[0]["EliteTeacher"].ToString();
				if (dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString().ToLower() == "true")
					{
						userInfos_History.GPNCTeacher = new bool?(true);
					}
					else
					{
						userInfos_History.GPNCTeacher = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString().ToLower() == "true")
					{
						userInfos_History.MBZZTeacher = new bool?(true);
					}
					else
					{
						userInfos_History.MBZZTeacher = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["TGTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["TGTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["TGTeacher"].ToString().ToLower() == "true")
					{
						userInfos_History.TGTeacher = new bool?(true);
					}
					else
					{
						userInfos_History.TGTeacher = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString().ToLower() == "true")
					{
						userInfos_History.IsEnabledEdit = new bool?(true);
					}
					else
					{
						userInfos_History.IsEnabledEdit = new bool?(false);
					}
				}
				userInfos_History.LastGraduateSchool = dataSet.Tables[0].Rows[0]["LastGraduateSchool"].ToString();
				if (dataSet.Tables[0].Rows[0]["LastGraduateTime"].ToString() != "")
				{
					userInfos_History.LastGraduateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["LastGraduateTime"].ToString()));
				}
				userInfos_History.LastMajorName = dataSet.Tables[0].Rows[0]["LastMajorName"].ToString();
				userInfos_History.ZGZType = dataSet.Tables[0].Rows[0]["ZGZType"].ToString();
				if (dataSet.Tables[0].Rows[0]["FirstDegreeID"].ToString() != "")
				{
					userInfos_History.FirstDegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FirstDegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["UserStatus"].ToString() != "")
				{
					userInfos_History.UserStatus = new int?(int.Parse(dataSet.Tables[0].Rows[0]["UserStatus"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatusTime"].ToString() != "")
				{
					userInfos_History.StatusTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["StatusTime"].ToString()));
				}
				result = userInfos_History;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0003FA88 File Offset: 0x0003EA88
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select HistoryID,UpdateType,UpdateTime,UpdateOver,UserID,UserNo,ColumnPath,TName,CengYongMing,NameQuanPin,Sex,Birthday,NationalID,PoliticalID,NativeID,UserPhoto,IdCard,Telephone,Email,WorkingTime,QualificationID,GraduateSchool,GraduateTime,MajorName,OtherQualificationID,OtherQualificationGetWay,DegreeID,UserTypeID,UserTypeName,AsCurrentJobTime,IsGetHeadmasterZGZ,GetHeadmasterZGZTime,HeadmasterCultivateCollege,IsGetHeadmasterAdvanceCultivateHGZ,GetHeadmasterAdvanceCultivateHGZTime,HeadmasterAdvanceCultivateCollege,IsPassSchool,SchoolPassBy,SchoolPassTime,SchoolPassComments,IsPassCounty,CountyPassBy,CountyPassTime,CountyPassComments,IsPassCity,CitylPassTime,CityPassBy,CityPassComments,IsPassProvince,ProvincePassBy,ProvincePassTime,ProvincePassComments,IsDelete,LastEditBy,LastEditDate,UserPwd,MobilePhone,StudyDegreeID,StudyQualificationID,TeachingSubject,SubjectHeader,EliteTeacher,GPNCTeacher,MBZZTeacher,TGTeacher,IsEnabledEdit,LastGraduateSchool,LastGraduateTime,LastMajorName,ZGZType,FirstDegreeID,UserStatus,StatusTime ");
			stringBuilder.Append(" FROM UserInfos_History ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0003FAF0 File Offset: 0x0003EAF0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" HistoryID,UpdateType,UpdateTime,UpdateOver,UserID,UserNo,ColumnPath,TName,CengYongMing,NameQuanPin,Sex,Birthday,NationalID,PoliticalID,NativeID,UserPhoto,IdCard,Telephone,Email,WorkingTime,QualificationID,GraduateSchool,GraduateTime,MajorName,OtherQualificationID,OtherQualificationGetWay,DegreeID,UserTypeID,UserTypeName,AsCurrentJobTime,IsGetHeadmasterZGZ,GetHeadmasterZGZTime,HeadmasterCultivateCollege,IsGetHeadmasterAdvanceCultivateHGZ,GetHeadmasterAdvanceCultivateHGZTime,HeadmasterAdvanceCultivateCollege,IsPassSchool,SchoolPassBy,SchoolPassTime,SchoolPassComments,IsPassCounty,CountyPassBy,CountyPassTime,CountyPassComments,IsPassCity,CitylPassTime,CityPassBy,CityPassComments,IsPassProvince,ProvincePassBy,ProvincePassTime,ProvincePassComments,IsDelete,LastEditBy,LastEditDate,UserPwd,MobilePhone,StudyDegreeID,StudyQualificationID,TeachingSubject,SubjectHeader,EliteTeacher,GPNCTeacher,MBZZTeacher,TGTeacher,IsEnabledEdit,LastGraduateSchool,LastGraduateTime,LastMajorName,ZGZType,FirstDegreeID,UserStatus,StatusTime ");
			stringBuilder.Append(" FROM UserInfos_History ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
