using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200005C RID: 92
	public class UserInfos
	{
		// Token: 0x060004EF RID: 1263 RVA: 0x0004FA74 File Offset: 0x0004DC74
		public UserInfos()
		{
			string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			this._EduYunConnection[0] = connectionString;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0004FAB4 File Offset: 0x0004DCB4
		public bool Exists(Guid UserInfoID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserInfoID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserInfoID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UserInfos_Exists", array, out num2, this._EduYunConnection);
			return num == 1;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0004FB04 File Offset: 0x0004DD04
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
				new SqlParameter("@ZGZType", SqlDbType.Int, 4),
				new SqlParameter("@FirstDegreeID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@NewCardId", SqlDbType.VarChar, 20),
				new SqlParameter("@IsMinBan", SqlDbType.Bit, 1),
				new SqlParameter("@IsDeleted", SqlDbType.Bit, 1),
				new SqlParameter("@UserQQ", SqlDbType.VarChar, 20),
				new SqlParameter("@UserStatus", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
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
			int num;
			DbHelperSQL.RunProcedure("UserInfos_ADD", array, out num, this._EduYunConnection);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00050544 File Offset: 0x0004E744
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
				new SqlParameter("@ZGZType", SqlDbType.Int, 4),
				new SqlParameter("@FirstDegreeID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@NewCardId", SqlDbType.VarChar, 20),
				new SqlParameter("@IsMinBan", SqlDbType.Bit, 1),
				new SqlParameter("@IsDeleted", SqlDbType.Bit, 1),
				new SqlParameter("@UserQQ", SqlDbType.VarChar, 20),
				new SqlParameter("@UserStatus", SqlDbType.Int, 4)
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
			DbHelperSQL.RunProcedure("UserInfos_UpdateUnique", array, out num, this._EduYunConnection);
			return num > 0;
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00050F90 File Offset: 0x0004F190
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
				new SqlParameter("@ZGZType", SqlDbType.Int, 4),
				new SqlParameter("@FirstDegreeID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@NewCardId", SqlDbType.VarChar, 20),
				new SqlParameter("@IsMinBan", SqlDbType.Bit, 1),
				new SqlParameter("@IsDeleted", SqlDbType.Bit, 1),
				new SqlParameter("@UserQQ", SqlDbType.VarChar, 20),
				new SqlParameter("@UserStatus", SqlDbType.Int, 4)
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
			DbHelperSQL.RunProcedure("UserInfos_Update", array, out num, this._EduYunConnection);
			return num > 0;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000519DC File Offset: 0x0004FBDC
		public bool Delete(Guid UserInfoID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserInfoID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserInfoID;
			DbHelperSQL.RunProcedure("UserInfos_Delete", array, out num, this._EduYunConnection);
			return num > 0;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00051A30 File Offset: 0x0004FC30
		public bool DeleteList(string UserInfoIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserInfos ");
			stringBuilder.Append(" where UserInfoID in (" + UserInfoIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), this._EduYunConnection);
			return num > 0;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00051A80 File Offset: 0x0004FC80
		public UserInfos GetModelByIdCard(string IdCard)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@IdCard", SqlDbType.NVarChar, 100)
			};
			array[0].Value = IdCard;
			UserInfos userInfos = new UserInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_GetModelByIdCard", array, "ds", this._EduYunConnection);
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
					userInfos.WorkingTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["WorkingTime"].ToString());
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
					userInfos.SchoolPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString());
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
					userInfos.CountyPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString());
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
					userInfos.CitylPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString());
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
					userInfos.ProvincePassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString());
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
				if (dataSet.Tables[0].Rows[0]["ZGZType"].ToString() != "")
				{
					userInfos.ZGZType = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ZGZType"].ToString()));
				}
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
				userInfos.UserQQ = dataSet.Tables[0].Rows[0]["UserQQ"].ToString();
				return userInfos;
			}
			return null;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00053588 File Offset: 0x00051788
		public UserInfos GetModelByUserId(Guid UserID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			UserInfos userInfos = new UserInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_GetModelByUserId", array, "ds", this._EduYunConnection);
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
					userInfos.WorkingTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["WorkingTime"].ToString());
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
					userInfos.SchoolPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString());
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
					userInfos.CountyPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString());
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
					userInfos.CitylPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString());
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
					userInfos.ProvincePassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString());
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
				if (dataSet.Tables[0].Rows[0]["ZGZType"].ToString() != "")
				{
					userInfos.ZGZType = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ZGZType"].ToString()));
				}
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
				userInfos.UserQQ = dataSet.Tables[0].Rows[0]["UserQQ"].ToString();
				return userInfos;
			}
			return null;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00055094 File Offset: 0x00053294
		public UserInfos GetModelByUserNo(string userNO)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserNo", SqlDbType.VarChar, 20)
			};
			array[0].Value = userNO;
			UserInfos userInfos = new UserInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_GetModelByUserNo", array, "ds", this._EduYunConnection);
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
					userInfos.WorkingTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["WorkingTime"].ToString());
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
					userInfos.SchoolPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString());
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
					userInfos.CountyPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString());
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
					userInfos.CitylPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString());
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
					userInfos.ProvincePassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString());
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
				if (dataSet.Tables[0].Rows[0]["ZGZType"].ToString() != "")
				{
					userInfos.ZGZType = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ZGZType"].ToString()));
				}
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
				userInfos.UserQQ = dataSet.Tables[0].Rows[0]["UserQQ"].ToString();
				return userInfos;
			}
			return null;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00056B9C File Offset: 0x00054D9C
		public UserInfos GetModelByNewCardId(string NewCardId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@NewCardId", SqlDbType.VarChar, 20)
			};
			array[0].Value = NewCardId;
			UserInfos userInfos = new UserInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_GetModelByNewCardId", array, "ds", this._EduYunConnection);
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
					userInfos.WorkingTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["WorkingTime"].ToString());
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
					userInfos.SchoolPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString());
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
					userInfos.CountyPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString());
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
					userInfos.CitylPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString());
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
					userInfos.ProvincePassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString());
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
				if (dataSet.Tables[0].Rows[0]["ZGZType"].ToString() != "")
				{
					userInfos.ZGZType = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ZGZType"].ToString()));
				}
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
				userInfos.UserQQ = dataSet.Tables[0].Rows[0]["UserQQ"].ToString();
				return userInfos;
			}
			return null;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000586A4 File Offset: 0x000568A4
		public UserInfos GetModel(Guid UserInfoID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserInfoID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserInfoID;
			UserInfos userInfos = new UserInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_GetModel", array, "ds", this._EduYunConnection);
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
					userInfos.WorkingTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["WorkingTime"].ToString());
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
					userInfos.SchoolPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["SchoolPassTime"].ToString());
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
					userInfos.CountyPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString());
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
					userInfos.CitylPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["CitylPassTime"].ToString());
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
					userInfos.ProvincePassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString());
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
				if (dataSet.Tables[0].Rows[0]["ZGZType"].ToString() != "")
				{
					userInfos.ZGZType = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ZGZType"].ToString()));
				}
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
				userInfos.UserQQ = dataSet.Tables[0].Rows[0]["UserQQ"].ToString();
				return userInfos;
			}
			return null;
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0005A1B0 File Offset: 0x000583B0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select *");
			stringBuilder.Append(" FROM UserInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), this._EduYunConnection);
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0005A210 File Offset: 0x00058410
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
			return DbHelperSQL.Query(stringBuilder.ToString(), this._EduYunConnection);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0005A2BC File Offset: 0x000584BC
		public int GetCountByStr(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(0) FROM UserInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return (int)DbHelperSQL.GetSingle(stringBuilder.ToString(), this._EduYunConnection);
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0005A318 File Offset: 0x00058518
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
			DbHelperSQL.RunProcedure("UP_GenerateUserNoByColumnId", array, out num, this._EduYunConnection);
			return array[2].Value.ToString();
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0005A3A4 File Offset: 0x000585A4
		public string GetUserNameByIdCard(string IdCard)
		{
			string sqlstring = " select a.UserNo from  UserInfos a  where a.NewCardId=@NewCardId ";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@NewCardId", SqlDbType.NVarChar, 200)
			};
			array[0].Value = IdCard;
			object single = DbHelperSQL.GetSingle(sqlstring, array, this._EduYunConnection);
			return (string)single;
		}

		// Token: 0x04000015 RID: 21
		private string[] _EduYunConnection = new string[1];
	}
}
