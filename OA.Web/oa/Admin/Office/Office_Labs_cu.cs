using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x0200008D RID: 141
	public class Office_Labs_cu : AdminCommonJC
	{
		// Token: 0x0600030B RID: 779 RVA: 0x0003D4E6 File Offset: 0x0003B6E6
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0003D4F8 File Offset: 0x0003B6F8
		private void DefaultDataBound()
		{
			string autoNumber = GetRecordByPageOrder.GetAutoNumber("sys", "OA_Labs", "LabNo");
			this.txtBianhao.Value = autoNumber;
			this.labId = base.Request.QueryString["lid"];
			if (!string.IsNullOrEmpty(this.labId))
			{
				this.modellabs = this.blllabs.GetModel(int.Parse(this.labId));
				this.modeluser = this.blluser.GetModel(this.modellabs.ManagerID);
				this.txtBianhao.Value = this.modellabs.LabNo;
				this.txtLabName.Value = this.modellabs.LabName;
				this.txtSiteCount.Value = this.modellabs.Accommodate.ToString();
				this.dropShenqing.Value = this.modellabs.LabStatus.ToString();
				this.txtPlace.Value = this.modellabs.LabPlace;
				this.txtJianjie.Value = this.modellabs.Infomation;
				OA.Model.UserInfos modelByUserId = this.blluser.GetModelByUserId(this.modellabs.ManagerID);
				if (modelByUserId != null)
				{
					this.txtAdminName.Value = modelByUserId.TName;
					AdminHomePage.Receive receive = new AdminHomePage.Receive();
					receive.UserId = modelByUserId.UserID.ToString();
					receive.ColumnId = modelByUserId.ColumnId.ToString();
					receive.ColumnPath = modelByUserId.ColumnPath;
					this.hfAdminID.Value = new JavaScriptSerializer().Serialize(receive);
				}
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0003D6B0 File Offset: 0x0003B8B0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.labId = base.Request.QueryString["lid"];
			if (!string.IsNullOrEmpty(this.labId))
			{
				this.Operation = "edit";
				this.modellabs = this.blllabs.GetModel(int.Parse(this.labId));
				this.modeluser = this.blluser.GetModel(this.modellabs.ManagerID);
			}
			else
			{
				this.modellabs = new OA.Model.OA_Labs();
				this.modeluser = this.blluser.GetModel(new Guid(base.UserId));
			}
			this.modellabs.LabNo = this.txtBianhao.Value;
			this.modellabs.LabName = this.txtLabName.Value;
			string value = "[" + this.hfAdminID.Value + "]";
			List<AdminHomePage.Receive> list = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(value);
			foreach (AdminHomePage.Receive receive in list)
			{
				this.modellabs.ManagerID = new Guid(receive.UserId);
			}
			this.modellabs.ManagerName = this.txtAdminName.Value;
			this.modellabs.Accommodate = new int?(int.Parse(this.txtSiteCount.Value));
			this.modellabs.LabStatus = new int?(int.Parse(this.dropShenqing.Value));
			this.modellabs.LabPlace = this.txtPlace.Value;
			this.modellabs.Infomation = this.txtJianjie.Value;
			this.modellabs.AreaId = new int?(base.modelAreaUser.ColumnID);
			this.modellabs.AreaPath = base.modelAreaUser.ColumnPath;
			if (this.Operation.Equals("edit"))
			{
				this.blllabs.Update(this.modellabs);
			}
			else
			{
				this.blllabs.Add(this.modellabs);
			}
			string str = DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]).Substring(0, 2);
			string str2 = DESEncrypt.Encrypt(this.bll_modules.GetList("ModuleId like '" + str + "%' and  IsShow=1 and ModuleUrl like '/oa/Admin/office/Office_Labs.aspx%'").Tables[0].Rows[0]["ModuleId"].ToString());
			MessageBox.ShowAndRedirect(this, "操作成功", "Office_Labs.aspx?MenuId=" + str2);
		}

		// Token: 0x040006F6 RID: 1782
		private OA.BLL.OA_Labs blllabs = new OA.BLL.OA_Labs();

		// Token: 0x040006F7 RID: 1783
		private OA.Model.OA_Labs modellabs = new OA.Model.OA_Labs();

		// Token: 0x040006F8 RID: 1784
		private OA.BLL.UserInfos blluser = new OA.BLL.UserInfos();

		// Token: 0x040006F9 RID: 1785
		private OA.Model.UserInfos modeluser = new OA.Model.UserInfos();

		// Token: 0x040006FA RID: 1786
		private YunEdu.BLL.aspnet_Modules bll_modules = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x040006FB RID: 1787
		private string Operation = "";

		// Token: 0x040006FC RID: 1788
		private string labId = "";

		// Token: 0x040006FD RID: 1789
		protected HtmlForm form1;

		// Token: 0x040006FE RID: 1790
		protected HtmlInputText txtBianhao;

		// Token: 0x040006FF RID: 1791
		protected HtmlInputText txtLabName;

		// Token: 0x04000700 RID: 1792
		protected HtmlInputText txtAdminName;

		// Token: 0x04000701 RID: 1793
		protected HiddenField hfAdminID;

		// Token: 0x04000702 RID: 1794
		protected HiddenField hidPhones;

		// Token: 0x04000703 RID: 1795
		protected HtmlInputText txtSiteCount;

		// Token: 0x04000704 RID: 1796
		protected HtmlInputText txtPlace;

		// Token: 0x04000705 RID: 1797
		protected HtmlSelect dropShenqing;

		// Token: 0x04000706 RID: 1798
		protected HtmlTextArea txtJianjie;

		// Token: 0x04000707 RID: 1799
		protected Button btnSubmit;
	}
}
