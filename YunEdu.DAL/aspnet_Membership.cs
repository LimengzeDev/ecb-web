using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000018 RID: 24
	public class aspnet_Membership
	{
		// Token: 0x06000136 RID: 310 RVA: 0x00019820 File Offset: 0x00018820
		public bool Exists(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_Membership_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00019888 File Offset: 0x00018888
		public bool Exists(Guid UserId, string AliasAccount)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AliasAccount", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = AliasAccount;
			array[1].Value = UserId;
			stringBuilder.Append("select count(0) FROM aspnet_Membership where AliasAccount=@AliasAccount and UserId<>@UserId");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00019904 File Offset: 0x00018904
		public void Add(aspnet_Membership model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Password", SqlDbType.NVarChar, 128),
				new SqlParameter("@PasswordFormat", SqlDbType.Int, 4),
				new SqlParameter("@PasswordSalt", SqlDbType.NVarChar, 128),
				new SqlParameter("@MobilePIN", SqlDbType.NVarChar, 16),
				new SqlParameter("@Email", SqlDbType.NVarChar, 256),
				new SqlParameter("@LoweredEmail", SqlDbType.NVarChar, 256),
				new SqlParameter("@PasswordQuestion", SqlDbType.NVarChar, 256),
				new SqlParameter("@PasswordAnswer", SqlDbType.NVarChar, 128),
				new SqlParameter("@IsApproved", SqlDbType.Bit, 1),
				new SqlParameter("@IsLockedOut", SqlDbType.Bit, 1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@LastLoginDate", SqlDbType.DateTime),
				new SqlParameter("@LastPasswordChangedDate", SqlDbType.DateTime),
				new SqlParameter("@LastLockoutDate", SqlDbType.DateTime),
				new SqlParameter("@FailedPasswordAttemptCount", SqlDbType.Int, 4),
				new SqlParameter("@FailedPasswordAttemptWindowStart", SqlDbType.DateTime),
				new SqlParameter("@FailedPasswordAnswerAttemptCount", SqlDbType.Int, 4),
				new SqlParameter("@FailedPasswordAnswerAttemptWindowStart", SqlDbType.DateTime),
				new SqlParameter("@Comment", SqlDbType.NText),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@DPassword", SqlDbType.NVarChar, 500),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 500),
				new SqlParameter("@CName", SqlDbType.NVarChar, 50),
				new SqlParameter("@AliasAccount", SqlDbType.NVarChar, 50),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@IDCardNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ClientId", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsFace", SqlDbType.Int, 4),
				new SqlParameter("@IsActivated", SqlDbType.Int, 4),
				new SqlParameter("@ActivateTime", SqlDbType.DateTime),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 256),
				new SqlParameter("@AppVersion", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = Guid.NewGuid();
			array[2].Value = model.Password;
			array[3].Value = model.PasswordFormat;
			array[4].Value = model.PasswordSalt;
			array[5].Value = model.MobilePIN;
			array[6].Value = model.Email;
			array[7].Value = model.LoweredEmail;
			array[8].Value = model.PasswordQuestion;
			array[9].Value = model.PasswordAnswer;
			array[10].Value = model.IsApproved;
			array[11].Value = model.IsLockedOut;
			array[12].Value = model.CreateDate;
			array[13].Value = model.LastLoginDate;
			array[14].Value = model.LastPasswordChangedDate;
			array[15].Value = model.LastLockoutDate;
			array[16].Value = model.FailedPasswordAttemptCount;
			array[17].Value = model.FailedPasswordAttemptWindowStart;
			array[18].Value = model.FailedPasswordAnswerAttemptCount;
			array[19].Value = model.FailedPasswordAnswerAttemptWindowStart;
			array[20].Value = model.Comment;
			array[21].Value = model.ColumnID;
			array[22].Value = model.ColumnPath;
			array[23].Value = model.DPassword;
			array[24].Value = model.MobilePhone;
			array[25].Value = model.Photo;
			array[26].Value = model.CName;
			array[27].Value = model.AliasAccount;
			array[28].Value = model.StudentCode;
			array[29].Value = model.TeacherNo;
			array[30].Value = model.IDCardNo;
			array[31].Value = model.ClientId;
			array[32].Value = model.IsFace;
			array[33].Value = model.IsActivated;
			if (model.ActivateTime == DateTime.MinValue)
			{
				array[34].Value = DBNull.Value;
			}
			else
			{
				array[34].Value = model.ActivateTime;
			}
			array[35].Value = model.UserName;
			array[36].Value = model.AppVersion;
			int num;
			DbHelperSQL.RunProcedure("aspnet_Membership_ADD", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00019E80 File Offset: 0x00018E80
		public bool Update(aspnet_Membership model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Password", SqlDbType.NVarChar, 128),
				new SqlParameter("@PasswordFormat", SqlDbType.Int, 4),
				new SqlParameter("@PasswordSalt", SqlDbType.NVarChar, 128),
				new SqlParameter("@MobilePIN", SqlDbType.NVarChar, 16),
				new SqlParameter("@Email", SqlDbType.NVarChar, 256),
				new SqlParameter("@LoweredEmail", SqlDbType.NVarChar, 256),
				new SqlParameter("@PasswordQuestion", SqlDbType.NVarChar, 256),
				new SqlParameter("@PasswordAnswer", SqlDbType.NVarChar, 128),
				new SqlParameter("@IsApproved", SqlDbType.Bit, 1),
				new SqlParameter("@IsLockedOut", SqlDbType.Bit, 1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@LastLoginDate", SqlDbType.DateTime),
				new SqlParameter("@LastPasswordChangedDate", SqlDbType.DateTime),
				new SqlParameter("@LastLockoutDate", SqlDbType.DateTime),
				new SqlParameter("@FailedPasswordAttemptCount", SqlDbType.Int, 4),
				new SqlParameter("@FailedPasswordAttemptWindowStart", SqlDbType.DateTime),
				new SqlParameter("@FailedPasswordAnswerAttemptCount", SqlDbType.Int, 4),
				new SqlParameter("@FailedPasswordAnswerAttemptWindowStart", SqlDbType.DateTime),
				new SqlParameter("@Comment", SqlDbType.NText),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@DPassword", SqlDbType.NVarChar, 500),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 500),
				new SqlParameter("@CName", SqlDbType.NVarChar, 50),
				new SqlParameter("@AliasAccount", SqlDbType.NVarChar, 50),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@IDCardNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ClientId", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsFace", SqlDbType.Int, 4),
				new SqlParameter("@IsActivated", SqlDbType.Int, 4),
				new SqlParameter("@ActivateTime", SqlDbType.DateTime),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 256),
				new SqlParameter("@AppVersion", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ApplicationId;
			array[1].Value = model.UserId;
			array[2].Value = model.Password;
			array[3].Value = model.PasswordFormat;
			array[4].Value = model.PasswordSalt;
			array[5].Value = model.MobilePIN;
			array[6].Value = model.Email;
			array[7].Value = model.LoweredEmail;
			array[8].Value = model.PasswordQuestion;
			array[9].Value = model.PasswordAnswer;
			array[10].Value = model.IsApproved;
			array[11].Value = model.IsLockedOut;
			array[12].Value = model.CreateDate;
			array[13].Value = model.LastLoginDate;
			array[14].Value = model.LastPasswordChangedDate;
			array[15].Value = model.LastLockoutDate;
			array[16].Value = model.FailedPasswordAttemptCount;
			array[17].Value = model.FailedPasswordAttemptWindowStart;
			array[18].Value = model.FailedPasswordAnswerAttemptCount;
			array[19].Value = model.FailedPasswordAnswerAttemptWindowStart;
			array[20].Value = model.Comment;
			array[21].Value = model.ColumnID;
			array[22].Value = model.ColumnPath;
			array[23].Value = model.DPassword;
			array[24].Value = model.MobilePhone;
			array[25].Value = model.Photo;
			array[26].Value = model.CName;
			array[27].Value = model.AliasAccount;
			array[28].Value = model.StudentCode;
			array[29].Value = model.TeacherNo;
			array[30].Value = model.IDCardNo;
			array[31].Value = model.ClientId;
			array[32].Value = model.IsFace;
			array[33].Value = model.IsActivated;
			if (model.ActivateTime == DateTime.MinValue)
			{
				array[34].Value = DBNull.Value;
			}
			else
			{
				array[34].Value = model.ActivateTime;
			}
			array[35].Value = model.UserName;
			array[36].Value = model.AppVersion;
			DbHelperSQL.RunProcedure("aspnet_Membership_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0001A418 File Offset: 0x00019418
		public bool Delete(Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			DbHelperSQL.RunProcedure("aspnet_Membership_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0001A47C File Offset: 0x0001947C
		public bool DeleteList(string UserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_Membership ");
			stringBuilder.Append(" where UserId in (" + UserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0001A4DC File Offset: 0x000194DC
		public aspnet_Membership GetModel(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			aspnet_Membership aspnet_Membership = new aspnet_Membership();
			DataSet dataSet = DbHelperSQL.RunProcedure("aspnet_Membership_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			aspnet_Membership result;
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

		// Token: 0x0600013D RID: 317 RVA: 0x0001A57C File Offset: 0x0001957C
		public aspnet_Membership DataRowToModel(DataRow row)
		{
			aspnet_Membership aspnet_Membership = new aspnet_Membership();
			if (row != null)
			{
				if (row["ApplicationId"].ToString() != "")
				{
					aspnet_Membership.ApplicationId = new Guid(row["ApplicationId"].ToString());
				}
				if (row["UserId"].ToString() != "")
				{
					aspnet_Membership.UserId = new Guid(row["UserId"].ToString());
				}
				aspnet_Membership.Password = row["Password"].ToString();
				if (row["PasswordFormat"].ToString() != "")
				{
					aspnet_Membership.PasswordFormat = int.Parse(row["PasswordFormat"].ToString());
				}
				aspnet_Membership.PasswordSalt = row["PasswordSalt"].ToString();
				aspnet_Membership.MobilePIN = row["MobilePIN"].ToString();
				aspnet_Membership.Email = row["Email"].ToString();
				aspnet_Membership.LoweredEmail = row["LoweredEmail"].ToString();
				aspnet_Membership.PasswordQuestion = row["PasswordQuestion"].ToString();
				aspnet_Membership.PasswordAnswer = row["PasswordAnswer"].ToString();
				if (row["IsApproved"].ToString() != "")
				{
					if (row["IsApproved"].ToString() == "1" || row["IsApproved"].ToString().ToLower() == "true")
					{
						aspnet_Membership.IsApproved = true;
					}
					else
					{
						aspnet_Membership.IsApproved = false;
					}
				}
				if (row["IsLockedOut"].ToString() != "")
				{
					if (row["IsLockedOut"].ToString() == "1" || row["IsLockedOut"].ToString().ToLower() == "true")
					{
						aspnet_Membership.IsLockedOut = true;
					}
					else
					{
						aspnet_Membership.IsLockedOut = false;
					}
				}
				if (row["CreateDate"].ToString() != "")
				{
					aspnet_Membership.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
				if (row["LastLoginDate"].ToString() != "")
				{
					aspnet_Membership.LastLoginDate = DateTime.Parse(row["LastLoginDate"].ToString());
				}
				if (row["LastPasswordChangedDate"].ToString() != "")
				{
					aspnet_Membership.LastPasswordChangedDate = DateTime.Parse(row["LastPasswordChangedDate"].ToString());
				}
				if (row["LastLockoutDate"].ToString() != "")
				{
					aspnet_Membership.LastLockoutDate = DateTime.Parse(row["LastLockoutDate"].ToString());
				}
				if (row["FailedPasswordAttemptCount"].ToString() != "")
				{
					aspnet_Membership.FailedPasswordAttemptCount = int.Parse(row["FailedPasswordAttemptCount"].ToString());
				}
				if (row["FailedPasswordAttemptWindowStart"].ToString() != "")
				{
					aspnet_Membership.FailedPasswordAttemptWindowStart = DateTime.Parse(row["FailedPasswordAttemptWindowStart"].ToString());
				}
				if (row["FailedPasswordAnswerAttemptCount"].ToString() != "")
				{
					aspnet_Membership.FailedPasswordAnswerAttemptCount = int.Parse(row["FailedPasswordAnswerAttemptCount"].ToString());
				}
				if (row["FailedPasswordAnswerAttemptWindowStart"].ToString() != "")
				{
					aspnet_Membership.FailedPasswordAnswerAttemptWindowStart = DateTime.Parse(row["FailedPasswordAnswerAttemptWindowStart"].ToString());
				}
				if (row["ColumnID"].ToString() != "")
				{
					aspnet_Membership.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				if (row["MobilePhone"].ToString() != "")
				{
					aspnet_Membership.MobilePhone = row["MobilePhone"].ToString();
				}
				if (row["DPassword"].ToString() != "")
				{
					aspnet_Membership.DPassword = row["DPassword"].ToString();
				}
				aspnet_Membership.ColumnPath = row["ColumnPath"].ToString();
				aspnet_Membership.Comment = row["Comment"].ToString();
				aspnet_Membership.Photo = row["Photo"].ToString();
				aspnet_Membership.CName = row["CName"].ToString();
				aspnet_Membership.AliasAccount = row["AliasAccount"].ToString();
				aspnet_Membership.StudentCode = row["StudentCode"].ToString();
				aspnet_Membership.TeacherNo = row["TeacherNo"].ToString();
				aspnet_Membership.IDCardNo = row["IDCardNo"].ToString();
				aspnet_Membership.ClientId = row["ClientId"].ToString();
				if (row["IsFace"].ToString() != "")
				{
					aspnet_Membership.IsFace = int.Parse(row["IsFace"].ToString());
				}
				if (row["IsActivated"].ToString() != "")
				{
					aspnet_Membership.IsActivated = int.Parse(row["IsActivated"].ToString());
				}
				if (row["ActivateTime"].ToString() != "")
				{
					aspnet_Membership.ActivateTime = DateTime.Parse(row["ActivateTime"].ToString());
				}
				if (row["UserName"].ToString() != "")
				{
					aspnet_Membership.UserName = row["UserName"].ToString();
				}
				if (row["ICCardNo"].ToString() != "")
				{
					aspnet_Membership.ICCardNo = row["ICCardNo"].ToString();
				}
				if (row["AppVersion"].ToString() != "")
				{
					aspnet_Membership.AppVersion = row["AppVersion"].ToString();
				}
			}
			return aspnet_Membership;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0001ACE4 File Offset: 0x00019CE4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Photo,CName,AliasAccount,StudentCode,TeacherNo,IDCardNo,DPassword,MobilePhone,ColumnID, ColumnPath,ApplicationId,UserId,Password,PasswordFormat,PasswordSalt,MobilePIN,Email,LoweredEmail,PasswordQuestion,PasswordAnswer,IsApproved,IsLockedOut,CreateDate,LastLoginDate,LastPasswordChangedDate,LastLockoutDate,FailedPasswordAttemptCount,FailedPasswordAttemptWindowStart,FailedPasswordAnswerAttemptCount,FailedPasswordAnswerAttemptWindowStart,Comment,ClientId,IsFace,IsActivated,ActivateTime,UserName,ICCardNo,AppVersion ");
			stringBuilder.Append(" FROM aspnet_Membership ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0001AD50 File Offset: 0x00019D50
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Photo,CName,AliasAccount,StudentCode,TeacherNo,IDCardNo,DPassword,MobilePhone,ColumnID, ColumnPath,ApplicationId,UserId,Password,PasswordFormat,PasswordSalt,MobilePIN,Email,LoweredEmail,PasswordQuestion,PasswordAnswer,IsApproved,IsLockedOut,CreateDate,LastLoginDate,LastPasswordChangedDate,LastLockoutDate,FailedPasswordAttemptCount,FailedPasswordAttemptWindowStart,FailedPasswordAnswerAttemptCount,FailedPasswordAnswerAttemptWindowStart,Comment,ClientId,IsFace,IsActivated,ActivateTime,UserName,ICCardNo,AppVersion ");
			stringBuilder.Append(" FROM aspnet_Membership ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0001AE00 File Offset: 0x00019E00
		public bool ValidatePwd(Guid UserId)
		{
			bool result = false;
			aspnet_Membership model = this.GetModel(UserId);
			string a = DESEncrypt.Decrypt(model.DPassword, "t@oZh1#888~");
			if (a == "123456" || a == "654321")
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0001AE58 File Offset: 0x00019E58
		public bool ValidateUserByUserName(string UserName, string pwd)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(0) FROM  aspnet_Membership a left JOIN UserInfos b on a.UserId=b.UserID LEFT JOIN aspnet_UsersInRoles c ON a.UserId = c.UserId where a.DPassword=@pwd and b.UserNo=@UserName and c.ColumnDepth = 6");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@pwd", SqlDbType.NVarChar, 500)
			};
			array[0].Value = UserName;
			array[1].Value = DESEncrypt.Encrypt(pwd, "t@oZh1#888~");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0001AEE4 File Offset: 0x00019EE4
		public bool ValidateUserByIdCard(string IdCard, string pwd)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(0) FROM  aspnet_Membership a left JOIN UserInfos b on a.UserId=b.UserID LEFT JOIN aspnet_UsersInRoles c ON a.UserId = c.UserId where a.DPassword=@pwd and b.IdCard=@IdCard and c.ColumnDepth = 6");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@IdCard", SqlDbType.NVarChar, 100),
				new SqlParameter("@pwd", SqlDbType.NVarChar, 500)
			};
			array[0].Value = DESEncrypt.Encrypt(IdCard, "taozhi");
			array[1].Value = DESEncrypt.Encrypt(pwd, "t@oZh1#888~");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0001AF78 File Offset: 0x00019F78
		public bool UpdatePhoto(string Photo, Guid UserId)
		{
			string sqlstring = "begin tran\r\n                                update aspnet_Membership set Photo=@Photo where UserId=@UserId\r\n                                update JC_StudentInfos set Photo=@Photo where ID=@UserId\r\n                                update UserInfos set UserPhoto=@Photo where UserID=@UserId\r\n                                update LWPS_Professor set Photo=@Photo where UserID=@UserId\r\n\r\n                                commit TRAN\r\n\r\n                                if @@error <> 0 \r\n                                begin\r\n                                        rollback tran\r\n                                end ";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Photo", SqlDbType.NVarChar, 500),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Photo;
			array[1].Value = UserId;
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, null);
			return num > 0;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0001AFF8 File Offset: 0x00019FF8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_Membership ");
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

		// Token: 0x06000145 RID: 325 RVA: 0x0001B06C File Offset: 0x0001A06C
		public bool ExistsByIdCardNo(string idCardNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@IdCard", SqlDbType.NVarChar, 50)
			};
			array[0].Value = idCardNo;
			stringBuilder.Append("select count(0) FROM aspnet_Membership where IDCardNo=@IdCard");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0001B0C8 File Offset: 0x0001A0C8
		public aspnet_Membership GetModelByIdCardNo(string idCardNo)
		{
			aspnet_Membership result;
			if (string.IsNullOrEmpty(idCardNo))
			{
				result = null;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@IdCard", SqlDbType.NVarChar, 50)
				};
				array[0].Value = idCardNo;
				stringBuilder.Append("select * FROM aspnet_Membership where IDCardNo=@IdCard");
				aspnet_Membership aspnet_Membership = new aspnet_Membership();
				DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
				if (dataSet.Tables[0].Rows.Count > 0)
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

		// Token: 0x06000147 RID: 327 RVA: 0x0001B18C File Offset: 0x0001A18C
		public aspnet_Membership GetModelByICCardNo(string icCardNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ICCardNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = icCardNo;
			stringBuilder.Append("select * FROM aspnet_Membership where ICCardNo=@ICCardNo");
			aspnet_Membership aspnet_Membership = new aspnet_Membership();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			aspnet_Membership result;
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

		// Token: 0x06000148 RID: 328 RVA: 0x0001B238 File Offset: 0x0001A238
		public bool UpdateIcCard(Guid UserId, long icCardNo)
		{
			string sqlstring = "update aspnet_Membership set ICCardNo=@ICCardNo where UserId=@UserId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ICCardNo", SqlDbType.NVarChar, 500),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = icCardNo;
			array[1].Value = UserId;
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, null);
			return num > 0;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0001B2C0 File Offset: 0x0001A2C0
		public aspnet_Membership GetModelByUserName(string userName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NVarChar, 500)
			};
			array[0].Value = userName;
			stringBuilder.Append("select * FROM aspnet_Membership where UserName=@UserName");
			aspnet_Membership aspnet_Membership = new aspnet_Membership();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			aspnet_Membership result;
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
