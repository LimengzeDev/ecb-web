using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WeiXin.Web.weixin.menu
{
	// Token: 0x0200001B RID: 27
	public class WeiXin_Agent_List : AdminCommonJC
	{
		// Token: 0x0600008C RID: 140 RVA: 0x0000829C File Offset: 0x0000649C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindWxList();
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000082AC File Offset: 0x000064AC
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000082B8 File Offset: 0x000064B8
		private void BindWxList()
		{
			DataSet wxList = this.bll_wx_config.GetWxList("");
			GetRecordByPageOrder.BindDropDownList(this.ddlWxList, wxList.Tables[0], "", "ConfigName", "ConfigId", "请选择", "");
		}

		// Token: 0x040000F9 RID: 249
		private wx_config bll_wx_config = new wx_config();

		// Token: 0x040000FA RID: 250
		protected HtmlForm form1;

		// Token: 0x040000FB RID: 251
		protected DropDownList ddlWxList;
	}
}
