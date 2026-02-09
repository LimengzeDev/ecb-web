using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001A4 RID: 420
	public class JC_TermInfos_edit : AdminCommonJC
	{
		// Token: 0x06000C21 RID: 3105 RVA: 0x00108CB4 File Offset: 0x00106EB4
		protected void Page_Load(object sender, EventArgs e)
		{
			this._menuId = base.Request.QueryString["MenuId"];
			if (base.Request.QueryString["act"] != null && base.Request.QueryString["id"] != null)
			{
				this._act = base.Request.QueryString["act"].ToString();
				this._id = new Guid(base.Request.QueryString["id"]);
			}
			this.GetArea();
			if (!base.IsPostBack)
			{
				CodeTable.BindDropDownList(this.ddlTermType, typeof(CodeTable.TermName));
				YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
				DataTable dt = site_Dictionary.GetList("DictTypeId = 81").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddl_SchoolYear, dt, 81, "请选择", "");
				if (this._id != Guid.Empty)
				{
					this.ShowInfo(this._id);
				}
			}
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x00108DC0 File Offset: 0x00106FC0
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x00108DCC File Offset: 0x00106FCC
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else if (string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modelArea == null)
				{
					return;
				}
				columnPath = this.modelArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			bool isEdit = true;
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", isEdit);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择县区", "", isEdit);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择学校", "", isEdit);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择附属学校", "", isEdit);
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", isEdit);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", isEdit);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", isEdit);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", isEdit);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", isEdit);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
						return;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", isEdit);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", isEdit);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				break;
			default:
				return;
			}
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0010924C File Offset: 0x0010744C
		private void ShowInfo(Guid ID)
		{
			this.model = this.bll.GetModel(ID);
			this.txtBeginDate.Text = this.model.BeginDate.ToString("yyyy-MM-dd");
			this.txtEndDate.Text = this.model.EndDate.ToString("yyyy-MM-dd");
			this.chkIsCurrentTerm.Checked = this.model.IsCurrentTerm;
			this.hidSchoolId.Value = this.model.SchoolColumnId.ToString();
			this.ddlTermType.SelectedValue = this.model.TypeCode;
			this.ddl_SchoolYear.SelectedValue = this.model.SchoolYear;
			this.modelArea = this.bllArea.GetModel(this.model.SchoolColumnId);
			string str = " and IsDelete=0";
			string[] array = this.modelArea.ColumnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + array[1] + str, 3, this.S2, this.ac.modelAreaUser.ParentID.ToString(), true, "==请选择县区==");
			this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + array[2] + str, 4, this.S3, this.ac.modelAreaUser.ColumnID.ToString(), true, "==请选择学校==");
			this.S1.SelectedValue = array[1];
			this.S2.SelectedValue = array[2];
			this.S3.SelectedValue = array[3];
			if (this.modelArea.ColumnDepth > 4)
			{
				this.bllArea.BindColumnList("ColumnDepth>4 and parentId=" + array[3] + str, 5, this.ddlChildSchool, array[4], true, "==请选择附属学校==");
			}
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x0010943C File Offset: 0x0010763C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			try
			{
				int columnID = 0;
				if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
				{
					columnID = int.Parse(this.hidChildSchool.Value);
				}
				else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
				{
					columnID = int.Parse(this.hidSchoolId.Value);
				}
				this.modelArea = this.bllArea.GetModel(columnID);
				if (this.modelArea == null)
				{
					MessageBox.Show(this, "未找到当前所选学校！");
				}
				else
				{
					string termCode = "";
					string text = this.ddlTermType.SelectedItem.Text;
					DateTime beginDate = DateTime.Parse(this.txtBeginDate.Text);
					DateTime endDate = DateTime.Parse(this.txtEndDate.Text);
					bool @checked = this.chkIsCurrentTerm.Checked;
					string selectedValue = this.ddlTermType.SelectedValue;
					string selectedValue2 = this.ddl_SchoolYear.SelectedValue;
					this.model.SchoolColumnId = this.modelArea.ColumnID;
					this.model.SchoolColumnPath = this.modelArea.ColumnPath;
					this.model.TermCode = termCode;
					this.model.TermName = text;
					this.model.BeginDate = beginDate;
					this.model.EndDate = endDate;
					this.model.TypeCode = selectedValue;
					this.model.SchoolYear = selectedValue2;
					this.model.IsCurrentTerm = @checked;
					if (this._act == CodeTable.ActionType.Edit.ToString())
					{
						this.model.ID = this._id;
						if (this.bll.Exists(this.model.SchoolColumnId, this.model.SchoolYear, this.model.TypeCode, this.model.ID))
						{
							MessageBox.Show(this, "当前学校的学年学期已存在！");
						}
						else if (this.bll.Update(this.model))
						{
							MessageBox.Show(this, "保存成功！");
						}
					}
					else
					{
						this.model.ID = Guid.NewGuid();
						if (this.bll.Exists(this.model.SchoolColumnId, this.model.SchoolYear, this.model.TypeCode, this.model.ID))
						{
							MessageBox.Show(this, "当前学校的学年学期已存在！");
						}
						else if (this.bll.Add(this.model))
						{
							MessageBox.ShowAndRedirect(this, "保存成功！", "JC_TermInfos_list.aspx?MenuId=" + this._menuId);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x040019D8 RID: 6616
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040019D9 RID: 6617
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040019DA RID: 6618
		private YunEdu.Model.JC_TermInfos model = new YunEdu.Model.JC_TermInfos();

		// Token: 0x040019DB RID: 6619
		private YunEdu.BLL.JC_TermInfos bll = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x040019DC RID: 6620
		private AdminCommon ac = new AdminCommon();

		// Token: 0x040019DD RID: 6621
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x040019DE RID: 6622
		private string _menuId = string.Empty;

		// Token: 0x040019DF RID: 6623
		private Guid _id;

		// Token: 0x040019E0 RID: 6624
		protected HtmlForm form1;

		// Token: 0x040019E1 RID: 6625
		protected Panel pnlSchool;

		// Token: 0x040019E2 RID: 6626
		protected DropDownList S1;

		// Token: 0x040019E3 RID: 6627
		protected DropDownList S2;

		// Token: 0x040019E4 RID: 6628
		protected DropDownList S3;

		// Token: 0x040019E5 RID: 6629
		protected DropDownList ddlChildSchool;

		// Token: 0x040019E6 RID: 6630
		protected HiddenField hidSchoolId;

		// Token: 0x040019E7 RID: 6631
		protected HiddenField hidChildSchool;

		// Token: 0x040019E8 RID: 6632
		protected DropDownList ddl_SchoolYear;

		// Token: 0x040019E9 RID: 6633
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x040019EA RID: 6634
		protected DropDownList ddlTermType;

		// Token: 0x040019EB RID: 6635
		protected TextBox txtBeginDate;

		// Token: 0x040019EC RID: 6636
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040019ED RID: 6637
		protected TextBox txtEndDate;

		// Token: 0x040019EE RID: 6638
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040019EF RID: 6639
		protected CheckBox chkIsCurrentTerm;

		// Token: 0x040019F0 RID: 6640
		protected HiddenField HiddenField1;

		// Token: 0x040019F1 RID: 6641
		protected Button btnSubmit;
	}
}
