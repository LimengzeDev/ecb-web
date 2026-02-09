using System;
using System.ComponentModel;
using System.Web.Services;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.webservice
{
	// Token: 0x0200030E RID: 782
	[ToolboxItem(false)]
	[WebService(Namespace = "http://tempuri.org/")]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	public class SiteUsers : WebService
	{
		// Token: 0x06001620 RID: 5664 RVA: 0x0015E1A8 File Offset: 0x0015C3A8
		[WebMethod(Description = "验证教师编号是否存在：返回用户对象")]
		public string GetSiteId(string CardId)
		{
			string result = Guid.Empty.ToString();
			YunEdu.Model.UserInfos userInfos = new YunEdu.Model.UserInfos();
			YunEdu.BLL.UserInfos userInfos2 = new YunEdu.BLL.UserInfos();
			YunEdu.BLL.Train_NewUsers train_NewUsers = new YunEdu.BLL.Train_NewUsers();
			YunEdu.Model.Train_NewUsers train_NewUsers2 = new YunEdu.Model.Train_NewUsers();
			userInfos = userInfos2.GetModelByIdCard(DESEncrypt.Encrypt(CardId));
			if (userInfos != null)
			{
				train_NewUsers2 = train_NewUsers.GetModelUserIdModelId(userInfos.UserID, 2);
				if (train_NewUsers2 != null)
				{
					result = train_NewUsers2.IsCheckedBy.ToString();
				}
			}
			return result;
		}
	}
}
