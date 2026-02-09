using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000031 RID: 49
	public class JC_StudentInfos : IJC_StudentInfos
	{
		// Token: 0x0600028D RID: 653 RVA: 0x00029C1C File Offset: 0x00027E1C
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_StudentInfos_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00029C80 File Offset: 0x00027E80
		public bool Add(JC_StudentInfos model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 30),
				new SqlParameter("@StudentName", SqlDbType.NVarChar, 10),
				new SqlParameter("@Sex", SqlDbType.NChar, 1),
				new SqlParameter("@BirthDay", SqlDbType.DateTime),
				new SqlParameter("@AreaCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@Native", SqlDbType.NVarChar, 50),
				new SqlParameter("@NationCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@NationalityCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CardTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@GATQW", SqlDbType.NVarChar, 10),
				new SqlParameter("@PoliticsCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@HealthStatusCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@BloodTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 500),
				new SqlParameter("@NamePY", SqlDbType.NVarChar, 100),
				new SqlParameter("@UsedName", SqlDbType.NVarChar, 10),
				new SqlParameter("@IdCardIndate", SqlDbType.NVarChar, 10),
				new SqlParameter("@RegisteredPlace", SqlDbType.NVarChar, 100),
				new SqlParameter("@RegisteredTypeCode", SqlDbType.NChar, 1),
				new SqlParameter("@Specialty", SqlDbType.NVarChar, 200),
				new SqlParameter("@StuAssistNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@StuInClassNo", SqlDbType.NVarChar, 10),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ToSchoolYear", SqlDbType.DateTime),
				new SqlParameter("@ToSchoolCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@AttendSchoolCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StudentSourceCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CurrentAddress", SqlDbType.NVarChar, 255),
				new SqlParameter("@CommunicateAddress", SqlDbType.NVarChar, 255),
				new SqlParameter("@HomeAddress", SqlDbType.NVarChar, 255),
				new SqlParameter("@TelPhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@PostalCode", SqlDbType.NVarChar, 6),
				new SqlParameter("@Email", SqlDbType.NVarChar, 50),
				new SqlParameter("@HomePage", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsOnlyChild", SqlDbType.Bit, 1),
				new SqlParameter("@IsPreschoolEdu", SqlDbType.Bit, 1),
				new SqlParameter("@IsLeftChildrenCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsToCityWorkers", SqlDbType.Bit, 1),
				new SqlParameter("@IsAccompanyingChildren", SqlDbType.Bit, 1),
				new SqlParameter("@IsOrphan", SqlDbType.Bit, 1),
				new SqlParameter("@IsMartyr", SqlDbType.Bit, 1),
				new SqlParameter("@WithClassCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@DisabilityTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsGovBuyDegree", SqlDbType.Bit, 1),
				new SqlParameter("@IsApplySupport", SqlDbType.Bit, 1),
				new SqlParameter("@IsHaveSubsidy", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolDistance", SqlDbType.NVarChar, 10),
				new SqlParameter("@TrafficModesCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsBySchoolBus", SqlDbType.Bit, 1),
				new SqlParameter("@RegisterDate", SqlDbType.DateTime),
				new SqlParameter("@IsGraduation", SqlDbType.Bit, 1),
				new SqlParameter("@GraduationDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@PassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PassDate", SqlDbType.DateTime),
				new SqlParameter("@StatusCode", SqlDbType.NChar, 10),
				new SqlParameter("@AbormalStatus", SqlDbType.Int, 4),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@SelfIntroduction", SqlDbType.NVarChar),
				new SqlParameter("@MyPhoto", SqlDbType.NVarChar),
				new SqlParameter("@Honors", SqlDbType.NVarChar),
				new SqlParameter("@Hobby", SqlDbType.NVarChar, 255),
				new SqlParameter("@Characters", SqlDbType.NVarChar, 100),
				new SqlParameter("@Ambition", SqlDbType.NVarChar, 255),
				new SqlParameter("@StuInSchoolNo", SqlDbType.NVarChar, 10),
				new SqlParameter("@Motto", SqlDbType.NVarChar, 500)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.StudentCode;
			array[4].Value = model.StudentName;
			array[5].Value = model.Sex;
			array[6].Value = model.BirthDay;
			array[7].Value = model.AreaCode;
			array[8].Value = model.Native;
			array[9].Value = model.NationCode;
			array[10].Value = model.NationalityCode;
			array[11].Value = model.CardTypeCode;
			array[12].Value = model.IdCardNo;
			array[13].Value = model.GATQW;
			array[14].Value = model.PoliticsCode;
			array[15].Value = model.HealthStatusCode;
			array[16].Value = model.BloodTypeCode;
			array[17].Value = model.Photo;
			array[18].Value = model.NamePY;
			array[19].Value = model.UsedName;
			array[20].Value = model.IdCardIndate;
			array[21].Value = model.RegisteredPlace;
			array[22].Value = model.RegisteredTypeCode;
			array[23].Value = model.Specialty;
			array[24].Value = model.StuAssistNo;
			array[25].Value = model.StuInClassNo;
			array[26].Value = model.GradeID;
			array[27].Value = model.ClassID;
			array[28].Value = model.ToSchoolYear;
			array[29].Value = model.ToSchoolCode;
			array[30].Value = model.AttendSchoolCode;
			array[31].Value = model.StudentSourceCode;
			array[32].Value = model.CurrentAddress;
			array[33].Value = model.CommunicateAddress;
			array[34].Value = model.HomeAddress;
			array[35].Value = model.TelPhone;
			array[36].Value = model.PostalCode;
			array[37].Value = model.Email;
			array[38].Value = model.HomePage;
			array[39].Value = model.IsOnlyChild;
			array[40].Value = model.IsPreschoolEdu;
			array[41].Value = model.IsLeftChildrenCode;
			array[42].Value = model.IsToCityWorkers;
			array[43].Value = model.IsAccompanyingChildren;
			array[44].Value = model.IsOrphan;
			array[45].Value = model.IsMartyr;
			array[46].Value = model.WithClassCode;
			array[47].Value = model.DisabilityTypeCode;
			array[48].Value = model.IsGovBuyDegree;
			array[49].Value = model.IsApplySupport;
			array[50].Value = model.IsHaveSubsidy;
			array[51].Value = model.SchoolDistance;
			array[52].Value = model.TrafficModesCode;
			array[53].Value = model.IsBySchoolBus;
			array[54].Value = model.RegisterDate;
			array[55].Value = model.IsGraduation;
			array[56].Value = model.GraduationDesc;
			array[57].Value = model.CreateUserId;
			array[58].Value = model.CreateDate;
			array[59].Value = model.PassBy;
			array[60].Value = model.PassDate;
			if (string.IsNullOrEmpty(model.StatusCode))
			{
				array[61].Value = "1";
			}
			else
			{
				array[61].Value = model.StatusCode;
			}
			array[62].Value = model.AbormalStatus;
			array[63].Value = model.SchoolYear;
			array[64].Value = model.UserName;
			array[65].Value = model.SelfIntroduction;
			array[66].Value = model.MyPhoto;
			array[67].Value = model.Honors;
			array[68].Value = model.Hobby;
			array[69].Value = model.Characters;
			array[70].Value = model.Ambition;
			array[71].Value = model.StuInSchoolNo;
			array[72].Value = model.Motto;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_StudentInfos_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0002A6E4 File Offset: 0x000288E4
		public bool Update(JC_StudentInfos model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 30),
				new SqlParameter("@StudentName", SqlDbType.NVarChar, 10),
				new SqlParameter("@Sex", SqlDbType.NChar, 1),
				new SqlParameter("@BirthDay", SqlDbType.DateTime),
				new SqlParameter("@AreaCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@Native", SqlDbType.NVarChar, 50),
				new SqlParameter("@NationCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@NationalityCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CardTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@GATQW", SqlDbType.NVarChar, 10),
				new SqlParameter("@PoliticsCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@HealthStatusCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@BloodTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 500),
				new SqlParameter("@NamePY", SqlDbType.NVarChar, 100),
				new SqlParameter("@UsedName", SqlDbType.NVarChar, 10),
				new SqlParameter("@IdCardIndate", SqlDbType.NVarChar, 10),
				new SqlParameter("@RegisteredPlace", SqlDbType.NVarChar, 100),
				new SqlParameter("@RegisteredTypeCode", SqlDbType.NChar, 1),
				new SqlParameter("@Specialty", SqlDbType.NVarChar, 200),
				new SqlParameter("@StuAssistNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@StuInClassNo", SqlDbType.NVarChar, 10),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ToSchoolYear", SqlDbType.DateTime),
				new SqlParameter("@ToSchoolCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@AttendSchoolCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StudentSourceCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CurrentAddress", SqlDbType.NVarChar, 255),
				new SqlParameter("@CommunicateAddress", SqlDbType.NVarChar, 255),
				new SqlParameter("@HomeAddress", SqlDbType.NVarChar, 255),
				new SqlParameter("@TelPhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@PostalCode", SqlDbType.NVarChar, 6),
				new SqlParameter("@Email", SqlDbType.NVarChar, 50),
				new SqlParameter("@HomePage", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsOnlyChild", SqlDbType.Bit, 1),
				new SqlParameter("@IsPreschoolEdu", SqlDbType.Bit, 1),
				new SqlParameter("@IsLeftChildrenCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsToCityWorkers", SqlDbType.Bit, 1),
				new SqlParameter("@IsAccompanyingChildren", SqlDbType.Bit, 1),
				new SqlParameter("@IsOrphan", SqlDbType.Bit, 1),
				new SqlParameter("@IsMartyr", SqlDbType.Bit, 1),
				new SqlParameter("@WithClassCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@DisabilityTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsGovBuyDegree", SqlDbType.Bit, 1),
				new SqlParameter("@IsApplySupport", SqlDbType.Bit, 1),
				new SqlParameter("@IsHaveSubsidy", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolDistance", SqlDbType.NVarChar, 10),
				new SqlParameter("@TrafficModesCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsBySchoolBus", SqlDbType.Bit, 1),
				new SqlParameter("@RegisterDate", SqlDbType.DateTime),
				new SqlParameter("@IsGraduation", SqlDbType.Bit, 1),
				new SqlParameter("@GraduationDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@PassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PassDate", SqlDbType.DateTime),
				new SqlParameter("@StatusCode", SqlDbType.NChar, 10),
				new SqlParameter("@AbormalStatus", SqlDbType.Int, 4),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@SelfIntroduction", SqlDbType.NVarChar),
				new SqlParameter("@MyPhoto", SqlDbType.NVarChar),
				new SqlParameter("@Honors", SqlDbType.NVarChar),
				new SqlParameter("@Hobby", SqlDbType.NVarChar, 255),
				new SqlParameter("@Characters", SqlDbType.NVarChar, 100),
				new SqlParameter("@Ambition", SqlDbType.NVarChar, 255),
				new SqlParameter("@StuInSchoolNo", SqlDbType.NVarChar, 10),
				new SqlParameter("@Motto", SqlDbType.NVarChar, 500)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.StudentCode;
			array[4].Value = model.StudentName;
			array[5].Value = model.Sex;
			array[6].Value = model.BirthDay;
			array[7].Value = model.AreaCode;
			array[8].Value = model.Native;
			array[9].Value = model.NationCode;
			array[10].Value = model.NationalityCode;
			array[11].Value = model.CardTypeCode;
			array[12].Value = model.IdCardNo;
			array[13].Value = model.GATQW;
			array[14].Value = model.PoliticsCode;
			array[15].Value = model.HealthStatusCode;
			array[16].Value = model.BloodTypeCode;
			array[17].Value = model.Photo;
			array[18].Value = model.NamePY;
			array[19].Value = model.UsedName;
			array[20].Value = model.IdCardIndate;
			array[21].Value = model.RegisteredPlace;
			array[22].Value = model.RegisteredTypeCode;
			array[23].Value = model.Specialty;
			array[24].Value = model.StuAssistNo;
			array[25].Value = model.StuInClassNo;
			array[26].Value = model.GradeID;
			array[27].Value = model.ClassID;
			array[28].Value = model.ToSchoolYear;
			array[29].Value = model.ToSchoolCode;
			array[30].Value = model.AttendSchoolCode;
			array[31].Value = model.StudentSourceCode;
			array[32].Value = model.CurrentAddress;
			array[33].Value = model.CommunicateAddress;
			array[34].Value = model.HomeAddress;
			array[35].Value = model.TelPhone;
			array[36].Value = model.PostalCode;
			array[37].Value = model.Email;
			array[38].Value = model.HomePage;
			array[39].Value = model.IsOnlyChild;
			array[40].Value = model.IsPreschoolEdu;
			array[41].Value = model.IsLeftChildrenCode;
			array[42].Value = model.IsToCityWorkers;
			array[43].Value = model.IsAccompanyingChildren;
			array[44].Value = model.IsOrphan;
			array[45].Value = model.IsMartyr;
			array[46].Value = model.WithClassCode;
			array[47].Value = model.DisabilityTypeCode;
			array[48].Value = model.IsGovBuyDegree;
			array[49].Value = model.IsApplySupport;
			array[50].Value = model.IsHaveSubsidy;
			array[51].Value = model.SchoolDistance;
			array[52].Value = model.TrafficModesCode;
			array[53].Value = model.IsBySchoolBus;
			array[54].Value = model.RegisterDate;
			array[55].Value = model.IsGraduation;
			array[56].Value = model.GraduationDesc;
			array[57].Value = model.CreateUserId;
			array[58].Value = model.CreateDate;
			if (model.PassBy == Guid.Empty)
			{
				array[59].Value = DBNull.Value;
			}
			else
			{
				array[59].Value = model.PassBy;
			}
			array[60].Value = model.PassDate;
			array[61].Value = model.StatusCode;
			array[62].Value = model.AbormalStatus;
			array[63].Value = model.SchoolYear;
			array[64].Value = model.UserName;
			array[65].Value = model.SelfIntroduction;
			array[66].Value = model.MyPhoto;
			array[67].Value = model.Honors;
			array[68].Value = model.Hobby;
			array[69].Value = model.Characters;
			array[70].Value = model.Ambition;
			array[71].Value = model.StuInSchoolNo;
			array[72].Value = model.Motto;
			DbHelperSQL.RunProcedure("UP_JC_StudentInfos_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0002B150 File Offset: 0x00029350
		public bool Delete(Guid ID)
		{
			return false;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0002B164 File Offset: 0x00029364
		public bool DeleteList(string IDlist)
		{
			return false;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0002B178 File Offset: 0x00029378
		public JC_StudentInfos GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_StudentInfos jc_StudentInfos = new JC_StudentInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_StudentInfos_GetModel", array, "ds", null);
			JC_StudentInfos result;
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

		// Token: 0x06000293 RID: 659 RVA: 0x0002B214 File Offset: 0x00029414
		public JC_StudentInfos DataRowToModel(DataRow row)
		{
			JC_StudentInfos jc_StudentInfos = new JC_StudentInfos();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_StudentInfos.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jc_StudentInfos.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_StudentInfos.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["StudentCode"] != null)
				{
					jc_StudentInfos.StudentCode = row["StudentCode"].ToString();
				}
				if (row["StudentName"] != null)
				{
					jc_StudentInfos.StudentName = row["StudentName"].ToString();
				}
				if (row["Sex"] != null)
				{
					jc_StudentInfos.Sex = row["Sex"].ToString();
				}
				if (row["BirthDay"] != null && row["BirthDay"].ToString() != "")
				{
					jc_StudentInfos.BirthDay = new DateTime?(DateTime.Parse(row["BirthDay"].ToString()));
				}
				if (row["AreaCode"] != null)
				{
					jc_StudentInfos.AreaCode = row["AreaCode"].ToString();
				}
				if (row["Native"] != null)
				{
					jc_StudentInfos.Native = row["Native"].ToString();
				}
				if (row["NationCode"] != null)
				{
					jc_StudentInfos.NationCode = row["NationCode"].ToString();
				}
				if (row["NationalityCode"] != null)
				{
					jc_StudentInfos.NationalityCode = row["NationalityCode"].ToString();
				}
				if (row["CardTypeCode"] != null)
				{
					jc_StudentInfos.CardTypeCode = row["CardTypeCode"].ToString();
				}
				if (row["IdCardNo"] != null)
				{
					jc_StudentInfos.IdCardNo = row["IdCardNo"].ToString();
				}
				if (row["GATQW"] != null)
				{
					jc_StudentInfos.GATQW = row["GATQW"].ToString();
				}
				if (row["PoliticsCode"] != null)
				{
					jc_StudentInfos.PoliticsCode = row["PoliticsCode"].ToString();
				}
				if (row["HealthStatusCode"] != null)
				{
					jc_StudentInfos.HealthStatusCode = row["HealthStatusCode"].ToString();
				}
				if (row["BloodTypeCode"] != null)
				{
					jc_StudentInfos.BloodTypeCode = row["BloodTypeCode"].ToString();
				}
				if (row["Photo"] != null)
				{
					jc_StudentInfos.Photo = row["Photo"].ToString();
				}
				if (row["NamePY"] != null)
				{
					jc_StudentInfos.NamePY = row["NamePY"].ToString();
				}
				if (row["UsedName"] != null)
				{
					jc_StudentInfos.UsedName = row["UsedName"].ToString();
				}
				if (row["IdCardIndate"] != null)
				{
					jc_StudentInfos.IdCardIndate = row["IdCardIndate"].ToString();
				}
				if (row["RegisteredPlace"] != null)
				{
					jc_StudentInfos.RegisteredPlace = row["RegisteredPlace"].ToString();
				}
				if (row["RegisteredTypeCode"] != null)
				{
					jc_StudentInfos.RegisteredTypeCode = row["RegisteredTypeCode"].ToString();
				}
				if (row["Specialty"] != null)
				{
					jc_StudentInfos.Specialty = row["Specialty"].ToString();
				}
				if (row["StuAssistNo"] != null)
				{
					jc_StudentInfos.StuAssistNo = row["StuAssistNo"].ToString();
				}
				if (row["StuInClassNo"] != null)
				{
					jc_StudentInfos.StuInClassNo = row["StuInClassNo"].ToString();
				}
				if (row["GradeID"] != null && row["GradeID"].ToString() != "")
				{
					jc_StudentInfos.GradeID = new Guid(row["GradeID"].ToString());
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_StudentInfos.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["ToSchoolYear"] != null && row["ToSchoolYear"].ToString() != "")
				{
					jc_StudentInfos.ToSchoolYear = new DateTime?(DateTime.Parse(row["ToSchoolYear"].ToString()));
				}
				if (row["ToSchoolCode"] != null)
				{
					jc_StudentInfos.ToSchoolCode = row["ToSchoolCode"].ToString();
				}
				if (row["AttendSchoolCode"] != null)
				{
					jc_StudentInfos.AttendSchoolCode = row["AttendSchoolCode"].ToString();
				}
				if (row["StudentSourceCode"] != null)
				{
					jc_StudentInfos.StudentSourceCode = row["StudentSourceCode"].ToString();
				}
				if (row["CurrentAddress"] != null)
				{
					jc_StudentInfos.CurrentAddress = row["CurrentAddress"].ToString();
				}
				if (row["CommunicateAddress"] != null)
				{
					jc_StudentInfos.CommunicateAddress = row["CommunicateAddress"].ToString();
				}
				if (row["HomeAddress"] != null)
				{
					jc_StudentInfos.HomeAddress = row["HomeAddress"].ToString();
				}
				if (row["TelPhone"] != null)
				{
					jc_StudentInfos.TelPhone = row["TelPhone"].ToString();
				}
				if (row["PostalCode"] != null)
				{
					jc_StudentInfos.PostalCode = row["PostalCode"].ToString();
				}
				if (row["Email"] != null)
				{
					jc_StudentInfos.Email = row["Email"].ToString();
				}
				if (row["HomePage"] != null)
				{
					jc_StudentInfos.HomePage = row["HomePage"].ToString();
				}
				if (row["IsOnlyChild"] != null && row["IsOnlyChild"].ToString() != "")
				{
					if (row["IsOnlyChild"].ToString() == "1" || row["IsOnlyChild"].ToString().ToLower() == "true")
					{
						jc_StudentInfos.IsOnlyChild = true;
					}
					else
					{
						jc_StudentInfos.IsOnlyChild = false;
					}
				}
				if (row["IsPreschoolEdu"] != null && row["IsPreschoolEdu"].ToString() != "")
				{
					if (row["IsPreschoolEdu"].ToString() == "1" || row["IsPreschoolEdu"].ToString().ToLower() == "true")
					{
						jc_StudentInfos.IsPreschoolEdu = true;
					}
					else
					{
						jc_StudentInfos.IsPreschoolEdu = false;
					}
				}
				if (row["IsLeftChildrenCode"] != null)
				{
					jc_StudentInfos.IsLeftChildrenCode = row["IsLeftChildrenCode"].ToString();
				}
				if (row["IsToCityWorkers"] != null && row["IsToCityWorkers"].ToString() != "")
				{
					if (row["IsToCityWorkers"].ToString() == "1" || row["IsToCityWorkers"].ToString().ToLower() == "true")
					{
						jc_StudentInfos.IsToCityWorkers = true;
					}
					else
					{
						jc_StudentInfos.IsToCityWorkers = false;
					}
				}
				if (row["IsAccompanyingChildren"] != null && row["IsAccompanyingChildren"].ToString() != "")
				{
					if (row["IsAccompanyingChildren"].ToString() == "1" || row["IsAccompanyingChildren"].ToString().ToLower() == "true")
					{
						jc_StudentInfos.IsAccompanyingChildren = true;
					}
					else
					{
						jc_StudentInfos.IsAccompanyingChildren = false;
					}
				}
				if (row["IsOrphan"] != null && row["IsOrphan"].ToString() != "")
				{
					if (row["IsOrphan"].ToString() == "1" || row["IsOrphan"].ToString().ToLower() == "true")
					{
						jc_StudentInfos.IsOrphan = true;
					}
					else
					{
						jc_StudentInfos.IsOrphan = false;
					}
				}
				if (row["IsMartyr"] != null && row["IsMartyr"].ToString() != "")
				{
					if (row["IsMartyr"].ToString() == "1" || row["IsMartyr"].ToString().ToLower() == "true")
					{
						jc_StudentInfos.IsMartyr = true;
					}
					else
					{
						jc_StudentInfos.IsMartyr = false;
					}
				}
				if (row["WithClassCode"] != null)
				{
					jc_StudentInfos.WithClassCode = row["WithClassCode"].ToString();
				}
				if (row["DisabilityTypeCode"] != null)
				{
					jc_StudentInfos.DisabilityTypeCode = row["DisabilityTypeCode"].ToString();
				}
				if (row["IsGovBuyDegree"] != null && row["IsGovBuyDegree"].ToString() != "")
				{
					if (row["IsGovBuyDegree"].ToString() == "1" || row["IsGovBuyDegree"].ToString().ToLower() == "true")
					{
						jc_StudentInfos.IsGovBuyDegree = true;
					}
					else
					{
						jc_StudentInfos.IsGovBuyDegree = false;
					}
				}
				if (row["IsApplySupport"] != null && row["IsApplySupport"].ToString() != "")
				{
					if (row["IsApplySupport"].ToString() == "1" || row["IsApplySupport"].ToString().ToLower() == "true")
					{
						jc_StudentInfos.IsApplySupport = true;
					}
					else
					{
						jc_StudentInfos.IsApplySupport = false;
					}
				}
				if (row["IsHaveSubsidy"] != null && row["IsHaveSubsidy"].ToString() != "")
				{
					if (row["IsHaveSubsidy"].ToString() == "1" || row["IsHaveSubsidy"].ToString().ToLower() == "true")
					{
						jc_StudentInfos.IsHaveSubsidy = true;
					}
					else
					{
						jc_StudentInfos.IsHaveSubsidy = false;
					}
				}
				if (row["SchoolDistance"] != null)
				{
					jc_StudentInfos.SchoolDistance = row["SchoolDistance"].ToString();
				}
				if (row["TrafficModesCode"] != null)
				{
					jc_StudentInfos.TrafficModesCode = row["TrafficModesCode"].ToString();
				}
				if (row["IsBySchoolBus"] != null && row["IsBySchoolBus"].ToString() != "")
				{
					if (row["IsBySchoolBus"].ToString() == "1" || row["IsBySchoolBus"].ToString().ToLower() == "true")
					{
						jc_StudentInfos.IsBySchoolBus = true;
					}
					else
					{
						jc_StudentInfos.IsBySchoolBus = false;
					}
				}
				if (row["RegisterDate"] != null && row["RegisterDate"].ToString() != "")
				{
					jc_StudentInfos.RegisterDate = new DateTime?(DateTime.Parse(row["RegisterDate"].ToString()));
				}
				if (row["IsGraduation"] != null && row["IsGraduation"].ToString() != "")
				{
					if (row["IsGraduation"].ToString() == "1" || row["IsGraduation"].ToString().ToLower() == "true")
					{
						jc_StudentInfos.IsGraduation = true;
					}
					else
					{
						jc_StudentInfos.IsGraduation = false;
					}
				}
				if (row["GraduationDesc"] != null)
				{
					jc_StudentInfos.GraduationDesc = row["GraduationDesc"].ToString();
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					jc_StudentInfos.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jc_StudentInfos.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["PassBy"] != null && row["PassBy"].ToString() != "")
				{
					jc_StudentInfos.PassBy = new Guid(row["PassBy"].ToString());
				}
				if (row["PassDate"] != null && row["PassDate"].ToString() != "")
				{
					jc_StudentInfos.PassDate = new DateTime?(DateTime.Parse(row["PassDate"].ToString()));
				}
				if (row["StatusCode"] != null && row["StatusCode"].ToString() != "")
				{
					jc_StudentInfos.StatusCode = row["StatusCode"].ToString();
				}
				if (row["AbormalStatus"] != null && row["AbormalStatus"].ToString() != "")
				{
					jc_StudentInfos.AbormalStatus = new int?(int.Parse(row["AbormalStatus"].ToString()));
				}
				if (row["SchoolYear"] != null)
				{
					jc_StudentInfos.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["UserName"] != null)
				{
					jc_StudentInfos.UserName = row["UserName"].ToString();
				}
				if (row["SelfIntroduction"] != null)
				{
					jc_StudentInfos.SelfIntroduction = row["SelfIntroduction"].ToString();
				}
				if (row["MyPhoto"] != null)
				{
					jc_StudentInfos.MyPhoto = row["MyPhoto"].ToString();
				}
				if (row["Honors"] != null)
				{
					jc_StudentInfos.Honors = row["Honors"].ToString();
				}
				if (row["Hobby"] != null)
				{
					jc_StudentInfos.Hobby = row["Hobby"].ToString();
				}
				if (row["Characters"] != null)
				{
					jc_StudentInfos.Characters = row["Characters"].ToString();
				}
				if (row["Ambition"] != null)
				{
					jc_StudentInfos.Ambition = row["Ambition"].ToString();
				}
				if (row["StuInSchoolNo"] != null)
				{
					jc_StudentInfos.StuInSchoolNo = row["StuInSchoolNo"].ToString();
				}
				if (row["Motto"] != null)
				{
					jc_StudentInfos.Motto = row["Motto"].ToString();
				}
			}
			return jc_StudentInfos;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0002C4D4 File Offset: 0x0002A6D4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_StudentInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0002C53C File Offset: 0x0002A73C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_StudentInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0002C5E8 File Offset: 0x0002A7E8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_StudentInfos ");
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

		// Token: 0x06000297 RID: 663 RVA: 0x0002C65C File Offset: 0x0002A85C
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_StudentInfos T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0002C720 File Offset: 0x0002A920
		public bool ExistsByClassID(Guid ClassID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT COUNT(*) FROM JC_StudentInfos WHERE ClassID = '" + ClassID + "'");
			return DbHelperSQL.Exists(stringBuilder.ToString(), null);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0002C760 File Offset: 0x0002A960
		public JC_StudentInfos GetModel(string idCardNo)
		{
			DataSet list = this.GetList(string.Format("IdCardNo='{0}'", idCardNo));
			JC_StudentInfos result;
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(list.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0002C7D0 File Offset: 0x0002A9D0
		public JC_StudentInfos GetModelByCode(string StudentCode)
		{
			DataSet list = this.GetList(string.Format("StudentCode='{0}'", StudentCode));
			JC_StudentInfos result;
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(list.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0002C840 File Offset: 0x0002AA40
		public JC_StudentInfos GetModelByUserName(string userName)
		{
			JC_StudentInfos result;
			if (string.IsNullOrEmpty(userName))
			{
				result = null;
			}
			else
			{
				string sqlstring = "select * from JC_StudentInfos where UserName=@UserName";
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
				};
				array[0].Value = userName;
				DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
				if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
				{
					result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0002C8EC File Offset: 0x0002AAEC
		public JC_StudentInfos GetModelByIdCard(string IdCard)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 30)
			};
			array[0].Value = IdCard;
			string sqlstring = " select a.* from JC_StudentInfos a where a.IdCardNo=@IdCardNo ";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			JC_StudentInfos result;
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0002C980 File Offset: 0x0002AB80
		public bool Exists(string StudentCode)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 30)
			};
			array[0].Value = StudentCode;
			string sqlstring = " select a.StudentCode from JC_StudentInfos a where a.StudentCode=@StudentCode ";
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, null);
			return num == 1;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0002C9DC File Offset: 0x0002ABDC
		public DataSet GetListByParentsUserID(string UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT c.* FROM  JC_FamilyInfos a left join JC_StudentFamily b on a.ID=b.FamilyId left join JC_StudentInfos c  ON b.StudentId = c.ID WHERE a.UserId ='" + UserId + "'");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0002CA18 File Offset: 0x0002AC18
		public DataSet GetListByDict(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.DictText SexCName");
			stringBuilder.Append(" FROM JC_StudentInfos a left join Site_Dictionary b on a.Sex=b.DictValue and b.DictTypeId=27");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0002CA80 File Offset: 0x0002AC80
		public string GetUserName(string columnId, string enterSchoolYear)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EnterSchoolYear", SqlDbType.NVarChar, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = enterSchoolYear;
			array[1].Value = columnId;
			string sqlstring = "SELECT a.MaxStudentNum FROM JC_SchoolConfig a WHERE a.ColumnID=@ColumnId AND a.EnterSchoolYear=@EnterSchoolYear";
			object single = DbHelperSQL.GetSingle(sqlstring, array, null);
			int num = 0;
			if (single != null && !string.IsNullOrEmpty(single.ToString()))
			{
				int.TryParse(single.ToString(), out num);
			}
			num++;
			return enterSchoolYear.Substring(2, 2) + columnId + "1" + string.Format("{0:d4}", num);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0002CB38 File Offset: 0x0002AD38
		public DataSet GetAccountList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" a.ID,a.StudentName,d.AreaName,b.GradeName,c.ClassName,a.UserName,'' Pwd ");
			stringBuilder.Append(" from JC_StudentInfos a  ");
			stringBuilder.Append(" left join JC_GradeInfos b on a.GradeID=b.ID  ");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassID=c.ID  ");
			stringBuilder.Append(" left join BM_Areas d on a.ColumnId=d.ColumnID  ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (!string.IsNullOrEmpty(filedOrder))
			{
				stringBuilder.Append(" order by " + filedOrder);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0002CC14 File Offset: 0x0002AE14
		public DataSet GetListByClass(int top, string field, Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (top > 0)
			{
				stringBuilder.Append(" top " + top.ToString());
			}
			stringBuilder.Append(" " + field + " ");
			stringBuilder.Append(" from JC_StudentInfos where ClassID=@ClassID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = classId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0002CCBC File Offset: 0x0002AEBC
		public DataSet GetListByClass(Guid classId)
		{
			string sqlstring = "SELECT a.ID,a.StudentName,a.UserName,a.TelPhone,b.ClassName FROM dbo.JC_StudentInfos a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassID=b.ID WHERE a.ClassID=@ClassID";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = classId;
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0002CD08 File Offset: 0x0002AF08
		public DataSet GetListByGrade(Guid gradeId)
		{
			string sqlstring = "SELECT a.ID,a.StudentName,a.UserName,a.TelPhone,b.ClassName FROM dbo.JC_StudentInfos a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassID=b.ID WHERE a.GradeID=@GradeID";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = gradeId;
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0002CD54 File Offset: 0x0002AF54
		public DataSet GetListHavingParent(int top, Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top " + top + " a.ID UserId,a.StudentName Name,a.UserName,d.DPassword from JC_StudentInfos a left join aspnet_Membership d on a.ID=d.UserId where ClassID=@ClassID and ");
			stringBuilder.Append("exists(select * from JC_StudentFamily b left join JC_FamilyInfos c on b.FamilyId=c.ID where b.StudentId=a.ID and c.UserId is not null)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = classId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0002CDCC File Offset: 0x0002AFCC
		public void CreateTimetable(Guid termId, Guid studentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("delete from ecb_TimeTable_stu where TermID=@TermId and StudentId=@StudentId");
			stringBuilder.AppendLine("insert into ecb_TimeTable_stu select NEWID(),a.ColumnId,a.ColumnPath,a.TermID,b.ID,a.PlaceId,a.ClassId,c.ClassTypeCode,a.SubjectCode,null,a.TeacherId,a.Weekday,a.Number,GETDATE()");
			stringBuilder.AppendLine(" from ecb_TimeTable a left join JC_StudentInfos b on a.ClassId=b.ClassID left join JC_ClassInfos c on a.ClassId=c.ID where a.TermID=@TermId and b.ID=@StudentId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = studentId;
			array[1].Value = termId;
			DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0002CE5C File Offset: 0x0002B05C
		public void DeleteTimetable(Guid termId, Guid studentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("delete from ecb_TimeTable_stu where TermID=@TermId and StudentId=@StudentId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = termId;
			array[1].Value = studentId;
			DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
		}
	}
}
