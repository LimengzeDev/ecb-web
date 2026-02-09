using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Leave.BLL;
using Leave.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace Leave.Web.TeacherLeave
{
	// Token: 0x02000008 RID: 8
	public class Leave_edit : AdminCommonJC
	{
		// Token: 0x0600001E RID: 30 RVA: 0x000050C0 File Offset: 0x000032C0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.Id);
			}
			if (!base.IsPostBack)
			{
				this.show();
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00005120 File Offset: 0x00003320
		private void show()
		{
			this.model_mbp = this.bll_mbp.GetModel(new Guid(base.UserId));
			if (this.model_mbp != null)
			{
				this.lblProposer.Text = this.model_mbp.CName;
			}
			this.model_Llist = this.bll_Llist.GetModel(this.Id);
			if (this.model_Llist != null)
			{
				this.model_mbp = this.bll_mbp.GetModel(this.model_Llist.Proposer);
				if (this.model_mbp != null)
				{
					this.lblProposer.Text = this.model_mbp.CName;
				}
				if (this.model_Llist.LeaveBegin != DateTime.MinValue.Date)
				{
					this.txtStart.Text = this.model_Llist.LeaveBegin.ToString();
				}
				if (this.model_Llist.LeaveEnd != DateTime.MinValue.Date)
				{
					this.txtEnd.Text = this.model_Llist.LeaveEnd.ToString();
				}
				this.txtdays.Text = (Convert.ToDateTime(this.model_Llist.LeaveEnd).Subtract(Convert.ToDateTime(this.model_Llist.LeaveBegin)).Days + 1).ToString();
				this.txtReason.Text = this.model_Llist.Reason.ToString();
				this.txtSubjectNum.Text = this.model_Llist.SubjectNum.ToString();
				this.model_mbp = this.bll_mbp.GetModel(this.model_Llist.SubstituteTeacher);
				if (this.model_mbp != null)
				{
					this.txtSubstituteTeacher.Text = this.model_mbp.CName;
				}
				if (this.model_Llist.StatusCode != "1")
				{
					this.btn_save.Visible = false;
					this.txtStart.Enabled = false;
					this.txtEnd.Enabled = false;
					this.txtReason.Enabled = false;
					this.txtReason.Style.Add("resize", "none");
					this.txtSubjectNum.Enabled = false;
					this.txtSubstituteTeacher.Enabled = false;
					this.btnClose.Visible = false;
					this.selectTeacher.Visible = false;
				}
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00005418 File Offset: 0x00003618
		protected void btn_save_Click(object sender, EventArgs e)
		{
			DateTime minValue = DateTime.MinValue;
			DateTime minValue2 = DateTime.MinValue;
			if (DateTime.TryParse(this.txtStart.Text, out minValue))
			{
			}
			if (DateTime.TryParse(this.txtEnd.Text, out minValue2))
			{
			}
			if (Guid.TryParse(base.Request.QueryString["id"], out this.Id))
			{
				this.model_Llist = this.bll_Llist.GetModel(this.Id);
				if (this.model_Llist != null)
				{
					this.model_Llist.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_Llist.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Llist.Proposer = new Guid(base.UserId);
					this.model_Llist.Reason = this.txtReason.Text.ToString();
					this.model_Llist.LeaveBegin = new DateTime?(minValue);
					this.model_Llist.LeaveEnd = new DateTime?(minValue2);
					this.model_Llist.SubjectNum = new int?(Convert.ToInt32(this.txtSubjectNum.Text.ToString()));
					if (!string.IsNullOrEmpty(this.hidTeacherNo.Value))
					{
						this.model_uifo = this.bll_uifo.GetModelByUserNo(this.hidTeacherNo.Value);
						if (this.model_uifo != null)
						{
							this.model_Llist.SubstituteTeacher = this.model_uifo.UserID;
						}
					}
					else
					{
						this.model_Llist.SubstituteTeacher = Guid.Empty;
					}
					this.model_Llist.StatusCode = "1";
					this.model_Llist.CheckFlowCode = "";
					this.model_Llist.CreateTime = new DateTime?(DateTime.Now);
					this.bll_Llist.Update(this.model_Llist);
					MessageBox.ResponseScript(this, "alert('操作成功');CloseBox();");
				}
			}
			else
			{
				this.model_Llist = new Leave.Model.Leave_list();
				this.model_Llist.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_Llist.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_Llist.Proposer = new Guid(base.UserId);
				this.model_Llist.Reason = this.txtReason.Text.ToString();
				this.model_Llist.LeaveBegin = new DateTime?(minValue);
				this.model_Llist.LeaveEnd = new DateTime?(minValue2);
				if (this.txtSubjectNum.Text == "")
				{
					this.model_Llist.SubjectNum = new int?(0);
				}
				else
				{
					this.model_Llist.SubjectNum = new int?(Convert.ToInt32(this.txtSubjectNum.Text.ToString()));
				}
				if (!string.IsNullOrEmpty(this.hidTeacherNo.Value))
				{
					this.model_uifo = this.bll_uifo.GetModelByUserNo(this.hidTeacherNo.Value);
					if (this.model_uifo != null)
					{
						this.model_Llist.SubstituteTeacher = this.model_uifo.UserID;
					}
				}
				else
				{
					this.model_Llist.SubstituteTeacher = Guid.Empty;
				}
				this.model_Llist.StatusCode = "1";
				this.model_Llist.CheckFlowCode = "";
				this.model_Llist.FlowGroupId = Guid.Empty;
				this.model_Llist.CreateTime = new DateTime?(DateTime.Now);
				this.bll_Llist.Add(this.model_Llist);
				MessageBox.ResponseScript(this, "alert('操作成功');CloseBox();");
			}
		}

		// Token: 0x04000016 RID: 22
		private Leave.BLL.Leave_list bll_Llist = new Leave.BLL.Leave_list();

		// Token: 0x04000017 RID: 23
		private Leave.Model.Leave_list model_Llist = new Leave.Model.Leave_list();

		// Token: 0x04000018 RID: 24
		private YunEdu.BLL.aspnet_Membership bll_mbp = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000019 RID: 25
		private YunEdu.Model.aspnet_Membership model_mbp = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400001A RID: 26
		private YunEdu.BLL.UserInfos bll_uifo = new YunEdu.BLL.UserInfos();

		// Token: 0x0400001B RID: 27
		private YunEdu.Model.UserInfos model_uifo = new YunEdu.Model.UserInfos();

		// Token: 0x0400001C RID: 28
		private Guid Id;

		// Token: 0x0400001D RID: 29
		protected HtmlForm form1;

		// Token: 0x0400001E RID: 30
		protected Label lblProposer;

		// Token: 0x0400001F RID: 31
		protected TextBox txtStart;

		// Token: 0x04000020 RID: 32
		protected TextBox txtEnd;

		// Token: 0x04000021 RID: 33
		protected TextBox txtdays;

		// Token: 0x04000022 RID: 34
		protected TextBox txtReason;

		// Token: 0x04000023 RID: 35
		protected TextBox txtSubjectNum;

		// Token: 0x04000024 RID: 36
		protected TextBox txtSubstituteTeacher;

		// Token: 0x04000025 RID: 37
		protected HtmlAnchor selectTeacher;

		// Token: 0x04000026 RID: 38
		protected HiddenField hidTeacherNo;

		// Token: 0x04000027 RID: 39
		protected Button btn_save;

		// Token: 0x04000028 RID: 40
		protected HtmlInputButton btnClose;
	}
}
