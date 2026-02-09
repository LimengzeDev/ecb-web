using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;

namespace OA.Web.oa.Admin.Finance
{
	// Token: 0x02000027 RID: 39
	public class admin_Travel_check : AdminCommonJC
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x000190E8 File Offset: 0x000172E8
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && text != null && text != "")
			{
				int travelID = Convert.ToInt32(base.Request.QueryString["id"]);
				this.ShowInfo(travelID);
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00019148 File Offset: 0x00017348
		private void ShowInfo(int TravelID)
		{
			this.modelTravels = this.bllTravels.GetModel(TravelID);
			this.txtTravelNo.Value = this.modelTravels.TravelNo;
			this.txtTravelName.Value = this.modelTravels.TravelName;
			this.txtUserId.Value = new YunEdu.BLL.aspnet_Users().GetCName(this.modelTravels.UserID);
			this.txtTraveTime.Value = this.modelTravels.CreateTime.Value.ToShortDateString();
			this.txtTotalMoney.Value = this.modelTravels.TotalMoney.Value.ToString();
			this.txtMarks.Value = this.modelTravels.CheckMark;
			this.txtReMark.Value = this.modelTravels.ReMark;
			OA.Model.OA_UserInfo model = this.bllUserinfo.GetModel(this.modelTravels.CheckUser);
			if (model != null)
			{
				this.txtAdminName.Value = model.ShowName;
				this.hfAdminID.Value = model.UserID.ToString();
			}
			if (this.modelTravels.CheckUser.ToString().Equals(base.UserId))
			{
				this.panle1.Visible = !this.modelTravels.IsChecked;
				return;
			}
			this.panle1.Visible = false;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000192C4 File Offset: 0x000174C4
		protected void Button1_Click(object sender, EventArgs e)
		{
			string s = base.Request.QueryString["id"];
			this.modelTravels = this.bllTravels.GetModel(int.Parse(s));
			if (this.modelTravels.CheckUser.ToString().Equals(base.UserId))
			{
				this.modelTravels.IsChecked = true;
				this.modelTravels.IsOver = true;
				this.modelTravels.CheckMark = this.txtMarks.Value;
				this.bllTravels.Update(this.modelTravels);
				this.bllmessage.DeleteMessage(CodeTable.MessageType.bao_xiao, this.modelTravels.TravelID.ToString(), this.modelTravels.CheckUser);
				this.bllmessage.AddMessage(this.modelTravels.UserID, CodeTable.MessageType.bao_xiao, this.modelTravels.TravelID.ToString());
				MessageBox.ShowAndRedirect(this, "操作成功", "admin_Travel.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000193EC File Offset: 0x000175EC
		protected void Button2_Click(object sender, EventArgs e)
		{
			string s = base.Request.QueryString["id"];
			this.modelTravels = this.bllTravels.GetModel(int.Parse(s));
			if (this.modelTravels.CheckUser.ToString().Equals(base.UserId))
			{
				this.modelTravels.IsChecked = false;
				this.modelTravels.IsOver = false;
				this.modelTravels.CheckMark = this.txtMarks.Value;
				this.bllTravels.Update(this.modelTravels);
				MessageBox.ShowAndRedirect(this, "操作成功", "admin_Travel.aspx" + base.Request.QueryString["MenuId"]);
			}
		}

		// Token: 0x04000133 RID: 307
		private OA.BLL.OA_Finance_Travels bllTravels = new OA.BLL.OA_Finance_Travels();

		// Token: 0x04000134 RID: 308
		private OA.Model.OA_Finance_Travels modelTravels = new OA.Model.OA_Finance_Travels();

		// Token: 0x04000135 RID: 309
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x04000136 RID: 310
		private OA.BLL.JC_Message bllmessage = new OA.BLL.JC_Message();

		// Token: 0x04000137 RID: 311
		private OA.Model.JC_Message modelmessage = new OA.Model.JC_Message();

		// Token: 0x04000138 RID: 312
		protected HtmlForm form1;

		// Token: 0x04000139 RID: 313
		protected HtmlInputText txtTravelNo;

		// Token: 0x0400013A RID: 314
		protected HtmlInputText txtUserId;

		// Token: 0x0400013B RID: 315
		protected HtmlInputText txtReMark;

		// Token: 0x0400013C RID: 316
		protected HtmlInputText txtTravelName;

		// Token: 0x0400013D RID: 317
		protected HtmlInputText txtAdminName;

		// Token: 0x0400013E RID: 318
		protected HiddenField hfAdminID;

		// Token: 0x0400013F RID: 319
		protected HtmlInputText txtTraveTime;

		// Token: 0x04000140 RID: 320
		protected HtmlInputText txtTotalMoney;

		// Token: 0x04000141 RID: 321
		protected HtmlInputText txtMarks;

		// Token: 0x04000142 RID: 322
		protected HtmlGenericControl panle1;

		// Token: 0x04000143 RID: 323
		protected Button btnPass;

		// Token: 0x04000144 RID: 324
		protected Button btnCanel;
	}
}
