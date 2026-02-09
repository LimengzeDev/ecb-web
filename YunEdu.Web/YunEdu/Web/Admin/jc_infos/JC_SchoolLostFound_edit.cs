using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200016E RID: 366
	public class JC_SchoolLostFound_edit : AdminCommonJC
	{
		// Token: 0x06000A72 RID: 2674 RVA: 0x000E4C3C File Offset: 0x000E2E3C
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
			throw new Exception("当前用户无法添加失物招领!");
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x000E4D1C File Offset: 0x000E2F1C
		private void ShowInfo(Guid id = default(Guid))
		{
			if (id != Guid.Empty)
			{
				this.modeLostFound = this.bllLostFound.GetModel(id);
				if (this.modeLostFound.FoundStatus == 1)
				{
					this.btnSubmit.Visible = false;
				}
				this.modeArea = this.bllArea.GetModel(this.modeLostFound.SchoolColumnID.Value);
				if (this.modeArea != null)
				{
					this.lblSchool.Text = this.modeArea.AreaName;
				}
				this.txtLostName.Text = this.modeLostFound.LostName;
				this.txtLostDesc.Text = this.modeLostFound.LostDesc;
				this.txtPickDate.Text = this.modeLostFound.PickDate.Value.ToString("yyyy-MM-dd HH:mm");
				this.txtFinder.Text = this.modeLostFound.Finder;
				this.txtFinderContacts.Text = this.modeLostFound.FinderContacts;
				this.txtPickPlace.Text = this.modeLostFound.PickPlace;
				return;
			}
			this.modeArea = this.bllArea.GetModel(base.modelAreaUser.ColumnID);
			if (this.modeArea != null)
			{
				this.lblSchool.Text = this.modeArea.AreaName;
			}
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x000E4E90 File Offset: 0x000E3090
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this._id != Guid.Empty && this._act == CodeTable.ActionType.Edit.ToString())
			{
				this.modeLostFound = this.bllLostFound.GetModel(this._id);
				this.modeLostFound.LostName = this.txtLostName.Text;
				this.modeLostFound.LostDesc = this.txtLostDesc.Text;
				this.modeLostFound.Finder = this.txtFinder.Text;
				this.modeLostFound.FinderContacts = this.txtFinderContacts.Text;
				this.modeLostFound.PickDate = new DateTime?(Convert.ToDateTime(this.txtPickDate.Text));
				this.modeLostFound.PickPlace = this.txtPickPlace.Text;
				this.modeLostFound.LastEditBy = new Guid(base.UserId);
				this.modeLostFound.LastEditDate = new DateTime?(DateTime.Now);
				this.modeLostFound.FoundStatus = new int?(0);
				if (this.bllLostFound.Update(this.modeLostFound))
				{
					MessageBox.Show(this, "保存成功!");
					this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>Reload();</script>");
					return;
				}
			}
			else if (this._act == CodeTable.ActionType.Add.ToString())
			{
				this.modeLostFound.ID = Guid.NewGuid();
				this.modeLostFound.SchoolColumnID = new int?(base.modelAreaUser.ColumnID);
				this.modeLostFound.SchoolColumnPath = base.modelAreaUser.ColumnPath;
				this.modeLostFound.LostName = this.txtLostName.Text;
				this.modeLostFound.LostDesc = this.txtLostDesc.Text;
				this.modeLostFound.Finder = this.txtFinder.Text;
				this.modeLostFound.FinderContacts = this.txtFinderContacts.Text;
				this.modeLostFound.PickDate = new DateTime?(Convert.ToDateTime(this.txtPickDate.Text));
				this.modeLostFound.PickPlace = this.txtPickPlace.Text;
				this.modeLostFound.LastEditBy = new Guid(base.UserId);
				this.modeLostFound.LastEditDate = new DateTime?(DateTime.Now);
				this.modeLostFound.FoundStatus = new int?(0);
				this.modeLostFound.SchoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				this.modeLostFound.TermID = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
				if (this.bllLostFound.Add(this.modeLostFound))
				{
					MessageBox.Show(this, "添加成功!");
					this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>Reload();</script>");
				}
			}
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x000E51A6 File Offset: 0x000E33A6
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0400153C RID: 5436
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400153D RID: 5437
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400153E RID: 5438
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x0400153F RID: 5439
		private YunEdu.BLL.JC_SchoolLostFound bllLostFound = new YunEdu.BLL.JC_SchoolLostFound();

		// Token: 0x04001540 RID: 5440
		private YunEdu.Model.JC_SchoolLostFound modeLostFound = new YunEdu.Model.JC_SchoolLostFound();

		// Token: 0x04001541 RID: 5441
		private Guid _id;

		// Token: 0x04001542 RID: 5442
		protected HtmlForm form1;

		// Token: 0x04001543 RID: 5443
		protected Label lblSchool;

		// Token: 0x04001544 RID: 5444
		protected HiddenField hidSchoolId;

		// Token: 0x04001545 RID: 5445
		protected TextBox txtLostName;

		// Token: 0x04001546 RID: 5446
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001547 RID: 5447
		protected TextBox txtLostDesc;

		// Token: 0x04001548 RID: 5448
		protected TextBox txtPickDate;

		// Token: 0x04001549 RID: 5449
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x0400154A RID: 5450
		protected TextBox txtFinder;

		// Token: 0x0400154B RID: 5451
		protected TextBox txtFinderContacts;

		// Token: 0x0400154C RID: 5452
		protected TextBox txtPickPlace;

		// Token: 0x0400154D RID: 5453
		protected Button btnSubmit;
	}
}
