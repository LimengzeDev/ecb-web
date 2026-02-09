using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Finance
{
	// Token: 0x02000023 RID: 35
	public class admin_Finance_Loans_show : AdminCommonJC
	{
		// Token: 0x060000E5 RID: 229 RVA: 0x00018B10 File Offset: 0x00016D10
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && text != null && text != "")
			{
				int loanID = Convert.ToInt32(base.Request.QueryString["id"]);
				this.ShowInfo(loanID);
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00018B70 File Offset: 0x00016D70
		private void ShowInfo(int LoanID)
		{
			this.modelLoans = this.bllLoans.GetModel(LoanID);
			this.txtLoanName.Value = this.modelLoans.LoanName;
			this.txtLoanNo.Value = this.modelLoans.LoanNo;
			this.txtPartAName.Value = this.modelLoans.PartAName;
			this.txtPartAFaren.Value = this.modelLoans.PartAFaren;
			this.txtPartAZhiZhao.Src = this.modelLoans.PartAZhiZhao;
			this.txtPartAPhone.Value = this.modelLoans.PartAPhone;
			this.txtPartAPlace.Value = this.modelLoans.PartAPlace;
			this.txtPartAIdCard.Value = this.modelLoans.PartAIdCard;
			this.txtPartBName.Value = this.modelLoans.PartBName;
			this.txtPartBFaren.Value = this.modelLoans.PartBFaren;
			this.txtPartBZhiZhao.Src = this.modelLoans.PartBZhiZhao;
			this.txtPartBPhone.Value = this.modelLoans.PartBPhone;
			this.txtPartBPlace.Value = this.modelLoans.PartBPlace;
			this.txtPartBIdCard.Value = this.modelLoans.PartBIdCard;
			this.txtLoanMoney.Value = this.modelLoans.LoanMoney.ToString();
			this.txtLoanContent.Value = this.modelLoans.LoanContent;
		}

		// Token: 0x040000FA RID: 250
		private OA_Finance_Loans bllLoans = new OA_Finance_Loans();

		// Token: 0x040000FB RID: 251
		private OA_Finance_Loanss modelLoans = new OA_Finance_Loanss();

		// Token: 0x040000FC RID: 252
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x040000FD RID: 253
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x040000FE RID: 254
		protected HtmlForm form1;

		// Token: 0x040000FF RID: 255
		protected Literal Literal1;

		// Token: 0x04000100 RID: 256
		protected HtmlInputText txtLoanName;

		// Token: 0x04000101 RID: 257
		protected HtmlInputText txtLoanNo;

		// Token: 0x04000102 RID: 258
		protected HtmlInputText txtPartAName;

		// Token: 0x04000103 RID: 259
		protected HtmlInputText txtPartAFaren;

		// Token: 0x04000104 RID: 260
		protected HtmlImage txtPartAZhiZhao;

		// Token: 0x04000105 RID: 261
		protected HtmlInputText txtPartAPhone;

		// Token: 0x04000106 RID: 262
		protected HtmlInputText txtPartAPlace;

		// Token: 0x04000107 RID: 263
		protected HtmlInputText txtPartAIdCard;

		// Token: 0x04000108 RID: 264
		protected HtmlInputText txtPartBName;

		// Token: 0x04000109 RID: 265
		protected HtmlInputText txtPartBFaren;

		// Token: 0x0400010A RID: 266
		protected HtmlImage txtPartBZhiZhao;

		// Token: 0x0400010B RID: 267
		protected HtmlInputText txtPartBPhone;

		// Token: 0x0400010C RID: 268
		protected HtmlInputText txtPartBPlace;

		// Token: 0x0400010D RID: 269
		protected HtmlInputText txtPartBIdCard;

		// Token: 0x0400010E RID: 270
		protected HtmlInputText txtLoanMoney;

		// Token: 0x0400010F RID: 271
		protected HtmlInputText txtLoanContent;
	}
}
