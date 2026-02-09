using System;
using System.Configuration;
using System.Web.Security;
using OA.BLL;
using OA.Common;
using OA.Common.DEncrypt;
using OA.Model;

namespace OA.SSO
{
	// Token: 0x02000007 RID: 7
	public class LocalUserBind
	{
		// Token: 0x06000053 RID: 83 RVA: 0x00003078 File Offset: 0x00001278
		public static void BindLocalUser(AuthUserModel user)
		{
			MembershipUser membershipUser = Membership.GetUser(user.UserName);
			if (membershipUser == null)
			{
				MembershipCreateStatus membershipCreateStatus;
				membershipUser = Membership.CreateUser(user.UserName, "123456", user.UserName + "@jxteacher.com", "邮箱地址", user.Email, true, out membershipCreateStatus);
				if (membershipUser == null)
				{
					membershipUser = Membership.CreateUser(user.UserName, "123456", user.UserName + "@jxteacher.com", "邮箱地址", user.UserName + "@jxteacher.com", true, out membershipCreateStatus);
				}
			}
			if (membershipUser != null)
			{
				OA.BLL.OA_UserInfo oa_UserInfo = new OA.BLL.OA_UserInfo();
				OA.Model.OA_UserInfo oa_UserInfo2 = new OA.Model.OA_UserInfo();
				if (oa_UserInfo.GetModel(new Guid(membershipUser.ProviderUserKey.ToString())) == null)
				{
					if (user.RoleName != null && !Roles.RoleExists(user.RoleName))
					{
						Roles.CreateRole(user.RoleName);
					}
					if (user.RoleName != null && !Roles.IsUserInRole(user.UserName, user.RoleName))
					{
						Roles.AddUserToRole(user.UserName, user.RoleName);
					}
					if (!oa_UserInfo.Exists(new Guid(membershipUser.ProviderUserKey.ToString())))
					{
						oa_UserInfo.Add(new OA.Model.OA_UserInfo
						{
							UserID = new Guid(membershipUser.ProviderUserKey.ToString()),
							UserName = user.UserName,
							UserPwd = DESEncrypt.Encrypt("123456"),
							UserFace = user.UserPhoto,
							CardId = "",
							CnName = user.TName,
							CreateTime = new DateTime?(DateTime.Now),
							LastLoginTime = new DateTime?(DateTime.Now)
						});
					}
				}
			}
			LocalUserBind.BindUserInfo(user);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003220 File Offset: 0x00001420
		private static void BindUserInfo(AuthUserModel user)
		{
			OA.BLL.OA_UserInfo oa_UserInfo = new OA.BLL.OA_UserInfo();
			OA.Model.OA_UserInfo oa_UserInfo2 = new OA.Model.OA_UserInfo();
			MembershipUser user2 = Membership.GetUser(user.UserName);
			if (user2 != null)
			{
				bool flag = false;
				oa_UserInfo2 = oa_UserInfo.GetModel(new Guid(user2.ProviderUserKey.ToString()));
				if (oa_UserInfo2 != null)
				{
					if (oa_UserInfo2.ShowName != user.TName)
					{
						oa_UserInfo2.ShowName = user.TName;
						flag = true;
					}
					if (!string.IsNullOrEmpty(user.Telephone) && oa_UserInfo2.Phone != user.Telephone && DESEncrypt.Decrypt(user.Telephone, LocalUserBind.DESEncryptKey) != "")
					{
						oa_UserInfo2.Phone = DESEncrypt.Decrypt(user.Telephone, LocalUserBind.DESEncryptKey);
						oa_UserInfo2.Phone = DataSecurity.ParseToBanJiao(oa_UserInfo2.Phone);
						flag = true;
					}
					if (oa_UserInfo2.UserFace != user.UserPhoto)
					{
						oa_UserInfo2.UserFace = user.UserPhoto;
						flag = true;
					}
					if (oa_UserInfo2.ColumnId != user.ColumnID)
					{
						oa_UserInfo2.ColumnId = new int?(user.ColumnID);
						flag = true;
					}
					if (!string.IsNullOrEmpty(user.ColumnPath) && oa_UserInfo2.ColumnPath != user.ColumnPath)
					{
						oa_UserInfo2.ColumnPath = user.ColumnPath;
						flag = true;
					}
					if (!string.IsNullOrEmpty(user.IdCard) && oa_UserInfo2.CardId != user.IdCard && DESEncrypt.Decrypt(user.IdCard, LocalUserBind.DESEncryptKey) != "")
					{
						oa_UserInfo2.CardId = DESEncrypt.Decrypt(user.IdCard, LocalUserBind.DESEncryptKey);
						flag = true;
					}
					if (flag)
					{
						oa_UserInfo.Update(oa_UserInfo2);
					}
				}
			}
		}

		// Token: 0x04000028 RID: 40
		private static string DESEncryptKey = ConfigurationManager.AppSettings["DESEncryptKey"].ToLower();
	}
}
