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
	// Token: 0x02000311 RID: 785
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[ToolboxItem(false)]
	[WebService(Namespace = "http://tempuri.org/")]
	public class validIdCard : WebService
	{
		// Token: 0x06001629 RID: 5673 RVA: 0x0015ED48 File Offset: 0x0015CF48
		[WebMethod(Description = "验证身份证号是否存在：0表示不存在-1为非法身份证 1表示存在，大于1表示身份证号有重复")]
		public int Valid(string idCard)
		{
			return GetRecordByPageOrder.GetCount("UserInfos", "idcard='" + DESEncrypt.Encrypt(idCard) + "'", null);
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x0015ED6C File Offset: 0x0015CF6C
		[WebMethod(Description = "验证教师编号是否存在：返回用户对象")]
		public UserInfo ValidUserNo(string UserNo)
		{
			YunEdu.Model.UserInfos userInfos = new YunEdu.Model.UserInfos();
			YunEdu.BLL.UserInfos userInfos2 = new YunEdu.BLL.UserInfos();
			userInfos = userInfos2.GetModelByUserNo(UserNo);
			UserInfo userInfo = new UserInfo();
			if (userInfos != null)
			{
				userInfo.CnName = userInfos.TName;
				userInfo.IdCard = userInfos.IdCard;
				userInfo.UserPwd = DESEncrypt.Encrypt(DESEncrypt.Decrypt(userInfos.UserPwd), "20130815");
				userInfo.UserNo = userInfos.UserNo;
				userInfo.ColumnId = userInfos.ColumnId;
				userInfo.ColumnPath = userInfos.ColumnPath;
				userInfo.UserPhoto = userInfos.UserPhoto;
				YunEdu.BLL.Train_NewUsers train_NewUsers = new YunEdu.BLL.Train_NewUsers();
				YunEdu.Model.Train_NewUsers train_NewUsers2 = new YunEdu.Model.Train_NewUsers();
				train_NewUsers2 = train_NewUsers.GetModelUserIdModelId(userInfos.UserID, 1);
				if (train_NewUsers2 != null)
				{
					userInfo.XueKe = train_NewUsers2.TrainSubject;
					userInfo.XueDuan = train_NewUsers2.XueDuan;
				}
				else
				{
					userInfo.XueKe = userInfos.TeachingSubject;
					YunEdu.Model.UserInfos_Teacher userInfos_Teacher = new YunEdu.Model.UserInfos_Teacher();
					YunEdu.BLL.UserInfos_Teacher userInfos_Teacher2 = new YunEdu.BLL.UserInfos_Teacher();
					userInfos_Teacher = userInfos_Teacher2.GetModel(userInfos.UserID);
					if (userInfos_Teacher != null)
					{
						userInfo.XueDuan = userInfos_Teacher.CurrentTeachingPeriod;
					}
					else
					{
						userInfo.XueDuan = "";
					}
				}
				userInfo.Email = DESEncrypt.Encrypt(DESEncrypt.Decrypt(userInfos.Email), "20130815");
				userInfo.Mobile = DESEncrypt.Encrypt(DESEncrypt.Decrypt(userInfos.MobilePhone), "20130815");
				userInfo.QQ = userInfos.UserQQ;
				YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
				YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
				YunEdu.Model.BM_Areas bm_Areas3 = new YunEdu.Model.BM_Areas();
				YunEdu.Model.BM_Areas bm_Areas4 = new YunEdu.Model.BM_Areas();
				bm_Areas2 = bm_Areas.GetModel(userInfos.ColumnId);
				if (bm_Areas2 != null)
				{
					userInfo.Unit = bm_Areas2.AreaName;
					bm_Areas4 = bm_Areas.GetModel(int.Parse(bm_Areas2.ParentID.ToString()));
					if (bm_Areas4 != null)
					{
						userInfo.County = bm_Areas4.AreaName;
						bm_Areas3 = bm_Areas.GetModel(int.Parse(bm_Areas4.ParentID.ToString()));
						if (bm_Areas3 != null)
						{
							userInfo.City = bm_Areas3.AreaName;
						}
						else
						{
							userInfo.City = "";
						}
					}
					else
					{
						userInfo.County = "";
					}
				}
				else
				{
					userInfo.Unit = "";
				}
				userInfo.Province = "江西省";
				return userInfo;
			}
			return userInfo;
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x0015EFA0 File Offset: 0x0015D1A0
		[WebMethod(Description = "验证身份证是是否存在：返回用户对象")]
		public UserInfo ValidUserInfo(string idCard)
		{
			YunEdu.Model.UserInfos userInfos = new YunEdu.Model.UserInfos();
			YunEdu.BLL.UserInfos userInfos2 = new YunEdu.BLL.UserInfos();
			userInfos = userInfos2.GetModelByIdCard(DESEncrypt.Encrypt(idCard));
			UserInfo userInfo = new UserInfo();
			if (userInfos != null)
			{
				userInfo.CnName = userInfos.TName;
				userInfo.IdCard = idCard;
				userInfo.UserPwd = DESEncrypt.Encrypt(DESEncrypt.Decrypt(userInfos.UserPwd), "20130815");
				userInfo.UserNo = userInfos.UserNo;
				userInfo.ColumnId = userInfos.ColumnId;
				userInfo.ColumnPath = userInfos.ColumnPath;
				YunEdu.BLL.Train_NewUsers train_NewUsers = new YunEdu.BLL.Train_NewUsers();
				YunEdu.Model.Train_NewUsers train_NewUsers2 = new YunEdu.Model.Train_NewUsers();
				train_NewUsers2 = train_NewUsers.GetModelUserIdModelId(userInfos.UserID, 1);
				if (train_NewUsers2 != null)
				{
					userInfo.XueKe = train_NewUsers2.TrainSubject;
					userInfo.XueDuan = train_NewUsers2.XueDuan;
				}
				else
				{
					userInfo.XueKe = userInfos.TeachingSubject;
					YunEdu.Model.UserInfos_Teacher userInfos_Teacher = new YunEdu.Model.UserInfos_Teacher();
					YunEdu.BLL.UserInfos_Teacher userInfos_Teacher2 = new YunEdu.BLL.UserInfos_Teacher();
					userInfos_Teacher = userInfos_Teacher2.GetModel(userInfos.UserID);
					if (userInfos_Teacher != null)
					{
						userInfo.XueDuan = userInfos_Teacher.CurrentTeachingPeriod;
					}
					else
					{
						userInfo.XueDuan = "";
					}
				}
				userInfo.Email = DESEncrypt.Encrypt(DESEncrypt.Decrypt(userInfos.Email), "20130815");
				userInfo.Mobile = DESEncrypt.Encrypt(DESEncrypt.Decrypt(userInfos.MobilePhone), "20130815");
				userInfo.QQ = userInfos.UserQQ;
				YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
				YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
				YunEdu.Model.BM_Areas bm_Areas3 = new YunEdu.Model.BM_Areas();
				YunEdu.Model.BM_Areas bm_Areas4 = new YunEdu.Model.BM_Areas();
				bm_Areas2 = bm_Areas.GetModel(userInfos.ColumnId);
				if (bm_Areas2 != null)
				{
					userInfo.Unit = bm_Areas2.AreaName;
					bm_Areas4 = bm_Areas.GetModel(int.Parse(bm_Areas2.ParentID.ToString()));
					if (bm_Areas4 != null)
					{
						userInfo.County = bm_Areas4.AreaName;
						bm_Areas3 = bm_Areas.GetModel(int.Parse(bm_Areas4.ParentID.ToString()));
						if (bm_Areas3 != null)
						{
							userInfo.City = bm_Areas3.AreaName;
						}
						else
						{
							userInfo.City = "";
						}
					}
					else
					{
						userInfo.County = "";
					}
				}
				else
				{
					userInfo.Unit = "";
				}
				userInfo.UserPhoto = userInfos.UserPhoto;
				userInfo.Province = "江西省";
				return userInfo;
			}
			return userInfo;
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x0015F1D4 File Offset: 0x0015D3D4
		[WebMethod(Description = "strUserNO教师编号，strOldPassWord 旧密码，strNewPassWord 新密码。 返回0表示正确修改，返回1表示没有修改成功.2表示提供的身份证和旧密码错误，无法修改,-1程序运行错误,3身份证不存在")]
		public int update(string strUserNo, string strOldPassWord, string strNewPassWord)
		{
			YunEdu.Model.UserInfos userInfos = new YunEdu.Model.UserInfos();
			YunEdu.BLL.UserInfos userInfos2 = new YunEdu.BLL.UserInfos();
			userInfos = userInfos2.GetModelByUserNo(strUserNo);
			if (userInfos == null)
			{
				return -1;
			}
			if (!Membership.ValidateUser(userInfos.UserNo, strOldPassWord))
			{
				return -2;
			}
			if (Globals.ResetPassword(userInfos.UserNo, strNewPassWord))
			{
				return 1;
			}
			return 0;
		}
	}
}
