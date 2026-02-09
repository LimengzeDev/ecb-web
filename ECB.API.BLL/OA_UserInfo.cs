using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using ECB.API.Common;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200006C RID: 108
	public class OA_UserInfo
	{
		// Token: 0x06000738 RID: 1848 RVA: 0x0006CE38 File Offset: 0x0006B038
		public bool Exists(Guid UserID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_UserInfo");
			stringBuilder.Append(" where UserID=@UserID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0006CEA0 File Offset: 0x0006B0A0
		public bool Add(OA_UserInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_UserInfo(");
			stringBuilder.Append("UserID,UserName,ShowName,CnName,DeptID,QQ,Msn,Email,CreateTime,Sex,Birthday,UserPwd,Address,ZipCode,PhonePrefix,Phone,PhonePostfix,IsPhone,MobilePhone,Marks,HistoryMarks,UserMoney,AlipayUserName,AlipayPwd,LastLoginTime,LastIp,UserNote,UserFace,CardId,CardPicture,IsValid,DefaultUrl,ThemeId,ServiceScore,IsPass,PayPWD,LoginCount,isWork,WorkingTime,GraduateSchool,GraduateTime,MajorName,IsEnabledEdit,EditBy,EditDate,IsDelete,ColumnId,ColumnPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@UserID,@UserName,@ShowName,@CnName,@DeptID,@QQ,@Msn,@Email,@CreateTime,@Sex,@Birthday,@UserPwd,@Address,@ZipCode,@PhonePrefix,@Phone,@PhonePostfix,@IsPhone,@MobilePhone,@Marks,@HistoryMarks,@UserMoney,@AlipayUserName,@AlipayPwd,@LastLoginTime,@LastIp,@UserNote,@UserFace,@CardId,@CardPicture,@IsValid,@DefaultUrl,@ThemeId,@ServiceScore,@IsPass,@PayPWD,@LoginCount,@isWork,@WorkingTime,@GraduateSchool,@GraduateTime,@MajorName,@IsEnabledEdit,@EditBy,@EditDate,@IsDelete,@ColumnId,@ColumnPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 256),
				new SqlParameter("@ShowName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CnName", SqlDbType.NVarChar, 50),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@QQ", SqlDbType.VarChar, 20),
				new SqlParameter("@Msn", SqlDbType.VarChar, 20),
				new SqlParameter("@Email", SqlDbType.NVarChar, 256),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Sex", SqlDbType.VarChar, 2),
				new SqlParameter("@Birthday", SqlDbType.DateTime),
				new SqlParameter("@UserPwd", SqlDbType.VarChar, 100),
				new SqlParameter("@Address", SqlDbType.VarChar, 100),
				new SqlParameter("@ZipCode", SqlDbType.VarChar, 10),
				new SqlParameter("@PhonePrefix", SqlDbType.VarChar, 4),
				new SqlParameter("@Phone", SqlDbType.VarChar, 20),
				new SqlParameter("@PhonePostfix", SqlDbType.VarChar, 4),
				new SqlParameter("@IsPhone", SqlDbType.Bit, 1),
				new SqlParameter("@MobilePhone", SqlDbType.VarChar, 100),
				new SqlParameter("@Marks", SqlDbType.Int, 4),
				new SqlParameter("@HistoryMarks", SqlDbType.Int, 4),
				new SqlParameter("@UserMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@AlipayUserName", SqlDbType.VarChar, 50),
				new SqlParameter("@AlipayPwd", SqlDbType.VarChar, 50),
				new SqlParameter("@LastLoginTime", SqlDbType.DateTime),
				new SqlParameter("@LastIp", SqlDbType.VarChar, 20),
				new SqlParameter("@UserNote", SqlDbType.VarChar, 255),
				new SqlParameter("@UserFace", SqlDbType.VarChar, 100),
				new SqlParameter("@CardId", SqlDbType.VarChar, 20),
				new SqlParameter("@CardPicture", SqlDbType.NVarChar, 100),
				new SqlParameter("@IsValid", SqlDbType.Bit, 1),
				new SqlParameter("@DefaultUrl", SqlDbType.VarChar, 50),
				new SqlParameter("@ThemeId", SqlDbType.Int, 4),
				new SqlParameter("@ServiceScore", SqlDbType.Decimal, 9),
				new SqlParameter("@IsPass", SqlDbType.Bit, 1),
				new SqlParameter("@PayPWD", SqlDbType.NVarChar, 128),
				new SqlParameter("@LoginCount", SqlDbType.Int, 4),
				new SqlParameter("@isWork", SqlDbType.Bit, 1),
				new SqlParameter("@WorkingTime", SqlDbType.DateTime),
				new SqlParameter("@GraduateSchool", SqlDbType.NVarChar, 20),
				new SqlParameter("@GraduateTime", SqlDbType.DateTime),
				new SqlParameter("@MajorName", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsEnabledEdit", SqlDbType.Bit, 1),
				new SqlParameter("@EditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EditDate", SqlDbType.DateTime),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.UserID;
			array[1].Value = model.UserName;
			array[2].Value = model.ShowName;
			array[3].Value = model.CnName;
			array[4].Value = model.DeptID;
			array[5].Value = model.QQ;
			array[6].Value = model.Msn;
			array[7].Value = model.Email;
			array[8].Value = model.CreateTime;
			array[9].Value = model.Sex;
			array[10].Value = model.Birthday;
			array[11].Value = model.UserPwd;
			array[12].Value = model.Address;
			array[13].Value = model.ZipCode;
			array[14].Value = model.PhonePrefix;
			array[15].Value = model.Phone;
			array[16].Value = model.PhonePostfix;
			array[17].Value = model.IsPhone;
			array[18].Value = model.MobilePhone;
			array[19].Value = model.Marks;
			array[20].Value = model.HistoryMarks;
			array[21].Value = model.UserMoney;
			array[22].Value = model.AlipayUserName;
			array[23].Value = model.AlipayPwd;
			array[24].Value = model.LastLoginTime;
			array[25].Value = model.LastIp;
			array[26].Value = model.UserNote;
			array[27].Value = model.UserFace;
			array[28].Value = model.CardId;
			array[29].Value = model.CardPicture;
			array[30].Value = model.IsValid;
			array[31].Value = model.DefaultUrl;
			array[32].Value = model.ThemeId;
			array[33].Value = model.ServiceScore;
			array[34].Value = model.IsPass;
			array[35].Value = model.PayPWD;
			array[36].Value = model.LoginCount;
			array[37].Value = model.isWork;
			array[38].Value = model.WorkingTime;
			array[39].Value = model.GraduateSchool;
			array[40].Value = model.GraduateTime;
			array[41].Value = model.MajorName;
			array[42].Value = model.IsEnabledEdit;
			array[43].Value = model.EditBy;
			array[44].Value = model.EditDate;
			array[45].Value = model.IsDelete;
			array[46].Value = model.ColumnId;
			array[47].Value = model.ColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0006D5E0 File Offset: 0x0006B7E0
		public bool Update(OA_UserInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_UserInfo set ");
			stringBuilder.Append("UserName=@UserName,");
			stringBuilder.Append("ShowName=@ShowName,");
			stringBuilder.Append("CnName=@CnName,");
			stringBuilder.Append("DeptID=@DeptID,");
			stringBuilder.Append("QQ=@QQ,");
			stringBuilder.Append("Msn=@Msn,");
			stringBuilder.Append("Email=@Email,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("Sex=@Sex,");
			stringBuilder.Append("Birthday=@Birthday,");
			stringBuilder.Append("UserPwd=@UserPwd,");
			stringBuilder.Append("Address=@Address,");
			stringBuilder.Append("ZipCode=@ZipCode,");
			stringBuilder.Append("PhonePrefix=@PhonePrefix,");
			stringBuilder.Append("Phone=@Phone,");
			stringBuilder.Append("PhonePostfix=@PhonePostfix,");
			stringBuilder.Append("IsPhone=@IsPhone,");
			stringBuilder.Append("MobilePhone=@MobilePhone,");
			stringBuilder.Append("Marks=@Marks,");
			stringBuilder.Append("HistoryMarks=@HistoryMarks,");
			stringBuilder.Append("UserMoney=@UserMoney,");
			stringBuilder.Append("AlipayUserName=@AlipayUserName,");
			stringBuilder.Append("AlipayPwd=@AlipayPwd,");
			stringBuilder.Append("LastLoginTime=@LastLoginTime,");
			stringBuilder.Append("LastIp=@LastIp,");
			stringBuilder.Append("UserNote=@UserNote,");
			stringBuilder.Append("UserFace=@UserFace,");
			stringBuilder.Append("CardId=@CardId,");
			stringBuilder.Append("CardPicture=@CardPicture,");
			stringBuilder.Append("IsValid=@IsValid,");
			stringBuilder.Append("DefaultUrl=@DefaultUrl,");
			stringBuilder.Append("ThemeId=@ThemeId,");
			stringBuilder.Append("ServiceScore=@ServiceScore,");
			stringBuilder.Append("IsPass=@IsPass,");
			stringBuilder.Append("PayPWD=@PayPWD,");
			stringBuilder.Append("LoginCount=@LoginCount,");
			stringBuilder.Append("isWork=@isWork,");
			stringBuilder.Append("WorkingTime=@WorkingTime,");
			stringBuilder.Append("GraduateSchool=@GraduateSchool,");
			stringBuilder.Append("GraduateTime=@GraduateTime,");
			stringBuilder.Append("MajorName=@MajorName,");
			stringBuilder.Append("IsEnabledEdit=@IsEnabledEdit,");
			stringBuilder.Append("EditBy=@EditBy,");
			stringBuilder.Append("EditDate=@EditDate,");
			stringBuilder.Append("IsDelete=@IsDelete,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where UserID=@UserID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NVarChar, 256),
				new SqlParameter("@ShowName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CnName", SqlDbType.NVarChar, 50),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@QQ", SqlDbType.VarChar, 20),
				new SqlParameter("@Msn", SqlDbType.VarChar, 20),
				new SqlParameter("@Email", SqlDbType.NVarChar, 256),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Sex", SqlDbType.VarChar, 2),
				new SqlParameter("@Birthday", SqlDbType.DateTime),
				new SqlParameter("@UserPwd", SqlDbType.VarChar, 100),
				new SqlParameter("@Address", SqlDbType.VarChar, 100),
				new SqlParameter("@ZipCode", SqlDbType.VarChar, 10),
				new SqlParameter("@PhonePrefix", SqlDbType.VarChar, 4),
				new SqlParameter("@Phone", SqlDbType.VarChar, 20),
				new SqlParameter("@PhonePostfix", SqlDbType.VarChar, 4),
				new SqlParameter("@IsPhone", SqlDbType.Bit, 1),
				new SqlParameter("@MobilePhone", SqlDbType.VarChar, 100),
				new SqlParameter("@Marks", SqlDbType.Int, 4),
				new SqlParameter("@HistoryMarks", SqlDbType.Int, 4),
				new SqlParameter("@UserMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@AlipayUserName", SqlDbType.VarChar, 50),
				new SqlParameter("@AlipayPwd", SqlDbType.VarChar, 50),
				new SqlParameter("@LastLoginTime", SqlDbType.DateTime),
				new SqlParameter("@LastIp", SqlDbType.VarChar, 20),
				new SqlParameter("@UserNote", SqlDbType.VarChar, 255),
				new SqlParameter("@UserFace", SqlDbType.VarChar, 100),
				new SqlParameter("@CardId", SqlDbType.VarChar, 20),
				new SqlParameter("@CardPicture", SqlDbType.NVarChar, 100),
				new SqlParameter("@IsValid", SqlDbType.Bit, 1),
				new SqlParameter("@DefaultUrl", SqlDbType.VarChar, 50),
				new SqlParameter("@ThemeId", SqlDbType.Int, 4),
				new SqlParameter("@ServiceScore", SqlDbType.Decimal, 9),
				new SqlParameter("@IsPass", SqlDbType.Bit, 1),
				new SqlParameter("@PayPWD", SqlDbType.NVarChar, 128),
				new SqlParameter("@LoginCount", SqlDbType.Int, 4),
				new SqlParameter("@isWork", SqlDbType.Bit, 1),
				new SqlParameter("@WorkingTime", SqlDbType.DateTime),
				new SqlParameter("@GraduateSchool", SqlDbType.NVarChar, 20),
				new SqlParameter("@GraduateTime", SqlDbType.DateTime),
				new SqlParameter("@MajorName", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsEnabledEdit", SqlDbType.Bit, 1),
				new SqlParameter("@EditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EditDate", SqlDbType.DateTime),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 50),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.UserName;
			array[1].Value = model.ShowName;
			array[2].Value = model.CnName;
			array[3].Value = model.DeptID;
			array[4].Value = model.QQ;
			array[5].Value = model.Msn;
			array[6].Value = model.Email;
			array[7].Value = model.CreateTime;
			array[8].Value = model.Sex;
			array[9].Value = model.Birthday;
			array[10].Value = model.UserPwd;
			array[11].Value = model.Address;
			array[12].Value = model.ZipCode;
			array[13].Value = model.PhonePrefix;
			array[14].Value = model.Phone;
			array[15].Value = model.PhonePostfix;
			array[16].Value = model.IsPhone;
			array[17].Value = model.MobilePhone;
			array[18].Value = model.Marks;
			array[19].Value = model.HistoryMarks;
			array[20].Value = model.UserMoney;
			array[21].Value = model.AlipayUserName;
			array[22].Value = model.AlipayPwd;
			array[23].Value = model.LastLoginTime;
			array[24].Value = model.LastIp;
			array[25].Value = model.UserNote;
			array[26].Value = model.UserFace;
			array[27].Value = model.CardId;
			array[28].Value = model.CardPicture;
			array[29].Value = model.IsValid;
			array[30].Value = model.DefaultUrl;
			array[31].Value = model.ThemeId;
			array[32].Value = model.ServiceScore;
			array[33].Value = model.IsPass;
			array[34].Value = model.PayPWD;
			array[35].Value = model.LoginCount;
			array[36].Value = model.isWork;
			array[37].Value = model.WorkingTime;
			array[38].Value = model.GraduateSchool;
			array[39].Value = model.GraduateTime;
			array[40].Value = model.MajorName;
			array[41].Value = model.IsEnabledEdit;
			array[42].Value = model.EditBy;
			array[43].Value = model.EditDate;
			array[44].Value = model.IsDelete;
			array[45].Value = model.ColumnId;
			array[46].Value = model.ColumnPath;
			array[47].Value = model.UserID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0006DF3C File Offset: 0x0006C13C
		public bool Delete(Guid UserID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_UserInfo ");
			stringBuilder.Append(" where UserID=@UserID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0006DFBC File Offset: 0x0006C1BC
		public bool DeleteList(string UserIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_UserInfo ");
			stringBuilder.Append(" where UserID in (" + UserIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0006E018 File Offset: 0x0006C218
		public OA_UserInfo GetModel(Guid UserID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 UserID,UserName,ShowName,CnName,DeptID,QQ,Msn,Email,CreateTime,Sex,Birthday,UserPwd,Address,ZipCode,PhonePrefix,Phone,PhonePostfix,IsPhone,MobilePhone,Marks,HistoryMarks,UserMoney,AlipayUserName,AlipayPwd,LastLoginTime,LastIp,UserNote,UserFace,CardId,CardPicture,IsValid,DefaultUrl,ThemeId,ServiceScore,IsPass,PayPWD,LoginCount,isWork,WorkingTime,GraduateSchool,GraduateTime,MajorName,IsEnabledEdit,EditBy,EditDate,IsDelete,ColumnId,ColumnPath from OA_UserInfo ");
			stringBuilder.Append(" where UserID=@UserID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			OA_UserInfo oa_UserInfo = new OA_UserInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			OA_UserInfo result;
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

		// Token: 0x0600073E RID: 1854 RVA: 0x0006E0D0 File Offset: 0x0006C2D0
		public OA_UserInfo DataRowToModel(DataRow row)
		{
			OA_UserInfo oa_UserInfo = new OA_UserInfo();
			if (row != null)
			{
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					oa_UserInfo.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["UserName"] != null)
				{
					oa_UserInfo.UserName = row["UserName"].ToString();
				}
				if (row["ShowName"] != null)
				{
					oa_UserInfo.ShowName = row["ShowName"].ToString();
				}
				if (row["CnName"] != null)
				{
					oa_UserInfo.CnName = row["CnName"].ToString();
				}
				if (row["DeptID"] != null && row["DeptID"].ToString() != "")
				{
					oa_UserInfo.DeptID = new int?(int.Parse(row["DeptID"].ToString()));
				}
				if (row["QQ"] != null)
				{
					oa_UserInfo.QQ = row["QQ"].ToString();
				}
				if (row["Msn"] != null)
				{
					oa_UserInfo.Msn = row["Msn"].ToString();
				}
				if (row["Email"] != null)
				{
					oa_UserInfo.Email = row["Email"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_UserInfo.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["Sex"] != null)
				{
					oa_UserInfo.Sex = row["Sex"].ToString();
				}
				if (row["Birthday"] != null && row["Birthday"].ToString() != "")
				{
					oa_UserInfo.Birthday = new DateTime?(DateTime.Parse(row["Birthday"].ToString()));
				}
				if (row["UserPwd"] != null)
				{
					oa_UserInfo.UserPwd = row["UserPwd"].ToString();
				}
				if (row["Address"] != null)
				{
					oa_UserInfo.Address = row["Address"].ToString();
				}
				if (row["ZipCode"] != null)
				{
					oa_UserInfo.ZipCode = row["ZipCode"].ToString();
				}
				if (row["PhonePrefix"] != null)
				{
					oa_UserInfo.PhonePrefix = row["PhonePrefix"].ToString();
				}
				if (row["Phone"] != null)
				{
					oa_UserInfo.Phone = row["Phone"].ToString();
				}
				if (row["PhonePostfix"] != null)
				{
					oa_UserInfo.PhonePostfix = row["PhonePostfix"].ToString();
				}
				if (row["IsPhone"] != null && row["IsPhone"].ToString() != "")
				{
					if (row["IsPhone"].ToString() == "1" || row["IsPhone"].ToString().ToLower() == "true")
					{
						oa_UserInfo.IsPhone = true;
					}
					else
					{
						oa_UserInfo.IsPhone = false;
					}
				}
				if (row["MobilePhone"] != null)
				{
					oa_UserInfo.MobilePhone = row["MobilePhone"].ToString();
				}
				if (row["Marks"] != null && row["Marks"].ToString() != "")
				{
					oa_UserInfo.Marks = new int?(int.Parse(row["Marks"].ToString()));
				}
				if (row["HistoryMarks"] != null && row["HistoryMarks"].ToString() != "")
				{
					oa_UserInfo.HistoryMarks = new int?(int.Parse(row["HistoryMarks"].ToString()));
				}
				if (row["UserMoney"] != null && row["UserMoney"].ToString() != "")
				{
					oa_UserInfo.UserMoney = new decimal?(decimal.Parse(row["UserMoney"].ToString()));
				}
				if (row["AlipayUserName"] != null)
				{
					oa_UserInfo.AlipayUserName = row["AlipayUserName"].ToString();
				}
				if (row["AlipayPwd"] != null)
				{
					oa_UserInfo.AlipayPwd = row["AlipayPwd"].ToString();
				}
				if (row["LastLoginTime"] != null && row["LastLoginTime"].ToString() != "")
				{
					oa_UserInfo.LastLoginTime = new DateTime?(DateTime.Parse(row["LastLoginTime"].ToString()));
				}
				if (row["LastIp"] != null)
				{
					oa_UserInfo.LastIp = row["LastIp"].ToString();
				}
				if (row["UserNote"] != null)
				{
					oa_UserInfo.UserNote = row["UserNote"].ToString();
				}
				if (row["UserFace"] != null)
				{
					oa_UserInfo.UserFace = row["UserFace"].ToString();
				}
				if (row["CardId"] != null)
				{
					oa_UserInfo.CardId = row["CardId"].ToString();
				}
				if (row["CardPicture"] != null)
				{
					oa_UserInfo.CardPicture = row["CardPicture"].ToString();
				}
				if (row["IsValid"] != null && row["IsValid"].ToString() != "")
				{
					if (row["IsValid"].ToString() == "1" || row["IsValid"].ToString().ToLower() == "true")
					{
						oa_UserInfo.IsValid = true;
					}
					else
					{
						oa_UserInfo.IsValid = false;
					}
				}
				if (row["DefaultUrl"] != null)
				{
					oa_UserInfo.DefaultUrl = row["DefaultUrl"].ToString();
				}
				if (row["ThemeId"] != null && row["ThemeId"].ToString() != "")
				{
					oa_UserInfo.ThemeId = new int?(int.Parse(row["ThemeId"].ToString()));
				}
				if (row["ServiceScore"] != null && row["ServiceScore"].ToString() != "")
				{
					oa_UserInfo.ServiceScore = new decimal?(decimal.Parse(row["ServiceScore"].ToString()));
				}
				if (row["IsPass"] != null && row["IsPass"].ToString() != "")
				{
					if (row["IsPass"].ToString() == "1" || row["IsPass"].ToString().ToLower() == "true")
					{
						oa_UserInfo.IsPass = true;
					}
					else
					{
						oa_UserInfo.IsPass = false;
					}
				}
				if (row["PayPWD"] != null)
				{
					oa_UserInfo.PayPWD = row["PayPWD"].ToString();
				}
				if (row["LoginCount"] != null && row["LoginCount"].ToString() != "")
				{
					oa_UserInfo.LoginCount = new int?(int.Parse(row["LoginCount"].ToString()));
				}
				if (row["isWork"] != null && row["isWork"].ToString() != "")
				{
					if (row["isWork"].ToString() == "1" || row["isWork"].ToString().ToLower() == "true")
					{
						oa_UserInfo.isWork = true;
					}
					else
					{
						oa_UserInfo.isWork = false;
					}
				}
				if (row["WorkingTime"] != null && row["WorkingTime"].ToString() != "")
				{
					oa_UserInfo.WorkingTime = new DateTime?(DateTime.Parse(row["WorkingTime"].ToString()));
				}
				if (row["GraduateSchool"] != null)
				{
					oa_UserInfo.GraduateSchool = row["GraduateSchool"].ToString();
				}
				if (row["GraduateTime"] != null && row["GraduateTime"].ToString() != "")
				{
					oa_UserInfo.GraduateTime = new DateTime?(DateTime.Parse(row["GraduateTime"].ToString()));
				}
				if (row["MajorName"] != null)
				{
					oa_UserInfo.MajorName = row["MajorName"].ToString();
				}
				if (row["IsEnabledEdit"] != null && row["IsEnabledEdit"].ToString() != "")
				{
					if (row["IsEnabledEdit"].ToString() == "1" || row["IsEnabledEdit"].ToString().ToLower() == "true")
					{
						oa_UserInfo.IsEnabledEdit = true;
					}
					else
					{
						oa_UserInfo.IsEnabledEdit = false;
					}
				}
				if (row["EditBy"] != null && row["EditBy"].ToString() != "")
				{
					oa_UserInfo.EditBy = new Guid(row["EditBy"].ToString());
				}
				if (row["EditDate"] != null && row["EditDate"].ToString() != "")
				{
					oa_UserInfo.EditDate = new DateTime?(DateTime.Parse(row["EditDate"].ToString()));
				}
				if (row["IsDelete"] != null && row["IsDelete"].ToString() != "")
				{
					if (row["IsDelete"].ToString() == "1" || row["IsDelete"].ToString().ToLower() == "true")
					{
						oa_UserInfo.IsDelete = true;
					}
					else
					{
						oa_UserInfo.IsDelete = false;
					}
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					oa_UserInfo.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					oa_UserInfo.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return oa_UserInfo;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0006EDFC File Offset: 0x0006CFFC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select UserID,UserName,ShowName,CnName,DeptID,QQ,Msn,Email,CreateTime,Sex,Birthday,UserPwd,Address,ZipCode,PhonePrefix,Phone,PhonePostfix,IsPhone,MobilePhone,Marks,HistoryMarks,UserMoney,AlipayUserName,AlipayPwd,LastLoginTime,LastIp,UserNote,UserFace,CardId,CardPicture,IsValid,DefaultUrl,ThemeId,ServiceScore,IsPass,PayPWD,LoginCount,isWork,WorkingTime,GraduateSchool,GraduateTime,MajorName,IsEnabledEdit,EditBy,EditDate,IsDelete,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM OA_UserInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0006EE64 File Offset: 0x0006D064
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" UserID,UserName,ShowName,CnName,DeptID,QQ,Msn,Email,CreateTime,Sex,Birthday,UserPwd,Address,ZipCode,PhonePrefix,Phone,PhonePostfix,IsPhone,MobilePhone,Marks,HistoryMarks,UserMoney,AlipayUserName,AlipayPwd,LastLoginTime,LastIp,UserNote,UserFace,CardId,CardPicture,IsValid,DefaultUrl,ThemeId,ServiceScore,IsPass,PayPWD,LoginCount,isWork,WorkingTime,GraduateSchool,GraduateTime,MajorName,IsEnabledEdit,EditBy,EditDate,IsDelete,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM OA_UserInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0006EF10 File Offset: 0x0006D110
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_UserInfo ");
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

		// Token: 0x06000742 RID: 1858 RVA: 0x0006EF84 File Offset: 0x0006D184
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
				stringBuilder.Append("order by T.UserID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_UserInfo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x0006F048 File Offset: 0x0006D248
		public void UpadtePwd(string userId, string newpwd)
		{
			GetRecordByPageOrder.ExeSql(string.Concat(new string[]
			{
				"update OA_UserInfo set userpwd='",
				DESEncrypt.Encrypt(newpwd),
				"' where UserID='",
				userId,
				"'"
			}), null);
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0006F090 File Offset: 0x0006D290
		public bool ResetPassword(string username, string newpassword)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ApplicationName", Membership.ApplicationName),
				new SqlParameter("@UserName", username),
				new SqlParameter("@NewPassword", "GPYeRkiY78QQCFWTa9+lPLdNW/U="),
				new SqlParameter("@PasswordSalt", "htFoCpehJh2CoScdW/Ho0w=="),
				new SqlParameter("@CurrentTimeUtc", DateTime.Now),
				new SqlParameter("@PasswordFormat", 1)
			};
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_Membership_SetPassword", parameters, out num2, null);
			Membership.GetUser(username).ChangePassword("123456", newpassword);
			return num == 0;
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0006F158 File Offset: 0x0006D358
		public OA_UserInfo GetModelByName(string userName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from OA_UserInfo ");
			stringBuilder.Append(" where UserName=@UserName ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.VarChar, 256)
			};
			array[0].Value = userName;
			OA_UserInfo oa_UserInfo = new OA_UserInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			OA_UserInfo result;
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

		// Token: 0x06000746 RID: 1862 RVA: 0x0006F210 File Offset: 0x0006D410
		public bool CreateStudentInfomation(string loginname, string name, string idcard, Random r, int areaID)
		{
			OA_UserInfo oa_UserInfo = new OA_UserInfo();
			bool result;
			try
			{
				string text = r.Next(100000, 999999).ToString();
				MembershipUser membershipUser = Membership.GetUser(loginname);
				if (membershipUser == null)
				{
					MembershipCreateStatus membershipCreateStatus;
					membershipUser = Membership.CreateUser(loginname, text, idcard + "@Project.com", "我的身份证号", idcard, true, out membershipCreateStatus);
					if (membershipUser != null)
					{
						if (!Roles.IsUserInRole(loginname, "student"))
						{
							Roles.AddUserToRole(loginname, "student");
						}
						oa_UserInfo = this.GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
						if (oa_UserInfo == null)
						{
							if (!this.Exists(new Guid(membershipUser.ProviderUserKey.ToString())))
							{
								this.Add(new OA_UserInfo
								{
									UserID = new Guid(membershipUser.ProviderUserKey.ToString()),
									UserName = loginname,
									UserPwd = DESEncrypt.Encrypt(text),
									UserFace = ConfigHelper.GetConfigString("DefaultFace"),
									CardId = idcard,
									CnName = name,
									CreateTime = new DateTime?(DateTime.Now),
									LastLoginTime = new DateTime?(DateTime.Now),
									ShowName = name
								});
							}
						}
					}
				}
				result = true;
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0006F3B0 File Offset: 0x0006D5B0
		public bool IsCompleteInfomation(string userId)
		{
			string text = "1";
			OA_UserInfo model = this.GetModel(new Guid(userId));
			if (model != null)
			{
				if (string.IsNullOrEmpty(model.ShowName))
				{
					text += "0";
				}
				if (string.IsNullOrEmpty(model.Phone))
				{
					text += "0";
				}
			}
			else
			{
				text = "0";
			}
			return !text.Contains("0");
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0006F438 File Offset: 0x0006D638
		public void AddLoginCount(string userId, Page page)
		{
			OA_UserInfo model = this.GetModel(new Guid(userId));
			if (model != null)
			{
				if (model.LoginCount == null)
				{
					model.LoginCount = new int?(1);
				}
				else
				{
					model.LoginCount++;
				}
				model.LastLoginTime = new DateTime?(DateTime.Now);
				model.LastIp = page.Request.UserHostAddress;
				this.Update(model);
			}
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x0006F4DC File Offset: 0x0006D6DC
		public void AddLoginCount(string userId, HttpContext hc)
		{
			OA_UserInfo model = this.GetModel(new Guid(userId));
			if (model != null)
			{
				if (model.LoginCount == null)
				{
					model.LoginCount = new int?(1);
				}
				else
				{
					model.LoginCount++;
				}
				model.LastLoginTime = new DateTime?(DateTime.Now);
				model.LastIp = hc.Request.UserHostAddress;
				this.Update(model);
			}
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x0006F580 File Offset: 0x0006D780
		public OA_UserInfo GetModelByIdCard(string idCard)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from OA_UserInfo ");
			stringBuilder.Append(" where CardId=@CardId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CardId", SqlDbType.VarChar, 256)
			};
			array[0].Value = idCard;
			OA_UserInfo oa_UserInfo = new OA_UserInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			OA_UserInfo result;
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

		// Token: 0x0600074B RID: 1867 RVA: 0x0006F638 File Offset: 0x0006D838
		public string getUserRole(string userName)
		{
			string text = "";
			foreach (string str in Roles.GetRolesForUser(userName))
			{
				string modelField = GetRecordByPageOrder.GetModelField("aspnet_Roles", "Description", "RoleName='" + str + "'");
				text = text + modelField + ",";
			}
			if (text.Length > 0)
			{
				text = text.Remove(text.Length - 1, 1);
			}
			return text;
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0006F6C8 File Offset: 0x0006D8C8
		public DataSet getSchoolManager(OA_UserInfo modelUserinfo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select u.UserId,u.UserName from dbo.aspnet_Roles r join dbo.aspnet_UsersInRoles uir on r.RoleId=uir.RoleId join dbo.aspnet_Users u on uir.UserId=u.UserId where  r.RoleName='oaSchoolAdmin'  and r.ColumnId = " + modelUserinfo.ColumnId);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
