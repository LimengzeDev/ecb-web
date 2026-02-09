using System;
using System.Drawing;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000066 RID: 102
	public class ZB_Companiess_view : AdminCommonJC
	{
		// Token: 0x06000265 RID: 613 RVA: 0x0002D764 File Offset: 0x0002B964
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (base.Request.QueryString["id"] != null)
			{
				this.modelCompaniess = new WXZB.BLL.ZB_Companiess().GetModel(new Guid(base.Request.QueryString["id"].ToString()));
				if (this.modelCompaniess.ColumnId != base.modelAreaUser.ColumnID)
				{
					throw new Exception("非法的链接请求！");
				}
				if (this.modelCompaniess != null)
				{
					if (!(this.trThreeInOne.Visible = !string.IsNullOrEmpty(this.imgThreeInOneImg.ImageUrl = this.modelCompaniess.ThreeInOneImg)))
					{
						this.imgOrgcode.ImageUrl = this.modelCompaniess.OrgCodeImg;
						this.imgBusinessLicence.ImageUrl = this.modelCompaniess.BusinessLicenceImg;
						this.trBusinessLincence.Visible = (this.trOrgcode.Visible = true);
					}
					this.lblAccount.Text = this.modelCompaniess.UserName;
					this.lblName.Text = this.modelCompaniess.Name;
					this.lblCorporateRepresentative.Text = this.modelCompaniess.CorporateRepresentative;
					this.lblOrgcode.Text = this.modelCompaniess.OrgCode;
					this.lblContactPhone.Text = this.modelCompaniess.ContactPhone;
					this.lblAddress.Text = this.modelCompaniess.Address;
					this.lblContactUser.Text = this.modelCompaniess.ContactUserCName;
					this.lblMobilePhone.Text = this.modelCompaniess.MobilePhone;
					YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(this.modelCompaniess.ColumnId);
					if (model != null)
					{
						this.lblColumn.Text = new YunEdu.BLL.BM_Areas().GetModel(model.ParentID.Value).AreaName + "-" + model.AreaName;
					}
					model = new YunEdu.BLL.BM_Areas().GetModel(this.modelCompaniess.RegAddress);
					if (model != null)
					{
						this.lblRegColumn.Text = new YunEdu.BLL.BM_Areas().GetModel(model.ParentID.Value).AreaName + "-" + model.AreaName;
					}
					if (base.Request.QueryString["CtlId"].ToString() != "btnCheck" && this.modelCompaniess.IsChecked)
					{
						if (this.modelCompaniess.IsPassed)
						{
							this.lblPass.Text = "已通过";
							this.lblPass.ForeColor = Color.Blue;
						}
						else
						{
							this.lblPass.Text = "未通过";
						}
						this.lblComments.Text = this.modelCompaniess.Comments;
						this.trCheck.Visible = (this.trComments.Visible = true);
					}
					else if (base.Request.QueryString["CtlId"].ToString() == "btnCheck")
					{
						this.trComments.Visible = (this.trCheck.Visible = true);
						this.rbtnCheck.Visible = (this.Comments.Visible = true);
						this.btnSave.Visible = true;
					}
				}
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0002DB24 File Offset: 0x0002BD24
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (this.rbtnCheck.SelectedValue == "false" && this.Comments.Text == string.Empty)
			{
				MessageBox.ResponseScript(this, "layer.alert('请填写审核批注', { icon: 7 });");
			}
			else if (this.modelCompaniess != null)
			{
				this.modelCompaniess.IsChecked = true;
				bool isLockedOut = true;
				if (this.rbtnCheck.SelectedValue == "true")
				{
					this.modelCompaniess.IsPassed = true;
					isLockedOut = false;
				}
				else
				{
					this.modelCompaniess.IsPassed = false;
				}
				this.modelCompaniess.Comments = this.Comments.Text;
				if (new WXZB.BLL.ZB_Companiess().Update(this.modelCompaniess))
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelCompaniess.UserId);
					if (model != null)
					{
						model.IsLockedOut = isLockedOut;
						new YunEdu.BLL.aspnet_Membership().Update(model);
					}
					MessageBox.ResponseScript(this, "parent.layer.msg(\"提交成功.\",{ icon: 6 });CloseBox(1);");
				}
			}
		}

		// Token: 0x04000539 RID: 1337
		private WXZB.Model.ZB_Companiess modelCompaniess = new WXZB.Model.ZB_Companiess();

		// Token: 0x0400053A RID: 1338
		protected HtmlForm form1;

		// Token: 0x0400053B RID: 1339
		protected Label lblAccount;

		// Token: 0x0400053C RID: 1340
		protected Label lblName;

		// Token: 0x0400053D RID: 1341
		protected Label lblCorporateRepresentative;

		// Token: 0x0400053E RID: 1342
		protected Label lblOrgcode;

		// Token: 0x0400053F RID: 1343
		protected HtmlTableRow trThreeInOne;

		// Token: 0x04000540 RID: 1344
		protected System.Web.UI.WebControls.Image imgThreeInOneImg;

		// Token: 0x04000541 RID: 1345
		protected HtmlTableRow trOrgcode;

		// Token: 0x04000542 RID: 1346
		protected System.Web.UI.WebControls.Image imgOrgcode;

		// Token: 0x04000543 RID: 1347
		protected HtmlTableRow trBusinessLincence;

		// Token: 0x04000544 RID: 1348
		protected System.Web.UI.WebControls.Image imgBusinessLicence;

		// Token: 0x04000545 RID: 1349
		protected Label lblContactPhone;

		// Token: 0x04000546 RID: 1350
		protected Label lblRegColumn;

		// Token: 0x04000547 RID: 1351
		protected Label lblColumn;

		// Token: 0x04000548 RID: 1352
		protected Label lblAddress;

		// Token: 0x04000549 RID: 1353
		protected Label lblContactUser;

		// Token: 0x0400054A RID: 1354
		protected Label lblMobilePhone;

		// Token: 0x0400054B RID: 1355
		protected HtmlTableRow trCheck;

		// Token: 0x0400054C RID: 1356
		protected Label lblPass;

		// Token: 0x0400054D RID: 1357
		protected RadioButtonList rbtnCheck;

		// Token: 0x0400054E RID: 1358
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400054F RID: 1359
		protected HtmlTableRow trComments;

		// Token: 0x04000550 RID: 1360
		protected Label lblComments;

		// Token: 0x04000551 RID: 1361
		protected TextBox Comments;

		// Token: 0x04000552 RID: 1362
		protected CustomValidator CustomValidator1;

		// Token: 0x04000553 RID: 1363
		protected Button btnSave;
	}
}
