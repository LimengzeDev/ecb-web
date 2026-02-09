using System;
using System.ComponentModel;
using System.Web.Security;
using System.Web.Services;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.webservice
{
	// Token: 0x02000310 RID: 784
	[ToolboxItem(false)]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[WebService(Namespace = "http://tempuri.org/")]
	public class UpdatePassWord : WebService
	{
		// Token: 0x06001626 RID: 5670 RVA: 0x0015ECAC File Offset: 0x0015CEAC
		[WebMethod(Description = "strUserICID身份证，strOldPassWord 旧密码，strNewPassWord 新密码。 返回0表示正确修改，返回1表示没有修改成功.2表示提供的身份证和旧密码错误，无法修改,-1程序运行错误,3身份证不存在")]
		public int update(string strUserICID, string strOldPassWord, string strNewPassWord)
		{
			YunEdu.Model.UserInfos userInfos = new YunEdu.Model.UserInfos();
			YunEdu.BLL.UserInfos userInfos2 = new YunEdu.BLL.UserInfos();
			userInfos = userInfos2.GetModelByIdCard(DESEncrypt.Encrypt(strUserICID.ToUpper()));
			if (userInfos == null)
			{
				return 3;
			}
			if (Membership.ValidateUser(userInfos.UserNo, strOldPassWord))
			{
				Globals.ResetPassword(userInfos.UserNo, strNewPassWord);
				return 0;
			}
			return 2;
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x0015ECFC File Offset: 0x0015CEFC
		[WebMethod(Description = "strUserNO教师编号，strOldPassWord 旧密码，strNewPassWord 新密码。 返回0表示正确修改，返回1表示没有修改成功.2表示提供的身份证和旧密码错误，无法修改,-1程序运行错误,3身份证不存在")]
		public int updatePwdByUserNo(string strUserNo, string strOldPassWord, string strNewPassWord)
		{
			YunEdu.Model.UserInfos userInfos = new YunEdu.Model.UserInfos();
			YunEdu.BLL.UserInfos userInfos2 = new YunEdu.BLL.UserInfos();
			userInfos = userInfos2.GetModelByUserNo(strUserNo);
			if (userInfos == null)
			{
				return 3;
			}
			if (Membership.ValidateUser(userInfos.UserNo, strOldPassWord))
			{
				Globals.ResetPassword(userInfos.UserNo, strNewPassWord);
				return 0;
			}
			return 2;
		}
	}
}
