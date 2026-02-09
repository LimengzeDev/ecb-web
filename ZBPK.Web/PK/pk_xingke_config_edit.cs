using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Common;
using ZBPK.Model;

namespace ZBPK.Web.PK
{
	// Token: 0x02000006 RID: 6
	public class pk_xingke_config_edit : AdminCommonJC
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00005D0C File Offset: 0x00003F0C
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["id"], out this.id);
			if (!base.IsPostBack)
			{
				this.DataBind();
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00005D50 File Offset: 0x00003F50
		private new void DataBind()
		{
			this.ddlGrade.DataSource = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString());
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataValueField = "GradeCode";
			this.ddlGrade.DataBind();
			this.ddlGrade.Items.Insert(0, new ListItem("==请选择年级==", ""));
			CodeTable.BindDropDownList(this.ddlCategory, typeof(CommonEnum.Category));
			this.ddlCategory.Items.Insert(0, new ListItem("==请选择类型==", ""));
			ZBPK.Model.pk_subject_config model = this.bllSubject_config.GetModel(this.id);
			if (model != null)
			{
				ZBPK.Model.pk_xingke_config model2 = this.bllXingke_config.GetModel(model.ConfigId);
				if (model2 != null)
				{
					this.ddlGrade.SelectedValue = model2.GradeCode;
					this.ddlDays.SelectedValue = model2.Days.ToString();
				}
				this.ddlGrade.Enabled = false;
				this.lblNum.Text = model.Num.ToString();
				this.ddlCategory.SelectedValue = model.Category;
				this.txtStartTime.Text = model.StartTime.Value.ToString();
				this.txtEndTime.Text = model.EndTime.Value.ToString();
			}
			else
			{
				this.ddlGrade.SelectedValue = base.Request.QueryString["grade"];
				this.defaultNum();
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00005F3C File Offset: 0x0000413C
		private void defaultNum()
		{
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue))
			{
				YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
				if (jc_TermInfos == null)
				{
					throw new Exception("学校未设置当前学期");
				}
				this.lblNum.Text = this.bllXingke_config.GetRecordCount(string.Concat(new object[]
				{
					"TermId='",
					jc_TermInfos.ID,
					"'AND GradeCode='",
					this.ddlGrade.SelectedValue,
					"'"
				})).ToString();
			}
			else
			{
				this.lblNum.Text = "";
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000600C File Offset: 0x0000420C
		protected void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				ZBPK.Model.pk_xingke_config pk_xingke_config = new ZBPK.Model.pk_xingke_config();
				ZBPK.Model.pk_subject_config pk_subject_config = this.bllSubject_config.GetModel(this.id);
				if (pk_subject_config != null)
				{
					pk_subject_config.Category = this.ddlCategory.SelectedValue;
					pk_subject_config.StartTime = new TimeSpan?(TimeSpan.Parse(this.txtStartTime.Text));
					pk_subject_config.EndTime = new TimeSpan?(TimeSpan.Parse(this.txtEndTime.Text));
					pk_xingke_config = this.bllXingke_config.GetModel(pk_subject_config.ConfigId);
					if (pk_xingke_config != null)
					{
						pk_xingke_config.Days = new int?(int.Parse(this.ddlDays.SelectedValue));
						this.bllXingke_config.Update(pk_xingke_config);
					}
					this.bllSubject_config.Update(pk_subject_config);
				}
				else
				{
					YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
					pk_xingke_config.ColumnId = new int?(base.modelAreaUser.ColumnID);
					pk_xingke_config.ColumnPath = base.modelAreaUser.ColumnPath;
					pk_xingke_config.TermId = jc_TermInfos.ID;
					pk_xingke_config.GradeCode = this.ddlGrade.SelectedValue;
					pk_xingke_config.Days = new int?(int.Parse(this.ddlDays.SelectedValue));
					pk_xingke_config.Id = Guid.NewGuid();
					pk_subject_config = new ZBPK.Model.pk_subject_config();
					pk_subject_config.ColumnId = pk_xingke_config.ColumnId;
					pk_subject_config.ColumnPath = pk_xingke_config.ColumnPath;
					pk_subject_config.ConfigId = pk_xingke_config.Id;
					pk_subject_config.Num = new int?(this.bllXingke_config.GetRecordCount(string.Concat(new object[]
					{
						"TermId='",
						jc_TermInfos.ID,
						"'AND GradeCode='",
						this.ddlGrade.SelectedValue,
						"'"
					})));
					pk_subject_config.Category = this.ddlCategory.SelectedValue;
					pk_subject_config.StartTime = new TimeSpan?(TimeSpan.Parse(this.txtStartTime.Text));
					pk_subject_config.EndTime = new TimeSpan?(TimeSpan.Parse(this.txtEndTime.Text));
					this.bllSubject_config.Add(pk_subject_config);
					this.bllXingke_config.Add(pk_xingke_config);
				}
			}
			catch (Exception)
			{
				MessageBox.ResponseScript(this, "parent.layer.msg('保存失败!');");
			}
			MessageBox.ResponseScript(this, "parent.layer.msg('保存成功!',function(){parent.$('#ddlGrade').val('" + this.ddlGrade.SelectedValue + "');parent.$('#btnSearch').click();});");
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000062B0 File Offset: 0x000044B0
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.defaultNum();
		}

		// Token: 0x04000043 RID: 67
		private ZBPK.BLL.pk_subject_config bllSubject_config = new ZBPK.BLL.pk_subject_config();

		// Token: 0x04000044 RID: 68
		private ZBPK.BLL.pk_xingke_config bllXingke_config = new ZBPK.BLL.pk_xingke_config();

		// Token: 0x04000045 RID: 69
		private Guid id = Guid.Empty;

		// Token: 0x04000046 RID: 70
		protected HtmlForm form1;

		// Token: 0x04000047 RID: 71
		protected DropDownList ddlGrade;

		// Token: 0x04000048 RID: 72
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000049 RID: 73
		protected Label lblNum;

		// Token: 0x0400004A RID: 74
		protected DropDownList ddlCategory;

		// Token: 0x0400004B RID: 75
		protected TextBox txtStartTime;

		// Token: 0x0400004C RID: 76
		protected TextBox txtEndTime;

		// Token: 0x0400004D RID: 77
		protected CustomValidator CustomValidator1;

		// Token: 0x0400004E RID: 78
		protected DropDownList ddlDays;

		// Token: 0x0400004F RID: 79
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000050 RID: 80
		protected Button btnSave;
	}
}
