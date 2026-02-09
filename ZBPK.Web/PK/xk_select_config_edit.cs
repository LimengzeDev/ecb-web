using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.PK
{
	// Token: 0x0200000B RID: 11
	public class xk_select_config_edit : AdminCommonJC
	{
		// Token: 0x06000043 RID: 67 RVA: 0x00008184 File Offset: 0x00006384
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["select_config_id"], out this.id);
			this.modelSelect_config = this.bllSelect_config.GetModel(this.id);
			if (this.modelSelect_config == null)
			{
				MessageBox.ResponseScript(this, "layer.msg('当前选课年级不存在！',{icon:6,time:0});");
			}
			else if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000081FC File Offset: 0x000063FC
		private void Show()
		{
			this.btnSave.Enabled = true;
			this.ckblSubjects.Enabled = true;
			this.ddlNum.Enabled = true;
			this.txtStartTime.Enabled = (this.txtEndTime.Enabled = true);
			this.aNext.Visible = false;
			YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(this.modelSelect_config.GradeId);
			if (model != null)
			{
				this.lblObjname.Text = string.Concat(new object[]
				{
					model.EnterSchoolYear,
					"级",
					model.GradeName,
					"选课分班(发布选课)"
				});
			}
			if (this.modelSelect_config.BeginTime != null)
			{
				this.txtStartTime.Text = this.modelSelect_config.BeginTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
			}
			if (this.modelSelect_config.EndTime != null)
			{
				this.txtEndTime.Text = this.modelSelect_config.EndTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
			}
			this.txtNotice.Text = this.modelSelect_config.Notice;
			this.ckblSubjects.DataSource = new ZBPK.BLL.pk_subjects().GetList("ColumnId=" + this.modelSelect_config.ColumnId + " AND SubjectName NOT IN('语文','数学','英语')  order by orderid");
			this.ckblSubjects.DataTextField = "SubjectName";
			this.ckblSubjects.DataValueField = "SubjectCode";
			this.ckblSubjects.DataBind();
			string text = "," + this.modelSelect_config.Subjects + ",";
			foreach (object obj in this.ckblSubjects.Items)
			{
				ListItem listItem = (ListItem)obj;
				if (text.Contains("," + listItem.Value + ","))
				{
					listItem.Selected = true;
				}
			}
			this.ddlNum.Items.Clear();
			int num = 0;
			while (num < this.ckblSubjects.Items.Count && num < 6)
			{
				this.ddlNum.Items.Add((num + 1).ToString());
				num++;
			}
			if (this.modelSelect_config.SelectNum != null)
			{
				this.ddlNum.SelectedValue = this.modelSelect_config.SelectNum.ToString();
				this.aNext.NavigateUrl = "/PK/xk_course_list.aspx" + base.Request.Url.Query;
				this.aNext.Visible = true;
				if (this.modelSelect_config.IsEnable)
				{
					this.btnRelease.Text = "取消发布";
					this.btnRelease.CssClass = "btn btn-warning";
					this.btnRelease.CommandName = "cancal";
					if (DateTime.Now >= this.modelSelect_config.BeginTime.Value)
					{
						this.ckblSubjects.Enabled = false;
						this.ddlNum.Enabled = false;
						this.txtStartTime.Enabled = (this.txtEndTime.Enabled = false);
						this.btnRelease.Visible = (this.btnSave.Visible = false);
						return;
					}
				}
				if (this.btnSave.CommandName == "edit")
				{
					this.btnSave.Text = "保存";
					if (this.modelSelect_config.IsEnable)
					{
						this.ckblSubjects.Enabled = false;
						this.ddlNum.Enabled = false;
						this.txtStartTime.Enabled = (this.txtEndTime.Enabled = false);
						this.btnSave.Enabled = false;
					}
					this.btnRelease.Visible = true;
				}
				else
				{
					this.ckblSubjects.Enabled = false;
					this.ddlNum.Enabled = false;
					this.txtStartTime.Enabled = (this.txtEndTime.Enabled = false);
					this.btnSave.Text = "编辑";
					this.btnRelease.Visible = false;
				}
			}
			else
			{
				this.ddlNum.SelectedValue = "3";
				this.btnSave.CommandName = "edit";
				this.btnSave.Text = "保存";
				this.btnRelease.Visible = true;
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00008760 File Offset: 0x00006960
		private void Save(bool _isEnable = false)
		{
			if (string.IsNullOrEmpty(this.ckblSubjects.SelectedValue))
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择学生选课！');");
			}
			else if (string.IsNullOrEmpty(this.ddlNum.SelectedValue))
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择学生选课数！');");
			}
			else if (string.IsNullOrEmpty(this.txtStartTime.Text.Trim()))
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择选课开始时间！');");
			}
			else if (string.IsNullOrEmpty(this.txtEndTime.Text.Trim()))
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择选课截取时间！');");
			}
			else if (!PageValidate.IsDateTime(this.txtStartTime.Text))
			{
				MessageBox.ResponseScript(this, "layer.msg('选课开始时间 格式不正确！');");
			}
			else if (!PageValidate.IsDateTime(this.txtEndTime.Text))
			{
				MessageBox.ResponseScript(this, "layer.msg('选课截取时间 格式不正确！');");
			}
			else if (DateTime.Parse(this.txtStartTime.Text) > DateTime.Parse(this.txtEndTime.Text))
			{
				MessageBox.ResponseScript(this, "layer.msg('选课截止时间必须大于选课开始时间！');");
			}
			else if (string.IsNullOrEmpty(this.txtNotice.Text.Trim()))
			{
				MessageBox.ResponseScript(this, "layer.msg('请设置通告！');");
			}
			else
			{
				string text = "";
				foreach (object obj in this.ckblSubjects.Items)
				{
					ListItem listItem = (ListItem)obj;
					if (listItem.Selected)
					{
						text = text + listItem.Value + ",";
					}
				}
				if (text.Length > 0)
				{
					text = text.Remove(text.Length - 1);
				}
				this.modelSelect_config.SelectNum = new int?(int.Parse(this.ddlNum.SelectedValue.ToString()));
				this.modelSelect_config.Notice = this.txtNotice.Text;
				this.modelSelect_config.BeginTime = new DateTime?(DateTime.Parse(this.txtStartTime.Text));
				this.modelSelect_config.EndTime = new DateTime?(DateTime.Parse(this.txtEndTime.Text));
				this.modelSelect_config.IsEnable = _isEnable;
				this.modelSelect_config.Subjects = text;
				this.bllSelect_config.Update(this.modelSelect_config);
				if (_isEnable)
				{
					MessageBox.ResponseScript(this, "layer.msg('保存发布成功!');");
				}
				else
				{
					MessageBox.ResponseScript(this, "layer.msg('保存成功!');");
				}
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00008A44 File Offset: 0x00006C44
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (this.btnSave.CommandName == "edit")
			{
				this.Save(false);
				this.btnSave.CommandName = "";
			}
			else
			{
				this.btnSave.CommandName = "edit";
			}
			this.Show();
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00008AA8 File Offset: 0x00006CA8
		protected void btnReleas_Click(object sender, EventArgs e)
		{
			if (this.btnRelease.CommandName == "cancal")
			{
				this.btnRelease.CommandName = "";
				this.btnRelease.Text = "保存并发布";
				this.btnRelease.CssClass = "btn btn-success";
				this.modelSelect_config.IsEnable = false;
				this.bllSelect_config.Update(this.modelSelect_config);
				MessageBox.ResponseScript(this, "layer.msg('取消发布成功!',{time:1200},function(){location.href=\"/pk/xk_select_list.aspx?MenuId=" + base.Request.QueryString["MenuId"] + "\";});");
			}
			else
			{
				this.Save(true);
			}
			this.btnSave.CommandName = "";
			this.Show();
		}

		// Token: 0x040000AA RID: 170
		public ZBPK.Model.xk_select_config modelSelect_config = new ZBPK.Model.xk_select_config();

		// Token: 0x040000AB RID: 171
		private ZBPK.BLL.xk_select_config bllSelect_config = new ZBPK.BLL.xk_select_config();

		// Token: 0x040000AC RID: 172
		private Guid id = Guid.Empty;

		// Token: 0x040000AD RID: 173
		protected HtmlForm form1;

		// Token: 0x040000AE RID: 174
		protected HyperLink aNext;

		// Token: 0x040000AF RID: 175
		protected Label lblObjname;

		// Token: 0x040000B0 RID: 176
		protected CheckBoxList ckblSubjects;

		// Token: 0x040000B1 RID: 177
		protected DropDownList ddlNum;

		// Token: 0x040000B2 RID: 178
		protected TextBox txtStartTime;

		// Token: 0x040000B3 RID: 179
		protected TextBox txtEndTime;

		// Token: 0x040000B4 RID: 180
		protected TextBox txtNotice;

		// Token: 0x040000B5 RID: 181
		protected Button btnSave;

		// Token: 0x040000B6 RID: 182
		protected Button btnRelease;
	}
}
