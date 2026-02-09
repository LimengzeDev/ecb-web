using System;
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
using YunEdu.Model;

namespace OA.Web.oa.Admin.Finance
{
	// Token: 0x02000028 RID: 40
	public class admin_Travel_cu : AdminCommonJC
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x000194F8 File Offset: 0x000176F8
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			string str = DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]).Substring(0, 2);
			if (!base.IsPostBack)
			{
				this._redirectMenuId = DESEncrypt.Encrypt(this.bll_modules.GetList("ModuleId like '" + str + "%' and  IsShow=1 and ModuleUrl like '/oa/Admin/Finance/My_admin_Travel.aspx?module=bx%'").Tables[0].Rows[0]["ModuleId"].ToString());
				this.DefaultDataBound();
				if (text != null && text != "")
				{
					int travelID = Convert.ToInt32(base.Request.QueryString["id"]);
					this.ShowInfo(travelID);
					return;
				}
				this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(base.UserId));
				string autoNumber = GetRecordByPageOrder.GetAutoNumber("BX", "OA_Finance_Travels", "TravelNo");
				this.txtTravelNo.Value = autoNumber;
				this.txtTravelName.Value = this.modelTravels.TravelName;
				string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(base.UserId));
				this.txtUserId.Value = cname;
				this.txtReMark.Value = this.modelTravels.ReMark;
				this.txtTraveTime.Value = DateTime.Now.ToShortDateString();
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00019674 File Offset: 0x00017874
		private void ShowInfo(int TravelID)
		{
			this.modelTravels = this.bllTravels.GetModel(TravelID);
			this.modelUserinfo = this.bllUserinfo.GetModel(this.modelTravels.UserID);
			this.txtTravelNo.Value = this.modelTravels.TravelNo;
			this.txtTravelName.Value = this.modelTravels.TravelName;
			string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(base.UserId));
			this.txtUserId.Value = cname;
			this.txtTraveTime.Value = this.modelTravels.CreateTime.Value.ToShortDateString();
			this.txtTotalMoney.Value = this.modelTravels.TotalMoney.Value.ToString();
			this.txtReMark.Value = this.modelTravels.ReMark;
			YunEdu.Model.aspnet_Membership model = this.bll_membership.GetModel(this.modelTravels.CheckUser);
			if (model != null)
			{
				this.txtAdminName.Value = new YunEdu.BLL.aspnet_Users().GetCName(model.UserId);
				AdminHomePage.Receive receive = new AdminHomePage.Receive();
				receive.UserId = model.UserId.ToString();
				receive.ColumnId = model.ColumnID.ToString();
				receive.ColumnPath = model.ColumnPath;
				this.hfAdminID.Value = new JavaScriptSerializer().Serialize(receive);
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x000197F0 File Offset: 0x000179F0
		private void DefaultDataBound()
		{
			string autoNumber = GetRecordByPageOrder.GetAutoNumber("BX", "OA_Finance_Travels", "TravelNo");
			this.txtTravelNo.Value = autoNumber;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00019820 File Offset: 0x00017A20
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string value = this.txtTravelNo.Value;
			string value2 = this.txtTravelName.Value;
			string value3 = this.txtReMark.Value;
			string text = base.Request.QueryString["id"];
			if (text != null && text != "")
			{
				this.modelTravels = this.bllTravels.GetModel(int.Parse(text));
			}
			else
			{
				this.modelTravels = new OA.Model.OA_Finance_Travels();
				this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(base.UserId));
			}
			this.modelTravels.TravelNo = value;
			this.modelTravels.TravelName = value2;
			this.modelTravels.CheckUser = new Guid(this.hfAdminID.Value);
			this.modelTravels.CreateTime = new DateTime?(DateTime.Now);
			this.modelTravels.UserID = new Guid(base.UserId);
			this.modelTravels.ReMark = value3;
			this.modelTravels.CheckTime = new DateTime?(DateTime.Now);
			this.modelTravels.AreaId = new int?(base.modelAreaUser.ColumnID);
			this.modelTravels.AreaPath = base.modelAreaUser.ColumnPath;
			if (text != null && text != "")
			{
				this.modelTravels = this.bllTravels.GetModel(int.Parse(text));
				this.modelTravels.TravelNo = value;
				this.modelTravels.TravelName = value2;
				this.modelTravels.CheckUser = new Guid(this.hfAdminID.Value);
				this.modelTravels.UserID = new Guid(base.UserId);
				this.modelTravels.ReMark = value3;
				this.bllTravels.Update(this.modelTravels);
				MessageBox.ShowAndRedirect(this, "修改成功", "admin_Travel.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(value2))
			{
				MessageBox.Show(this, "不能为空");
				return;
			}
			if (!this.bllTravels.Exists(this.modelTravels.TravelID))
			{
				this.bllTravels.Add(this.modelTravels);
				MessageBox.ShowAndRedirect(this, "添加成功", "admin_Travel.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			MessageBox.Show(this, "该报销单号已存在");
		}

		// Token: 0x04000145 RID: 325
		private OA.BLL.OA_Finance_Travels bllTravels = new OA.BLL.OA_Finance_Travels();

		// Token: 0x04000146 RID: 326
		private OA.Model.OA_Finance_Travels modelTravels = new OA.Model.OA_Finance_Travels();

		// Token: 0x04000147 RID: 327
		private OA.BLL.UserInfos bllUserinfo = new OA.BLL.UserInfos();

		// Token: 0x04000148 RID: 328
		private OA.Model.UserInfos modelUserinfo = new OA.Model.UserInfos();

		// Token: 0x04000149 RID: 329
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400014A RID: 330
		private OA.BLL.JC_Message bllmessage = new OA.BLL.JC_Message();

		// Token: 0x0400014B RID: 331
		private OA.Model.JC_Message modelmessage = new OA.Model.JC_Message();

		// Token: 0x0400014C RID: 332
		private YunEdu.BLL.aspnet_Modules bll_modules = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x0400014D RID: 333
		public string _redirectMenuId = string.Empty;

		// Token: 0x0400014E RID: 334
		protected HtmlForm form1;

		// Token: 0x0400014F RID: 335
		protected Literal Literal1;

		// Token: 0x04000150 RID: 336
		protected HtmlInputText txtTravelNo;

		// Token: 0x04000151 RID: 337
		protected HtmlInputText txtUserId;

		// Token: 0x04000152 RID: 338
		protected HtmlInputText txtReMark;

		// Token: 0x04000153 RID: 339
		protected HtmlInputText txtTravelName;

		// Token: 0x04000154 RID: 340
		protected HtmlInputText txtAdminName;

		// Token: 0x04000155 RID: 341
		protected HiddenField hfPhones;

		// Token: 0x04000156 RID: 342
		protected HiddenField hfAdminID;

		// Token: 0x04000157 RID: 343
		protected HtmlInputText txtTraveTime;

		// Token: 0x04000158 RID: 344
		protected HtmlInputText txtTotalMoney;
	}
}
