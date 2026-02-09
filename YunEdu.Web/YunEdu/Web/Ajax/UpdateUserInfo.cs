using System;
using System.Web.UI.HtmlControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Ajax
{
	// Token: 0x020001EC RID: 492
	public class UpdateUserInfo : UserCommon
	{
		// Token: 0x06000E41 RID: 3649 RVA: 0x0012C828 File Offset: 0x0012AA28
		protected void Page_Load(object sender, EventArgs e)
		{
			string s = "[{'ErrCode':'0'}]";
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
			if (!string.IsNullOrEmpty(base.Request.QueryString.ToString()))
			{
				userInfos2 = userInfos.GetModelByUserId(new Guid(base.Request["UserId"].ToString()));
				if (userInfos2 != null)
				{
					string email = base.Request["email"].ToString();
					string text = base.Request["usermobile"].ToString();
					string userQQ = base.Request["qq"].ToString();
					string text2 = base.Request["cardId"].ToString();
					userInfos2.Email = email;
					userInfos2.MobilePhone = DESEncrypt.Encrypt(text);
					userInfos2.UserQQ = userQQ;
					userInfos2.IdCard = DESEncrypt.Encrypt(text2);
					userInfos2.NewCardId = text2;
					if (PageValidate.CheckIDCard(text2))
					{
						if (userInfos.Update(userInfos2))
						{
							s = "[{'ErrCode':'1','IdCard':'" + DESEncrypt.Encrypt(text2, "20130815") + "'}]";
						}
					}
					else
					{
						s = "[{'ErrCode':'-1','IdCard':'" + DESEncrypt.Encrypt(text2, "20130815") + "'}]";
					}
				}
				base.Response.Clear();
				base.Response.Write(s);
				base.Response.End();
			}
		}

		// Token: 0x04001E3B RID: 7739
		protected HtmlForm form1;
	}
}
