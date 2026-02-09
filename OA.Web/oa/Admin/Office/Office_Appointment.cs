using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000089 RID: 137
	public class Office_Appointment : AdminCommonJC
	{
		// Token: 0x06000300 RID: 768 RVA: 0x0003D1BC File Offset: 0x0003B3BC
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && text != null && text != "")
			{
				int labID = Convert.ToInt32(base.Request.QueryString["id"]);
				this.ShowInfo(labID);
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0003D21C File Offset: 0x0003B41C
		private void ShowInfo(int LabID)
		{
			this.modelLabs = this.bllLabs.GetModel(LabID);
			this.txtLabID.Value = this.modelLabs.LabID.ToString();
			this.txtLabNo.Value = this.modelLabs.LabNo;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0003D270 File Offset: 0x0003B470
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string value = this.txtAppointmentName.Value;
			string value2 = this.txtLabID.Value;
			string value3 = this.txtAppointmentContent.Value;
			if (!this.bllAppointment.Exists(this.modelAppointment.AppointmentID))
			{
				this.modelAppointment.AppointmentName = value;
				this.modelAppointment.LabID = new int?(int.Parse(value2));
				this.modelAppointment.BeginTime = new DateTime?(DateTime.Parse(this.txtBeginTime.Value));
				this.modelAppointment.EndTime = new DateTime?(DateTime.Parse(this.txtEndTime.Value));
				this.modelAppointment.AppointmentContent = value3;
				this.modelAppointment.AppointmentUser = new Guid(base.UserId);
				this.modelAppointment.AppointmentTime = new DateTime?(DateTime.Now);
				this.bllAppointment.Add(this.modelAppointment);
				MessageBox.ShowAndRedirect(this, "添加成功", "Office_Labs.aspx");
				return;
			}
			MessageBox.Show(this, "不能为空");
		}

		// Token: 0x040006D7 RID: 1751
		private OA.BLL.OA_Appointment bllAppointment = new OA.BLL.OA_Appointment();

		// Token: 0x040006D8 RID: 1752
		private OA.Model.OA_Appointment modelAppointment = new OA.Model.OA_Appointment();

		// Token: 0x040006D9 RID: 1753
		private OA.BLL.OA_Labs bllLabs = new OA.BLL.OA_Labs();

		// Token: 0x040006DA RID: 1754
		private OA.Model.OA_Labs modelLabs = new OA.Model.OA_Labs();

		// Token: 0x040006DB RID: 1755
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x040006DC RID: 1756
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x040006DD RID: 1757
		protected HtmlForm form1;

		// Token: 0x040006DE RID: 1758
		protected HtmlInputText txtLabID;

		// Token: 0x040006DF RID: 1759
		protected HtmlInputText txtLabNo;

		// Token: 0x040006E0 RID: 1760
		protected HtmlInputText txtAppointmentName;

		// Token: 0x040006E1 RID: 1761
		protected HtmlInputText txtBeginTime;

		// Token: 0x040006E2 RID: 1762
		protected HtmlInputText txtEndTime;

		// Token: 0x040006E3 RID: 1763
		protected HtmlTextArea txtAppointmentContent;

		// Token: 0x040006E4 RID: 1764
		protected Button btnSubmit;
	}
}
