using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.HtmlControls;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Ajax
{
	// Token: 0x020001E6 RID: 486
	public class getMessages : UserCommon
	{
		// Token: 0x06000E35 RID: 3637 RVA: 0x0012AB74 File Offset: 0x00128D74
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["list"] != null)
			{
				this._list = base.Request.QueryString["list"].ToString();
			}
			if (base.User.IsInRole("Administrator"))
			{
				if (this._list.Equals("all"))
				{
					this._strWhere = "(MessageTypeId=99 or MessageTypeId=0) and isshow=1";
				}
				else
				{
					this._strWhere = "(MessageTypeId=99 or MessageTypeId=0) and isshow=1 and messageid not in (select messageId from dbo.Site_MessageUsers where IsFinished=1 and ToUserId='" + base.MyUser.ProviderUserKey.ToString() + "')";
				}
			}
			else if (base.User.IsInRole("Admin"))
			{
				if (this._list.Equals("all"))
				{
					this._strWhere = "(MessageTypeId=88 or MessageTypeId=0) and isshow=1";
				}
				else
				{
					this._strWhere = "(MessageTypeId=88 or MessageTypeId=0) and isshow=1 and  messageid not in (select messageId from dbo.Site_MessageUsers where IsFinished=1 and  ToUserId='" + base.MyUser.ProviderUserKey.ToString() + "')";
				}
			}
			else if (base.User.IsInRole("ProvinceAdmin"))
			{
				if (this._list.Equals("all"))
				{
					this._strWhere = "(MessageTypeId=3 or MessageTypeId=0) and isshow=1";
				}
				else
				{
					this._strWhere = "(MessageTypeId=3 or MessageTypeId=0) and isshow=1 and  messageid not in (select messageId from dbo.Site_MessageUsers where IsFinished=1 and  ToUserId='" + base.MyUser.ProviderUserKey.ToString() + "')";
				}
			}
			else if (base.User.IsInRole("CityAdmin"))
			{
				if (this._list.Equals("all"))
				{
					this._strWhere = "(MessageTypeId=4  or MessageTypeId=0) and isshow=1";
				}
				else
				{
					this._strWhere = "(MessageTypeId=4 or MessageTypeId=0) and isshow=1 and  messageid not in (select messageId from dbo.Site_MessageUsers where IsFinished=1 and  ToUserId='" + base.MyUser.ProviderUserKey.ToString() + "')";
				}
			}
			if (base.User.IsInRole("CountyAdmin"))
			{
				if (this._list.Equals("all"))
				{
					this._strWhere = "(MessageTypeId=5 or MessageTypeId=1 or MessageTypeId=0) and isshow=1";
				}
				else
				{
					this._strWhere = "(MessageTypeId=5 or MessageTypeId=1 or MessageTypeId=0) and isshow=1 and messageid not in (select messageId from dbo.Site_MessageUsers where IsFinished=1 and ToUserId='" + base.MyUser.ProviderUserKey.ToString() + "')";
				}
			}
			else if (base.User.IsInRole("schooladmin"))
			{
				if (this._list.Equals("all"))
				{
					this._strWhere = "(MessageTypeId=6 or MessageTypeId=1 or MessageTypeId=0) and isshow=1";
				}
				else
				{
					this._strWhere = "(MessageTypeId=6 or MessageTypeId=1 or MessageTypeId=0) and isshow=1 and  messageid not in (select messageId from dbo.Site_MessageUsers where IsFinished=1 and  ToUserId='" + base.MyUser.ProviderUserKey.ToString() + "')";
				}
			}
			else if (base.User.IsInRole("Visitors"))
			{
				if (this._list.Equals("all"))
				{
					this._strWhere = "(MessageTypeId=7 or MessageTypeId=0) and isshow=1";
				}
				else
				{
					this._strWhere = "(MessageTypeId=7 or MessageTypeId=0) and isshow=1 and  messageid not in (select messageId from dbo.Site_MessageUsers where IsFinished=1 and  ToUserId='" + base.MyUser.ProviderUserKey.ToString() + "')";
				}
			}
			else if (base.User.IsInRole("Teacher"))
			{
				if (this._list.Equals("all"))
				{
					this._strWhere = "(MessageTypeId=2 or MessageTypeId=0) and isshow=1";
				}
				else
				{
					this._strWhere = "(MessageTypeId=2 or MessageTypeId=0) and isshow=1 and  messageid not in (select messageId from dbo.Site_MessageUsers where IsFinished=1 and  ToUserId='" + base.MyUser.ProviderUserKey.ToString() + "')";
				}
			}
			else if (this._list.Equals("all"))
			{
				this._strWhere = "MessageTypeId=0 and isshow=1";
			}
			else
			{
				this._strWhere = " MessageTypeId=0 and isshow=1 and  messageid not in (select messageId from dbo.Site_MessageUsers where IsFinished=1 and  ToUserId='" + base.MyUser.ProviderUserKey.ToString() + "')";
			}
			new StringBuilder();
			YunEdu.BLL.Site_Messages site_Messages = new YunEdu.BLL.Site_Messages();
			List<YunEdu.Model.Site_Messages> modelList = site_Messages.GetModelList(5, this._strWhere, "istop desc,messageAdddate desc");
			string s = JsonConvert.SerializeObject(modelList);
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x04001E28 RID: 7720
		private string _strWhere = "";

		// Token: 0x04001E29 RID: 7721
		private string _list = "";

		// Token: 0x04001E2A RID: 7722
		protected HtmlForm form1;
	}
}
