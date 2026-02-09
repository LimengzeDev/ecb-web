using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using TCSBM.Model;
using YunEdu.DBUtility;

namespace TCSBM.BLL
{
	// Token: 0x02000005 RID: 5
	public class TCSBM_StudentInfo
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00004310 File Offset: 0x00002510
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from TCSBM_StudentInfo");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00004378 File Offset: 0x00002578
		public bool Add(TCSBM_StudentInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into TCSBM_StudentInfo(");
			stringBuilder.Append("Id,RecordId,ColumnId,ColumnPath,StudentName,Sex,BirthDay,Photo,GraduateSchool,EnrolNo,IdCardNo,EnrolItem,HomeAddress,TelPhone,PermitNo,IsChecked,CheckTime,CheckUserId,CheckResult,IsMatriculate,MatriculateUserId,MatriculateTime,ClassId,GradeId,IsExistInSystem,IsNeedSms,IsSendCheckResult,SendCheckResultTime,IsSendEnrolResult,SendEnrolResultTime,TotalScore,LoginPassword,SchoolNo,ClassNo,ClassName)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@RecordId,@ColumnId,@ColumnPath,@StudentName,@Sex,@BirthDay,@Photo,@GraduateSchool,@EnrolNo,@IdCardNo,@EnrolItem,@HomeAddress,@TelPhone,@PermitNo,@IsChecked,@CheckTime,@CheckUserId,@CheckResult,@IsMatriculate,@MatriculateUserId,@MatriculateTime,@ClassId,@GradeId,@IsExistInSystem,@IsNeedSms,@IsSendCheckResult,@SendCheckResultTime,@IsSendEnrolResult,@SendEnrolResultTime,@TotalScore,@LoginPassword,@SchoolNo,@ClassNo,@ClassName)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@StudentName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Sex", SqlDbType.NVarChar, 2),
				new SqlParameter("@BirthDay", SqlDbType.DateTime),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 256),
				new SqlParameter("@GraduateSchool", SqlDbType.NVarChar, 255),
				new SqlParameter("@EnrolNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@EnrolItem", SqlDbType.NVarChar, -1),
				new SqlParameter("@HomeAddress", SqlDbType.NVarChar, 255),
				new SqlParameter("@TelPhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@PermitNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckResult", SqlDbType.Bit, 1),
				new SqlParameter("@IsMatriculate", SqlDbType.Bit, 1),
				new SqlParameter("@MatriculateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MatriculateTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsExistInSystem", SqlDbType.Bit, 1),
				new SqlParameter("@IsNeedSms", SqlDbType.Bit, 1),
				new SqlParameter("@IsSendCheckResult", SqlDbType.Bit, 1),
				new SqlParameter("@SendCheckResultTime", SqlDbType.DateTime),
				new SqlParameter("@IsSendEnrolResult", SqlDbType.Bit, 1),
				new SqlParameter("@SendEnrolResultTime", SqlDbType.DateTime),
				new SqlParameter("@TotalScore", SqlDbType.Decimal, 5),
				new SqlParameter("@LoginPassword", SqlDbType.NVarChar, 128),
				new SqlParameter("@SchoolNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@ClassNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 30)
			};
			array[0].Value = model.Id;
			array[1].Value = model.RecordId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.StudentName;
			array[5].Value = model.Sex;
			array[6].Value = model.BirthDay;
			array[7].Value = model.Photo;
			array[8].Value = model.GraduateSchool;
			array[9].Value = model.EnrolNo;
			array[10].Value = model.IdCardNo;
			array[11].Value = model.EnrolItem;
			array[12].Value = model.HomeAddress;
			array[13].Value = model.TelPhone;
			array[14].Value = model.PermitNo;
			array[15].Value = model.IsChecked;
			array[16].Value = model.CheckTime;
			array[17].Value = model.CheckUserId;
			array[18].Value = model.CheckResult;
			array[19].Value = model.IsMatriculate;
			array[20].Value = model.MatriculateUserId;
			array[21].Value = model.MatriculateTime;
			array[22].Value = model.ClassId;
			array[23].Value = model.GradeId;
			array[24].Value = model.IsExistInSystem;
			array[25].Value = model.IsNeedSms;
			array[26].Value = model.IsSendCheckResult;
			array[27].Value = model.SendCheckResultTime;
			array[28].Value = model.IsSendEnrolResult;
			array[29].Value = model.SendEnrolResultTime;
			array[30].Value = model.TotalScore;
			array[31].Value = model.LoginPassword;
			array[32].Value = model.SchoolNo;
			array[33].Value = model.ClassNo;
			array[34].Value = model.ClassName;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000048F4 File Offset: 0x00002AF4
		public bool Update(TCSBM_StudentInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update TCSBM_StudentInfo set ");
			stringBuilder.Append("RecordId=@RecordId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("StudentName=@StudentName,");
			stringBuilder.Append("Sex=@Sex,");
			stringBuilder.Append("BirthDay=@BirthDay,");
			stringBuilder.Append("Photo=@Photo,");
			stringBuilder.Append("GraduateSchool=@GraduateSchool,");
			stringBuilder.Append("EnrolNo=@EnrolNo,");
			stringBuilder.Append("IdCardNo=@IdCardNo,");
			stringBuilder.Append("EnrolItem=@EnrolItem,");
			stringBuilder.Append("HomeAddress=@HomeAddress,");
			stringBuilder.Append("TelPhone=@TelPhone,");
			stringBuilder.Append("PermitNo=@PermitNo,");
			stringBuilder.Append("IsChecked=@IsChecked,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("CheckUserId=@CheckUserId,");
			stringBuilder.Append("CheckResult=@CheckResult,");
			stringBuilder.Append("IsMatriculate=@IsMatriculate,");
			stringBuilder.Append("MatriculateUserId=@MatriculateUserId,");
			stringBuilder.Append("MatriculateTime=@MatriculateTime,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("IsExistInSystem=@IsExistInSystem,");
			stringBuilder.Append("IsNeedSms=@IsNeedSms,");
			stringBuilder.Append("IsSendCheckResult=@IsSendCheckResult,");
			stringBuilder.Append("SendCheckResultTime=@SendCheckResultTime,");
			stringBuilder.Append("IsSendEnrolResult=@IsSendEnrolResult,");
			stringBuilder.Append("SendEnrolResultTime=@SendEnrolResultTime,");
			stringBuilder.Append("TotalScore=@TotalScore,");
			stringBuilder.Append("LoginPassword=@LoginPassword,");
			stringBuilder.Append("SchoolNo=@SchoolNo,");
			stringBuilder.Append("ClassNo=@ClassNo,");
			stringBuilder.Append("ClassName=@ClassName");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@StudentName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Sex", SqlDbType.NVarChar, 2),
				new SqlParameter("@BirthDay", SqlDbType.DateTime),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 256),
				new SqlParameter("@GraduateSchool", SqlDbType.NVarChar, 255),
				new SqlParameter("@EnrolNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@EnrolItem", SqlDbType.NVarChar, -1),
				new SqlParameter("@HomeAddress", SqlDbType.NVarChar, 255),
				new SqlParameter("@TelPhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@PermitNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckResult", SqlDbType.Bit, 1),
				new SqlParameter("@IsMatriculate", SqlDbType.Bit, 1),
				new SqlParameter("@MatriculateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MatriculateTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsExistInSystem", SqlDbType.Bit, 1),
				new SqlParameter("@IsNeedSms", SqlDbType.Bit, 1),
				new SqlParameter("@IsSendCheckResult", SqlDbType.Bit, 1),
				new SqlParameter("@SendCheckResultTime", SqlDbType.DateTime),
				new SqlParameter("@IsSendEnrolResult", SqlDbType.Bit, 1),
				new SqlParameter("@SendEnrolResultTime", SqlDbType.DateTime),
				new SqlParameter("@TotalScore", SqlDbType.Decimal, 5),
				new SqlParameter("@LoginPassword", SqlDbType.NVarChar, 128),
				new SqlParameter("@SchoolNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@ClassNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 30)
			};
			array[0].Value = model.RecordId;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.StudentName;
			array[4].Value = model.Sex;
			array[5].Value = model.BirthDay;
			array[6].Value = model.Photo;
			array[7].Value = model.GraduateSchool;
			array[8].Value = model.EnrolNo;
			array[9].Value = model.IdCardNo;
			array[10].Value = model.EnrolItem;
			array[11].Value = model.HomeAddress;
			array[12].Value = model.TelPhone;
			array[13].Value = model.PermitNo;
			array[14].Value = model.IsChecked;
			array[15].Value = model.CheckTime;
			array[16].Value = model.CheckUserId;
			array[17].Value = model.CheckResult;
			array[18].Value = model.IsMatriculate;
			array[19].Value = model.MatriculateUserId;
			array[20].Value = model.MatriculateTime;
			array[21].Value = model.ClassId;
			array[22].Value = model.GradeId;
			array[23].Value = model.IsExistInSystem;
			array[24].Value = model.IsNeedSms;
			array[25].Value = model.IsSendCheckResult;
			array[26].Value = model.SendCheckResultTime;
			array[27].Value = model.IsSendEnrolResult;
			array[28].Value = model.SendEnrolResultTime;
			array[29].Value = model.TotalScore;
			array[30].Value = model.LoginPassword;
			array[31].Value = model.SchoolNo;
			array[32].Value = model.ClassNo;
			array[33].Value = model.Id;
			array[34].Value = model.ClassName;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004FF0 File Offset: 0x000031F0
		public bool Delete(Guid Id)
		{
			int num = DbHelperSQL.ExecuteSqlTran(new ArrayList
			{
				string.Format("DELETE FROM TCSBM_Awards WHERE StudentId ='{0}'", Id),
				string.Format("DELETE FROM TCSBM_TestScore WHERE StudentId='{0}'", Id),
				string.Format("delete from TCSBM_StudentInfo where Id='{0}'", Id)
			}, null);
			return num > 0;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00005068 File Offset: 0x00003268
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from TCSBM_StudentInfo ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000050C4 File Offset: 0x000032C4
		public TCSBM_StudentInfo GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,RecordId,ColumnId,ColumnPath,StudentName,Sex,BirthDay,Photo,GraduateSchool,EnrolNo,IdCardNo,EnrolItem,HomeAddress,TelPhone,PermitNo,IsChecked,CheckTime,CheckUserId,CheckResult,IsMatriculate,MatriculateUserId,MatriculateTime,ClassId,GradeId,IsExistInSystem,IsNeedSms,IsSendCheckResult,SendCheckResultTime,IsSendEnrolResult,SendEnrolResultTime,TotalScore,LoginPassword,SchoolNo,ClassNo,ClassName from TCSBM_StudentInfo ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			TCSBM_StudentInfo tcsbm_StudentInfo = new TCSBM_StudentInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			TCSBM_StudentInfo result;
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

		// Token: 0x06000031 RID: 49 RVA: 0x0000517C File Offset: 0x0000337C
		public TCSBM_StudentInfo DataRowToModel(DataRow row)
		{
			TCSBM_StudentInfo tcsbm_StudentInfo = new TCSBM_StudentInfo();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					tcsbm_StudentInfo.Id = new Guid(row["Id"].ToString());
				}
				if (row["RecordId"] != null && row["RecordId"].ToString() != "")
				{
					tcsbm_StudentInfo.RecordId = new Guid(row["RecordId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					tcsbm_StudentInfo.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					tcsbm_StudentInfo.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["StudentName"] != null)
				{
					tcsbm_StudentInfo.StudentName = row["StudentName"].ToString();
				}
				if (row["Sex"] != null)
				{
					tcsbm_StudentInfo.Sex = row["Sex"].ToString();
				}
				if (row["BirthDay"] != null && row["BirthDay"].ToString() != "")
				{
					tcsbm_StudentInfo.BirthDay = new DateTime?(DateTime.Parse(row["BirthDay"].ToString()));
				}
				if (row["Photo"] != null)
				{
					tcsbm_StudentInfo.Photo = row["Photo"].ToString();
				}
				if (row["GraduateSchool"] != null)
				{
					tcsbm_StudentInfo.GraduateSchool = row["GraduateSchool"].ToString();
				}
				if (row["EnrolNo"] != null)
				{
					tcsbm_StudentInfo.EnrolNo = row["EnrolNo"].ToString();
				}
				if (row["IdCardNo"] != null)
				{
					tcsbm_StudentInfo.IdCardNo = row["IdCardNo"].ToString();
				}
				if (row["EnrolItem"] != null)
				{
					tcsbm_StudentInfo.EnrolItem = row["EnrolItem"].ToString();
				}
				if (row["HomeAddress"] != null)
				{
					tcsbm_StudentInfo.HomeAddress = row["HomeAddress"].ToString();
				}
				if (row["TelPhone"] != null)
				{
					tcsbm_StudentInfo.TelPhone = row["TelPhone"].ToString();
				}
				if (row["PermitNo"] != null)
				{
					tcsbm_StudentInfo.PermitNo = row["PermitNo"].ToString();
				}
				if (row["IsChecked"] != null && row["IsChecked"].ToString() != "")
				{
					if (row["IsChecked"].ToString() == "1" || row["IsChecked"].ToString().ToLower() == "true")
					{
						tcsbm_StudentInfo.IsChecked = true;
					}
					else
					{
						tcsbm_StudentInfo.IsChecked = false;
					}
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					tcsbm_StudentInfo.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["CheckUserId"] != null && row["CheckUserId"].ToString() != "")
				{
					tcsbm_StudentInfo.CheckUserId = new Guid(row["CheckUserId"].ToString());
				}
				if (row["CheckResult"] != null && row["CheckResult"].ToString() != "")
				{
					if (row["CheckResult"].ToString() == "1" || row["CheckResult"].ToString().ToLower() == "true")
					{
						tcsbm_StudentInfo.CheckResult = true;
					}
					else
					{
						tcsbm_StudentInfo.CheckResult = false;
					}
				}
				if (row["IsMatriculate"] != null && row["IsMatriculate"].ToString() != "")
				{
					if (row["IsMatriculate"].ToString() == "1" || row["IsMatriculate"].ToString().ToLower() == "true")
					{
						tcsbm_StudentInfo.IsMatriculate = true;
					}
					else
					{
						tcsbm_StudentInfo.IsMatriculate = false;
					}
				}
				if (row["MatriculateUserId"] != null && row["MatriculateUserId"].ToString() != "")
				{
					tcsbm_StudentInfo.MatriculateUserId = new Guid(row["MatriculateUserId"].ToString());
				}
				if (row["MatriculateTime"] != null && row["MatriculateTime"].ToString() != "")
				{
					tcsbm_StudentInfo.MatriculateTime = new DateTime?(DateTime.Parse(row["MatriculateTime"].ToString()));
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					tcsbm_StudentInfo.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					tcsbm_StudentInfo.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["IsExistInSystem"] != null && row["IsExistInSystem"].ToString() != "")
				{
					if (row["IsExistInSystem"].ToString() == "1" || row["IsExistInSystem"].ToString().ToLower() == "true")
					{
						tcsbm_StudentInfo.IsExistInSystem = true;
					}
					else
					{
						tcsbm_StudentInfo.IsExistInSystem = false;
					}
				}
				if (row["IsNeedSms"] != null && row["IsNeedSms"].ToString() != "")
				{
					if (row["IsNeedSms"].ToString() == "1" || row["IsNeedSms"].ToString().ToLower() == "true")
					{
						tcsbm_StudentInfo.IsNeedSms = true;
					}
					else
					{
						tcsbm_StudentInfo.IsNeedSms = false;
					}
				}
				if (row["IsSendCheckResult"] != null && row["IsSendCheckResult"].ToString() != "")
				{
					if (row["IsSendCheckResult"].ToString() == "1" || row["IsSendCheckResult"].ToString().ToLower() == "true")
					{
						tcsbm_StudentInfo.IsSendCheckResult = true;
					}
					else
					{
						tcsbm_StudentInfo.IsSendCheckResult = false;
					}
				}
				if (row["SendCheckResultTime"] != null && row["SendCheckResultTime"].ToString() != "")
				{
					tcsbm_StudentInfo.SendCheckResultTime = new DateTime?(DateTime.Parse(row["SendCheckResultTime"].ToString()));
				}
				if (row["IsSendEnrolResult"] != null && row["IsSendEnrolResult"].ToString() != "")
				{
					if (row["IsSendEnrolResult"].ToString() == "1" || row["IsSendEnrolResult"].ToString().ToLower() == "true")
					{
						tcsbm_StudentInfo.IsSendEnrolResult = true;
					}
					else
					{
						tcsbm_StudentInfo.IsSendEnrolResult = false;
					}
				}
				if (row["SendEnrolResultTime"] != null && row["SendEnrolResultTime"].ToString() != "")
				{
					tcsbm_StudentInfo.SendEnrolResultTime = new DateTime?(DateTime.Parse(row["SendEnrolResultTime"].ToString()));
				}
				if (row["TotalScore"] != null && row["TotalScore"].ToString() != "")
				{
					tcsbm_StudentInfo.TotalScore = new decimal?(decimal.Parse(row["TotalScore"].ToString()));
				}
				if (row["LoginPassword"] != null)
				{
					tcsbm_StudentInfo.LoginPassword = row["LoginPassword"].ToString();
				}
				if (row["SchoolNo"] != null)
				{
					tcsbm_StudentInfo.SchoolNo = row["SchoolNo"].ToString();
				}
				if (row["ClassNo"] != null)
				{
					tcsbm_StudentInfo.ClassNo = row["ClassNo"].ToString();
				}
				if (row["ClassName"] != null)
				{
					tcsbm_StudentInfo.ClassName = row["ClassName"].ToString();
				}
			}
			return tcsbm_StudentInfo;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00005C4C File Offset: 0x00003E4C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,RecordId,ColumnId,ColumnPath,StudentName,Sex,BirthDay,Photo,GraduateSchool,EnrolNo,IdCardNo,EnrolItem,HomeAddress,TelPhone,PermitNo,IsChecked,CheckTime,CheckUserId,CheckResult,IsMatriculate,MatriculateUserId,MatriculateTime,ClassId,GradeId,IsExistInSystem,IsNeedSms,IsSendCheckResult,SendCheckResultTime,IsSendEnrolResult,SendEnrolResultTime,TotalScore,LoginPassword,SchoolNo,ClassNo,ClassName ");
			stringBuilder.Append(" FROM TCSBM_StudentInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00005CB4 File Offset: 0x00003EB4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,RecordId,ColumnId,ColumnPath,StudentName,Sex,BirthDay,Photo,GraduateSchool,EnrolNo,IdCardNo,EnrolItem,HomeAddress,TelPhone,PermitNo,IsChecked,CheckTime,CheckUserId,CheckResult,IsMatriculate,MatriculateUserId,MatriculateTime,ClassId,GradeId,IsExistInSystem,IsNeedSms,IsSendCheckResult,SendCheckResultTime,IsSendEnrolResult,SendEnrolResultTime,TotalScore,LoginPassword,SchoolNo,ClassNo,ClassName ");
			stringBuilder.Append(" FROM TCSBM_StudentInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00005D60 File Offset: 0x00003F60
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM TCSBM_StudentInfo ");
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

		// Token: 0x06000035 RID: 53 RVA: 0x00005DD4 File Offset: 0x00003FD4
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
			stringBuilder.Append(")AS Row, T.*  from TCSBM_StudentInfo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00005E98 File Offset: 0x00004098
		public TCSBM_StudentInfo GetModelByIdCardNo(string idcard)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,RecordId,ColumnId,ColumnPath,StudentName,Sex,BirthDay,Photo,GraduateSchool,EnrolNo,IdCardNo,EnrolItem,HomeAddress,TelPhone,PermitNo,IsChecked,CheckTime,CheckUserId,CheckResult,IsMatriculate,MatriculateUserId,MatriculateTime,ClassId,GradeId,IsExistInSystem,IsNeedSms,IsSendCheckResult,SendCheckResultTime,IsSendEnrolResult,SendEnrolResultTime,TotalScore,LoginPassword,SchoolNo,ClassNo,ClassName from TCSBM_StudentInfo ");
			stringBuilder.Append(" where IdCardNo=@IdCardNo AND RecordId IN(SELECT iD FROM TCSBM_Records WHERE TCSBM_Records.IsEnable=1) ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = idcard;
			TCSBM_StudentInfo tcsbm_StudentInfo = new TCSBM_StudentInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			TCSBM_StudentInfo result;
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
	}
}
