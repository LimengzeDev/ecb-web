using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WPSL.Web.wpsl
{
	// Token: 0x0200002B RID: 43
	public class wpsl_apply_edit : AdminCommonJC
	{
		// Token: 0x0600013F RID: 319 RVA: 0x0001B370 File Offset: 0x00019570
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ApplyNo"]))
			{
				this.ApplyNo = base.Request.QueryString["ApplyNo"];
			}
			if (!base.IsPostBack)
			{
				this.Bindddl();
				if (!string.IsNullOrEmpty(this.ApplyNo))
				{
					this.ShowEditInfo();
				}
				else
				{
					this.lblApplyNoTitle.Visible = false;
					this.ShowAddInfo();
				}
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0001B3FC File Offset: 0x000195FC
		private void Bindddl()
		{
			DataTable dataTable = this.bllApply.GetList("DeptName,b.ID", "dbo.JC_TeacherDept a left join dbo.JC_Department b on a.DeptId=b.ID", "TeacherNo='" + base.UserName + "'").Tables[0];
			GetRecordByPageOrder.BindCheckBoxList(this.cbDept, dataTable, "", "DeptName", "ID", "请选择", "");
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in this.cbDept.Items)
				{
					ListItem listItem = (ListItem)obj;
					listItem.Attributes.Add("alt", listItem.Value);
				}
				this.cbDept.Items[0].Selected = true;
			}
			else
			{
				this.cbDept.Items.Add("请添加部门！");
				this.cbDept.Items[0].Enabled = false;
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0001B538 File Offset: 0x00019738
		private void ShowAddInfo()
		{
			this.lblName.Text = new aspnet_Users().GetCName(new Guid(base.UserId));
			this.txtTitle.Text = this.getTitle();
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0001B570 File Offset: 0x00019770
		private void ShowEditInfo()
		{
			WPSL.Model.wpsl_apply model = this.bllApply.GetModel(this.ApplyNo);
			if (model != null)
			{
				this.lblName.Text = new aspnet_Users().GetCName(model.Applier);
				this.lblApplyNo.Text = model.ApplyNo;
				this.txtTitle.Text = StringHelper.ToHtml(model.Title);
				this.txtReason.Text = StringHelper.ToHtml(model.Reason);
				this.cbDept.SelectedValue = model.DeptId.ToString();
				StringBuilder stringBuilder = new StringBuilder();
				DataSet list = this.bllApply_goods.GetList(model.ColumnId.Value, model.ApplyNo);
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Append("[");
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append(string.Concat(new object[]
						{
							"{\"SerialNo\":\"",
							dataRow["SerialNo"],
							"\",\"GoodName\":\"",
							dataRow["Name"],
							"\",\"GoodUnit\":\"",
							dataRow["Unit"],
							"\",\"GoodNum\":",
							dataRow["Num"],
							"}"
						}));
						stringBuilder.Append(",");
					}
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
					stringBuilder.Append("]");
					this.hidGoodList.Value = stringBuilder.ToString();
				}
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0001B7B4 File Offset: 0x000199B4
		private string getTitle()
		{
			string str = DateTime.Now.ToString("yyyy年MM月dd日的申领单");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(new aspnet_Users().GetCName(new Guid(base.UserId)) + str);
			return stringBuilder.ToString();
		}

		// Token: 0x040001C2 RID: 450
		private WPSL.Model.wpsl_apply modelApply = new WPSL.Model.wpsl_apply();

		// Token: 0x040001C3 RID: 451
		private WPSL.BLL.wpsl_apply bllApply = new WPSL.BLL.wpsl_apply();

		// Token: 0x040001C4 RID: 452
		private WPSL.Model.wpsl_apply_goods modelApply_goods = new WPSL.Model.wpsl_apply_goods();

		// Token: 0x040001C5 RID: 453
		private WPSL.BLL.wpsl_apply_goods bllApply_goods = new WPSL.BLL.wpsl_apply_goods();

		// Token: 0x040001C6 RID: 454
		protected string ApplyNo = string.Empty;

		// Token: 0x040001C7 RID: 455
		protected HtmlForm form1;

		// Token: 0x040001C8 RID: 456
		protected Label lblName;

		// Token: 0x040001C9 RID: 457
		protected Label lblApplyNoTitle;

		// Token: 0x040001CA RID: 458
		protected Label lblApplyNo;

		// Token: 0x040001CB RID: 459
		protected HiddenField hidGoodList;

		// Token: 0x040001CC RID: 460
		protected CheckBoxList cbDept;

		// Token: 0x040001CD RID: 461
		protected TextBox txtTitle;

		// Token: 0x040001CE RID: 462
		protected TextBox txtReason;

		// Token: 0x040001CF RID: 463
		protected TextBox txtGoodName;

		// Token: 0x040001D0 RID: 464
		protected HiddenField hidIndex;

		// Token: 0x040001D1 RID: 465
		protected HiddenField hidGoodId;

		// Token: 0x040001D2 RID: 466
		protected HiddenField hidGoodUnit;

		// Token: 0x040001D3 RID: 467
		protected TextBox txtNum;
	}
}
