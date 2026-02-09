using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSBD.Model;
using YunEdu.DBUtility;

namespace XSBD.BLL
{
	// Token: 0x02000007 RID: 7
	public class BD_StudentInfo
	{
		// Token: 0x06000043 RID: 67 RVA: 0x000050E8 File Offset: 0x000032E8
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from BD_StudentInfo");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00005150 File Offset: 0x00003350
		public bool Add(BD_StudentInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into BD_StudentInfo(");
			stringBuilder.Append("Id,RegistrationId,ColumnId,ColumnPath,SchoolYear,StudentName,Sex,BirthDay,PoliticsCode,IdCardNo,ClassId,GradeId,NationCode,StudentCode,ToSchoolYear,HomeAddress,Phone,GraduateSchool,HeadTeacher,RegisterNo,PersonalDetail,Specialty,StuAssistNo,StuInClassNo,GradeOneMiddleScore,GradeOneFinalScore,IsRegistered,RegisteredTime,TelPhone,Contacts,IsExistInSystem,IsSendResisterInfo,SendRegisterTime,IsSendSuccessInfo,SendSuccessTime,Creator,CreateTime,CastResult,EnrollWay,AdmissionTicket,Photo,ClassNo,SchoolNo)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@RegistrationId,@ColumnId,@ColumnPath,@SchoolYear,@StudentName,@Sex,@BirthDay,@PoliticsCode,@IdCardNo,@ClassId,@GradeId,@NationCode,@StudentCode,@ToSchoolYear,@HomeAddress,@Phone,@GraduateSchool,@HeadTeacher,@RegisterNo,@PersonalDetail,@Specialty,@StuAssistNo,@StuInClassNo,@GradeOneMiddleScore,@GradeOneFinalScore,@IsRegistered,@RegisteredTime,@TelPhone,@Contacts,@IsExistInSystem,@IsSendResisterInfo,@SendRegisterTime,@IsSendSuccessInfo,@SendSuccessTime,@Creator,@CreateTime,@CastResult,@EnrollWay,@AdmissionTicket,@Photo,@ClassNo,@SchoolNo)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RegistrationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@StudentName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Sex", SqlDbType.NVarChar, 2),
				new SqlParameter("@BirthDay", SqlDbType.DateTime),
				new SqlParameter("@PoliticsCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NationCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 30),
				new SqlParameter("@ToSchoolYear", SqlDbType.DateTime),
				new SqlParameter("@HomeAddress", SqlDbType.NVarChar, 255),
				new SqlParameter("@Phone", SqlDbType.NVarChar, 20),
				new SqlParameter("@GraduateSchool", SqlDbType.NVarChar, 255),
				new SqlParameter("@HeadTeacher", SqlDbType.NVarChar, 50),
				new SqlParameter("@RegisterNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@PersonalDetail", SqlDbType.NVarChar, -1),
				new SqlParameter("@Specialty", SqlDbType.NVarChar, -1),
				new SqlParameter("@StuAssistNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@StuInClassNo", SqlDbType.NVarChar, 10),
				new SqlParameter("@GradeOneMiddleScore", SqlDbType.Decimal, 5),
				new SqlParameter("@GradeOneFinalScore", SqlDbType.Decimal, 5),
				new SqlParameter("@IsRegistered", SqlDbType.Bit, 1),
				new SqlParameter("@RegisteredTime", SqlDbType.DateTime),
				new SqlParameter("@TelPhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@Contacts", SqlDbType.NVarChar, 256),
				new SqlParameter("@IsExistInSystem", SqlDbType.Bit, 1),
				new SqlParameter("@IsSendResisterInfo", SqlDbType.Bit, 1),
				new SqlParameter("@SendRegisterTime", SqlDbType.DateTime),
				new SqlParameter("@IsSendSuccessInfo", SqlDbType.Bit, 1),
				new SqlParameter("@SendSuccessTime", SqlDbType.DateTime),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CastResult", SqlDbType.Int),
				new SqlParameter("@EnrollWay", SqlDbType.NVarChar, 250),
				new SqlParameter("@AdmissionTicket", SqlDbType.NVarChar, 30),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 250),
				new SqlParameter("@ClassNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@SchoolNo", SqlDbType.NVarChar, 30)
			};
			array[0].Value = model.Id;
			array[1].Value = model.RegistrationId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.SchoolYear;
			array[5].Value = model.StudentName;
			array[6].Value = model.Sex;
			array[7].Value = model.BirthDay;
			array[8].Value = model.PoliticsCode;
			array[9].Value = model.IdCardNo;
			array[10].Value = model.ClassId;
			array[11].Value = model.GradeId;
			array[12].Value = model.NationCode;
			array[13].Value = model.StudentCode;
			array[14].Value = model.ToSchoolYear;
			array[15].Value = model.HomeAddress;
			array[16].Value = model.Phone;
			array[17].Value = model.GraduateSchool;
			array[18].Value = model.HeadTeacher;
			array[19].Value = model.RegisterNo;
			array[20].Value = model.PersonalDetail;
			array[21].Value = model.Specialty;
			array[22].Value = model.StuAssistNo;
			array[23].Value = model.StuInClassNo;
			array[24].Value = model.GradeOneMiddleScore;
			array[25].Value = model.GradeOneFinalScore;
			array[26].Value = model.IsRegistered;
			array[27].Value = model.RegisteredTime;
			array[28].Value = model.TelPhone;
			array[29].Value = model.Contacts;
			array[30].Value = model.IsExistInSystem;
			array[31].Value = model.IsSendResisterInfo;
			array[32].Value = model.SendRegisterTime;
			array[33].Value = model.IsSendSuccessInfo;
			array[34].Value = model.SendSuccessTime;
			array[35].Value = model.Creator;
			array[36].Value = model.CreateTime;
			array[37].Value = model.CastResult;
			array[38].Value = model.EnrollWay;
			array[39].Value = model.AdmissionTicket;
			array[40].Value = model.Photo;
			array[41].Value = model.ClassNo;
			array[42].Value = model.SchoolNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000057E0 File Offset: 0x000039E0
		public bool Update(BD_StudentInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update BD_StudentInfo set ");
			stringBuilder.Append("RegistrationId=@RegistrationId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("StudentName=@StudentName,");
			stringBuilder.Append("Sex=@Sex,");
			stringBuilder.Append("BirthDay=@BirthDay,");
			stringBuilder.Append("PoliticsCode=@PoliticsCode,");
			stringBuilder.Append("IdCardNo=@IdCardNo,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("NationCode=@NationCode,");
			stringBuilder.Append("StudentCode=@StudentCode,");
			stringBuilder.Append("ToSchoolYear=@ToSchoolYear,");
			stringBuilder.Append("HomeAddress=@HomeAddress,");
			stringBuilder.Append("Phone=@Phone,");
			stringBuilder.Append("GraduateSchool=@GraduateSchool,");
			stringBuilder.Append("HeadTeacher=@HeadTeacher,");
			stringBuilder.Append("RegisterNo=@RegisterNo,");
			stringBuilder.Append("PersonalDetail=@PersonalDetail,");
			stringBuilder.Append("Specialty=@Specialty,");
			stringBuilder.Append("StuAssistNo=@StuAssistNo,");
			stringBuilder.Append("StuInClassNo=@StuInClassNo,");
			stringBuilder.Append("GradeOneMiddleScore=@GradeOneMiddleScore,");
			stringBuilder.Append("GradeOneFinalScore=@GradeOneFinalScore,");
			stringBuilder.Append("IsRegistered=@IsRegistered,");
			stringBuilder.Append("RegisteredTime=@RegisteredTime,");
			stringBuilder.Append("TelPhone=@TelPhone,");
			stringBuilder.Append("Contacts=@Contacts,");
			stringBuilder.Append("IsExistInSystem=@IsExistInSystem,");
			stringBuilder.Append("IsSendResisterInfo=@IsSendResisterInfo,");
			stringBuilder.Append("SendRegisterTime=@SendRegisterTime,");
			stringBuilder.Append("IsSendSuccessInfo=@IsSendSuccessInfo,");
			stringBuilder.Append("SendSuccessTime=@SendSuccessTime,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CastResult=@CastResult,");
			stringBuilder.Append("EnrollWay=@EnrollWay,");
			stringBuilder.Append("AdmissionTicket=@AdmissionTicket,");
			stringBuilder.Append("Photo=@Photo,");
			stringBuilder.Append("ClassNo=@ClassNo,");
			stringBuilder.Append("SchoolNo=@SchoolNo,");
			stringBuilder.Append("SummerNum=@SummerNum,");
			stringBuilder.Append("SummerSize=@SummerSize,");
			stringBuilder.Append("AutumnSize=@AutumnSize,");
			stringBuilder.Append("AutumnNum=@AutumnNum,");
			stringBuilder.Append("IsStay=@IsStay");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RegistrationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@StudentName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Sex", SqlDbType.NVarChar, 2),
				new SqlParameter("@BirthDay", SqlDbType.DateTime),
				new SqlParameter("@PoliticsCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NationCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 30),
				new SqlParameter("@ToSchoolYear", SqlDbType.DateTime),
				new SqlParameter("@HomeAddress", SqlDbType.NVarChar, 255),
				new SqlParameter("@Phone", SqlDbType.NVarChar, 20),
				new SqlParameter("@GraduateSchool", SqlDbType.NVarChar, 255),
				new SqlParameter("@HeadTeacher", SqlDbType.NVarChar, 50),
				new SqlParameter("@RegisterNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@PersonalDetail", SqlDbType.NVarChar, -1),
				new SqlParameter("@Specialty", SqlDbType.NVarChar, -1),
				new SqlParameter("@StuAssistNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@StuInClassNo", SqlDbType.NVarChar, 10),
				new SqlParameter("@GradeOneMiddleScore", SqlDbType.Decimal, 5),
				new SqlParameter("@GradeOneFinalScore", SqlDbType.Decimal, 5),
				new SqlParameter("@IsRegistered", SqlDbType.Bit, 1),
				new SqlParameter("@RegisteredTime", SqlDbType.DateTime),
				new SqlParameter("@TelPhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@Contacts", SqlDbType.NVarChar, 256),
				new SqlParameter("@IsExistInSystem", SqlDbType.Bit, 1),
				new SqlParameter("@IsSendResisterInfo", SqlDbType.Bit, 1),
				new SqlParameter("@SendRegisterTime", SqlDbType.DateTime),
				new SqlParameter("@IsSendSuccessInfo", SqlDbType.Bit, 1),
				new SqlParameter("@SendSuccessTime", SqlDbType.DateTime),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CastResult", SqlDbType.Int),
				new SqlParameter("@EnrollWay", SqlDbType.NVarChar, 250),
				new SqlParameter("@AdmissionTicket", SqlDbType.NVarChar, 30),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 250),
				new SqlParameter("@ClassNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@SchoolNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@SummerSize", SqlDbType.NVarChar, 50),
				new SqlParameter("@SummerNum", SqlDbType.Int),
				new SqlParameter("@AutumnSize", SqlDbType.NVarChar, 50),
				new SqlParameter("@AutumnNum", SqlDbType.Int),
				new SqlParameter("@IsStay", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.RegistrationId;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.StudentName;
			array[5].Value = model.Sex;
			array[6].Value = model.BirthDay;
			array[7].Value = model.PoliticsCode;
			array[8].Value = model.IdCardNo;
			array[9].Value = model.ClassId;
			array[10].Value = model.GradeId;
			array[11].Value = model.NationCode;
			array[12].Value = model.StudentCode;
			array[13].Value = model.ToSchoolYear;
			array[14].Value = model.HomeAddress;
			array[15].Value = model.Phone;
			array[16].Value = model.GraduateSchool;
			array[17].Value = model.HeadTeacher;
			array[18].Value = model.RegisterNo;
			array[19].Value = model.PersonalDetail;
			array[20].Value = model.Specialty;
			array[21].Value = model.StuAssistNo;
			array[22].Value = model.StuInClassNo;
			array[23].Value = model.GradeOneMiddleScore;
			array[24].Value = model.GradeOneFinalScore;
			array[25].Value = model.IsRegistered;
			array[26].Value = model.RegisteredTime;
			array[27].Value = model.TelPhone;
			array[28].Value = model.Contacts;
			array[29].Value = model.IsExistInSystem;
			array[30].Value = model.IsSendResisterInfo;
			array[31].Value = model.SendRegisterTime;
			array[32].Value = model.IsSendSuccessInfo;
			array[33].Value = model.SendSuccessTime;
			array[34].Value = model.Creator;
			array[35].Value = model.CreateTime;
			array[36].Value = model.Id;
			array[37].Value = model.CastResult;
			array[38].Value = model.EnrollWay;
			array[39].Value = model.AdmissionTicket;
			array[40].Value = model.Photo;
			array[41].Value = model.ClassNo;
			array[42].Value = model.SchoolNo;
			array[43].Value = model.SummerSize;
			array[44].Value = model.SummerNum;
			array[45].Value = model.AutumnSize;
			array[46].Value = model.AutumnNum;
			array[47].Value = model.IsStay;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00006144 File Offset: 0x00004344
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BD_StudentInfo ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000061C4 File Offset: 0x000043C4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BD_StudentInfo ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00006220 File Offset: 0x00004420
		public BD_StudentInfo GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from BD_StudentInfo ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			BD_StudentInfo bd_StudentInfo = new BD_StudentInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			BD_StudentInfo result;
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

		// Token: 0x06000049 RID: 73 RVA: 0x000062D8 File Offset: 0x000044D8
		public BD_StudentInfo DataRowToModel(DataRow row)
		{
			BD_StudentInfo bd_StudentInfo = new BD_StudentInfo();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					bd_StudentInfo.Id = new Guid(row["Id"].ToString());
				}
				if (row["RegistrationId"] != null && row["RegistrationId"].ToString() != "")
				{
					bd_StudentInfo.RegistrationId = new Guid(row["RegistrationId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					bd_StudentInfo.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					bd_StudentInfo.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					bd_StudentInfo.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["StudentName"] != null)
				{
					bd_StudentInfo.StudentName = row["StudentName"].ToString();
				}
				if (row["Sex"] != null)
				{
					bd_StudentInfo.Sex = row["Sex"].ToString();
				}
				if (row["BirthDay"] != null && row["BirthDay"].ToString() != "")
				{
					bd_StudentInfo.BirthDay = new DateTime?(DateTime.Parse(row["BirthDay"].ToString()));
				}
				if (row["PoliticsCode"] != null)
				{
					bd_StudentInfo.PoliticsCode = row["PoliticsCode"].ToString();
				}
				if (row["IdCardNo"] != null)
				{
					bd_StudentInfo.IdCardNo = row["IdCardNo"].ToString();
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					bd_StudentInfo.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					bd_StudentInfo.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["NationCode"] != null)
				{
					bd_StudentInfo.NationCode = row["NationCode"].ToString();
				}
				if (row["StudentCode"] != null)
				{
					bd_StudentInfo.StudentCode = row["StudentCode"].ToString();
				}
				if (row["ToSchoolYear"] != null && row["ToSchoolYear"].ToString() != "")
				{
					bd_StudentInfo.ToSchoolYear = new DateTime?(DateTime.Parse(row["ToSchoolYear"].ToString()));
				}
				if (row["HomeAddress"] != null)
				{
					bd_StudentInfo.HomeAddress = row["HomeAddress"].ToString();
				}
				if (row["Phone"] != null)
				{
					bd_StudentInfo.Phone = row["Phone"].ToString();
				}
				if (row["GraduateSchool"] != null)
				{
					bd_StudentInfo.GraduateSchool = row["GraduateSchool"].ToString();
				}
				if (row["HeadTeacher"] != null)
				{
					bd_StudentInfo.HeadTeacher = row["HeadTeacher"].ToString();
				}
				if (row["RegisterNo"] != null)
				{
					bd_StudentInfo.RegisterNo = row["RegisterNo"].ToString();
				}
				if (row["PersonalDetail"] != null)
				{
					bd_StudentInfo.PersonalDetail = row["PersonalDetail"].ToString();
				}
				if (row["Specialty"] != null)
				{
					bd_StudentInfo.Specialty = row["Specialty"].ToString();
				}
				if (row["StuAssistNo"] != null)
				{
					bd_StudentInfo.StuAssistNo = row["StuAssistNo"].ToString();
				}
				if (row["StuInClassNo"] != null)
				{
					bd_StudentInfo.StuInClassNo = row["StuInClassNo"].ToString();
				}
				if (row["GradeOneMiddleScore"] != null && row["GradeOneMiddleScore"].ToString() != "")
				{
					bd_StudentInfo.GradeOneMiddleScore = new decimal?(decimal.Parse(row["GradeOneMiddleScore"].ToString()));
				}
				if (row["GradeOneFinalScore"] != null && row["GradeOneFinalScore"].ToString() != "")
				{
					bd_StudentInfo.GradeOneFinalScore = new decimal?(decimal.Parse(row["GradeOneFinalScore"].ToString()));
				}
				if (row["IsRegistered"] != null && row["IsRegistered"].ToString() != "")
				{
					if (row["IsRegistered"].ToString() == "1" || row["IsRegistered"].ToString().ToLower() == "true")
					{
						bd_StudentInfo.IsRegistered = true;
					}
					else
					{
						bd_StudentInfo.IsRegistered = false;
					}
				}
				if (row["RegisteredTime"] != null && row["RegisteredTime"].ToString() != "")
				{
					bd_StudentInfo.RegisteredTime = new DateTime?(DateTime.Parse(row["RegisteredTime"].ToString()));
				}
				if (row["TelPhone"] != null)
				{
					bd_StudentInfo.TelPhone = row["TelPhone"].ToString();
				}
				if (row["Contacts"] != null)
				{
					bd_StudentInfo.Contacts = row["Contacts"].ToString();
				}
				if (row["IsExistInSystem"] != null && row["IsExistInSystem"].ToString() != "")
				{
					if (row["IsExistInSystem"].ToString() == "1" || row["IsExistInSystem"].ToString().ToLower() == "true")
					{
						bd_StudentInfo.IsExistInSystem = true;
					}
					else
					{
						bd_StudentInfo.IsExistInSystem = false;
					}
				}
				if (row["IsSendResisterInfo"] != null && row["IsSendResisterInfo"].ToString() != "")
				{
					if (row["IsSendResisterInfo"].ToString() == "1" || row["IsSendResisterInfo"].ToString().ToLower() == "true")
					{
						bd_StudentInfo.IsSendResisterInfo = true;
					}
					else
					{
						bd_StudentInfo.IsSendResisterInfo = false;
					}
				}
				if (row["SendRegisterTime"] != null && row["SendRegisterTime"].ToString() != "")
				{
					bd_StudentInfo.SendRegisterTime = new DateTime?(DateTime.Parse(row["SendRegisterTime"].ToString()));
				}
				if (row["IsSendSuccessInfo"] != null && row["IsSendSuccessInfo"].ToString() != "")
				{
					if (row["IsSendSuccessInfo"].ToString() == "1" || row["IsSendSuccessInfo"].ToString().ToLower() == "true")
					{
						bd_StudentInfo.IsSendSuccessInfo = true;
					}
					else
					{
						bd_StudentInfo.IsSendSuccessInfo = false;
					}
				}
				if (row["SendSuccessTime"] != null && row["SendSuccessTime"].ToString() != "")
				{
					bd_StudentInfo.SendSuccessTime = new DateTime?(DateTime.Parse(row["SendSuccessTime"].ToString()));
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					bd_StudentInfo.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					bd_StudentInfo.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CastResult"] != null && row["CastResult"].ToString() != "")
				{
					bd_StudentInfo.CastResult = int.Parse(row["CastResult"].ToString());
				}
				if (row["EnrollWay"] != null)
				{
					bd_StudentInfo.EnrollWay = row["EnrollWay"].ToString();
				}
				if (row["AdmissionTicket"] != null)
				{
					bd_StudentInfo.AdmissionTicket = row["AdmissionTicket"].ToString();
				}
				if (row["Photo"] != null)
				{
					bd_StudentInfo.Photo = row["Photo"].ToString();
				}
				if (row["ClassNo"] != null)
				{
					bd_StudentInfo.ClassNo = row["ClassNo"].ToString();
				}
				if (row["SchoolNo"] != null)
				{
					bd_StudentInfo.SchoolNo = row["SchoolNo"].ToString();
				}
				if (row["SummerSize"] != null)
				{
					bd_StudentInfo.SummerSize = row["SummerSize"].ToString();
				}
				if (row["SummerNum"] != null && row["SummerNum"].ToString() != "")
				{
					bd_StudentInfo.SummerNum = new int?(int.Parse(row["SummerNum"].ToString()));
				}
				if (row["AutumnSize"] != null)
				{
					bd_StudentInfo.AutumnSize = row["AutumnSize"].ToString();
				}
				if (row["AutumnNum"] != null && row["AutumnNum"].ToString() != "")
				{
					bd_StudentInfo.AutumnNum = new int?(int.Parse(row["AutumnNum"].ToString()));
				}
				if (row["IsStay"] != null && row["IsStay"].ToString() != "")
				{
					if (row["IsStay"].ToString() == "1" || row["IsStay"].ToString().ToLower() == "true")
					{
						bd_StudentInfo.IsStay = true;
					}
					else
					{
						bd_StudentInfo.IsStay = false;
					}
				}
			}
			return bd_StudentInfo;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00006FAC File Offset: 0x000051AC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select *");
			stringBuilder.Append(" FROM BD_StudentInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00007014 File Offset: 0x00005214
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" *");
			stringBuilder.Append(" FROM BD_StudentInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000070C0 File Offset: 0x000052C0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM BD_StudentInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00007134 File Offset: 0x00005334
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from BD_StudentInfo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000071F8 File Offset: 0x000053F8
		public BD_StudentInfo GetModel(string IdCardNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from BD_StudentInfo ");
			stringBuilder.Append(" where IdCardNo=@IdCardNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 30)
			};
			array[0].Value = IdCardNo;
			BD_StudentInfo bd_StudentInfo = new BD_StudentInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			BD_StudentInfo result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				bd_StudentInfo = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
				BD_Registration bd_Registration = new BD_Registration();
				BD_Registration model = bd_Registration.GetModel(bd_StudentInfo.RegistrationId);
				if (model != null && model.IsEnable)
				{
					result = bd_StudentInfo;
				}
				else
				{
					result = null;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000072E4 File Offset: 0x000054E4
		public bool SaveAllInfo(ArrayList sql)
		{
			try
			{
				if (DbHelperSQL.ExecuteSqlTran(sql, null) > 0)
				{
					return true;
				}
			}
			catch (Exception)
			{
			}
			return false;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00007328 File Offset: 0x00005528
		public DataSet Get_Site_list(string _where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from Site_Dictionary");
			if (_where.Trim() != "")
			{
				stringBuilder.Append(" where " + _where);
			}
			stringBuilder.Append(" order by DictTextOrder");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00007390 File Offset: 0x00005590
		public DataSet ExeclOut(string _where)
		{
			string text = "SELECT RegisterNo AS '报名号',StudentName AS '姓名',CastResult AS '投档成绩', GraduateSchool AS '录取方式',\r\n            Contacts AS '联系方式',EnrollWay AS '毕业初中', (case when sex='2' then '女' else '男' end) AS '性别',\r\n            AdmissionTicket AS '准考证号',IdCardNo AS '身份证号',SchoolNo as '校号',ClassNo as '班号', \r\n            (case IsStay when 1  then '是' else '否' end) AS '住宿',SummerSize as 夏装尺码,SummerNum as 夏装数量\r\n            ,AutumnSize as 秋装尺码,AutumnNum as 秋装数量,ShenGao 身高,YaoWei 腰围\r\n            FROM dbo.BD_StudentInfo a left join  BD_SpecialSize b on a.ID=b.BD_Id";
			if (_where.Trim() != "")
			{
				text = text + " where " + _where;
			}
			text += " order by RegisterNo";
			return DbHelperSQL.Query(text, null);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000073E4 File Offset: 0x000055E4
		public DataTable ExeclSize(int columnId)
		{
			string text = string.Format("SELECT b.*,a.*\r\n            FROM   (\r\n                       SELECT ROW_NUMBER() OVER(ORDER BY SummerSize) AS RowNum,\r\n                              SummerSize 夏装尺码,\r\n                              SUM(SummerNum) 夏装数量\r\n                       FROM   BD_StudentInfo\r\n                       WHERE  SummerSize IS NOT NULL AND ColumnId={0}\r\n                       GROUP BY\r\n                              SummerSize\r\n                   )b\r\n                   FULL OUTER JOIN (\r\n                            SELECT ROW_NUMBER() OVER(ORDER BY AutumnSize) AS RowNum,\r\n                                   AutumnSize 秋装尺码 ,\r\n                                   SUM(AutumnNum)秋装数量\r\n                            FROM   BD_StudentInfo\r\n                            WHERE  AutumnSize IS NOT NULL AND ColumnId={0}\r\n                            GROUP BY\r\n                                   AutumnSize\r\n                        )a\r\n                        ON  a.RowNum = b.RowNum", columnId);
			return DbHelperSQL.Query(text.ToString(), null).Tables[0];
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00007420 File Offset: 0x00005620
		public DataSet Enroll_School(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select Count(*) as Count,GraduateSchool as AreaName,RegistrationId from BD_StudentInfo ");
			if (where.Trim() != "")
			{
				stringBuilder.Append(" where " + where);
			}
			stringBuilder.Append(" group by GraduateSchool,RegistrationId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
