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

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x0200009B RID: 155
	public class Office_WorkLeave_cu : AdminCommonJC
	{
		// Token: 0x0600033D RID: 829 RVA: 0x00040108 File Offset: 0x0003E308
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack)
			{
				if (text != null && text != "")
				{
					int leaveID = Convert.ToInt32(base.Request.QueryString["id"]);
					this.ShowInfo(leaveID);
					return;
				}
				this.txtLeaveName.Value = base.UserName + "的请假单";
			}
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00040184 File Offset: 0x0003E384
		private void ShowInfo(int LeaveID)
		{
			this.modelWorkLeave = this.bllWorkLeave.GetModel(LeaveID);
			this.txtLeaveName.Value = this.modelWorkLeave.LeaveName;
			this.stLeaveType.Value = this.modelWorkLeave.LeaveType.ToString();
			this.txtLeaveReason.Value = this.modelWorkLeave.LeaveReason.ToString();
			this.txtBeginTime.Value = this.modelWorkLeave.BeginTime.ToString();
			this.txtEndTime.Value = this.modelWorkLeave.EndTime.ToString();
			OA.Model.UserInfos modelByUserId = this.bllUserinfo.GetModelByUserId(this.modelWorkLeave.CheckUser);
			if (modelByUserId != null)
			{
				this.txtAdminName.Value = modelByUserId.TName;
				AdminHomePage.Receive receive = new AdminHomePage.Receive();
				receive.UserId = modelByUserId.UserID.ToString();
				receive.DeptId = this.modelWorkLeave.DeptID.ToString();
				receive.ColumnId = modelByUserId.ColumnId.ToString();
				receive.ColumnPath = modelByUserId.ColumnPath;
				this.hfAdminID.Value = new JavaScriptSerializer().Serialize(receive);
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x000402E8 File Offset: 0x0003E4E8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string value = this.txtLeaveName.Value;
			int value2 = int.Parse(this.stLeaveType.Value);
			string value3 = this.txtLeaveReason.Value;
			string value4 = this.txtBeginTime.Value;
			string value5 = this.txtEndTime.Value;
			string text = base.Request.QueryString["id"];
			this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(base.UserId));
			if (text != null && text != "")
			{
				this.modelWorkLeave = this.bllWorkLeave.GetModel(int.Parse(text));
			}
			else
			{
				this.modelWorkLeave = new OA.Model.OA_WorkLeave();
				this.modelWorkLeave.CreateTime = new DateTime?(DateTime.Now);
				this.modelWorkLeave.UserID = new Guid(base.UserId);
				OA.BLL.JC_Department jc_Department = new OA.BLL.JC_Department();
				List<OA.Model.JC_Department> modelByUserId = jc_Department.GetModelByUserId(new Guid(base.UserId));
				if (modelByUserId != null)
				{
					this.modelWorkLeave.DeptID = new int?(modelByUserId[0].ID);
				}
			}
			this.modelWorkLeave.LeaveName = value;
			this.modelWorkLeave.LeaveType = new int?(value2);
			this.modelWorkLeave.LeaveReason = value3;
			this.modelWorkLeave.BeginTime = new DateTime?(DateTime.Parse(this.txtBeginTime.Value));
			this.modelWorkLeave.EndTime = new DateTime?(DateTime.Parse(this.txtEndTime.Value));
			string value6 = "[" + this.hfAdminID.Value + "]";
			List<AdminHomePage.Receive> list = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(value6);
			foreach (AdminHomePage.Receive receive in list)
			{
				this.modelWorkLeave.CheckUser = new Guid(receive.UserId);
			}
			this.modelWorkLeave.AreaId = new int?(base.modelAreaUser.ColumnID);
			this.modelWorkLeave.AreaPath = base.modelAreaUser.ColumnPath;
			if (text != null && text != "")
			{
				this.bllWorkLeave.Update(this.modelWorkLeave);
				MessageBox.ShowAndRedirect(this, "修改成功", "Office_WorkLeave.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			this.bllWorkLeave.Add(this.modelWorkLeave);
			MessageBox.ShowAndRedirect(this, "添加成功", "Office_WorkLeave.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x040007BB RID: 1979
		private OA.BLL.OA_WorkLeave bllWorkLeave = new OA.BLL.OA_WorkLeave();

		// Token: 0x040007BC RID: 1980
		private OA.Model.OA_WorkLeave modelWorkLeave = new OA.Model.OA_WorkLeave();

		// Token: 0x040007BD RID: 1981
		private OA.BLL.UserInfos bllUserinfo = new OA.BLL.UserInfos();

		// Token: 0x040007BE RID: 1982
		private OA.Model.UserInfos modelUserinfo = new OA.Model.UserInfos();

		// Token: 0x040007BF RID: 1983
		protected HtmlForm form1;

		// Token: 0x040007C0 RID: 1984
		protected HtmlInputText txtLeaveName;

		// Token: 0x040007C1 RID: 1985
		protected HtmlInputText txtAdminName;

		// Token: 0x040007C2 RID: 1986
		protected HiddenField hfAdminID;

		// Token: 0x040007C3 RID: 1987
		protected HiddenField hfPhones;

		// Token: 0x040007C4 RID: 1988
		protected HtmlSelect stLeaveType;

		// Token: 0x040007C5 RID: 1989
		protected HtmlInputText txtBeginTime;

		// Token: 0x040007C6 RID: 1990
		protected HtmlInputText txtEndTime;

		// Token: 0x040007C7 RID: 1991
		protected HtmlInputText txtLeaveReason;

		// Token: 0x040007C8 RID: 1992
		protected Button btnSubmit;
	}
}
