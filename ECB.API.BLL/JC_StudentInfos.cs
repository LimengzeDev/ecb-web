using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000056 RID: 86
	public class JC_StudentInfos
	{
		// Token: 0x060005AE RID: 1454 RVA: 0x00054FD8 File Offset: 0x000531D8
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

		// Token: 0x060005AF RID: 1455 RVA: 0x0005503C File Offset: 0x0005323C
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

		// Token: 0x060005B0 RID: 1456 RVA: 0x00055AA0 File Offset: 0x00053CA0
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

		// Token: 0x060005B1 RID: 1457 RVA: 0x0005650C File Offset: 0x0005470C
		public bool Delete(Guid ID)
		{
			return false;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00056520 File Offset: 0x00054720
		public bool DeleteList(string IDlist)
		{
			return false;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00056534 File Offset: 0x00054734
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

		// Token: 0x060005B4 RID: 1460 RVA: 0x000565D0 File Offset: 0x000547D0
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

		// Token: 0x060005B5 RID: 1461 RVA: 0x00057890 File Offset: 0x00055A90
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

		// Token: 0x060005B6 RID: 1462 RVA: 0x000578F8 File Offset: 0x00055AF8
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

		// Token: 0x060005B7 RID: 1463 RVA: 0x000579A4 File Offset: 0x00055BA4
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

		// Token: 0x060005B8 RID: 1464 RVA: 0x00057A18 File Offset: 0x00055C18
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

		// Token: 0x060005B9 RID: 1465 RVA: 0x00057ADC File Offset: 0x00055CDC
		public bool ExistsByClassID(Guid ClassID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT COUNT(*) FROM JC_StudentInfos WHERE ClassID = '" + ClassID + "'");
			return DbHelperSQL.Exists(stringBuilder.ToString(), null);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00057B1C File Offset: 0x00055D1C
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

		// Token: 0x060005BB RID: 1467 RVA: 0x00057B8C File Offset: 0x00055D8C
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

		// Token: 0x060005BC RID: 1468 RVA: 0x00057BFC File Offset: 0x00055DFC
		public JC_StudentInfos GetModelByUserName(string userName)
		{
			string sqlstring = "select * from JC_StudentInfos where UserName=@UserName";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = userName;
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

		// Token: 0x060005BD RID: 1469 RVA: 0x00057C90 File Offset: 0x00055E90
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

		// Token: 0x060005BE RID: 1470 RVA: 0x00057D24 File Offset: 0x00055F24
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

		// Token: 0x060005BF RID: 1471 RVA: 0x00057D80 File Offset: 0x00055F80
		public DataSet GetListByParentsUserID(string UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT c.* FROM  JC_FamilyInfos a left join JC_StudentFamily b on a.ID=b.FamilyId left join JC_StudentInfos c  ON b.StudentId = c.ID WHERE a.UserId ='" + UserId + "'");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00057DBC File Offset: 0x00055FBC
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

		// Token: 0x060005C1 RID: 1473 RVA: 0x00057E24 File Offset: 0x00056024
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

		// Token: 0x060005C2 RID: 1474 RVA: 0x00057EDC File Offset: 0x000560DC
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

		// Token: 0x060005C3 RID: 1475 RVA: 0x00057FB8 File Offset: 0x000561B8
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

		// Token: 0x060005C4 RID: 1476 RVA: 0x00058060 File Offset: 0x00056260
		public DataSet GetListByClass(Guid classId)
		{
			string sqlstring = "SELECT a.ID,a.StudentName,a.UserName,a.TelPhone,b.ClassName,a.Photo FROM dbo.JC_StudentInfos a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassID=b.ID WHERE a.ClassID=@ClassID";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = classId;
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x000580AC File Offset: 0x000562AC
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

		// Token: 0x060005C6 RID: 1478 RVA: 0x000580F8 File Offset: 0x000562F8
		public DataTable GetClassLeader(Guid classId)
		{
			string sqlstring = "  SELECT c.*,d.StudentName,mem.Photo,d.Sex\r\n          FROM  (SELECT a.StudentId,b.CadreName ,0 UserType,b.OrderId\r\n          FROM [ecb_ClasscadreConfig] a LEFT JOIN ecb_ClassCadre b ON a.cadreId=b.Id WHERE a.ClassId=@ClassId \r\n          UNION ALL\r\n          SELECT a.StudentId,b.DictText+'课代表' as CadreName,1 UserType,b.DictTextOrder\r\n          FROM ecb_classSubjectRepresent a LEFT JOIN Site_Dictionary b ON a.SubjectCode=b.DictValue AND b.DictTypeId=28 where a.ClassId=@ClassId\r\n          UNION all\r\n          SELECT a.StudentId,b.GroupName+'组长' AS CadreName,1 UserType,b.OrderId\r\n          FROM ecb_ClassGroupConfig a LEFT JOIN ecb_ClassGroup b ON a.GroupId=b.ID WHERE a.ClassId=@ClassId and Type=1 )c \r\n          LEFT JOIN jc_studentinfos d ON c.StudentId=d.ID left join aspnet_Membership mem on d.ID=mem.UserId  ORDER BY c.UserType,c.OrderId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = classId;
			return DbHelperSQL.Query(sqlstring, array, null).Tables[0];
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0005814C File Offset: 0x0005634C
		public string GetSelfClassLeader(Guid StudentId)
		{
			string sqlstring = "  SELECT c.*,d.StudentName,d.Photo\r\n          FROM  (SELECT a.StudentId,b.CadreName ,0 UserType,b.OrderId\r\n          FROM [ecb_ClasscadreConfig] a LEFT JOIN ecb_ClassCadre b ON a.cadreId=b.Id WHERE a.StudentId=@StudentId \r\n          UNION ALL\r\n          SELECT a.StudentId,b.DictText+'课代表' as CadreName,1 UserType,b.DictTextOrder\r\n          FROM ecb_classSubjectRepresent a , Site_Dictionary b where a.SubjectCode=b.DictValue AND b.DictTypeId=28 AND a.StudentId=@StudentId\r\n          UNION all\r\n          SELECT a.StudentId,b.GroupName+'组长' AS CadreName,1 UserType,b.OrderId\r\n          FROM ecb_ClassGroupConfig a LEFT JOIN ecb_ClassGroup b ON a.GroupId=b.ID WHERE a.StudentId=@StudentId and Type=1 )c \r\n          LEFT JOIN jc_studentinfos d ON c.StudentId=d.ID ORDER BY c.UserType,c.OrderId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = StudentId;
			DataTable dataTable = DbHelperSQL.Query(sqlstring, array, null).Tables[0];
			List<string> list = new List<string>();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				list.Add(dataRow["CadreName"].ToString());
			}
			return string.Join(",", list);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0005822C File Offset: 0x0005642C
		public DataSet GetprentsByClassId(Guid ClassId)
		{
			string sqlstring = "SELECT a.ID,a.StudentName,a.UserName,c.UserId as p_ID,c.Name,c.UserName as p_username FROM JC_StudentInfos a LEFT JOIN JC_StudentFamily b ON a.ID = b.StudentId LEFT JOIN JC_FamilyInfos c ON b.FamilyId = c.ID  where a.ClassID =@ClassId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassId;
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00058278 File Offset: 0x00056478
		public DataSet GetFamilys(Guid ClassId)
		{
			string sqlstring = "SELECT c.UserId,c.Name,c.UserName,d.Photo FROM JC_StudentInfos a LEFT JOIN JC_StudentFamily b ON a.ID = b.StudentId LEFT JOIN JC_FamilyInfos c ON b.FamilyId = c.ID left join aspnet_Membership d on c.UserId=d.UserId  where a.ClassID =@ClassId and c.ID is not null and c.UserId is not null ";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassId;
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x000582C4 File Offset: 0x000564C4
		public DataSet GetprentsByGradeId(Guid GradeID)
		{
			string sqlstring = "SELECT a.ID,a.StudentName,a.UserName,c.UserId as p_ID,c.Name,c.UserName as p_username FROM JC_StudentInfos a LEFT JOIN JC_StudentFamily b ON a.ID = b.StudentId LEFT JOIN JC_FamilyInfos c ON b.FamilyId = c.ID  where a.GradeID =@GradeID";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = GradeID;
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00058310 File Offset: 0x00056510
		public DataSet GetprentsByColumnId(int ColumnId)
		{
			string sqlstring = "SELECT DISTINCT c.UserId as p_ID, a.ID,a.StudentName,a.UserName,c.Name,c.UserName as p_username FROM JC_StudentInfos a LEFT JOIN JC_StudentFamily b ON a.ID = b.StudentId LEFT JOIN JC_FamilyInfos c ON b.FamilyId = c.ID  where a.ColumnId =@ColumnId AND c.UserId IS NOT NULL  AND a.IsGraduation =0";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00058358 File Offset: 0x00056558
		public List<string> getprentsIdsbyClassId(Guid ClassId)
		{
			List<string> list = new List<string>();
			DataSet dataSet = this.GetprentsByClassId(ClassId);
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["p_ID"].ToString() != "")
					{
						list.Add(dataRow["p_ID"].ToString() ?? "");
					}
				}
			}
			List<string> result;
			if (list.Count > 0)
			{
				HashSet<string> collection = new HashSet<string>(list);
				list.Clear();
				list.AddRange(collection);
				result = list;
			}
			else
			{
				result = new List<string>();
			}
			return result;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00058498 File Offset: 0x00056698
		public List<string> getprentsIdsbyGradeId(Guid GradeID)
		{
			List<string> list = new List<string>();
			DataSet dataSet = this.GetprentsByGradeId(GradeID);
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["p_ID"].ToString() != "")
					{
						list.Add(dataRow["p_ID"].ToString() ?? "");
					}
				}
			}
			List<string> result;
			if (list.Count > 0)
			{
				HashSet<string> collection = new HashSet<string>(list);
				list.Clear();
				list.AddRange(collection);
				result = list;
			}
			else
			{
				result = new List<string>();
			}
			return result;
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x000585D8 File Offset: 0x000567D8
		public List<string> getprentsIdsbyColumnId(int ColumnId)
		{
			List<string> list = new List<string>();
			DataSet dataSet = this.GetprentsByColumnId(ColumnId);
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["p_ID"].ToString() != "")
					{
						list.Add(dataRow["p_ID"].ToString() ?? "");
					}
				}
			}
			List<string> result;
			if (list.Count > 0)
			{
				HashSet<string> collection = new HashSet<string>(list);
				list.Clear();
				list.AddRange(collection);
				result = list;
			}
			else
			{
				result = new List<string>();
			}
			return result;
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00058718 File Offset: 0x00056918
		public DataSet GetListByClassId(Guid classId, string keyword)
		{
			string sqlstring = "SELECT a.ID,a.StudentName,a.UserName,a.TelPhone,a.Photo,b.ClassName FROM dbo.JC_StudentInfos a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassID=b.ID WHERE a.ClassID=@ClassID and StudentName like @keyword+'%'";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@keyword", SqlDbType.NVarChar, 50)
			};
			array[0].Value = classId;
			array[1].Value = keyword;
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0005877C File Offset: 0x0005697C
		public bool DeleteStudentWork(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_StudentWorks ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x000587FC File Offset: 0x000569FC
		public DataSet GetManager(Guid StudentId)
		{
			string sqlstring = "SELECT ID,a.StudentName Name,a.Photo,a.SelfIntroduction UserSummary,(SELECT AreaName FROM  dbo.BM_Areas WHERE ColumnID=a.ColumnId) AreaName,(SELECT ClassName FROM dbo.JC_ClassInfos WHERE ID=a.ClassID) ClassName,ClassID  FROM dbo.JC_StudentInfos a WHERE ID=@StudentId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = StudentId;
			return DbHelperSQL.Query(sqlstring, array, null);
		}
	}
}
