using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000096 RID: 150
	public class Office_Topic_New_cu : AdminCommonJC
	{
		// Token: 0x0600032B RID: 811 RVA: 0x0003F434 File Offset: 0x0003D634
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack)
			{
				this.hdUserName.Value = base.UserName;
				this.DefaultDataBound();
				if (text != null && text != "")
				{
					this.ShowInfo(text);
				}
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0003F490 File Offset: 0x0003D690
		private void ShowInfo(string id)
		{
			OA.Model.OA_Topic_New model = this.bllTopic_New.GetModel(Convert.ToInt32(id));
			this.txtTopicNumber.Value = model.Topic_Number;
			this.txtTopicName.Value = model.Name;
			this.ddl_Topic_Type.SelectedIndex = this.ddl_Topic_Type.Items.IndexOf(this.ddl_Topic_Type.Items.FindByValue(model.Topic_Type.ToString()));
			this.ddl_Topic_Level.SelectedIndex = this.ddl_Topic_Level.Items.IndexOf(this.ddl_Topic_Level.Items.FindByValue(model.Topic_Level.ToString()));
			this.txtYear.Value = model.End_Year.ToString();
			this.txtOrder.Value = model.OrderID.ToString();
			this.txtRole.SelectedIndex = this.txtRole.Items.IndexOf(new ListItem(model.Role));
			this.txtChk.Checked = model.Is_H;
			this.txtSubject.SelectedIndex = this.txtSubject.Items.IndexOf(new ListItem(model.Subject_Name));
			this.txtFee.Value = model.Fee.ToString();
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0003F5F4 File Offset: 0x0003D7F4
		private void DefaultDataBound()
		{
			string strWhere = "AreaPath Like '" + base.modelAreaUser.ColumnPath + "%'";
			this.ddl_Topic_Type.DataSource = this.bllTopic_Type.GetList(strWhere);
			this.ddl_Topic_Type.DataValueField = "ID";
			this.ddl_Topic_Type.DataTextField = "Name";
			this.ddl_Topic_Type.DataBind();
			this.ddl_Topic_Type.SelectedIndex = 0;
			this.ddl_Topic_Level.DataSource = this.bllTopic_Level.GetList(strWhere);
			this.ddl_Topic_Level.DataValueField = "ID";
			this.ddl_Topic_Level.DataTextField = "Name";
			this.ddl_Topic_Level.DataBind();
			this.ddl_Topic_Level.SelectedIndex = 0;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0003F6B8 File Offset: 0x0003D8B8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!string.IsNullOrWhiteSpace(text))
			{
				OA.Model.OA_Topic_New model = this.bllTopic_New.GetModel(int.Parse(text));
				model.Topic_Number = this.txtTopicNumber.Value;
				model.Name = this.txtTopicName.Value;
				model.Topic_Type = Convert.ToInt32(this.ddl_Topic_Type.SelectedValue);
				model.Topic_Level = new int?(Convert.ToInt32(this.ddl_Topic_Level.SelectedValue));
				model.Author = new Guid(base.UserId);
				model.End_Year = Convert.ToInt32(this.txtYear.Value);
				model.Fee = Convert.ToDecimal(this.txtFee.Value);
				model.Is_H = this.txtChk.Checked;
				model.OrderID = Convert.ToInt32(this.txtOrder.Value);
				model.Role = this.txtRole.Value;
				model.Subject_Name = this.txtSubject.Value;
				this.bllTopic_New.Update(model);
				MessageBox.ShowAndRedirect(this, "修改成功", "Office_Topic_New.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			if (!string.IsNullOrWhiteSpace(this.txtTopicName.Value))
			{
				if (string.IsNullOrWhiteSpace(this.txtTopicNumber.Value))
				{
					MessageBox.Show(this, "课题编号不能为空");
				}
				if (string.IsNullOrWhiteSpace(this.txtYear.Value))
				{
					MessageBox.Show(this, "结项年份不能为空");
				}
				if (string.IsNullOrWhiteSpace(this.txtOrder.Value))
				{
					MessageBox.Show(this, "排名不能为空");
				}
				if (string.IsNullOrWhiteSpace(this.txtYear.Value))
				{
					MessageBox.Show(this, "结项年份不能为空");
				}
				if (string.IsNullOrWhiteSpace(this.txtFee.Value))
				{
					MessageBox.Show(this, "经费不能为空");
				}
				string fileUrl = "";
				foreach (string text2 in this.file_path.Value.Split(new char[]
				{
					','
				}))
				{
					if (!string.IsNullOrWhiteSpace(text2))
					{
						fileUrl = IO.UploadMoveFile(base.Server.MapPath("/"), text2, "/userfiles/" + base.UserName + "/files/keti/", base.UserName, "");
					}
				}
				this.modelTopic_New = new OA.Model.OA_Topic_New();
				this.modelTopic_New.Name = this.txtTopicName.Value;
				this.modelTopic_New.Topic_Number = this.txtTopicNumber.Value;
				this.modelTopic_New.Topic_Type = Convert.ToInt32(this.ddl_Topic_Type.SelectedValue);
				this.modelTopic_New.Topic_Level = new int?(Convert.ToInt32(this.ddl_Topic_Level.SelectedValue));
				this.modelTopic_New.Author = new Guid(base.UserId);
				this.modelTopic_New.AddTime = new DateTime?(DateTime.Now);
				this.modelTopic_New.End_Year = Convert.ToInt32(this.txtYear.Value);
				this.modelTopic_New.Fee = Convert.ToDecimal(this.txtFee.Value);
				this.modelTopic_New.Is_H = this.txtChk.Checked;
				this.modelTopic_New.OrderID = Convert.ToInt32(this.txtOrder.Value);
				this.modelTopic_New.Role = this.txtRole.Value;
				this.modelTopic_New.Subject_Name = this.txtSubject.Value;
				this.modelTopic_New.CheckState = "待审核";
				this.modelTopic_New.FileUrl = fileUrl;
				this.modelTopic_New.AreaId = new int?(base.modelAreaUser.ColumnID);
				this.modelTopic_New.AreaPath = base.modelAreaUser.ColumnPath;
				this.bllTopic_New.Add(this.modelTopic_New);
				MessageBox.ShowAndRedirect(this, "添加成功", "Office_Topic_New.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			MessageBox.Show(this, "课题名称不能为空");
		}

		// Token: 0x04000784 RID: 1924
		private OA.BLL.OA_Topic_New bllTopic_New = new OA.BLL.OA_Topic_New();

		// Token: 0x04000785 RID: 1925
		private OA.Model.OA_Topic_New modelTopic_New = new OA.Model.OA_Topic_New();

		// Token: 0x04000786 RID: 1926
		private OA.BLL.OA_Topic_Type bllTopic_Type = new OA.BLL.OA_Topic_Type();

		// Token: 0x04000787 RID: 1927
		private OA.Model.OA_Topic_Type modelTopic_Type = new OA.Model.OA_Topic_Type();

		// Token: 0x04000788 RID: 1928
		private OA.BLL.OA_Topic_Level bllTopic_Level = new OA.BLL.OA_Topic_Level();

		// Token: 0x04000789 RID: 1929
		private OA.Model.OA_Topic_Level modelTopic_Level = new OA.Model.OA_Topic_Level();

		// Token: 0x0400078A RID: 1930
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x0400078B RID: 1931
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x0400078C RID: 1932
		protected HtmlForm form1;

		// Token: 0x0400078D RID: 1933
		protected HiddenField hdUserName;

		// Token: 0x0400078E RID: 1934
		protected HtmlInputText txtTopicNumber;

		// Token: 0x0400078F RID: 1935
		protected HtmlInputText txtTopicName;

		// Token: 0x04000790 RID: 1936
		protected DropDownList ddl_Topic_Type;

		// Token: 0x04000791 RID: 1937
		protected DropDownList ddl_Topic_Level;

		// Token: 0x04000792 RID: 1938
		protected HtmlInputText txtYear;

		// Token: 0x04000793 RID: 1939
		protected HtmlInputText txtOrder;

		// Token: 0x04000794 RID: 1940
		protected HtmlSelect txtRole;

		// Token: 0x04000795 RID: 1941
		protected HtmlInputCheckBox txtChk;

		// Token: 0x04000796 RID: 1942
		protected HtmlSelect txtSubject;

		// Token: 0x04000797 RID: 1943
		protected HtmlInputText txtFee;

		// Token: 0x04000798 RID: 1944
		protected HtmlInputHidden file_path;

		// Token: 0x04000799 RID: 1945
		protected Button btnSubmit;
	}
}
