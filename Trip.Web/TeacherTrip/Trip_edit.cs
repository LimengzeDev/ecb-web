using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Trip.BLL;
using Trip.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace Trip.Web.TeacherTrip
{
	// Token: 0x02000009 RID: 9
	public class Trip_edit : AdminCommonJC
	{
		// Token: 0x06000022 RID: 34 RVA: 0x000053E0 File Offset: 0x000035E0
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

		// Token: 0x06000023 RID: 35 RVA: 0x00005440 File Offset: 0x00003640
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
				if (this.model_Llist.TripBegin != DateTime.MinValue.Date)
				{
					this.txtStart.Text = this.model_Llist.TripBegin.ToString();
				}
				if (this.model_Llist.TripEnd != DateTime.MinValue.Date)
				{
					this.txtEnd.Text = this.model_Llist.TripEnd.ToString();
				}
				this.txtdays.Text = (Convert.ToDateTime(this.model_Llist.TripEnd).Subtract(Convert.ToDateTime(this.model_Llist.TripBegin)).Days + 1).ToString();
				if (!string.IsNullOrEmpty(this.model_Llist.Address))
				{
					this.txtAdress.Text = this.model_Llist.Address.ToString();
				}
				if (!string.IsNullOrEmpty(this.model_Llist.Reason))
				{
					this.txtReason.Text = this.model_Llist.Reason.ToString();
				}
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
					this.txtAdress.Enabled = false;
					this.txtReason.Style.Add("resize", "none");
					this.txtSubjectNum.Enabled = false;
					this.txtSubstituteTeacher.Enabled = false;
					this.btnClose.Visible = false;
					this.selectTeacher.Visible = false;
				}
				if (!string.IsNullOrEmpty(this.model_Llist.Photo))
				{
					this.hidImgList.Value = this.model_Llist.Photo;
				}
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000057BC File Offset: 0x000039BC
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
					this.model_Llist.Address = this.txtAdress.Text.ToString();
					this.model_Llist.Reason = this.txtReason.Text.ToString();
					this.model_Llist.TripBegin = new DateTime?(minValue);
					this.model_Llist.TripEnd = new DateTime?(minValue2);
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
					if (!string.IsNullOrEmpty(this.hidImgList.Value))
					{
						this.model_Llist.Photo = this.hidImgList.Value;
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
				this.model_Llist = new Trip.Model.Trip_list();
				this.model_Llist.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_Llist.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_Llist.Proposer = new Guid(base.UserId);
				this.model_Llist.Address = this.txtAdress.Text.ToString();
				this.model_Llist.Reason = this.txtReason.Text.ToString();
				this.model_Llist.TripBegin = new DateTime?(minValue);
				this.model_Llist.TripEnd = new DateTime?(minValue2);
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
				if (!string.IsNullOrEmpty(this.hidImgList.Value))
				{
					this.model_Llist.Photo = this.hidImgList.Value;
				}
				this.model_Llist.StatusCode = "1";
				this.model_Llist.CheckFlowCode = "";
				this.model_Llist.FlowGroupId = Guid.Empty;
				this.model_Llist.CreateTime = new DateTime?(DateTime.Now);
				this.bll_Llist.Add(this.model_Llist);
				MessageBox.ResponseScript(this, "alert('操作成功');CloseBox();");
			}
		}

		// Token: 0x04000028 RID: 40
		private Trip.BLL.Trip_list bll_Llist = new Trip.BLL.Trip_list();

		// Token: 0x04000029 RID: 41
		private Trip.Model.Trip_list model_Llist = new Trip.Model.Trip_list();

		// Token: 0x0400002A RID: 42
		private YunEdu.BLL.aspnet_Membership bll_mbp = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400002B RID: 43
		private YunEdu.Model.aspnet_Membership model_mbp = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400002C RID: 44
		private YunEdu.BLL.UserInfos bll_uifo = new YunEdu.BLL.UserInfos();

		// Token: 0x0400002D RID: 45
		private YunEdu.Model.UserInfos model_uifo = new YunEdu.Model.UserInfos();

		// Token: 0x0400002E RID: 46
		private Guid Id;

		// Token: 0x0400002F RID: 47
		protected HtmlForm form1;

		// Token: 0x04000030 RID: 48
		protected Label lblProposer;

		// Token: 0x04000031 RID: 49
		protected TextBox txtStart;

		// Token: 0x04000032 RID: 50
		protected TextBox txtEnd;

		// Token: 0x04000033 RID: 51
		protected TextBox txtdays;

		// Token: 0x04000034 RID: 52
		protected TextBox txtAdress;

		// Token: 0x04000035 RID: 53
		protected TextBox txtReason;

		// Token: 0x04000036 RID: 54
		protected TextBox txtSubjectNum;

		// Token: 0x04000037 RID: 55
		protected TextBox txtSubstituteTeacher;

		// Token: 0x04000038 RID: 56
		protected HtmlAnchor selectTeacher;

		// Token: 0x04000039 RID: 57
		protected HiddenField hidTeacherNo;

		// Token: 0x0400003A RID: 58
		protected HiddenField hidImgList;

		// Token: 0x0400003B RID: 59
		protected Button btn_save;

		// Token: 0x0400003C RID: 60
		protected HtmlInputButton btnClose;
	}
}
