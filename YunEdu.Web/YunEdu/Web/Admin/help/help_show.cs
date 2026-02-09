using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.help
{
	// Token: 0x0200004E RID: 78
	public class help_show : Page
	{
		// Token: 0x060001BC RID: 444 RVA: 0x0001C229 File Offset: 0x0001A429
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0001C22C File Offset: 0x0001A42C
		protected void btnQuery_Click(object sender, EventArgs e)
		{
			try
			{
				Guid appId = new Guid(this.hid_AppId.Value);
				string value = this.hid_ModuleId.Value;
				YunEdu.BLL.aspnet_Modules aspnet_Modules = new YunEdu.BLL.aspnet_Modules();
				YunEdu.Model.aspnet_Modules model = aspnet_Modules.GetModel(appId, value);
				if (model != null)
				{
					if (string.IsNullOrWhiteSpace(model.HelpVideo))
					{
						this.ltlContent.Text = string.Format("<div>{0}</div>", model.HelpMemo);
					}
					else
					{
						this.ltlContent.Text = string.Format("<div id=\"video-box\" class=\"video-box\" style=\"width: 600px; height: 340px;\"><object pluginspage=\"http://www.macromedia.com/go/getflashplayer\" classid=\"clsid:d27cdb6e-ae6d-11cf-96b8-444553540000\" codebase=\"http://download.macromedia.com/pub/shockwave/cabs/flash/swflash.cab#version=11,3,0,0\" width=\"100%\" height=\"100%\" id=\"video_v1\" name=\"video_v1\" align=\"middle\"><param name=\"allowScriptAccess\" value=\"always\"><param name=\"allowFullScreen\" value=\"true\"><param name=\"quality\" value=\"high\"><param name=\"bgcolor\" value=\"#FFF\"><param name=\"wmode\" value=\"transparent\"><param name=\"movie\" value=\"/js/ckplayer/ckplayer.swf\"><param name=\"flashvars\" value=\"f={0}&amp;c=0&amp;loaded=loadedHandler\"><embed allowscriptaccess=\"always\" allowfullscreen=\"true\" quality=\"high\" bgcolor=\"#FFF\" wmode=\"transparent\" src=\"/js/ckplayer/ckplayer.swf\" flashvars=\"f={0}&amp;c=0&amp;loaded=loadedHandler\" width=\"100%\" height=\"100%\" name=\"video_v1\" id=\"video_v1\" align=\"middle\" type=\"application/x-shockwave-flash\" pluginspage=\"http://www.macromedia.com/go/getflashplayer\"></object></div><div>{1}</div>", model.HelpVideo, model.HelpMemo);
					}
				}
				else
				{
					this.ltlContent.Text = "";
				}
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		// Token: 0x0400031F RID: 799
		protected HtmlForm form1;

		// Token: 0x04000320 RID: 800
		protected Literal ltlContent;

		// Token: 0x04000321 RID: 801
		protected HiddenField hid_ModuleId;

		// Token: 0x04000322 RID: 802
		protected HiddenField hid_AppId;

		// Token: 0x04000323 RID: 803
		protected Button btnQuery;
	}
}
