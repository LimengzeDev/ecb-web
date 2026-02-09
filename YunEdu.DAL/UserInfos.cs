using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200003D RID: 61
	public class UserInfos
	{
		// Token: 0x06000300 RID: 768 RVA: 0x000459FC File Offset: 0x000449FC
		public bool Exists(Guid UserInfoID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserInfoID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserInfoID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UserInfos_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00045A60 File Offset: 0x00044A60
		public void Add(UserInfos model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserInfoID", SqlDbType.UniqueIdentifier, 16),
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
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@NewCardId", SqlDbType.VarChar, 20),
				new SqlParameter("@IsMinBan", SqlDbType.Bit, 1),
				new SqlParameter("@IsDeleted", SqlDbType.Bit, 1),
				new SqlParameter("@UserQQ", SqlDbType.VarChar, 20),
				new SqlParameter("@UserStatus", SqlDbType.Int, 4),
				new SqlParameter("@isOrg", SqlDbType.NVarChar, 2)
			};
			array[0].Value = model.UserInfoID;
			array[1].Value = model.UserID;
			array[2].Value = model.UserNo;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.TName;
			array[5].Value = model.CengYongMing;
			array[6].Value = model.NameQuanPin;
			array[7].Value = model.Sex;
			array[8].Value = model.Birthday;
			array[9].Value = model.NationalID;
			array[10].Value = model.PoliticalID;
			array[11].Value = model.NativeID;
			array[12].Value = model.UserPhoto;
			array[13].Value = model.IdCard;
			array[14].Value = model.Telephone;
			array[15].Value = model.Email;
			array[16].Value = model.WorkingTime;
			array[17].Value = model.QualificationID;
			array[18].Value = model.GraduateSchool;
			array[19].Value = model.GraduateTime;
			array[20].Value = model.MajorName;
			array[21].Value = model.OtherQualificationID;
			array[22].Value = model.OtherQualificationGetWay;
			array[23].Value = model.DegreeID;
			array[24].Value = model.UserTypeID;
			array[25].Value = model.UserTypeName;
			array[26].Value = model.AsCurrentJobTime;
			array[27].Value = model.IsGetHeadmasterZGZ;
			array[28].Value = model.GetHeadmasterZGZTime;
			array[29].Value = model.HeadmasterCultivateCollege;
			array[30].Value = model.IsGetHeadmasterAdvanceCultivateHGZ;
			array[31].Value = model.GetHeadmasterAdvanceCultivateHGZTime;
			array[32].Value = model.HeadmasterAdvanceCultivateCollege;
			array[33].Value = model.IsPassSchool;
			array[34].Value = model.SchoolPassBy;
			array[35].Value = model.SchoolPassTime;
			array[36].Value = model.SchoolPassComments;
			array[37].Value = model.IsPassCounty;
			array[38].Value = model.CountyPassBy;
			array[39].Value = model.CountyPassTime;
			array[40].Value = model.CountyPassComments;
			array[41].Value = model.IsPassCity;
			array[42].Value = model.CitylPassTime;
			array[43].Value = model.CityPassBy;
			array[44].Value = model.CityPassComments;
			array[45].Value = model.IsPassProvince;
			array[46].Value = model.ProvincePassBy;
			array[47].Value = model.ProvincePassTime;
			array[48].Value = model.ProvincePassComments;
			array[49].Value = model.IsDelete;
			array[50].Value = model.LastEditBy;
			array[51].Value = model.LastEditDate;
			array[52].Value = model.UserPwd;
			array[53].Value = model.MobilePhone;
			array[54].Value = model.StudyDegreeID;
			array[55].Value = model.StudyQualificationID;
			array[56].Value = model.TeachingSubject;
			array[57].Value = model.SubjectHeader;
			array[58].Value = model.EliteTeacher;
			array[59].Value = model.GPNCTeacher;
			array[60].Value = model.MBZZTeacher;
			array[61].Value = model.TGTeacher;
			array[62].Value = model.IsEnabledEdit;
			array[63].Value = model.LastGraduateSchool;
			array[64].Value = model.LastGraduateTime;
			array[65].Value = model.LastMajorName;
			array[66].Value = model.ZGZType;
			array[67].Value = model.FirstDegreeID;
			array[68].Value = model.ColumnId;
			array[69].Value = model.NewCardId;
			array[70].Value = model.IsMinBan;
			array[71].Value = model.IsDeleted;
			array[72].Value = model.UserQQ;
			array[73].Value = model.UserStatus;
			array[74].Value = model.isOrg;
			int num;
			DbHelperSQL.RunProcedure("UserInfos_ADD", array, out num, null);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00046508 File Offset: 0x00045508
		public bool UpdateUnique(UserInfos model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserInfoID", SqlDbType.UniqueIdentifier, 16),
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
				new SqlParameter("@ZGZType", SqlDbType.VarChar, 255),
				new SqlParameter("@FirstDegreeID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@NewCardId", SqlDbType.VarChar, 20),
				new SqlParameter("@IsMinBan", SqlDbType.Bit, 1),
				new SqlParameter("@IsDeleted", SqlDbType.Bit, 1),
				new SqlParameter("@UserQQ", SqlDbType.VarChar, 20),
				new SqlParameter("@UserStatus", SqlDbType.Int, 4),
				new SqlParameter("@StatusTime", SqlDbType.DateTime),
				new SqlParameter("@isOrg", SqlDbType.NVarChar, 2)
			};
			array[0].Value = model.UserInfoID;
			array[1].Value = model.UserID;
			array[2].Value = model.UserNo;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.TName;
			array[5].Value = model.CengYongMing;
			array[6].Value = model.NameQuanPin;
			array[7].Value = model.Sex;
			array[8].Value = model.Birthday;
			array[9].Value = model.NationalID;
			array[10].Value = model.PoliticalID;
			array[11].Value = model.NativeID;
			array[12].Value = model.UserPhoto;
			array[13].Value = model.IdCard;
			array[14].Value = model.Telephone;
			array[15].Value = model.Email;
			array[16].Value = model.WorkingTime;
			array[17].Value = model.QualificationID;
			array[18].Value = model.GraduateSchool;
			array[19].Value = model.GraduateTime;
			array[20].Value = model.MajorName;
			array[21].Value = model.OtherQualificationID;
			array[22].Value = model.OtherQualificationGetWay;
			array[23].Value = model.DegreeID;
			array[24].Value = model.UserTypeID;
			array[25].Value = model.UserTypeName;
			array[26].Value = model.AsCurrentJobTime;
			array[27].Value = model.IsGetHeadmasterZGZ;
			array[28].Value = model.GetHeadmasterZGZTime;
			array[29].Value = model.HeadmasterCultivateCollege;
			array[30].Value = model.IsGetHeadmasterAdvanceCultivateHGZ;
			array[31].Value = model.GetHeadmasterAdvanceCultivateHGZTime;
			array[32].Value = model.HeadmasterAdvanceCultivateCollege;
			array[33].Value = model.IsPassSchool;
			array[34].Value = model.SchoolPassBy;
			array[35].Value = model.SchoolPassTime;
			array[36].Value = model.SchoolPassComments;
			array[37].Value = model.IsPassCounty;
			array[38].Value = model.CountyPassBy;
			array[39].Value = model.CountyPassTime;
			array[40].Value = model.CountyPassComments;
			array[41].Value = model.IsPassCity;
			array[42].Value = model.CitylPassTime;
			array[43].Value = model.CityPassBy;
			array[44].Value = model.CityPassComments;
			array[45].Value = model.IsPassProvince;
			array[46].Value = model.ProvincePassBy;
			array[47].Value = model.ProvincePassTime;
			array[48].Value = model.ProvincePassComments;
			array[49].Value = model.IsDelete;
			array[50].Value = model.LastEditBy;
			array[51].Value = model.LastEditDate;
			array[52].Value = model.UserPwd;
			array[53].Value = model.MobilePhone;
			array[54].Value = model.StudyDegreeID;
			array[55].Value = model.StudyQualificationID;
			array[56].Value = model.TeachingSubject;
			array[57].Value = model.SubjectHeader;
			array[58].Value = model.EliteTeacher;
			array[59].Value = model.GPNCTeacher;
			array[60].Value = model.MBZZTeacher;
			array[61].Value = model.TGTeacher;
			array[62].Value = model.IsEnabledEdit;
			array[63].Value = model.LastGraduateSchool;
			array[64].Value = model.LastGraduateTime;
			array[65].Value = model.LastMajorName;
			array[66].Value = model.ZGZType;
			array[67].Value = model.FirstDegreeID;
			array[68].Value = model.ColumnId;
			array[69].Value = model.NewCardId;
			array[70].Value = model.IsMinBan;
			array[71].Value = model.IsDeleted;
			array[72].Value = model.UserQQ;
			array[73].Value = model.UserStatus;
			array[74].Value = model.StatusTime;
			array[75].Value = model.isOrg;
			DbHelperSQL.RunProcedure("UserInfos_UpdateUnique", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00046FF0 File Offset: 0x00045FF0
		public bool Update(UserInfos model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserInfoID", SqlDbType.UniqueIdentifier, 16),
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
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@NewCardId", SqlDbType.VarChar, 20),
				new SqlParameter("@IsMinBan", SqlDbType.Bit, 1),
				new SqlParameter("@IsDeleted", SqlDbType.Bit, 1),
				new SqlParameter("@UserQQ", SqlDbType.VarChar, 20),
				new SqlParameter("@UserStatus", SqlDbType.Int, 4),
				new SqlParameter("@StatusTime", SqlDbType.DateTime),
				new SqlParameter("@isOrg", SqlDbType.NVarChar, 2)
			};
			array[0].Value = model.UserInfoID;
			array[1].Value = model.UserID;
			array[2].Value = model.UserNo;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.TName;
			array[5].Value = model.CengYongMing;
			array[6].Value = model.NameQuanPin;
			array[7].Value = model.Sex;
			array[8].Value = model.Birthday;
			array[9].Value = model.NationalID;
			array[10].Value = model.PoliticalID;
			array[11].Value = model.NativeID;
			array[12].Value = model.UserPhoto;
			array[13].Value = model.IdCard;
			array[14].Value = model.Telephone;
			array[15].Value = model.Email;
			array[16].Value = model.WorkingTime;
			array[17].Value = model.QualificationID;
			array[18].Value = model.GraduateSchool;
			array[19].Value = model.GraduateTime;
			array[20].Value = model.MajorName;
			array[21].Value = model.OtherQualificationID;
			array[22].Value = model.OtherQualificationGetWay;
			array[23].Value = model.DegreeID;
			array[24].Value = model.UserTypeID;
			array[25].Value = model.UserTypeName;
			array[26].Value = model.AsCurrentJobTime;
			array[27].Value = model.IsGetHeadmasterZGZ;
			array[28].Value = model.GetHeadmasterZGZTime;
			array[29].Value = model.HeadmasterCultivateCollege;
			array[30].Value = model.IsGetHeadmasterAdvanceCultivateHGZ;
			array[31].Value = model.GetHeadmasterAdvanceCultivateHGZTime;
			array[32].Value = model.HeadmasterAdvanceCultivateCollege;
			array[33].Value = model.IsPassSchool;
			array[34].Value = model.SchoolPassBy;
			array[35].Value = model.SchoolPassTime;
			array[36].Value = model.SchoolPassComments;
			array[37].Value = model.IsPassCounty;
			array[38].Value = model.CountyPassBy;
			array[39].Value = model.CountyPassTime;
			array[40].Value = model.CountyPassComments;
			array[41].Value = model.IsPassCity;
			array[42].Value = model.CitylPassTime;
			array[43].Value = model.CityPassBy;
			array[44].Value = model.CityPassComments;
			array[45].Value = model.IsPassProvince;
			array[46].Value = model.ProvincePassBy;
			array[47].Value = model.ProvincePassTime;
			array[48].Value = model.ProvincePassComments;
			array[49].Value = model.IsDelete;
			array[50].Value = model.LastEditBy;
			array[51].Value = model.LastEditDate;
			array[52].Value = model.UserPwd;
			array[53].Value = model.MobilePhone;
			array[54].Value = model.StudyDegreeID;
			array[55].Value = model.StudyQualificationID;
			array[56].Value = model.TeachingSubject;
			array[57].Value = model.SubjectHeader;
			array[58].Value = model.EliteTeacher;
			array[59].Value = model.GPNCTeacher;
			array[60].Value = model.MBZZTeacher;
			array[61].Value = model.TGTeacher;
			array[62].Value = model.IsEnabledEdit;
			array[63].Value = model.LastGraduateSchool;
			array[64].Value = model.LastGraduateTime;
			array[65].Value = model.LastMajorName;
			array[66].Value = model.ZGZType;
			array[67].Value = model.FirstDegreeID;
			array[68].Value = model.ColumnId;
			array[69].Value = model.NewCardId;
			array[70].Value = model.IsMinBan;
			array[71].Value = model.IsDeleted;
			array[72].Value = model.UserQQ;
			array[73].Value = model.UserStatus;
			array[74].Value = model.StatusTime;
			array[75].Value = model.isOrg;
			DbHelperSQL.RunProcedure("UserInfos_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00047AD8 File Offset: 0x00046AD8
		public bool Delete(Guid UserInfoID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserInfoID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserInfoID;
			DbHelperSQL.RunProcedure("UserInfos_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00047B38 File Offset: 0x00046B38
		public bool DeleteList(string UserInfoIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserInfos ");
			stringBuilder.Append(" where UserInfoID in (" + UserInfoIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00047B94 File Offset: 0x00046B94
		public UserInfos GetModelByIdCard(string IdCard)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@IdCard", SqlDbType.NVarChar, 100)
			};
			array[0].Value = IdCard;
			UserInfos userInfos = new UserInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_GetModelByIdCard", array, "ds", null);
			UserInfos result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["UserInfoID"].ToString() != "")
				{
					userInfos.UserInfoID = new Guid(dataSet.Tables[0].Rows[0]["UserInfoID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					userInfos.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				userInfos.UserNo = dataSet.Tables[0].Rows[0]["UserNo"].ToString();
				userInfos.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				userInfos.TName = dataSet.Tables[0].Rows[0]["TName"].ToString();
				userInfos.CengYongMing = dataSet.Tables[0].Rows[0]["CengYongMing"].ToString();
				userInfos.NameQuanPin = dataSet.Tables[0].Rows[0]["NameQuanPin"].ToString();
				userInfos.Sex = dataSet.Tables[0].Rows[0]["Sex"].ToString();
				userInfos.Birthday = dataSet.Tables[0].Rows[0]["Birthday"].ToString();
				if (dataSet.Tables[0].Rows[0]["NationalID"].ToString() != "")
				{
					userInfos.NationalID = int.Parse(dataSet.Tables[0].Rows[0]["NationalID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PoliticalID"].ToString() != "")
				{
					userInfos.PoliticalID = int.Parse(dataSet.Tables[0].Rows[0]["PoliticalID"].ToString());
				}
				userInfos.NativeID = dataSet.Tables[0].Rows[0]["NativeID"].ToString();
				userInfos.UserPhoto = dataSet.Tables[0].Rows[0]["UserPhoto"].ToString();
				userInfos.IdCard = dataSet.Tables[0].Rows[0]["IdCard"].ToString();
				userInfos.Telephone = dataSet.Tables[0].Rows[0]["Telephone"].ToString();
				userInfos.Email = dataSet.Tables[0].Rows[0]["Email"].ToString();
				if (dataSet.Tables[0].Rows[0]["WorkingTime"].ToString() != "")
				{
					userInfos.WorkingTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["WorkingTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["QualificationID"].ToString() != "")
				{
					userInfos.QualificationID = int.Parse(dataSet.Tables[0].Rows[0]["QualificationID"].ToString());
				}
				userInfos.GraduateSchool = dataSet.Tables[0].Rows[0]["GraduateSchool"].ToString();
				if (dataSet.Tables[0].Rows[0]["GraduateTime"].ToString() != "")
				{
					userInfos.GraduateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GraduateTime"].ToString()));
				}
				userInfos.MajorName = dataSet.Tables[0].Rows[0]["MajorName"].ToString();
				if (dataSet.Tables[0].Rows[0]["OtherQualificationID"].ToString() != "")
				{
					userInfos.OtherQualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OtherQualificationID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["OtherQualificationGetWay"].ToString() != "")
				{
					userInfos.OtherQualificationGetWay = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OtherQualificationGetWay"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["DegreeID"].ToString() != "")
				{
					userInfos.DegreeID = int.Parse(dataSet.Tables[0].Rows[0]["DegreeID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserTypeID"].ToString() != "")
				{
					userInfos.UserTypeID = int.Parse(dataSet.Tables[0].Rows[0]["UserTypeID"].ToString());
				}
				userInfos.UserTypeName = dataSet.Tables[0].Rows[0]["UserTypeName"].ToString();
				if (dataSet.Tables[0].Rows[0]["AsCurrentJobTime"].ToString() != "")
				{
					userInfos.AsCurrentJobTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["AsCurrentJobTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString().ToLower() == "true")
					{
						userInfos.IsGetHeadmasterZGZ = new bool?(true);
					}
					else
					{
						userInfos.IsGetHeadmasterZGZ = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["GetHeadmasterZGZTime"].ToString() != "")
				{
					userInfos.GetHeadmasterZGZTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GetHeadmasterZGZTime"].ToString()));
				}
				userInfos.HeadmasterCultivateCollege = dataSet.Tables[0].Rows[0]["HeadmasterCultivateCollege"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString().ToLower() == "true")
					{
						userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(true);
					}
					else
					{
						userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["GetHeadmasterAdvanceCultivateHGZTime"].ToString() != "")
				{
					userInfos.GetHeadmasterAdvanceCultivateHGZTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GetHeadmasterAdvanceCultivateHGZTime"].ToString()));
				}
				userInfos.HeadmasterAdvanceCultivateCollege = dataSet.Tables[0].Rows[0]["HeadmasterAdvanceCultivateCollege"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString().ToLower() == "true")
					{
						userInfos.IsPassSchool = true;
					}
					else
					{
						userInfos.IsPassSchool = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString() != "")
				{
					userInfos.SchoolPassBy = new Guid(dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString() != "")
				{
					userInfos.SchoolPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString()));
				}
				userInfos.SchoolPassComments = dataSet.Tables[0].Rows[0]["SchoolPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString().ToLower() == "true")
					{
						userInfos.IsPassCounty = true;
					}
					else
					{
						userInfos.IsPassCounty = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString() != "")
				{
					userInfos.CountyPassBy = new Guid(dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString() != "")
				{
					userInfos.CountyPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString()));
				}
				userInfos.CountyPassComments = dataSet.Tables[0].Rows[0]["CountyPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassCity"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCity"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCity"].ToString().ToLower() == "true")
					{
						userInfos.IsPassCity = true;
					}
					else
					{
						userInfos.IsPassCity = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString() != "")
				{
					userInfos.CitylPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CityPassBy"].ToString() != "")
				{
					userInfos.CityPassBy = new Guid(dataSet.Tables[0].Rows[0]["CityPassBy"].ToString());
				}
				userInfos.CityPassComments = dataSet.Tables[0].Rows[0]["CityPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString().ToLower() == "true")
					{
						userInfos.IsPassProvince = true;
					}
					else
					{
						userInfos.IsPassProvince = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString() != "")
				{
					userInfos.ProvincePassBy = new Guid(dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString() != "")
				{
					userInfos.ProvincePassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString()));
				}
				userInfos.ProvincePassComments = dataSet.Tables[0].Rows[0]["ProvincePassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						userInfos.IsDelete = true;
					}
					else
					{
						userInfos.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastEditBy"].ToString() != "")
				{
					userInfos.LastEditBy = new Guid(dataSet.Tables[0].Rows[0]["LastEditBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastEditDate"].ToString() != "")
				{
					userInfos.LastEditDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastEditDate"].ToString());
				}
				userInfos.UserPwd = dataSet.Tables[0].Rows[0]["UserPwd"].ToString();
				userInfos.MobilePhone = dataSet.Tables[0].Rows[0]["MobilePhone"].ToString();
				if (dataSet.Tables[0].Rows[0]["StudyDegreeID"].ToString() != "")
				{
					userInfos.StudyDegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StudyDegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StudyQualificationID"].ToString() != "")
				{
					userInfos.StudyQualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StudyQualificationID"].ToString()));
				}
				userInfos.TeachingSubject = dataSet.Tables[0].Rows[0]["TeachingSubject"].ToString();
				if (dataSet.Tables[0].Rows[0]["SubjectHeader"].ToString() != "")
				{
					userInfos.SubjectHeader = dataSet.Tables[0].Rows[0]["SubjectHeader"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["EliteTeacher"].ToString() != "")
				{
					userInfos.EliteTeacher = dataSet.Tables[0].Rows[0]["EliteTeacher"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString().ToLower() == "true")
					{
						userInfos.GPNCTeacher = true;
					}
					else
					{
						userInfos.GPNCTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString().ToLower() == "true")
					{
						userInfos.MBZZTeacher = true;
					}
					else
					{
						userInfos.MBZZTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["TGTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["TGTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["TGTeacher"].ToString().ToLower() == "true")
					{
						userInfos.TGTeacher = true;
					}
					else
					{
						userInfos.TGTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString().ToLower() == "true")
					{
						userInfos.IsEnabledEdit = new bool?(true);
					}
					else
					{
						userInfos.IsEnabledEdit = new bool?(false);
					}
				}
				userInfos.LastGraduateSchool = dataSet.Tables[0].Rows[0]["LastGraduateSchool"].ToString();
				if (dataSet.Tables[0].Rows[0]["LastGraduateTime"].ToString() != "")
				{
					userInfos.LastGraduateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["LastGraduateTime"].ToString()));
				}
				userInfos.LastMajorName = dataSet.Tables[0].Rows[0]["LastMajorName"].ToString();
				userInfos.ZGZType = dataSet.Tables[0].Rows[0]["ZGZType"].ToString();
				if (dataSet.Tables[0].Rows[0]["FirstDegreeID"].ToString() != "")
				{
					userInfos.FirstDegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FirstDegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					userInfos.ColumnId = int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString());
				}
				userInfos.NewCardId = dataSet.Tables[0].Rows[0]["NewCardId"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsMinBan"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsMinBan"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsMinBan"].ToString().ToLower() == "true")
					{
						userInfos.IsMinBan = true;
					}
					else
					{
						userInfos.IsMinBan = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsDeleted"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDeleted"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDeleted"].ToString().ToLower() == "true")
					{
						userInfos.IsDeleted = true;
					}
					else
					{
						userInfos.IsDeleted = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["UserStatus"].ToString() != "")
				{
					userInfos.UserStatus = new int?(int.Parse(dataSet.Tables[0].Rows[0]["UserStatus"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatusTime"].ToString() != "")
				{
					userInfos.StatusTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["StatusTime"].ToString()));
				}
				userInfos.LastMajorName = dataSet.Tables[0].Rows[0]["LastMajorName"].ToString();
				userInfos.UserQQ = dataSet.Tables[0].Rows[0]["UserQQ"].ToString();
				userInfos.isOrg = dataSet.Tables[0].Rows[0]["isOrg"].ToString();
				result = userInfos;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00049A24 File Offset: 0x00048A24
		public UserInfos GetModelByUserId(Guid UserID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			UserInfos userInfos = new UserInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_GetModelByUserId", array, "ds", null);
			UserInfos result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["UserInfoID"].ToString() != "")
				{
					userInfos.UserInfoID = new Guid(dataSet.Tables[0].Rows[0]["UserInfoID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					userInfos.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				userInfos.UserNo = dataSet.Tables[0].Rows[0]["UserNo"].ToString();
				userInfos.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				userInfos.TName = dataSet.Tables[0].Rows[0]["TName"].ToString();
				userInfos.CengYongMing = dataSet.Tables[0].Rows[0]["CengYongMing"].ToString();
				userInfos.NameQuanPin = dataSet.Tables[0].Rows[0]["NameQuanPin"].ToString();
				userInfos.Sex = dataSet.Tables[0].Rows[0]["Sex"].ToString();
				userInfos.Birthday = dataSet.Tables[0].Rows[0]["Birthday"].ToString();
				if (dataSet.Tables[0].Rows[0]["NationalID"].ToString() != "")
				{
					userInfos.NationalID = int.Parse(dataSet.Tables[0].Rows[0]["NationalID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PoliticalID"].ToString() != "")
				{
					userInfos.PoliticalID = int.Parse(dataSet.Tables[0].Rows[0]["PoliticalID"].ToString());
				}
				userInfos.NativeID = dataSet.Tables[0].Rows[0]["NativeID"].ToString();
				userInfos.UserPhoto = dataSet.Tables[0].Rows[0]["UserPhoto"].ToString();
				userInfos.IdCard = dataSet.Tables[0].Rows[0]["IdCard"].ToString();
				userInfos.Telephone = dataSet.Tables[0].Rows[0]["Telephone"].ToString();
				userInfos.Email = dataSet.Tables[0].Rows[0]["Email"].ToString();
				if (dataSet.Tables[0].Rows[0]["WorkingTime"].ToString() != "")
				{
					userInfos.WorkingTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["WorkingTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["QualificationID"].ToString() != "")
				{
					userInfos.QualificationID = int.Parse(dataSet.Tables[0].Rows[0]["QualificationID"].ToString());
				}
				userInfos.GraduateSchool = dataSet.Tables[0].Rows[0]["GraduateSchool"].ToString();
				if (dataSet.Tables[0].Rows[0]["GraduateTime"].ToString() != "")
				{
					userInfos.GraduateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GraduateTime"].ToString()));
				}
				userInfos.MajorName = dataSet.Tables[0].Rows[0]["MajorName"].ToString();
				if (dataSet.Tables[0].Rows[0]["OtherQualificationID"].ToString() != "")
				{
					userInfos.OtherQualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OtherQualificationID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["OtherQualificationGetWay"].ToString() != "")
				{
					userInfos.OtherQualificationGetWay = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OtherQualificationGetWay"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["DegreeID"].ToString() != "")
				{
					userInfos.DegreeID = int.Parse(dataSet.Tables[0].Rows[0]["DegreeID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserTypeID"].ToString() != "")
				{
					userInfos.UserTypeID = int.Parse(dataSet.Tables[0].Rows[0]["UserTypeID"].ToString());
				}
				userInfos.UserTypeName = dataSet.Tables[0].Rows[0]["UserTypeName"].ToString();
				if (dataSet.Tables[0].Rows[0]["AsCurrentJobTime"].ToString() != "")
				{
					userInfos.AsCurrentJobTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["AsCurrentJobTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString().ToLower() == "true")
					{
						userInfos.IsGetHeadmasterZGZ = new bool?(true);
					}
					else
					{
						userInfos.IsGetHeadmasterZGZ = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["GetHeadmasterZGZTime"].ToString() != "")
				{
					userInfos.GetHeadmasterZGZTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GetHeadmasterZGZTime"].ToString()));
				}
				userInfos.HeadmasterCultivateCollege = dataSet.Tables[0].Rows[0]["HeadmasterCultivateCollege"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString().ToLower() == "true")
					{
						userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(true);
					}
					else
					{
						userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["GetHeadmasterAdvanceCultivateHGZTime"].ToString() != "")
				{
					userInfos.GetHeadmasterAdvanceCultivateHGZTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GetHeadmasterAdvanceCultivateHGZTime"].ToString()));
				}
				userInfos.HeadmasterAdvanceCultivateCollege = dataSet.Tables[0].Rows[0]["HeadmasterAdvanceCultivateCollege"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString().ToLower() == "true")
					{
						userInfos.IsPassSchool = true;
					}
					else
					{
						userInfos.IsPassSchool = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString() != "")
				{
					userInfos.SchoolPassBy = new Guid(dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString() != "")
				{
					userInfos.SchoolPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString()));
				}
				userInfos.SchoolPassComments = dataSet.Tables[0].Rows[0]["SchoolPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString().ToLower() == "true")
					{
						userInfos.IsPassCounty = true;
					}
					else
					{
						userInfos.IsPassCounty = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString() != "")
				{
					userInfos.CountyPassBy = new Guid(dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString() != "")
				{
					userInfos.CountyPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString()));
				}
				userInfos.CountyPassComments = dataSet.Tables[0].Rows[0]["CountyPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassCity"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCity"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCity"].ToString().ToLower() == "true")
					{
						userInfos.IsPassCity = true;
					}
					else
					{
						userInfos.IsPassCity = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString() != "")
				{
					userInfos.CitylPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CityPassBy"].ToString() != "")
				{
					userInfos.CityPassBy = new Guid(dataSet.Tables[0].Rows[0]["CityPassBy"].ToString());
				}
				userInfos.CityPassComments = dataSet.Tables[0].Rows[0]["CityPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString().ToLower() == "true")
					{
						userInfos.IsPassProvince = true;
					}
					else
					{
						userInfos.IsPassProvince = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString() != "")
				{
					userInfos.ProvincePassBy = new Guid(dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString() != "")
				{
					userInfos.ProvincePassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString()));
				}
				userInfos.ProvincePassComments = dataSet.Tables[0].Rows[0]["ProvincePassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						userInfos.IsDelete = true;
					}
					else
					{
						userInfos.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastEditBy"].ToString() != "")
				{
					userInfos.LastEditBy = new Guid(dataSet.Tables[0].Rows[0]["LastEditBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastEditDate"].ToString() != "")
				{
					userInfos.LastEditDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastEditDate"].ToString());
				}
				userInfos.UserPwd = dataSet.Tables[0].Rows[0]["UserPwd"].ToString();
				userInfos.MobilePhone = dataSet.Tables[0].Rows[0]["MobilePhone"].ToString();
				if (dataSet.Tables[0].Rows[0]["StudyDegreeID"].ToString() != "")
				{
					userInfos.StudyDegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StudyDegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StudyQualificationID"].ToString() != "")
				{
					userInfos.StudyQualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StudyQualificationID"].ToString()));
				}
				userInfos.TeachingSubject = dataSet.Tables[0].Rows[0]["TeachingSubject"].ToString();
				if (dataSet.Tables[0].Rows[0]["SubjectHeader"].ToString() != "")
				{
					userInfos.SubjectHeader = dataSet.Tables[0].Rows[0]["SubjectHeader"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["EliteTeacher"].ToString() != "")
				{
					userInfos.EliteTeacher = dataSet.Tables[0].Rows[0]["EliteTeacher"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString().ToLower() == "true")
					{
						userInfos.GPNCTeacher = true;
					}
					else
					{
						userInfos.GPNCTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString().ToLower() == "true")
					{
						userInfos.MBZZTeacher = true;
					}
					else
					{
						userInfos.MBZZTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["TGTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["TGTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["TGTeacher"].ToString().ToLower() == "true")
					{
						userInfos.TGTeacher = true;
					}
					else
					{
						userInfos.TGTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString().ToLower() == "true")
					{
						userInfos.IsEnabledEdit = new bool?(true);
					}
					else
					{
						userInfos.IsEnabledEdit = new bool?(false);
					}
				}
				userInfos.LastGraduateSchool = dataSet.Tables[0].Rows[0]["LastGraduateSchool"].ToString();
				if (dataSet.Tables[0].Rows[0]["LastGraduateTime"].ToString() != "")
				{
					userInfos.LastGraduateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["LastGraduateTime"].ToString()));
				}
				userInfos.LastMajorName = dataSet.Tables[0].Rows[0]["LastMajorName"].ToString();
				userInfos.ZGZType = dataSet.Tables[0].Rows[0]["ZGZType"].ToString();
				if (dataSet.Tables[0].Rows[0]["FirstDegreeID"].ToString() != "")
				{
					userInfos.FirstDegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FirstDegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					userInfos.ColumnId = int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString());
				}
				userInfos.NewCardId = dataSet.Tables[0].Rows[0]["NewCardId"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsMinBan"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsMinBan"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsMinBan"].ToString().ToLower() == "true")
					{
						userInfos.IsMinBan = true;
					}
					else
					{
						userInfos.IsMinBan = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsDeleted"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDeleted"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDeleted"].ToString().ToLower() == "true")
					{
						userInfos.IsDeleted = true;
					}
					else
					{
						userInfos.IsDeleted = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["UserStatus"].ToString() != "")
				{
					userInfos.UserStatus = new int?(int.Parse(dataSet.Tables[0].Rows[0]["UserStatus"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatusTime"].ToString() != "")
				{
					userInfos.StatusTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["StatusTime"].ToString()));
				}
				userInfos.UserQQ = dataSet.Tables[0].Rows[0]["UserQQ"].ToString();
				userInfos.isOrg = dataSet.Tables[0].Rows[0]["isOrg"].ToString();
				result = userInfos;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0004B88C File Offset: 0x0004A88C
		public UserInfos GetModelByUserNo(string userNO)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserNo", SqlDbType.VarChar, 20)
			};
			array[0].Value = userNO;
			UserInfos userInfos = new UserInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_GetModelByUserNo", array, "ds", null);
			UserInfos result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["UserInfoID"].ToString() != "")
				{
					userInfos.UserInfoID = new Guid(dataSet.Tables[0].Rows[0]["UserInfoID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					userInfos.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				userInfos.UserNo = dataSet.Tables[0].Rows[0]["UserNo"].ToString();
				userInfos.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				userInfos.TName = dataSet.Tables[0].Rows[0]["TName"].ToString();
				userInfos.CengYongMing = dataSet.Tables[0].Rows[0]["CengYongMing"].ToString();
				userInfos.NameQuanPin = dataSet.Tables[0].Rows[0]["NameQuanPin"].ToString();
				userInfos.Sex = dataSet.Tables[0].Rows[0]["Sex"].ToString();
				userInfos.Birthday = dataSet.Tables[0].Rows[0]["Birthday"].ToString();
				if (dataSet.Tables[0].Rows[0]["NationalID"].ToString() != "")
				{
					userInfos.NationalID = int.Parse(dataSet.Tables[0].Rows[0]["NationalID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PoliticalID"].ToString() != "")
				{
					userInfos.PoliticalID = int.Parse(dataSet.Tables[0].Rows[0]["PoliticalID"].ToString());
				}
				userInfos.NativeID = dataSet.Tables[0].Rows[0]["NativeID"].ToString();
				userInfos.UserPhoto = dataSet.Tables[0].Rows[0]["UserPhoto"].ToString();
				userInfos.IdCard = dataSet.Tables[0].Rows[0]["IdCard"].ToString();
				userInfos.Telephone = dataSet.Tables[0].Rows[0]["Telephone"].ToString();
				userInfos.Email = dataSet.Tables[0].Rows[0]["Email"].ToString();
				if (dataSet.Tables[0].Rows[0]["WorkingTime"].ToString() != "")
				{
					userInfos.WorkingTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["WorkingTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["QualificationID"].ToString() != "")
				{
					userInfos.QualificationID = int.Parse(dataSet.Tables[0].Rows[0]["QualificationID"].ToString());
				}
				userInfos.GraduateSchool = dataSet.Tables[0].Rows[0]["GraduateSchool"].ToString();
				if (dataSet.Tables[0].Rows[0]["GraduateTime"].ToString() != "")
				{
					userInfos.GraduateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GraduateTime"].ToString()));
				}
				userInfos.MajorName = dataSet.Tables[0].Rows[0]["MajorName"].ToString();
				if (dataSet.Tables[0].Rows[0]["OtherQualificationID"].ToString() != "")
				{
					userInfos.OtherQualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OtherQualificationID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["OtherQualificationGetWay"].ToString() != "")
				{
					userInfos.OtherQualificationGetWay = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OtherQualificationGetWay"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["DegreeID"].ToString() != "")
				{
					userInfos.DegreeID = int.Parse(dataSet.Tables[0].Rows[0]["DegreeID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserTypeID"].ToString() != "")
				{
					userInfos.UserTypeID = int.Parse(dataSet.Tables[0].Rows[0]["UserTypeID"].ToString());
				}
				userInfos.UserTypeName = dataSet.Tables[0].Rows[0]["UserTypeName"].ToString();
				if (dataSet.Tables[0].Rows[0]["AsCurrentJobTime"].ToString() != "")
				{
					userInfos.AsCurrentJobTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["AsCurrentJobTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString().ToLower() == "true")
					{
						userInfos.IsGetHeadmasterZGZ = new bool?(true);
					}
					else
					{
						userInfos.IsGetHeadmasterZGZ = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["GetHeadmasterZGZTime"].ToString() != "")
				{
					userInfos.GetHeadmasterZGZTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GetHeadmasterZGZTime"].ToString()));
				}
				userInfos.HeadmasterCultivateCollege = dataSet.Tables[0].Rows[0]["HeadmasterCultivateCollege"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString().ToLower() == "true")
					{
						userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(true);
					}
					else
					{
						userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["GetHeadmasterAdvanceCultivateHGZTime"].ToString() != "")
				{
					userInfos.GetHeadmasterAdvanceCultivateHGZTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GetHeadmasterAdvanceCultivateHGZTime"].ToString()));
				}
				userInfos.HeadmasterAdvanceCultivateCollege = dataSet.Tables[0].Rows[0]["HeadmasterAdvanceCultivateCollege"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString().ToLower() == "true")
					{
						userInfos.IsPassSchool = true;
					}
					else
					{
						userInfos.IsPassSchool = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString() != "")
				{
					userInfos.SchoolPassBy = new Guid(dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString() != "")
				{
					userInfos.SchoolPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString()));
				}
				userInfos.SchoolPassComments = dataSet.Tables[0].Rows[0]["SchoolPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString().ToLower() == "true")
					{
						userInfos.IsPassCounty = true;
					}
					else
					{
						userInfos.IsPassCounty = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString() != "")
				{
					userInfos.CountyPassBy = new Guid(dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString() != "")
				{
					userInfos.CountyPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString()));
				}
				userInfos.CountyPassComments = dataSet.Tables[0].Rows[0]["CountyPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassCity"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCity"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCity"].ToString().ToLower() == "true")
					{
						userInfos.IsPassCity = true;
					}
					else
					{
						userInfos.IsPassCity = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString() != "")
				{
					userInfos.CitylPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CityPassBy"].ToString() != "")
				{
					userInfos.CityPassBy = new Guid(dataSet.Tables[0].Rows[0]["CityPassBy"].ToString());
				}
				userInfos.CityPassComments = dataSet.Tables[0].Rows[0]["CityPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString().ToLower() == "true")
					{
						userInfos.IsPassProvince = true;
					}
					else
					{
						userInfos.IsPassProvince = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString() != "")
				{
					userInfos.ProvincePassBy = new Guid(dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString() != "")
				{
					userInfos.ProvincePassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString()));
				}
				userInfos.ProvincePassComments = dataSet.Tables[0].Rows[0]["ProvincePassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						userInfos.IsDelete = true;
					}
					else
					{
						userInfos.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastEditBy"].ToString() != "")
				{
					userInfos.LastEditBy = new Guid(dataSet.Tables[0].Rows[0]["LastEditBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastEditDate"].ToString() != "")
				{
					userInfos.LastEditDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastEditDate"].ToString());
				}
				userInfos.UserPwd = dataSet.Tables[0].Rows[0]["UserPwd"].ToString();
				userInfos.MobilePhone = dataSet.Tables[0].Rows[0]["MobilePhone"].ToString();
				if (dataSet.Tables[0].Rows[0]["StudyDegreeID"].ToString() != "")
				{
					userInfos.StudyDegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StudyDegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StudyQualificationID"].ToString() != "")
				{
					userInfos.StudyQualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StudyQualificationID"].ToString()));
				}
				userInfos.TeachingSubject = dataSet.Tables[0].Rows[0]["TeachingSubject"].ToString();
				if (dataSet.Tables[0].Rows[0]["SubjectHeader"].ToString() != "")
				{
					userInfos.SubjectHeader = dataSet.Tables[0].Rows[0]["SubjectHeader"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["EliteTeacher"].ToString() != "")
				{
					userInfos.EliteTeacher = dataSet.Tables[0].Rows[0]["EliteTeacher"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString().ToLower() == "true")
					{
						userInfos.GPNCTeacher = true;
					}
					else
					{
						userInfos.GPNCTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString().ToLower() == "true")
					{
						userInfos.MBZZTeacher = true;
					}
					else
					{
						userInfos.MBZZTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["TGTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["TGTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["TGTeacher"].ToString().ToLower() == "true")
					{
						userInfos.TGTeacher = true;
					}
					else
					{
						userInfos.TGTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString().ToLower() == "true")
					{
						userInfos.IsEnabledEdit = new bool?(true);
					}
					else
					{
						userInfos.IsEnabledEdit = new bool?(false);
					}
				}
				userInfos.LastGraduateSchool = dataSet.Tables[0].Rows[0]["LastGraduateSchool"].ToString();
				if (dataSet.Tables[0].Rows[0]["LastGraduateTime"].ToString() != "")
				{
					userInfos.LastGraduateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["LastGraduateTime"].ToString()));
				}
				userInfos.LastMajorName = dataSet.Tables[0].Rows[0]["LastMajorName"].ToString();
				userInfos.ZGZType = dataSet.Tables[0].Rows[0]["ZGZType"].ToString();
				if (dataSet.Tables[0].Rows[0]["FirstDegreeID"].ToString() != "")
				{
					userInfos.FirstDegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FirstDegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					userInfos.ColumnId = int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString());
				}
				userInfos.NewCardId = dataSet.Tables[0].Rows[0]["NewCardId"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsMinBan"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsMinBan"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsMinBan"].ToString().ToLower() == "true")
					{
						userInfos.IsMinBan = true;
					}
					else
					{
						userInfos.IsMinBan = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsDeleted"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDeleted"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDeleted"].ToString().ToLower() == "true")
					{
						userInfos.IsDeleted = true;
					}
					else
					{
						userInfos.IsDeleted = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["UserStatus"].ToString() != "")
				{
					userInfos.UserStatus = new int?(int.Parse(dataSet.Tables[0].Rows[0]["UserStatus"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatusTime"].ToString() != "")
				{
					userInfos.StatusTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["StatusTime"].ToString()));
				}
				userInfos.UserQQ = dataSet.Tables[0].Rows[0]["UserQQ"].ToString();
				userInfos.isOrg = dataSet.Tables[0].Rows[0]["isOrg"].ToString();
				result = userInfos;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0004D6F0 File Offset: 0x0004C6F0
		public UserInfos GetModelByNewCardId(string NewCardId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@NewCardId", SqlDbType.VarChar, 20)
			};
			array[0].Value = NewCardId;
			UserInfos userInfos = new UserInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_GetModelByNewCardId", array, "ds", null);
			UserInfos result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["UserInfoID"].ToString() != "")
				{
					userInfos.UserInfoID = new Guid(dataSet.Tables[0].Rows[0]["UserInfoID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					userInfos.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				userInfos.UserNo = dataSet.Tables[0].Rows[0]["UserNo"].ToString();
				userInfos.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				userInfos.TName = dataSet.Tables[0].Rows[0]["TName"].ToString();
				userInfos.CengYongMing = dataSet.Tables[0].Rows[0]["CengYongMing"].ToString();
				userInfos.NameQuanPin = dataSet.Tables[0].Rows[0]["NameQuanPin"].ToString();
				userInfos.Sex = dataSet.Tables[0].Rows[0]["Sex"].ToString();
				userInfos.Birthday = dataSet.Tables[0].Rows[0]["Birthday"].ToString();
				if (dataSet.Tables[0].Rows[0]["NationalID"].ToString() != "")
				{
					userInfos.NationalID = int.Parse(dataSet.Tables[0].Rows[0]["NationalID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PoliticalID"].ToString() != "")
				{
					userInfos.PoliticalID = int.Parse(dataSet.Tables[0].Rows[0]["PoliticalID"].ToString());
				}
				userInfos.NativeID = dataSet.Tables[0].Rows[0]["NativeID"].ToString();
				userInfos.UserPhoto = dataSet.Tables[0].Rows[0]["UserPhoto"].ToString();
				userInfos.IdCard = dataSet.Tables[0].Rows[0]["IdCard"].ToString();
				userInfos.Telephone = dataSet.Tables[0].Rows[0]["Telephone"].ToString();
				userInfos.Email = dataSet.Tables[0].Rows[0]["Email"].ToString();
				if (dataSet.Tables[0].Rows[0]["WorkingTime"].ToString() != "")
				{
					userInfos.WorkingTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["WorkingTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["QualificationID"].ToString() != "")
				{
					userInfos.QualificationID = int.Parse(dataSet.Tables[0].Rows[0]["QualificationID"].ToString());
				}
				userInfos.GraduateSchool = dataSet.Tables[0].Rows[0]["GraduateSchool"].ToString();
				if (dataSet.Tables[0].Rows[0]["GraduateTime"].ToString() != "")
				{
					userInfos.GraduateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GraduateTime"].ToString()));
				}
				userInfos.MajorName = dataSet.Tables[0].Rows[0]["MajorName"].ToString();
				if (dataSet.Tables[0].Rows[0]["OtherQualificationID"].ToString() != "")
				{
					userInfos.OtherQualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OtherQualificationID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["OtherQualificationGetWay"].ToString() != "")
				{
					userInfos.OtherQualificationGetWay = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OtherQualificationGetWay"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["DegreeID"].ToString() != "")
				{
					userInfos.DegreeID = int.Parse(dataSet.Tables[0].Rows[0]["DegreeID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserTypeID"].ToString() != "")
				{
					userInfos.UserTypeID = int.Parse(dataSet.Tables[0].Rows[0]["UserTypeID"].ToString());
				}
				userInfos.UserTypeName = dataSet.Tables[0].Rows[0]["UserTypeName"].ToString();
				if (dataSet.Tables[0].Rows[0]["AsCurrentJobTime"].ToString() != "")
				{
					userInfos.AsCurrentJobTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["AsCurrentJobTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString().ToLower() == "true")
					{
						userInfos.IsGetHeadmasterZGZ = new bool?(true);
					}
					else
					{
						userInfos.IsGetHeadmasterZGZ = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["GetHeadmasterZGZTime"].ToString() != "")
				{
					userInfos.GetHeadmasterZGZTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GetHeadmasterZGZTime"].ToString()));
				}
				userInfos.HeadmasterCultivateCollege = dataSet.Tables[0].Rows[0]["HeadmasterCultivateCollege"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString().ToLower() == "true")
					{
						userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(true);
					}
					else
					{
						userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["GetHeadmasterAdvanceCultivateHGZTime"].ToString() != "")
				{
					userInfos.GetHeadmasterAdvanceCultivateHGZTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GetHeadmasterAdvanceCultivateHGZTime"].ToString()));
				}
				userInfos.HeadmasterAdvanceCultivateCollege = dataSet.Tables[0].Rows[0]["HeadmasterAdvanceCultivateCollege"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString().ToLower() == "true")
					{
						userInfos.IsPassSchool = true;
					}
					else
					{
						userInfos.IsPassSchool = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString() != "")
				{
					userInfos.SchoolPassBy = new Guid(dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString() != "")
				{
					userInfos.SchoolPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString()));
				}
				userInfos.SchoolPassComments = dataSet.Tables[0].Rows[0]["SchoolPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString().ToLower() == "true")
					{
						userInfos.IsPassCounty = true;
					}
					else
					{
						userInfos.IsPassCounty = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString() != "")
				{
					userInfos.CountyPassBy = new Guid(dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString() != "")
				{
					userInfos.CountyPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString()));
				}
				userInfos.CountyPassComments = dataSet.Tables[0].Rows[0]["CountyPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassCity"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCity"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCity"].ToString().ToLower() == "true")
					{
						userInfos.IsPassCity = true;
					}
					else
					{
						userInfos.IsPassCity = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString() != "")
				{
					userInfos.CitylPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CityPassBy"].ToString() != "")
				{
					userInfos.CityPassBy = new Guid(dataSet.Tables[0].Rows[0]["CityPassBy"].ToString());
				}
				userInfos.CityPassComments = dataSet.Tables[0].Rows[0]["CityPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString().ToLower() == "true")
					{
						userInfos.IsPassProvince = true;
					}
					else
					{
						userInfos.IsPassProvince = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString() != "")
				{
					userInfos.ProvincePassBy = new Guid(dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString() != "")
				{
					userInfos.ProvincePassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString()));
				}
				userInfos.ProvincePassComments = dataSet.Tables[0].Rows[0]["ProvincePassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						userInfos.IsDelete = true;
					}
					else
					{
						userInfos.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastEditBy"].ToString() != "")
				{
					userInfos.LastEditBy = new Guid(dataSet.Tables[0].Rows[0]["LastEditBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastEditDate"].ToString() != "")
				{
					userInfos.LastEditDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastEditDate"].ToString());
				}
				userInfos.UserPwd = dataSet.Tables[0].Rows[0]["UserPwd"].ToString();
				userInfos.MobilePhone = dataSet.Tables[0].Rows[0]["MobilePhone"].ToString();
				if (dataSet.Tables[0].Rows[0]["StudyDegreeID"].ToString() != "")
				{
					userInfos.StudyDegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StudyDegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StudyQualificationID"].ToString() != "")
				{
					userInfos.StudyQualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StudyQualificationID"].ToString()));
				}
				userInfos.TeachingSubject = dataSet.Tables[0].Rows[0]["TeachingSubject"].ToString();
				if (dataSet.Tables[0].Rows[0]["SubjectHeader"].ToString() != "")
				{
					userInfos.SubjectHeader = dataSet.Tables[0].Rows[0]["SubjectHeader"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["EliteTeacher"].ToString() != "")
				{
					userInfos.EliteTeacher = dataSet.Tables[0].Rows[0]["EliteTeacher"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString().ToLower() == "true")
					{
						userInfos.GPNCTeacher = true;
					}
					else
					{
						userInfos.GPNCTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString().ToLower() == "true")
					{
						userInfos.MBZZTeacher = true;
					}
					else
					{
						userInfos.MBZZTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["TGTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["TGTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["TGTeacher"].ToString().ToLower() == "true")
					{
						userInfos.TGTeacher = true;
					}
					else
					{
						userInfos.TGTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString().ToLower() == "true")
					{
						userInfos.IsEnabledEdit = new bool?(true);
					}
					else
					{
						userInfos.IsEnabledEdit = new bool?(false);
					}
				}
				userInfos.LastGraduateSchool = dataSet.Tables[0].Rows[0]["LastGraduateSchool"].ToString();
				if (dataSet.Tables[0].Rows[0]["LastGraduateTime"].ToString() != "")
				{
					userInfos.LastGraduateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["LastGraduateTime"].ToString()));
				}
				userInfos.LastMajorName = dataSet.Tables[0].Rows[0]["LastMajorName"].ToString();
				userInfos.ZGZType = dataSet.Tables[0].Rows[0]["ZGZType"].ToString();
				if (dataSet.Tables[0].Rows[0]["FirstDegreeID"].ToString() != "")
				{
					userInfos.FirstDegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FirstDegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					userInfos.ColumnId = int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString());
				}
				userInfos.NewCardId = dataSet.Tables[0].Rows[0]["NewCardId"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsMinBan"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsMinBan"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsMinBan"].ToString().ToLower() == "true")
					{
						userInfos.IsMinBan = true;
					}
					else
					{
						userInfos.IsMinBan = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsDeleted"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDeleted"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDeleted"].ToString().ToLower() == "true")
					{
						userInfos.IsDeleted = true;
					}
					else
					{
						userInfos.IsDeleted = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["UserStatus"].ToString() != "")
				{
					userInfos.UserStatus = new int?(int.Parse(dataSet.Tables[0].Rows[0]["UserStatus"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatusTime"].ToString() != "")
				{
					userInfos.StatusTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["StatusTime"].ToString()));
				}
				userInfos.UserQQ = dataSet.Tables[0].Rows[0]["UserQQ"].ToString();
				userInfos.isOrg = dataSet.Tables[0].Rows[0]["isOrg"].ToString();
				result = userInfos;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0004F554 File Offset: 0x0004E554
		public UserInfos GetModel(Guid UserInfoID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserInfoID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserInfoID;
			UserInfos userInfos = new UserInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_GetModel", array, "ds", null);
			UserInfos result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["UserInfoID"].ToString() != "")
				{
					userInfos.UserInfoID = new Guid(dataSet.Tables[0].Rows[0]["UserInfoID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					userInfos.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				userInfos.UserNo = dataSet.Tables[0].Rows[0]["UserNo"].ToString();
				userInfos.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				userInfos.TName = dataSet.Tables[0].Rows[0]["TName"].ToString();
				userInfos.CengYongMing = dataSet.Tables[0].Rows[0]["CengYongMing"].ToString();
				userInfos.NameQuanPin = dataSet.Tables[0].Rows[0]["NameQuanPin"].ToString();
				userInfos.Sex = dataSet.Tables[0].Rows[0]["Sex"].ToString();
				userInfos.Birthday = dataSet.Tables[0].Rows[0]["Birthday"].ToString();
				if (dataSet.Tables[0].Rows[0]["NationalID"].ToString() != "")
				{
					userInfos.NationalID = int.Parse(dataSet.Tables[0].Rows[0]["NationalID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PoliticalID"].ToString() != "")
				{
					userInfos.PoliticalID = int.Parse(dataSet.Tables[0].Rows[0]["PoliticalID"].ToString());
				}
				userInfos.NativeID = dataSet.Tables[0].Rows[0]["NativeID"].ToString();
				userInfos.UserPhoto = dataSet.Tables[0].Rows[0]["UserPhoto"].ToString();
				userInfos.IdCard = dataSet.Tables[0].Rows[0]["IdCard"].ToString();
				userInfos.Telephone = dataSet.Tables[0].Rows[0]["Telephone"].ToString();
				userInfos.Email = dataSet.Tables[0].Rows[0]["Email"].ToString();
				if (dataSet.Tables[0].Rows[0]["WorkingTime"].ToString() != "")
				{
					userInfos.WorkingTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["WorkingTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["QualificationID"].ToString() != "")
				{
					userInfos.QualificationID = int.Parse(dataSet.Tables[0].Rows[0]["QualificationID"].ToString());
				}
				userInfos.GraduateSchool = dataSet.Tables[0].Rows[0]["GraduateSchool"].ToString();
				if (dataSet.Tables[0].Rows[0]["GraduateTime"].ToString() != "")
				{
					userInfos.GraduateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GraduateTime"].ToString()));
				}
				userInfos.MajorName = dataSet.Tables[0].Rows[0]["MajorName"].ToString();
				if (dataSet.Tables[0].Rows[0]["OtherQualificationID"].ToString() != "")
				{
					userInfos.OtherQualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OtherQualificationID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["OtherQualificationGetWay"].ToString() != "")
				{
					userInfos.OtherQualificationGetWay = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OtherQualificationGetWay"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["DegreeID"].ToString() != "")
				{
					userInfos.DegreeID = int.Parse(dataSet.Tables[0].Rows[0]["DegreeID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserTypeID"].ToString() != "")
				{
					userInfos.UserTypeID = int.Parse(dataSet.Tables[0].Rows[0]["UserTypeID"].ToString());
				}
				userInfos.UserTypeName = dataSet.Tables[0].Rows[0]["UserTypeName"].ToString();
				if (dataSet.Tables[0].Rows[0]["AsCurrentJobTime"].ToString() != "")
				{
					userInfos.AsCurrentJobTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["AsCurrentJobTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetHeadmasterZGZ"].ToString().ToLower() == "true")
					{
						userInfos.IsGetHeadmasterZGZ = new bool?(true);
					}
					else
					{
						userInfos.IsGetHeadmasterZGZ = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["GetHeadmasterZGZTime"].ToString() != "")
				{
					userInfos.GetHeadmasterZGZTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GetHeadmasterZGZTime"].ToString()));
				}
				userInfos.HeadmasterCultivateCollege = dataSet.Tables[0].Rows[0]["HeadmasterCultivateCollege"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetHeadmasterAdvanceCultivateHGZ"].ToString().ToLower() == "true")
					{
						userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(true);
					}
					else
					{
						userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["GetHeadmasterAdvanceCultivateHGZTime"].ToString() != "")
				{
					userInfos.GetHeadmasterAdvanceCultivateHGZTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["GetHeadmasterAdvanceCultivateHGZTime"].ToString()));
				}
				userInfos.HeadmasterAdvanceCultivateCollege = dataSet.Tables[0].Rows[0]["HeadmasterAdvanceCultivateCollege"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString().ToLower() == "true")
					{
						userInfos.IsPassSchool = true;
					}
					else
					{
						userInfos.IsPassSchool = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString() != "")
				{
					userInfos.SchoolPassBy = new Guid(dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString() != "")
				{
					userInfos.SchoolPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString()));
				}
				userInfos.SchoolPassComments = dataSet.Tables[0].Rows[0]["SchoolPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString().ToLower() == "true")
					{
						userInfos.IsPassCounty = true;
					}
					else
					{
						userInfos.IsPassCounty = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString() != "")
				{
					userInfos.CountyPassBy = new Guid(dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString() != "")
				{
					userInfos.CountyPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString()));
				}
				userInfos.CountyPassComments = dataSet.Tables[0].Rows[0]["CountyPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassCity"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCity"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCity"].ToString().ToLower() == "true")
					{
						userInfos.IsPassCity = true;
					}
					else
					{
						userInfos.IsPassCity = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString() != "")
				{
					userInfos.CitylPassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CityPassBy"].ToString() != "")
				{
					userInfos.CityPassBy = new Guid(dataSet.Tables[0].Rows[0]["CityPassBy"].ToString());
				}
				userInfos.CityPassComments = dataSet.Tables[0].Rows[0]["CityPassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString().ToLower() == "true")
					{
						userInfos.IsPassProvince = true;
					}
					else
					{
						userInfos.IsPassProvince = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString() != "")
				{
					userInfos.ProvincePassBy = new Guid(dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString() != "")
				{
					userInfos.ProvincePassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString()));
				}
				userInfos.ProvincePassComments = dataSet.Tables[0].Rows[0]["ProvincePassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						userInfos.IsDelete = true;
					}
					else
					{
						userInfos.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastEditBy"].ToString() != "")
				{
					userInfos.LastEditBy = new Guid(dataSet.Tables[0].Rows[0]["LastEditBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastEditDate"].ToString() != "")
				{
					userInfos.LastEditDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastEditDate"].ToString());
				}
				userInfos.UserPwd = dataSet.Tables[0].Rows[0]["UserPwd"].ToString();
				userInfos.MobilePhone = dataSet.Tables[0].Rows[0]["MobilePhone"].ToString();
				if (dataSet.Tables[0].Rows[0]["StudyDegreeID"].ToString() != "")
				{
					userInfos.StudyDegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StudyDegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StudyQualificationID"].ToString() != "")
				{
					userInfos.StudyQualificationID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StudyQualificationID"].ToString()));
				}
				userInfos.TeachingSubject = dataSet.Tables[0].Rows[0]["TeachingSubject"].ToString();
				if (dataSet.Tables[0].Rows[0]["SubjectHeader"].ToString() != "")
				{
					userInfos.SubjectHeader = dataSet.Tables[0].Rows[0]["SubjectHeader"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["EliteTeacher"].ToString() != "")
				{
					userInfos.EliteTeacher = dataSet.Tables[0].Rows[0]["EliteTeacher"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["GPNCTeacher"].ToString().ToLower() == "true")
					{
						userInfos.GPNCTeacher = true;
					}
					else
					{
						userInfos.GPNCTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["MBZZTeacher"].ToString().ToLower() == "true")
					{
						userInfos.MBZZTeacher = true;
					}
					else
					{
						userInfos.MBZZTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["TGTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["TGTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["TGTeacher"].ToString().ToLower() == "true")
					{
						userInfos.TGTeacher = true;
					}
					else
					{
						userInfos.TGTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsEnabledEdit"].ToString().ToLower() == "true")
					{
						userInfos.IsEnabledEdit = new bool?(true);
					}
					else
					{
						userInfos.IsEnabledEdit = new bool?(false);
					}
				}
				userInfos.LastGraduateSchool = dataSet.Tables[0].Rows[0]["LastGraduateSchool"].ToString();
				if (dataSet.Tables[0].Rows[0]["LastGraduateTime"].ToString() != "")
				{
					userInfos.LastGraduateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["LastGraduateTime"].ToString()));
				}
				userInfos.LastMajorName = dataSet.Tables[0].Rows[0]["LastMajorName"].ToString();
				userInfos.ZGZType = dataSet.Tables[0].Rows[0]["ZGZType"].ToString();
				if (dataSet.Tables[0].Rows[0]["FirstDegreeID"].ToString() != "")
				{
					userInfos.FirstDegreeID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FirstDegreeID"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					userInfos.ColumnId = int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString());
				}
				userInfos.NewCardId = dataSet.Tables[0].Rows[0]["NewCardId"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsMinBan"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsMinBan"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsMinBan"].ToString().ToLower() == "true")
					{
						userInfos.IsMinBan = true;
					}
					else
					{
						userInfos.IsMinBan = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsDeleted"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDeleted"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDeleted"].ToString().ToLower() == "true")
					{
						userInfos.IsDeleted = true;
					}
					else
					{
						userInfos.IsDeleted = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["UserStatus"].ToString() != "")
				{
					userInfos.UserStatus = new int?(int.Parse(dataSet.Tables[0].Rows[0]["UserStatus"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatusTime"].ToString() != "")
				{
					userInfos.StatusTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["StatusTime"].ToString()));
				}
				userInfos.UserQQ = dataSet.Tables[0].Rows[0]["UserQQ"].ToString();
				userInfos.isOrg = dataSet.Tables[0].Rows[0]["isOrg"].ToString();
				result = userInfos;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x000513BC File Offset: 0x000503BC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select *");
			stringBuilder.Append(" FROM UserInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00051424 File Offset: 0x00050424
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append("*");
			stringBuilder.Append(" FROM UserInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (filedOrder.Trim() != "")
			{
				stringBuilder.Append(" order by " + filedOrder);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x000514E8 File Offset: 0x000504E8
		public int GetCountByStr(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(0) FROM UserInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where IsOrg=0 and " + strWhere);
			}
			else
			{
				stringBuilder.Append(" where IsOrg=0 ");
			}
			return (int)DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00051558 File Offset: 0x00050558
		public string GenerateUserNoByColumnId(string teacherName, int columnId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TeacherName", SqlDbType.NVarChar, 10),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@UserNo", SqlDbType.VarChar, 20)
			};
			array[0].Value = teacherName;
			array[1].Value = columnId;
			array[2].Direction = ParameterDirection.Output;
			int num2 = DbHelperSQL.RunProcedure("UP_GenerateUserNoByColumnId", array, out num, null);
			return array[2].Value.ToString();
		}

		// Token: 0x0600030F RID: 783 RVA: 0x000515EC File Offset: 0x000505EC
		public string GetUserNameByIdCard(string IdCard)
		{
			string sqlstring = " select a.UserNo from  UserInfos a  where a.NewCardId=@NewCardId ";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@NewCardId", SqlDbType.NVarChar, 200)
			};
			array[0].Value = IdCard;
			object single = DbHelperSQL.GetSingle(sqlstring, array, null);
			return (string)single;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00051640 File Offset: 0x00050640
		public DataSet GetBirthDay(string month, string columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT UserID,TName,MobilePhone,isnull(Birthday,'') Birthday FROM  UserInfos  WHERE IsDelete=0");
			stringBuilder.Append(" AND ColumnId=" + columnId);
			if (!month.Equals(""))
			{
				stringBuilder.Append(string.Format(" AND charindex('-{0}-',Birthday)>0", month.Trim()));
			}
			stringBuilder.Append(" ORDER BY\r\n       MONTH(\r\n           CASE \r\n                WHEN ISDATE(Birthday) = 1 THEN Birthday\r\n                ELSE '9999-12-30'\r\n           END\r\n       ),\r\n       DAY(\r\n           CASE \r\n                WHEN ISDATE(Birthday) = 1 THEN Birthday\r\n                ELSE '9999-12-30'\r\n           END\r\n       )");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x000516B8 File Offset: 0x000506B8
		public bool? Transfer_Teacher(Guid UserId, int NewcolumnId, string Newcolumnpath)
		{
			int num = 6;
			object single = DbHelperSQL.GetSingle(string.Format("SELECT RoleId from aspnet_Roles WHERE ColumnID={0} AND RoleName='Teacher'", NewcolumnId), DbHelperSQL.CommonConnection);
			bool? result;
			if (single == null || single.ToString() == "")
			{
				result = null;
			}
			else
			{
				UserInfos modelByUserId = this.GetModelByUserId(UserId);
				int num2 = 0;
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
					new SqlParameter("@NewcolumnId", SqlDbType.Int),
					new SqlParameter("@Newcolumnpath", SqlDbType.NVarChar, 255),
					new SqlParameter("@columnDepth", SqlDbType.Int),
					new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
					new SqlParameter("@OldColumnId", SqlDbType.Int)
				};
				array[0].Value = UserId;
				array[1].Value = NewcolumnId;
				array[2].Value = Newcolumnpath;
				array[3].Value = num;
				array[4].Value = new Guid(single.ToString());
				array[5].Value = modelByUserId.ColumnId;
				int num3 = DbHelperSQL.RunProcedure("UP_JC_Teacher_Transfer", array, out num2, DbHelperSQL.CommonConnection);
				if (num3 > 0)
				{
					result = new bool?(true);
				}
				else
				{
					result = new bool?(false);
				}
			}
			return result;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00051838 File Offset: 0x00050838
		public bool TransferTeacher(Guid userId, int oldColumnId, int newColumnId, string newColumnpath, Guid roleId, int roleLevle, int transferType)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NewcolumnId", SqlDbType.Int),
				new SqlParameter("@Newcolumnpath", SqlDbType.NVarChar, 255),
				new SqlParameter("@columnDepth", SqlDbType.Int),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OldColumnId", SqlDbType.Int),
				new SqlParameter("@TransferType", SqlDbType.Int)
			};
			array[0].Value = userId;
			array[1].Value = newColumnId;
			array[2].Value = newColumnpath;
			array[3].Value = roleLevle;
			array[4].Value = roleId;
			array[5].Value = oldColumnId;
			array[6].Value = transferType;
			int num2 = DbHelperSQL.RunProcedure("UP_Teacher_Transfer", array, out num, DbHelperSQL.CommonConnection);
			return num2 > 0;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0005195C File Offset: 0x0005095C
		public DataSet GetListCustom(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.AreaName ");
			stringBuilder.Append(" FROM UserInfos a left join BM_Areas b on a.ColumnId=b.ColumnID");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by a.TName");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x000519D0 File Offset: 0x000509D0
		public DataSet GetListByDept(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.*,c.DeptName ");
			stringBuilder.Append("FROM (SELECT * from UserInfos WHERE " + strWhere);
			stringBuilder.Append(") a LEFT JOIN JC_TeacherDept b ON a.UserNo=b.TeacherNo LEFT JOIN JC_Department c ON b.DeptId=c.ID ORDER BY c.OrderId desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00051A20 File Offset: 0x00050A20
		public bool ChangeOrgTeacher(Guid UserId, int ColumnId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = UserId;
			array[1].Value = ColumnId;
			DbHelperSQL.RunProcedure("ChangeOrg_teacher", array, out num, null);
			return num > 0;
		}
	}
}
