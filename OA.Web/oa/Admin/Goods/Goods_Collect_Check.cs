using System;
using System.Web.UI.HtmlControls;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000055 RID: 85
	public class Goods_Collect_Check : AdminCommonJC
	{
		// Token: 0x0600021C RID: 540 RVA: 0x0002BC18 File Offset: 0x00029E18
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && text != null && text != "")
			{
				int collcetId = Convert.ToInt32(base.Request.QueryString["id"]);
				this.ShowInfo(collcetId);
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0002BC78 File Offset: 0x00029E78
		private void ShowInfo(int collcetId)
		{
			this.modelcollect = this.bllcollect.GetModel(collcetId);
			this.txtApplyNo.Value = this.modelcollect.CollectNo;
			this.txtName.Value = this.modelcollect.CollectName;
			this.txtTime.Value = this.modelcollect.CreateTime.Value.ToShortDateString();
			this.txtDeptName.Value = this.modelcollect.DeptName;
			this.txtCollectName.Value = this.modelcollect.UserName;
			this.txtJiHua.Value = this.modelcollect.PlanTime.Value.ToShortDateString();
			this.Text4.Value = this.modelcollect.CollectMarks.ToString();
			this.txtMarks.Value = this.modelcollect.Remark;
			if (this.modelcollect.IsCheck)
			{
				this.panle1.Visible = false;
			}
		}

		// Token: 0x040003F0 RID: 1008
		private OA.BLL.OA_Goods_Collect bllcollect = new OA.BLL.OA_Goods_Collect();

		// Token: 0x040003F1 RID: 1009
		private OA.Model.OA_Goods_Collect modelcollect = new OA.Model.OA_Goods_Collect();

		// Token: 0x040003F2 RID: 1010
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x040003F3 RID: 1011
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x040003F4 RID: 1012
		private OA.BLL.OA_Department blldept = new OA.BLL.OA_Department();

		// Token: 0x040003F5 RID: 1013
		protected HtmlForm form1;

		// Token: 0x040003F6 RID: 1014
		protected HtmlInputText txtApplyNo;

		// Token: 0x040003F7 RID: 1015
		protected HtmlInputText txtName;

		// Token: 0x040003F8 RID: 1016
		protected HtmlInputText txtTime;

		// Token: 0x040003F9 RID: 1017
		protected HtmlInputText txtCollectName;

		// Token: 0x040003FA RID: 1018
		protected HtmlInputText txtDeptName;

		// Token: 0x040003FB RID: 1019
		protected HtmlInputText txtJiHua;

		// Token: 0x040003FC RID: 1020
		protected HtmlInputText Text4;

		// Token: 0x040003FD RID: 1021
		protected HtmlInputText txtMarks;

		// Token: 0x040003FE RID: 1022
		protected HtmlGenericControl panle1;
	}
}
