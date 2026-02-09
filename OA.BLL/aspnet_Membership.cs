using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000003 RID: 3
	public class aspnet_Membership
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00002A44 File Offset: 0x00000C44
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

		// Token: 0x06000012 RID: 18 RVA: 0x00002A94 File Offset: 0x00000C94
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
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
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
			int num;
			DbHelperSQL.RunProcedure("aspnet_Membership_ADD", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002DDC File Offset: 0x00000FDC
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
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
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
			DbHelperSQL.RunProcedure("aspnet_Membership_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00003130 File Offset: 0x00001330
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

		// Token: 0x06000015 RID: 21 RVA: 0x00003184 File Offset: 0x00001384
		public bool DeleteList(string UserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_Membership ");
			stringBuilder.Append(" where UserId in (" + UserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000031D4 File Offset: 0x000013D4
		public aspnet_Membership GetModel(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			aspnet_Membership aspnet_Membership = new aspnet_Membership();
			DataSet dataSet = DbHelperSQL.RunProcedure("aspnet_Membership_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["ApplicationId"].ToString() != "")
				{
					aspnet_Membership.ApplicationId = new Guid(dataSet.Tables[0].Rows[0]["ApplicationId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					aspnet_Membership.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				aspnet_Membership.Password = dataSet.Tables[0].Rows[0]["Password"].ToString();
				if (dataSet.Tables[0].Rows[0]["PasswordFormat"].ToString() != "")
				{
					aspnet_Membership.PasswordFormat = int.Parse(dataSet.Tables[0].Rows[0]["PasswordFormat"].ToString());
				}
				aspnet_Membership.PasswordSalt = dataSet.Tables[0].Rows[0]["PasswordSalt"].ToString();
				aspnet_Membership.MobilePIN = dataSet.Tables[0].Rows[0]["MobilePIN"].ToString();
				aspnet_Membership.Email = dataSet.Tables[0].Rows[0]["Email"].ToString();
				aspnet_Membership.LoweredEmail = dataSet.Tables[0].Rows[0]["LoweredEmail"].ToString();
				aspnet_Membership.PasswordQuestion = dataSet.Tables[0].Rows[0]["PasswordQuestion"].ToString();
				aspnet_Membership.PasswordAnswer = dataSet.Tables[0].Rows[0]["PasswordAnswer"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsApproved"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsApproved"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsApproved"].ToString().ToLower() == "true")
					{
						aspnet_Membership.IsApproved = true;
					}
					else
					{
						aspnet_Membership.IsApproved = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsLockedOut"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsLockedOut"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsLockedOut"].ToString().ToLower() == "true")
					{
						aspnet_Membership.IsLockedOut = true;
					}
					else
					{
						aspnet_Membership.IsLockedOut = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["CreateDate"].ToString() != "")
				{
					aspnet_Membership.CreateDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateDate"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastLoginDate"].ToString() != "")
				{
					aspnet_Membership.LastLoginDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastLoginDate"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastPasswordChangedDate"].ToString() != "")
				{
					aspnet_Membership.LastPasswordChangedDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastPasswordChangedDate"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastLockoutDate"].ToString() != "")
				{
					aspnet_Membership.LastLockoutDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastLockoutDate"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["FailedPasswordAttemptCount"].ToString() != "")
				{
					aspnet_Membership.FailedPasswordAttemptCount = int.Parse(dataSet.Tables[0].Rows[0]["FailedPasswordAttemptCount"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["FailedPasswordAttemptWindowStart"].ToString() != "")
				{
					aspnet_Membership.FailedPasswordAttemptWindowStart = DateTime.Parse(dataSet.Tables[0].Rows[0]["FailedPasswordAttemptWindowStart"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["FailedPasswordAnswerAttemptCount"].ToString() != "")
				{
					aspnet_Membership.FailedPasswordAnswerAttemptCount = int.Parse(dataSet.Tables[0].Rows[0]["FailedPasswordAnswerAttemptCount"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["FailedPasswordAnswerAttemptWindowStart"].ToString() != "")
				{
					aspnet_Membership.FailedPasswordAnswerAttemptWindowStart = DateTime.Parse(dataSet.Tables[0].Rows[0]["FailedPasswordAnswerAttemptWindowStart"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					aspnet_Membership.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				aspnet_Membership.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				aspnet_Membership.Comment = dataSet.Tables[0].Rows[0]["Comment"].ToString();
				aspnet_Membership.MobilePhone = dataSet.Tables[0].Rows[0]["MobilePhone"].ToString();
				aspnet_Membership.DPassword = dataSet.Tables[0].Rows[0]["DPassword"].ToString();
				return aspnet_Membership;
			}
			return null;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003A24 File Offset: 0x00001C24
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ColumnID, ColumnPath,ApplicationId,UserId,Password,PasswordFormat,PasswordSalt,MobilePIN,Email,LoweredEmail,PasswordQuestion,PasswordAnswer,IsApproved,IsLockedOut,CreateDate,LastLoginDate,LastPasswordChangedDate,LastLockoutDate,FailedPasswordAttemptCount,FailedPasswordAttemptWindowStart,FailedPasswordAnswerAttemptCount,FailedPasswordAnswerAttemptWindowStart,Comment,MobilePhone,DPassword ");
			stringBuilder.Append(" FROM aspnet_Membership ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00003A84 File Offset: 0x00001C84
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ColumnID, ColumnPath,ApplicationId,UserId,Password,PasswordFormat,PasswordSalt,MobilePIN,Email,LoweredEmail,PasswordQuestion,PasswordAnswer,IsApproved,IsLockedOut,CreateDate,LastLoginDate,LastPasswordChangedDate,LastLockoutDate,FailedPasswordAttemptCount,FailedPasswordAttemptWindowStart,FailedPasswordAnswerAttemptCount,FailedPasswordAnswerAttemptWindowStart,Comment,MobilePhone,DPassword ");
			stringBuilder.Append(" FROM aspnet_Membership ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003B20 File Offset: 0x00001D20
		public List<aspnet_Membership> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00003B48 File Offset: 0x00001D48
		public List<aspnet_Membership> DataTableToList(DataTable dt)
		{
			List<aspnet_Membership> list = new List<aspnet_Membership>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					aspnet_Membership aspnet_Membership = new aspnet_Membership();
					if (dt.Rows[i]["ApplicationId"].ToString() != "")
					{
						aspnet_Membership.ApplicationId = new Guid(dt.Rows[i]["ApplicationId"].ToString());
					}
					if (dt.Rows[i]["UserId"].ToString() != "")
					{
						aspnet_Membership.UserId = new Guid(dt.Rows[i]["UserId"].ToString());
					}
					aspnet_Membership.Password = dt.Rows[i]["Password"].ToString();
					if (dt.Rows[i]["PasswordFormat"].ToString() != "")
					{
						aspnet_Membership.PasswordFormat = int.Parse(dt.Rows[i]["PasswordFormat"].ToString());
					}
					aspnet_Membership.PasswordSalt = dt.Rows[i]["PasswordSalt"].ToString();
					aspnet_Membership.MobilePIN = dt.Rows[i]["MobilePIN"].ToString();
					aspnet_Membership.Email = dt.Rows[i]["Email"].ToString();
					aspnet_Membership.LoweredEmail = dt.Rows[i]["LoweredEmail"].ToString();
					aspnet_Membership.PasswordQuestion = dt.Rows[i]["PasswordQuestion"].ToString();
					aspnet_Membership.PasswordAnswer = dt.Rows[i]["PasswordAnswer"].ToString();
					if (dt.Rows[i]["IsApproved"].ToString() != "")
					{
						if (dt.Rows[i]["IsApproved"].ToString() == "1" || dt.Rows[i]["IsApproved"].ToString().ToLower() == "true")
						{
							aspnet_Membership.IsApproved = true;
						}
						else
						{
							aspnet_Membership.IsApproved = false;
						}
					}
					if (dt.Rows[i]["IsLockedOut"].ToString() != "")
					{
						if (dt.Rows[i]["IsLockedOut"].ToString() == "1" || dt.Rows[i]["IsLockedOut"].ToString().ToLower() == "true")
						{
							aspnet_Membership.IsLockedOut = true;
						}
						else
						{
							aspnet_Membership.IsLockedOut = false;
						}
					}
					if (dt.Rows[i]["CreateDate"].ToString() != "")
					{
						aspnet_Membership.CreateDate = DateTime.Parse(dt.Rows[i]["CreateDate"].ToString());
					}
					if (dt.Rows[i]["LastLoginDate"].ToString() != "")
					{
						aspnet_Membership.LastLoginDate = DateTime.Parse(dt.Rows[i]["LastLoginDate"].ToString());
					}
					if (dt.Rows[i]["LastPasswordChangedDate"].ToString() != "")
					{
						aspnet_Membership.LastPasswordChangedDate = DateTime.Parse(dt.Rows[i]["LastPasswordChangedDate"].ToString());
					}
					if (dt.Rows[i]["LastLockoutDate"].ToString() != "")
					{
						aspnet_Membership.LastLockoutDate = DateTime.Parse(dt.Rows[i]["LastLockoutDate"].ToString());
					}
					if (dt.Rows[i]["FailedPasswordAttemptCount"].ToString() != "")
					{
						aspnet_Membership.FailedPasswordAttemptCount = int.Parse(dt.Rows[i]["FailedPasswordAttemptCount"].ToString());
					}
					if (dt.Rows[i]["FailedPasswordAttemptWindowStart"].ToString() != "")
					{
						aspnet_Membership.FailedPasswordAttemptWindowStart = DateTime.Parse(dt.Rows[i]["FailedPasswordAttemptWindowStart"].ToString());
					}
					if (dt.Rows[i]["FailedPasswordAnswerAttemptCount"].ToString() != "")
					{
						aspnet_Membership.FailedPasswordAnswerAttemptCount = int.Parse(dt.Rows[i]["FailedPasswordAnswerAttemptCount"].ToString());
					}
					if (dt.Rows[i]["FailedPasswordAnswerAttemptWindowStart"].ToString() != "")
					{
						aspnet_Membership.FailedPasswordAnswerAttemptWindowStart = DateTime.Parse(dt.Rows[i]["FailedPasswordAnswerAttemptWindowStart"].ToString());
					}
					aspnet_Membership.Comment = dt.Rows[i]["Comment"].ToString();
					list.Add(aspnet_Membership);
				}
			}
			return list;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000040F9 File Offset: 0x000022F9
		public DataSet GetAllList()
		{
			return this.GetList("");
		}
	}
}
