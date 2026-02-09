using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Admin.Mail
{
	// Token: 0x0200007D RID: 125
	public class Mail_List : AdminCommonJC
	{
		// Token: 0x060002D5 RID: 725 RVA: 0x000382D4 File Offset: 0x000364D4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.url = DESEncrypt.Encrypt(base.Request.Url.PathAndQuery);
				DataSet list = new OA_MailTypes().GetList("CreateUser='" + base.UserId + "'");
				this.dropMarker.DataSource = (this.dropMarker1.DataSource = list);
				this.dropMarker.DataTextField = (this.dropMarker1.DataTextField = "TypeName");
				this.dropMarker.DataValueField = (this.dropMarker1.DataValueField = "TypeID");
				this.dropMarker1.DataBind();
				this.dropMarker.DataBind();
				this.dropMarker1.Items.Insert(0, new ListItem("标记分类...", ""));
				this.dropMarker.Items.Insert(0, new ListItem("标记分类...", ""));
				if (list.Tables[0].Rows.Count == 0)
				{
					this.dropMarker.Visible = (this.dropMarker1.Visible = false);
				}
			}
		}

		// Token: 0x04000640 RID: 1600
		protected string url = string.Empty;

		// Token: 0x04000641 RID: 1601
		protected HtmlForm form1;

		// Token: 0x04000642 RID: 1602
		protected DropDownList dropRead1;

		// Token: 0x04000643 RID: 1603
		protected DropDownList dropMarker1;

		// Token: 0x04000644 RID: 1604
		protected DropDownList dropType;

		// Token: 0x04000645 RID: 1605
		protected TextBox inputName;

		// Token: 0x04000646 RID: 1606
		protected DropDownList dropRead;

		// Token: 0x04000647 RID: 1607
		protected DropDownList dropMarker;
	}
}
