using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000061 RID: 97
	public class JC_StationSms_detail : AdminCommonJC
	{
		// Token: 0x06000251 RID: 593 RVA: 0x0002C914 File Offset: 0x0002AB14
		protected void Page_Load(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				throw new Exception("参数错误,初始化失败!");
			}
			string g = base.Request.QueryString["ID"];
			YunEdu.BLL.JC_StationSMS_Info jc_StationSMS_Info = new YunEdu.BLL.JC_StationSMS_Info();
			YunEdu.Model.JC_StationSMS_Info jc_StationSMS_Info2 = new YunEdu.Model.JC_StationSMS_Info();
			jc_StationSMS_Info2 = jc_StationSMS_Info.GetModel(new Guid(g));
			this.lblTitle.Text = ((jc_StationSMS_Info2.NoteTitle == null) ? "" : jc_StationSMS_Info2.NoteTitle);
			this.lblDate.Text = jc_StationSMS_Info2.NoteDate.ToString();
			this.lblContent.Text = ((jc_StationSMS_Info2.NoteContent == null) ? "" : jc_StationSMS_Info2.NoteContent);
			YunEdu.Model.JC_StationSMS_Users model = new YunEdu.BLL.JC_StationSMS_Users().GetModel(jc_StationSMS_Info2.ID, base.UserName);
			if (model != null && !model.IsRead)
			{
				model.IsRead = true;
				model.ReadTime = new DateTime?(DateTime.Now);
				new YunEdu.BLL.JC_StationSMS_Users().Update(model);
				return;
			}
		}

		// Token: 0x040004C4 RID: 1220
		protected HtmlForm form1;

		// Token: 0x040004C5 RID: 1221
		protected Label lblTitle;

		// Token: 0x040004C6 RID: 1222
		protected Label lblDate;

		// Token: 0x040004C7 RID: 1223
		protected Label lblContent;
	}
}
