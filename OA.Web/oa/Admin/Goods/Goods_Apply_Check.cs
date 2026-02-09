using System;
using System.Web.UI.HtmlControls;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000050 RID: 80
	public class Goods_Apply_Check : AdminCommonJC
	{
		// Token: 0x0600020C RID: 524 RVA: 0x0002B648 File Offset: 0x00029848
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && text != null && text != "")
			{
				int applyID = Convert.ToInt32(base.Request.QueryString["id"]);
				this.ShowInfo(applyID);
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0002B6A8 File Offset: 0x000298A8
		private void ShowInfo(int ApplyID)
		{
			this.modelApply = this.bllApply.GetModel(ApplyID);
			this.txtApplyNo.Value = this.modelApply.ApplyNo;
			this.txtName.Value = this.modelApply.ApplyName;
			this.txtTime.Value = this.modelApply.CreateTime.Value.ToShortDateString();
			this.txtDeptName.Value = this.modelApply.DeptName;
			this.txtShenGouName.Value = this.modelApply.UserName;
			this.txtJiHua.Value = this.modelApply.PlanTime.Value.ToShortDateString();
			this.Text4.Value = this.modelApply.ApplyMarks.ToString();
			this.txtMarks.Value = this.modelApply.Remark;
			if (this.modelApply.IsCheck)
			{
				this.panle1.Visible = false;
			}
		}

		// Token: 0x040003C3 RID: 963
		private OA.BLL.OA_Goods_Apply bllApply = new OA.BLL.OA_Goods_Apply();

		// Token: 0x040003C4 RID: 964
		private OA.Model.OA_Goods_Apply modelApply = new OA.Model.OA_Goods_Apply();

		// Token: 0x040003C5 RID: 965
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x040003C6 RID: 966
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x040003C7 RID: 967
		private OA.BLL.OA_Department blldept = new OA.BLL.OA_Department();

		// Token: 0x040003C8 RID: 968
		protected HtmlForm form1;

		// Token: 0x040003C9 RID: 969
		protected HtmlInputText txtApplyNo;

		// Token: 0x040003CA RID: 970
		protected HtmlInputText txtName;

		// Token: 0x040003CB RID: 971
		protected HtmlInputText txtTime;

		// Token: 0x040003CC RID: 972
		protected HtmlInputText txtShenGouName;

		// Token: 0x040003CD RID: 973
		protected HtmlInputText txtDeptName;

		// Token: 0x040003CE RID: 974
		protected HtmlInputText txtJiHua;

		// Token: 0x040003CF RID: 975
		protected HtmlInputText Text4;

		// Token: 0x040003D0 RID: 976
		protected HtmlInputText txtMarks;

		// Token: 0x040003D1 RID: 977
		protected HtmlGenericControl panle1;
	}
}
