using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000171 RID: 369
	public class JC_SchoolMessages_edit : AdminCommonJC
	{
		// Token: 0x06000A7E RID: 2686 RVA: 0x000E5818 File Offset: 0x000E3A18
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["action"] != null && base.Request.QueryString["ID"] != null)
			{
				this._act = base.Request.QueryString["action"].ToString();
				this._id = new Guid(base.Request.QueryString["ID"]);
			}
			if (base.IsPostBack)
			{
				return;
			}
			if (this._id != Guid.Empty)
			{
				this.ShowInfo(this._id);
				return;
			}
			if (base.modelAreaUser != null)
			{
				int columnDepth = base.modelAreaUser.ColumnDepth;
				if (base.modelAreaUser.ColumnDepth > 3)
				{
					this.ShowInfo(default(Guid));
					return;
				}
			}
			throw new Exception("当前用户没有权限!");
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x000E58F8 File Offset: 0x000E3AF8
		private void ShowInfo(Guid id = default(Guid))
		{
			if (id != Guid.Empty)
			{
				this.modeSchoolNotes = this.bllSchoolNotes.GetModel(id);
				this.lblSchool.Text = this.bllArea.GetModel(this.modeSchoolNotes.SchoolColumnID.Value).AreaName;
				this.txtTitle.Text = this.modeSchoolNotes.NoteTitle;
				this.txtContents.Text = this.modeSchoolNotes.NoteContent;
				this.cbIsEnabled.Checked = this.modeSchoolNotes.IsEnabled;
				this.cbIsRemind.Checked = this.modeSchoolNotes.IsRemind;
				return;
			}
			this.modeArea = this.bllArea.GetModel(base.modelAreaUser.ColumnID);
			if (this.modeArea != null)
			{
				this.lblSchool.Text = this.modeArea.AreaName;
			}
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x000E59E8 File Offset: 0x000E3BE8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this._id != Guid.Empty && this._act == CodeTable.ActionType.Edit.ToString())
			{
				this.modeSchoolNotes = this.bllSchoolNotes.GetModel(this._id);
				this.modeSchoolNotes.NoteTitle = this.txtTitle.Text;
				this.modeSchoolNotes.NoteContent = this.txtContents.Text;
				this.modeSchoolNotes.IsEnabled = this.cbIsEnabled.Checked;
				this.modeSchoolNotes.IsRemind = this.cbIsRemind.Checked;
				if (this.bllSchoolNotes.Update(this.modeSchoolNotes))
				{
					MessageBox.Show(this, "保存成功!");
					this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>CloseBox();</script>");
					return;
				}
			}
			else if (this._act == CodeTable.ActionType.Add.ToString())
			{
				this.modeSchoolNotes.ID = Guid.NewGuid();
				this.modeSchoolNotes.UserID = new Guid(base.UserId);
				this.modeSchoolNotes.NoteContent = this.txtContents.Text;
				this.modeSchoolNotes.NoteTitle = this.txtTitle.Text;
				this.modeSchoolNotes.NoteDate = new DateTime?(DateTime.Now);
				this.modeSchoolNotes.SchoolColumnID = new int?(base.modelAreaUser.ColumnID);
				this.modeSchoolNotes.SchoolColumnPath = base.modelAreaUser.ColumnPath;
				this.modeSchoolNotes.IsEnabled = this.cbIsEnabled.Checked;
				this.modeSchoolNotes.IsRemind = this.cbIsRemind.Checked;
				this.modeSchoolNotes.NoteType = new int?(1);
				this.modeSchoolNotes.TermID = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
				this.modeSchoolNotes.SchoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (this.bllSchoolNotes.Add(this.modeSchoolNotes))
				{
					MessageBox.Show(this, "添加成功!");
					this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>CloseBox();</script>");
				}
			}
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x000E5C56 File Offset: 0x000E3E56
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x04001574 RID: 5492
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001575 RID: 5493
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001576 RID: 5494
		private YunEdu.BLL.JC_SchoolNotes bllSchoolNotes = new YunEdu.BLL.JC_SchoolNotes();

		// Token: 0x04001577 RID: 5495
		private YunEdu.Model.JC_SchoolNotes modeSchoolNotes = new YunEdu.Model.JC_SchoolNotes();

		// Token: 0x04001578 RID: 5496
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x04001579 RID: 5497
		private Guid _id;

		// Token: 0x0400157A RID: 5498
		protected HtmlForm form1;

		// Token: 0x0400157B RID: 5499
		protected Label lblSchool;

		// Token: 0x0400157C RID: 5500
		protected HiddenField hidSchoolId;

		// Token: 0x0400157D RID: 5501
		protected TextBox txtTitle;

		// Token: 0x0400157E RID: 5502
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400157F RID: 5503
		protected TextBox txtContents;

		// Token: 0x04001580 RID: 5504
		protected CheckBox cbIsRemind;

		// Token: 0x04001581 RID: 5505
		protected CheckBox cbIsEnabled;

		// Token: 0x04001582 RID: 5506
		protected Button btnSubmit;
	}
}
