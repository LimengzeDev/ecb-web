using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JsonHelper;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.help
{
	// Token: 0x0200004F RID: 79
	public class help_show_left : AdminCommonJC
	{
		// Token: 0x060001BF RID: 447 RVA: 0x0001C2F0 File Offset: 0x0001A4F0
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				string text = base.Request.QueryString["AppId"];
				Guid guid = new Guid(DESEncrypt.Decrypt(text));
				string text2 = DESEncrypt.Decrypt(base.Request.QueryString["AppName"]);
				this.hid_AppId.Value = guid.ToString();
				this.hid_AppName.Value = text2;
				this.lblAppName.Text = text2;
				aspnet_Modules aspnet_Modules = new aspnet_Modules();
				string strWhere = string.Format("AppId='{0}' and ModuleType=1 and IsButton=0 and IsShow=1 and ModuleDepth in (1,2) and charindex(convert(varchar(50),'|'+ModuleId +'|'),'{1}')>0 ", DESEncrypt.Decrypt(base.Request.QueryString["AppId"]), base.AuthorityStr);
				DataSet list = aspnet_Modules.GetList(0, strWhere, "SortId asc");
				this.hid_ModuleList.Value = Json.DataTableToJSON(list.Tables[0], "tb");
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		// Token: 0x04000324 RID: 804
		protected HtmlForm form1;

		// Token: 0x04000325 RID: 805
		protected Label lblAppName;

		// Token: 0x04000326 RID: 806
		protected HiddenField hid_ModuleList;

		// Token: 0x04000327 RID: 807
		protected HiddenField hid_AppId;

		// Token: 0x04000328 RID: 808
		protected HiddenField hid_AppName;
	}
}
