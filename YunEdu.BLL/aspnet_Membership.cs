using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000076 RID: 118
	public class aspnet_Membership
	{
		// Token: 0x060007CC RID: 1996 RVA: 0x0001CC60 File Offset: 0x0001BC60
		public bool Exists(Guid UserId)
		{
			return this.dal.Exists(UserId);
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x0001CC80 File Offset: 0x0001BC80
		public bool Exists(Guid UserId, string AliasAccount)
		{
			return this.dal.Exists(UserId, AliasAccount);
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x0001CC9F File Offset: 0x0001BC9F
		public void Add(YunEdu.Model.aspnet_Membership model)
		{
			this.dal.Add(model);
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x0001CCB0 File Offset: 0x0001BCB0
		public bool Update(YunEdu.Model.aspnet_Membership model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x0001CCD0 File Offset: 0x0001BCD0
		public bool Delete(Guid UserId)
		{
			return this.dal.Delete(UserId);
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x0001CCF0 File Offset: 0x0001BCF0
		public bool DeleteList(string UserIdlist)
		{
			return this.dal.DeleteList(UserIdlist);
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x0001CD10 File Offset: 0x0001BD10
		public YunEdu.Model.aspnet_Membership GetModel(Guid UserId)
		{
			return this.dal.GetModel(UserId);
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x0001CD30 File Offset: 0x0001BD30
		public YunEdu.Model.aspnet_Membership GetModelByCache(Guid UserId)
		{
			string cacheKey = "aspnet_MembershipModel-" + UserId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(UserId);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (YunEdu.Model.aspnet_Membership)obj;
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0001CDCC File Offset: 0x0001BDCC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0001CDEC File Offset: 0x0001BDEC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0001CE0C File Offset: 0x0001BE0C
		public List<YunEdu.Model.aspnet_Membership> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x0001CE40 File Offset: 0x0001BE40
		public List<YunEdu.Model.aspnet_Membership> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_Membership> list = new List<YunEdu.Model.aspnet_Membership>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_Membership aspnet_Membership = new YunEdu.Model.aspnet_Membership();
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
					aspnet_Membership.Photo = dt.Rows[i]["Photo"].ToString();
					aspnet_Membership.CName = dt.Rows[i]["CName"].ToString();
					aspnet_Membership.AliasAccount = dt.Rows[i]["AliasAccount"].ToString();
					aspnet_Membership.StudentCode = dt.Rows[i]["StudentCode"].ToString();
					aspnet_Membership.TeacherNo = dt.Rows[i]["TeacherNo"].ToString();
					aspnet_Membership.IDCardNo = dt.Rows[i]["IDCardNo"].ToString();
					list.Add(aspnet_Membership);
				}
			}
			return list;
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0001D584 File Offset: 0x0001C584
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0001D5A4 File Offset: 0x0001C5A4
		public bool ValidatePwd(Guid UserId)
		{
			return this.dal.ValidatePwd(UserId);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0001D5C4 File Offset: 0x0001C5C4
		public bool ValidateUserByUserName(string UserName, string pwd)
		{
			return this.dal.ValidateUserByUserName(UserName, pwd);
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x0001D5E4 File Offset: 0x0001C5E4
		public bool ValidateUserByIdCard(string IdCard, string pwd)
		{
			return this.dal.ValidateUserByIdCard(IdCard, pwd);
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0001D604 File Offset: 0x0001C604
		public bool UpdatePhoto(string Photo, Guid UserId)
		{
			return this.dal.UpdatePhoto(Photo, UserId);
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0001D624 File Offset: 0x0001C624
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0001D644 File Offset: 0x0001C644
		public YunEdu.Model.aspnet_Membership DataRowToModel(DataRow row)
		{
			return this.dal.DataRowToModel(row);
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x0001D664 File Offset: 0x0001C664
		public bool ExistsByIdCardNo(string idCardNo)
		{
			return this.dal.ExistsByIdCardNo(idCardNo);
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0001D684 File Offset: 0x0001C684
		public YunEdu.Model.aspnet_Membership GetModelByIdCardNo(string idCardNo)
		{
			return this.dal.GetModelByIdCardNo(idCardNo);
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0001D6A4 File Offset: 0x0001C6A4
		public YunEdu.Model.aspnet_Membership GetModelByICCardNo(string icCardNo)
		{
			return this.dal.GetModelByICCardNo(icCardNo);
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0001D6C4 File Offset: 0x0001C6C4
		public bool UpdateIcCard(Guid UserId, long icCardNo)
		{
			return this.dal.UpdateIcCard(UserId, icCardNo);
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0001D6E4 File Offset: 0x0001C6E4
		public YunEdu.Model.aspnet_Membership GetModelByUserName(string userName)
		{
			return this.dal.GetModelByUserName(userName);
		}

		// Token: 0x04000075 RID: 117
		private readonly YunEdu.DAL.aspnet_Membership dal = new YunEdu.DAL.aspnet_Membership();
	}
}
