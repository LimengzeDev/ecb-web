using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000051 RID: 81
	public class Goods_Apply_cu : AdminCommonJC
	{
		// Token: 0x0600020F RID: 527 RVA: 0x0002B7F4 File Offset: 0x000299F4
		protected void Page_Load(object sender, EventArgs e)
		{
			string str = DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]).Substring(0, 2);
			this._redirectMenuId = DESEncrypt.Encrypt(this.bll_modules.GetList("ModuleId like '" + str + "%' and  IsShow=1 and ModuleUrl like '/oa/Admin/goods/Goods_Apply.aspx?type=my%'").Tables[0].Rows[0]["ModuleId"].ToString());
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack)
			{
				if (text != null && text != "")
				{
					int applyID = Convert.ToInt32(base.Request.QueryString["id"]);
					this.ShowInfo(applyID);
					return;
				}
				string autoNumber = GetRecordByPageOrder.GetAutoNumber("SG", "OA_Goods_Apply", "ApplyNo");
				this.txtApplyNo.Value = autoNumber;
				this.txtTime.Value = (this.txtJiHua.Value = DateTime.Now.ToShortDateString());
				this.txtShenGouName.Value = this.bllUser.GetCName(new Guid(base.UserId));
				this.hdShenGouUserId.Value = base.UserId;
				List<OA.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(new Guid(base.UserId));
				if (modelByUserId != null && modelByUserId.Count > 0)
				{
					this.txtDeptName.Value = modelByUserId[0].DeptName;
				}
			}
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0002B97C File Offset: 0x00029B7C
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
			OA.Model.UserInfos modelByUserId = this.blluser.GetModelByUserId(this.modelApply.CheckUser);
			if (modelByUserId != null)
			{
				this.txtCheckName.Value = modelByUserId.TName;
				AdminHomePage.Receive receive = new AdminHomePage.Receive();
				receive.UserId = modelByUserId.UserID.ToString();
				receive.ColumnId = modelByUserId.ColumnId.ToString();
				receive.ColumnPath = modelByUserId.ColumnPath;
				this.txtCheckID.Value = new JavaScriptSerializer().Serialize(receive);
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0002BADF File Offset: 0x00029CDF
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x040003D2 RID: 978
		private OA.BLL.OA_Goods_Apply bllApply = new OA.BLL.OA_Goods_Apply();

		// Token: 0x040003D3 RID: 979
		private OA.Model.OA_Goods_Apply modelApply = new OA.Model.OA_Goods_Apply();

		// Token: 0x040003D4 RID: 980
		private OA.BLL.aspnet_Users bllUser = new OA.BLL.aspnet_Users();

		// Token: 0x040003D5 RID: 981
		private OA.BLL.JC_Department bllDept = new OA.BLL.JC_Department();

		// Token: 0x040003D6 RID: 982
		private OA.BLL.UserInfos blluser = new OA.BLL.UserInfos();

		// Token: 0x040003D7 RID: 983
		private OA.Model.UserInfos modeluser = new OA.Model.UserInfos();

		// Token: 0x040003D8 RID: 984
		private YunEdu.BLL.aspnet_Modules bll_modules = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x040003D9 RID: 985
		public string _redirectMenuId = string.Empty;

		// Token: 0x040003DA RID: 986
		protected HtmlForm form1;

		// Token: 0x040003DB RID: 987
		protected HtmlInputText txtApplyNo;

		// Token: 0x040003DC RID: 988
		protected HtmlInputText txtName;

		// Token: 0x040003DD RID: 989
		protected HtmlInputText txtTime;

		// Token: 0x040003DE RID: 990
		protected HtmlInputText txtShenGouName;

		// Token: 0x040003DF RID: 991
		protected HtmlInputHidden hdShenGouUserId;

		// Token: 0x040003E0 RID: 992
		protected HtmlInputText txtDeptName;

		// Token: 0x040003E1 RID: 993
		protected HtmlInputText txtJiHua;

		// Token: 0x040003E2 RID: 994
		protected HtmlInputText Text4;

		// Token: 0x040003E3 RID: 995
		protected HtmlInputText txtCheckName;

		// Token: 0x040003E4 RID: 996
		protected HiddenField txtCheckID;

		// Token: 0x040003E5 RID: 997
		protected HiddenField hfPhones;
	}
}
