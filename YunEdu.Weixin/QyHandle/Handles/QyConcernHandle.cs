using System;
using System.Web;
using YunEdu.BLL;
using YunEdu.Model;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.BLL;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Event;
using YunEdu.Weixin.Entities.Model;
using YunEdu.Weixin.Entities.Response;
using YunEdu.Weixin.QyHandle.IHandles;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Weixin.QyHandle.Handles
{
	// Token: 0x0200004B RID: 75
	public class QyConcernHandle : IQyHandle
	{
		// Token: 0x060001BA RID: 442 RVA: 0x00006100 File Offset: 0x00004300
		public QyConcernHandle(string requestXml)
		{
			this.requestMessage = XmlUtility.DeserializeFromXML<QyConcernEvent>(requestXml);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00006164 File Offset: 0x00004364
		public string HandleRequest()
		{
			string empty = string.Empty;
			if (this.requestMessage.AgentID == "0")
			{
				QyUserApi qyUserApi = new QyUserApi();
				QyGetUserResult user = qyUserApi.GetUser(this.requestMessage.FromUserName);
				if (user != null)
				{
					this.model_WxUser.UserName = user.userid;
					this.model_WxUser.UserCName = user.name;
					string userId = this.bll_users.GetUserId(user.userid);
					if (!string.IsNullOrEmpty(userId))
					{
						this.model_WxUser.UserId = new Guid(userId);
						YunEdu.Model.aspnet_Membership model = this.bll_membership.GetModel(this.model_WxUser.UserId);
						this.model_WxUser.ColumnId = new int?(model.ColumnID);
						this.model_WxUser.ColumnPath = model.ColumnPath;
						this.model_WxUser.RoleLevel = this.bll_roles.GetRoleLevel(model.ApplicationId, this.model_WxUser.UserId);
					}
					this.model_WxUser.Mobile = user.mobile;
					this.model_WxUser.WeixinId = user.weixinid;
					this.model_WxUser.Avatar = user.avatar;
					this.model_WxUser.Department = string.Join<int>(",", user.department);
					string domainName = "http://" + HttpContext.Current.Request.Url.Authority;
					this.model_WxUser.CorpConfigId = this.bll_wx_config.GetModel(domainName).ConfigId;
					this.model_WxUser.Status = user.status;
					this.bll_wxuser.SynchroData(this.model_WxUser);
				}
			}
			return empty;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00006319 File Offset: 0x00004519
		public T GetResponseMessage<T>() where T : QyResponseMessageBase
		{
			return QyResponseMessageBase.CreateFromRequestMessage<T>(this.requestMessage);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00006326 File Offset: 0x00004526
		public string HandleRequest<T>(T t) where T : QyResponseMessageBase
		{
			return XmlUtility.SerializeToXML(t);
		}

		// Token: 0x040001A2 RID: 418
		private YunEdu.Weixin.BLL.WX_Users bll_wxuser = new YunEdu.Weixin.BLL.WX_Users();

		// Token: 0x040001A3 RID: 419
		private YunEdu.Weixin.Entities.Model.WX_Users model_WxUser = new YunEdu.Weixin.Entities.Model.WX_Users();

		// Token: 0x040001A4 RID: 420
		private YunEdu.Weixin.BLL.wx_config bll_wx_config = new YunEdu.Weixin.BLL.wx_config();

		// Token: 0x040001A5 RID: 421
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040001A6 RID: 422
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040001A7 RID: 423
		private YunEdu.BLL.aspnet_Roles bll_roles = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x040001A8 RID: 424
		private QyConcernEvent requestMessage;
	}
}
