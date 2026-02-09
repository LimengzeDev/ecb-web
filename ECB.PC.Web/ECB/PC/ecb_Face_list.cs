using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200001F RID: 31
	public class ecb_Face_list : AdminCommonJC
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x0000E87C File Offset: 0x0000CA7C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				YunEdu.Model.JC_Config model = new YunEdu.BLL.JC_Config().GetModel(base.modelAreaUser.ColumnPath, DESEncrypt.Encrypt(base.Request.Url.Authority, "Xue@Yun%66"));
				bool flag2 = model != null;
				if (flag2)
				{
					this.groupId = "BP_" + model.AreaId.ToString();
					this.pcServiceApiUrl = model.ApiUrl;
					bool flag3 = !this.pcServiceApiUrl.Contains("http");
					if (flag3)
					{
						this.pcServiceApiUrl = "http://" + this.pcServiceApiUrl;
					}
				}
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.Area_Class.IsTermEnable = false;
				DataTable dataSource = new YunEdu.BLL.JC_Department().GetList("Columnpath+'|' LIKE '" + base.modelAreaUser.ColumnPath + "|%'").Tables[0];
				this.ddlDept.DataSource = dataSource;
				this.ddlDept.DataTextField = "DeptName";
				this.ddlDept.DataValueField = "ID";
				this.ddlDept.DataBind();
				this.ddlDept.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
		}

		// Token: 0x040001AA RID: 426
		public string groupId = "";

		// Token: 0x040001AB RID: 427
		public string pcServiceApiUrl = "";

		// Token: 0x040001AC RID: 428
		protected HtmlForm form1;

		// Token: 0x040001AD RID: 429
		protected Panel pnlButtons;

		// Token: 0x040001AE RID: 430
		protected Area_Class Area_Class;

		// Token: 0x040001AF RID: 431
		protected HiddenField hidClassId;

		// Token: 0x040001B0 RID: 432
		protected DropDownList ddlDept;

		// Token: 0x040001B1 RID: 433
		protected DropDownList ddlRole;

		// Token: 0x040001B2 RID: 434
		protected HtmlInputFile file_upload1;

		// Token: 0x040001B3 RID: 435
		protected TextBox txtSearch;

		// Token: 0x040001B4 RID: 436
		protected Panel pnlSaveImg;

		// Token: 0x040001B5 RID: 437
		protected HtmlInputFile file_upload;

		// Token: 0x040001B6 RID: 438
		protected HiddenField hidImgList;

		// Token: 0x040001B7 RID: 439
		protected HiddenField hidNameList;

		// Token: 0x040001B8 RID: 440
		protected HiddenField hidImgBase64;

		// Token: 0x040001B9 RID: 441
		protected Label lblmsg;

		// Token: 0x040001BA RID: 442
		protected HiddenField hidUserId;
	}
}
