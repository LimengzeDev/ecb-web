using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000076 RID: 118
	public class UserInfos
	{
		// Token: 0x060007C5 RID: 1989 RVA: 0x00078114 File Offset: 0x00076314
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

		// Token: 0x060007C6 RID: 1990 RVA: 0x00078178 File Offset: 0x00076378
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

		// Token: 0x060007C7 RID: 1991 RVA: 0x00078C20 File Offset: 0x00076E20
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

		// Token: 0x060007C8 RID: 1992 RVA: 0x00079708 File Offset: 0x00077908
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

		// Token: 0x060007C9 RID: 1993 RVA: 0x0007A1F0 File Offset: 0x000783F0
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

		// Token: 0x060007CA RID: 1994 RVA: 0x0007A250 File Offset: 0x00078450
		public bool DeleteList(string UserInfoIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserInfos ");
			stringBuilder.Append(" where UserInfoID in (" + UserInfoIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0007A2AC File Offset: 0x000784AC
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

		// Token: 0x060007CC RID: 1996 RVA: 0x0007C13C File Offset: 0x0007A33C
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

		// Token: 0x060007CD RID: 1997 RVA: 0x0007DFA4 File Offset: 0x0007C1A4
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

		// Token: 0x060007CE RID: 1998 RVA: 0x0007FE08 File Offset: 0x0007E008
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

		// Token: 0x060007CF RID: 1999 RVA: 0x00081C6C File Offset: 0x0007FE6C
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

		// Token: 0x060007D0 RID: 2000 RVA: 0x00083AD4 File Offset: 0x00081CD4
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

		// Token: 0x060007D1 RID: 2001 RVA: 0x00083B3C File Offset: 0x00081D3C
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

		// Token: 0x060007D2 RID: 2002 RVA: 0x00083C00 File Offset: 0x00081E00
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

		// Token: 0x060007D3 RID: 2003 RVA: 0x00083C70 File Offset: 0x00081E70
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

		// Token: 0x060007D4 RID: 2004 RVA: 0x00083D04 File Offset: 0x00081F04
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

		// Token: 0x060007D5 RID: 2005 RVA: 0x00083D58 File Offset: 0x00081F58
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

		// Token: 0x060007D6 RID: 2006 RVA: 0x00083DD0 File Offset: 0x00081FD0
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

		// Token: 0x060007D7 RID: 2007 RVA: 0x00083E44 File Offset: 0x00082044
		public DataSet GetListByDept(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.*,c.DeptName ");
			stringBuilder.Append("FROM (SELECT * from UserInfos WHERE " + strWhere);
			stringBuilder.Append(") a LEFT JOIN JC_TeacherDept b ON a.UserNo=b.TeacherNo LEFT JOIN JC_Department c ON b.DeptId=c.ID ORDER BY c.OrderId desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00083E94 File Offset: 0x00082094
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

		// Token: 0x060007D9 RID: 2009 RVA: 0x00083F14 File Offset: 0x00082114
		public UserInfos GetUserModel(Guid UserID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 UserInfoID,UserID,UserNo,ColumnPath,TName,CengYongMing,NameQuanPin,Sex,Birthday,NationalID,PoliticalID,NativeID,UserPhoto,IdCard,Telephone,Email,WorkingTime,QualificationID,GraduateSchool,GraduateTime,MajorName,OtherQualificationID,OtherQualificationGetWay,DegreeID,UserTypeID,UserTypeName,AsCurrentJobTime,IsGetHeadmasterZGZ,GetHeadmasterZGZTime,HeadmasterCultivateCollege,IsGetHeadmasterAdvanceCultivateHGZ,GetHeadmasterAdvanceCultivateHGZTime,HeadmasterAdvanceCultivateCollege,IsPassSchool,SchoolPassBy,SchoolPassTime,SchoolPassComments,IsPassCounty,CountyPassBy,CountyPassTime,CountyPassComments,IsPassCity,CitylPassTime,CityPassBy,CityPassComments,IsPassProvince,ProvincePassBy,ProvincePassTime,ProvincePassComments,IsDelete,LastEditBy,LastEditDate,UserPwd,MobilePhone,StudyDegreeID,StudyQualificationID,TeachingSubject,SubjectHeader,EliteTeacher,GPNCTeacher,MBZZTeacher,TGTeacher,IsEnabledEdit,LastGraduateSchool,LastGraduateTime,LastMajorName,ZGZType,FirstDegreeID,UserStatus,ColumnId,NewCardId,IsMinBan,IsDeleted,UserQQ,StatusTime,isOrg from UserInfos ");
			stringBuilder.Append(" where UserID=@UserID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			UserInfos userInfos = new UserInfos();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			UserInfos result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x00083FCC File Offset: 0x000821CC
		public UserInfos DataRowToModel(DataRow row)
		{
			UserInfos userInfos = new UserInfos();
			if (row != null)
			{
				if (row["UserInfoID"] != null && row["UserInfoID"].ToString() != "")
				{
					userInfos.UserInfoID = new Guid(row["UserInfoID"].ToString());
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					userInfos.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["UserNo"] != null)
				{
					userInfos.UserNo = row["UserNo"].ToString();
				}
				if (row["ColumnPath"] != null)
				{
					userInfos.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TName"] != null)
				{
					userInfos.TName = row["TName"].ToString();
				}
				if (row["CengYongMing"] != null)
				{
					userInfos.CengYongMing = row["CengYongMing"].ToString();
				}
				if (row["NameQuanPin"] != null)
				{
					userInfos.NameQuanPin = row["NameQuanPin"].ToString();
				}
				if (row["Sex"] != null)
				{
					userInfos.Sex = row["Sex"].ToString();
				}
				if (row["Birthday"] != null)
				{
					userInfos.Birthday = row["Birthday"].ToString();
				}
				if (row["NationalID"] != null && row["NationalID"].ToString() != "")
				{
					userInfos.NationalID = int.Parse(row["NationalID"].ToString());
				}
				if (row["PoliticalID"] != null && row["PoliticalID"].ToString() != "")
				{
					userInfos.PoliticalID = int.Parse(row["PoliticalID"].ToString());
				}
				if (row["NativeID"] != null)
				{
					userInfos.NativeID = row["NativeID"].ToString();
				}
				if (row["UserPhoto"] != null)
				{
					userInfos.UserPhoto = row["UserPhoto"].ToString();
				}
				if (row["IdCard"] != null)
				{
					userInfos.IdCard = row["IdCard"].ToString();
				}
				if (row["Telephone"] != null)
				{
					userInfos.Telephone = row["Telephone"].ToString();
				}
				if (row["Email"] != null)
				{
					userInfos.Email = row["Email"].ToString();
				}
				if (row["WorkingTime"] != null && row["WorkingTime"].ToString() != "")
				{
					userInfos.WorkingTime = new DateTime?(DateTime.Parse(row["WorkingTime"].ToString()));
				}
				if (row["QualificationID"] != null && row["QualificationID"].ToString() != "")
				{
					userInfos.QualificationID = int.Parse(row["QualificationID"].ToString());
				}
				if (row["GraduateSchool"] != null)
				{
					userInfos.GraduateSchool = row["GraduateSchool"].ToString();
				}
				if (row["GraduateTime"] != null && row["GraduateTime"].ToString() != "")
				{
					userInfos.GraduateTime = new DateTime?(DateTime.Parse(row["GraduateTime"].ToString()));
				}
				if (row["MajorName"] != null)
				{
					userInfos.MajorName = row["MajorName"].ToString();
				}
				if (row["OtherQualificationID"] != null && row["OtherQualificationID"].ToString() != "")
				{
					userInfos.OtherQualificationID = new int?(int.Parse(row["OtherQualificationID"].ToString()));
				}
				if (row["OtherQualificationGetWay"] != null && row["OtherQualificationGetWay"].ToString() != "")
				{
					userInfos.OtherQualificationGetWay = new int?(int.Parse(row["OtherQualificationGetWay"].ToString()));
				}
				if (row["DegreeID"] != null && row["DegreeID"].ToString() != "")
				{
					userInfos.DegreeID = int.Parse(row["DegreeID"].ToString());
				}
				if (row["UserTypeID"] != null && row["UserTypeID"].ToString() != "")
				{
					userInfos.UserTypeID = int.Parse(row["UserTypeID"].ToString());
				}
				if (row["UserTypeName"] != null)
				{
					userInfos.UserTypeName = row["UserTypeName"].ToString();
				}
				if (row["AsCurrentJobTime"] != null && row["AsCurrentJobTime"].ToString() != "")
				{
					userInfos.AsCurrentJobTime = new DateTime?(DateTime.Parse(row["AsCurrentJobTime"].ToString()));
				}
				if (row["IsGetHeadmasterZGZ"] != null && row["IsGetHeadmasterZGZ"].ToString() != "")
				{
					if (row["IsGetHeadmasterZGZ"].ToString() == "1" || row["IsGetHeadmasterZGZ"].ToString().ToLower() == "true")
					{
						userInfos.IsGetHeadmasterZGZ = new bool?(true);
					}
					else
					{
						userInfos.IsGetHeadmasterZGZ = new bool?(false);
					}
				}
				if (row["GetHeadmasterZGZTime"] != null && row["GetHeadmasterZGZTime"].ToString() != "")
				{
					userInfos.GetHeadmasterZGZTime = new DateTime?(DateTime.Parse(row["GetHeadmasterZGZTime"].ToString()));
				}
				if (row["HeadmasterCultivateCollege"] != null)
				{
					userInfos.HeadmasterCultivateCollege = row["HeadmasterCultivateCollege"].ToString();
				}
				if (row["IsGetHeadmasterAdvanceCultivateHGZ"] != null && row["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() != "")
				{
					if (row["IsGetHeadmasterAdvanceCultivateHGZ"].ToString() == "1" || row["IsGetHeadmasterAdvanceCultivateHGZ"].ToString().ToLower() == "true")
					{
						userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(true);
					}
					else
					{
						userInfos.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(false);
					}
				}
				if (row["GetHeadmasterAdvanceCultivateHGZTime"] != null && row["GetHeadmasterAdvanceCultivateHGZTime"].ToString() != "")
				{
					userInfos.GetHeadmasterAdvanceCultivateHGZTime = new DateTime?(DateTime.Parse(row["GetHeadmasterAdvanceCultivateHGZTime"].ToString()));
				}
				if (row["HeadmasterAdvanceCultivateCollege"] != null)
				{
					userInfos.HeadmasterAdvanceCultivateCollege = row["HeadmasterAdvanceCultivateCollege"].ToString();
				}
				if (row["IsPassSchool"] != null && row["IsPassSchool"].ToString() != "")
				{
					if (row["IsPassSchool"].ToString() == "1" || row["IsPassSchool"].ToString().ToLower() == "true")
					{
						userInfos.IsPassSchool = true;
					}
					else
					{
						userInfos.IsPassSchool = false;
					}
				}
				if (row["SchoolPassBy"] != null && row["SchoolPassBy"].ToString() != "")
				{
					userInfos.SchoolPassBy = new Guid(row["SchoolPassBy"].ToString());
				}
				if (row["SchoolPassTime"] != null && row["SchoolPassTime"].ToString() != "")
				{
					userInfos.SchoolPassTime = new DateTime?(DateTime.Parse(row["SchoolPassTime"].ToString()));
				}
				if (row["SchoolPassComments"] != null)
				{
					userInfos.SchoolPassComments = row["SchoolPassComments"].ToString();
				}
				if (row["IsPassCounty"] != null && row["IsPassCounty"].ToString() != "")
				{
					if (row["IsPassCounty"].ToString() == "1" || row["IsPassCounty"].ToString().ToLower() == "true")
					{
						userInfos.IsPassCounty = true;
					}
					else
					{
						userInfos.IsPassCounty = false;
					}
				}
				if (row["CountyPassBy"] != null && row["CountyPassBy"].ToString() != "")
				{
					userInfos.CountyPassBy = new Guid(row["CountyPassBy"].ToString());
				}
				if (row["CountyPassTime"] != null && row["CountyPassTime"].ToString() != "")
				{
					userInfos.CountyPassTime = new DateTime?(DateTime.Parse(row["CountyPassTime"].ToString()));
				}
				if (row["CountyPassComments"] != null)
				{
					userInfos.CountyPassComments = row["CountyPassComments"].ToString();
				}
				if (row["IsPassCity"] != null && row["IsPassCity"].ToString() != "")
				{
					if (row["IsPassCity"].ToString() == "1" || row["IsPassCity"].ToString().ToLower() == "true")
					{
						userInfos.IsPassCity = true;
					}
					else
					{
						userInfos.IsPassCity = false;
					}
				}
				if (row["CitylPassTime"] != null && row["CitylPassTime"].ToString() != "")
				{
					userInfos.CitylPassTime = new DateTime?(DateTime.Parse(row["CitylPassTime"].ToString()));
				}
				if (row["CityPassBy"] != null && row["CityPassBy"].ToString() != "")
				{
					userInfos.CityPassBy = new Guid(row["CityPassBy"].ToString());
				}
				if (row["CityPassComments"] != null)
				{
					userInfos.CityPassComments = row["CityPassComments"].ToString();
				}
				if (row["IsPassProvince"] != null && row["IsPassProvince"].ToString() != "")
				{
					if (row["IsPassProvince"].ToString() == "1" || row["IsPassProvince"].ToString().ToLower() == "true")
					{
						userInfos.IsPassProvince = true;
					}
					else
					{
						userInfos.IsPassProvince = false;
					}
				}
				if (row["ProvincePassBy"] != null && row["ProvincePassBy"].ToString() != "")
				{
					userInfos.ProvincePassBy = new Guid(row["ProvincePassBy"].ToString());
				}
				if (row["ProvincePassTime"] != null && row["ProvincePassTime"].ToString() != "")
				{
					userInfos.ProvincePassTime = new DateTime?(DateTime.Parse(row["ProvincePassTime"].ToString()));
				}
				if (row["ProvincePassComments"] != null)
				{
					userInfos.ProvincePassComments = row["ProvincePassComments"].ToString();
				}
				if (row["IsDelete"] != null && row["IsDelete"].ToString() != "")
				{
					if (row["IsDelete"].ToString() == "1" || row["IsDelete"].ToString().ToLower() == "true")
					{
						userInfos.IsDelete = true;
					}
					else
					{
						userInfos.IsDelete = false;
					}
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					userInfos.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					userInfos.LastEditDate = DateTime.Parse(row["LastEditDate"].ToString());
				}
				if (row["UserPwd"] != null)
				{
					userInfos.UserPwd = row["UserPwd"].ToString();
				}
				if (row["MobilePhone"] != null)
				{
					userInfos.MobilePhone = row["MobilePhone"].ToString();
				}
				if (row["StudyDegreeID"] != null && row["StudyDegreeID"].ToString() != "")
				{
					userInfos.StudyDegreeID = new int?(int.Parse(row["StudyDegreeID"].ToString()));
				}
				if (row["StudyQualificationID"] != null && row["StudyQualificationID"].ToString() != "")
				{
					userInfos.StudyQualificationID = new int?(int.Parse(row["StudyQualificationID"].ToString()));
				}
				if (row["TeachingSubject"] != null)
				{
					userInfos.TeachingSubject = row["TeachingSubject"].ToString();
				}
				if (row["SubjectHeader"] != null)
				{
					userInfos.SubjectHeader = row["SubjectHeader"].ToString();
				}
				if (row["EliteTeacher"] != null)
				{
					userInfos.EliteTeacher = row["EliteTeacher"].ToString();
				}
				if (row["GPNCTeacher"] != null && row["GPNCTeacher"].ToString() != "")
				{
					if (row["GPNCTeacher"].ToString() == "1" || row["GPNCTeacher"].ToString().ToLower() == "true")
					{
						userInfos.GPNCTeacher = true;
					}
					else
					{
						userInfos.GPNCTeacher = false;
					}
				}
				if (row["MBZZTeacher"] != null && row["MBZZTeacher"].ToString() != "")
				{
					if (row["MBZZTeacher"].ToString() == "1" || row["MBZZTeacher"].ToString().ToLower() == "true")
					{
						userInfos.MBZZTeacher = true;
					}
					else
					{
						userInfos.MBZZTeacher = false;
					}
				}
				if (row["TGTeacher"] != null && row["TGTeacher"].ToString() != "")
				{
					if (row["TGTeacher"].ToString() == "1" || row["TGTeacher"].ToString().ToLower() == "true")
					{
						userInfos.TGTeacher = true;
					}
					else
					{
						userInfos.TGTeacher = false;
					}
				}
				if (row["IsEnabledEdit"] != null && row["IsEnabledEdit"].ToString() != "")
				{
					if (row["IsEnabledEdit"].ToString() == "1" || row["IsEnabledEdit"].ToString().ToLower() == "true")
					{
						userInfos.IsEnabledEdit = new bool?(true);
					}
					else
					{
						userInfos.IsEnabledEdit = new bool?(false);
					}
				}
				if (row["LastGraduateSchool"] != null)
				{
					userInfos.LastGraduateSchool = row["LastGraduateSchool"].ToString();
				}
				if (row["LastGraduateTime"] != null && row["LastGraduateTime"].ToString() != "")
				{
					userInfos.LastGraduateTime = new DateTime?(DateTime.Parse(row["LastGraduateTime"].ToString()));
				}
				if (row["LastMajorName"] != null)
				{
					userInfos.LastMajorName = row["LastMajorName"].ToString();
				}
				if (row["ZGZType"] != null)
				{
					userInfos.ZGZType = row["ZGZType"].ToString();
				}
				if (row["FirstDegreeID"] != null && row["FirstDegreeID"].ToString() != "")
				{
					userInfos.FirstDegreeID = new int?(int.Parse(row["FirstDegreeID"].ToString()));
				}
				if (row["UserStatus"] != null && row["UserStatus"].ToString() != "")
				{
					userInfos.UserStatus = new int?(int.Parse(row["UserStatus"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					userInfos.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["NewCardId"] != null)
				{
					userInfos.NewCardId = row["NewCardId"].ToString();
				}
				if (row["IsMinBan"] != null && row["IsMinBan"].ToString() != "")
				{
					if (row["IsMinBan"].ToString() == "1" || row["IsMinBan"].ToString().ToLower() == "true")
					{
						userInfos.IsMinBan = true;
					}
					else
					{
						userInfos.IsMinBan = false;
					}
				}
				if (row["IsDeleted"] != null && row["IsDeleted"].ToString() != "")
				{
					if (row["IsDeleted"].ToString() == "1" || row["IsDeleted"].ToString().ToLower() == "true")
					{
						userInfos.IsDeleted = true;
					}
					else
					{
						userInfos.IsDeleted = false;
					}
				}
				if (row["UserQQ"] != null)
				{
					userInfos.UserQQ = row["UserQQ"].ToString();
				}
				if (row["StatusTime"] != null && row["StatusTime"].ToString() != "")
				{
					userInfos.StatusTime = new DateTime?(DateTime.Parse(row["StatusTime"].ToString()));
				}
				if (row["isOrg"] != null)
				{
					userInfos.isOrg = row["isOrg"].ToString();
				}
			}
			return userInfos;
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x000856C8 File Offset: 0x000838C8
		public DataSet GetManager(Guid termId, Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.UserID,UserNo,a.TName Name,a.UserPhoto Photo,a.Birthday,a.MobilePhone,a.UserTypeName,'('+c.DeptName+')' DeptName,(SELECT AreaName FROM  dbo.BM_Areas WHERE ColumnID=a.ColumnId) AreaName,");
			stringBuilder.Append("(SELECT UserSummary FROM dbo.UserInfos_Summarys WHERE UserId=a.UserID) UserSummary ,");
			stringBuilder.Append("ClassName=(stuff((select '，' + ClassName FROM dbo.JC_ClassInfos WHERE ID IN (SELECT ClassID from JC_Subjects WHERE TeacherNo = a.UserNo AND StatusCode=1 AND TermID='" + termId + "') ORDER BY OrderId for xml path('')),1,1,'')),");
			stringBuilder.Append("SubjectName=(stuff((select ','+ DictText FROM dbo.Site_Dictionary WHERE DictValue IN (SELECT SubjectCode from JC_Subjects WHERE TeacherNo = a.UserNo  AND StatusCode=1  AND TermID='" + termId + "') and DictTypeId=28 FOR xml path('')),1,1,''))");
			stringBuilder.Append("FROM dbo.UserInfos a  LEFT JOIN dbo.JC_TeacherDept b ON a.UserNo=b.TeacherNo ");
			stringBuilder.Append(" LEFT JOIN dbo.JC_Department c ON c.ID=b.DeptId  WHERE a.UserID='" + userId + "'");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
