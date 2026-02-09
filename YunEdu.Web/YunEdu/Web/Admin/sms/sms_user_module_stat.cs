using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.sms
{
	// Token: 0x02000099 RID: 153
	public class sms_user_module_stat : AdminCommonJC
	{
		// Token: 0x060003B5 RID: 949 RVA: 0x00042275 File Offset: 0x00040475
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0004228C File Offset: 0x0004048C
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
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择市", "", false);
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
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
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.pnlSchool.Visible = false;
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00042740 File Offset: 0x00040940
		private void BindData()
		{
			DateTime? begin = null;
			DateTime? end = null;
			if (string.IsNullOrEmpty(this.txtBegin.Text.Trim()) && string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				begin = new DateTime?(DateTime.Parse(DateTime.Now.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59")));
				end = new DateTime?(DateTime.Parse(DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd 00:00:00")));
			}
			else
			{
				if (!string.IsNullOrEmpty(this.txtBegin.Text.Trim()))
				{
					begin = new DateTime?(DateTime.Parse(DateTime.Parse(this.txtBegin.Text.Trim()).AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59")));
				}
				if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
				{
					end = new DateTime?(DateTime.Parse(DateTime.Parse(this.txtEnd.Text.Trim()).AddDays(1.0).ToString("yyyy-MM-dd 00:00:00")));
				}
			}
			if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
			}
			else if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidChildSchool.Value));
			}
			else
			{
				this.modelArea = base.modelAreaUser;
			}
			switch (this.modelArea.ColumnDepth)
			{
			case 1:
				this.gvStat.Columns[0].Visible = true;
				this.gvStat.Columns[1].Visible = true;
				this.gvStat.Columns[2].Visible = true;
				break;
			case 2:
				this.gvStat.Columns[0].Visible = false;
				this.gvStat.Columns[1].Visible = true;
				this.gvStat.Columns[2].Visible = true;
				break;
			case 3:
			case 4:
			case 5:
				this.gvStat.Columns[0].Visible = false;
				this.gvStat.Columns[1].Visible = false;
				this.gvStat.Columns[2].Visible = true;
				break;
			}
			DataSet recordsStat = this.bll_records.GetRecordsStat(this.modelArea.ColumnPath, CodeTable.PaymentModule.Homeworks, begin, end);
			this.gvStat.DataSource = recordsStat;
			this.gvStat.DataBind();
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00042A4D File Offset: 0x00040C4D
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00042A58 File Offset: 0x00040C58
		protected void gvStat_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = e.Row.FindControl("lblProvince") as Label;
				Label label2 = e.Row.FindControl("lblCity") as Label;
				Label label3 = e.Row.FindControl("lblCountry") as Label;
				Label label4 = e.Row.FindControl("lblSchool") as Label;
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				string[] array = dataRowView["ColumnPath"].ToString().Split(new char[]
				{
					'|'
				});
				switch (array.Length)
				{
				case 1:
					this.modelArea = this.bllArea.GetModel(int.Parse(array[0]));
					label.Text = this.modelArea.AreaName;
					return;
				case 2:
					this.modelArea = this.bllArea.GetModel(int.Parse(array[0]));
					label.Text = this.modelArea.AreaName;
					this.modelArea = this.bllArea.GetModel(int.Parse(array[1]));
					label2.Text = this.modelArea.AreaName;
					return;
				case 3:
					this.modelArea = this.bllArea.GetModel(int.Parse(array[0]));
					label.Text = this.modelArea.AreaName;
					this.modelArea = this.bllArea.GetModel(int.Parse(array[1]));
					label2.Text = this.modelArea.AreaName;
					this.modelArea = this.bllArea.GetModel(int.Parse(array[2]));
					label3.Text = this.modelArea.AreaName;
					return;
				case 4:
				case 5:
					this.modelArea = this.bllArea.GetModel(int.Parse(array[0]));
					label.Text = this.modelArea.AreaName;
					this.modelArea = this.bllArea.GetModel(int.Parse(array[1]));
					label2.Text = this.modelArea.AreaName;
					this.modelArea = this.bllArea.GetModel(int.Parse(array[2]));
					label3.Text = this.modelArea.AreaName;
					if (array.Length == 4)
					{
						this.modelArea = this.bllArea.GetModel(int.Parse(array[3]));
					}
					else
					{
						this.modelArea = this.bllArea.GetModel(int.Parse(array[4]));
					}
					label4.Text = this.modelArea.AreaName;
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x04000788 RID: 1928
		private YunEdu.BLL.SMS_Records bll_records = new YunEdu.BLL.SMS_Records();

		// Token: 0x04000789 RID: 1929
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400078A RID: 1930
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400078B RID: 1931
		protected HtmlForm form1;

		// Token: 0x0400078C RID: 1932
		protected Panel pnlArea;

		// Token: 0x0400078D RID: 1933
		protected Panel pnlSchool;

		// Token: 0x0400078E RID: 1934
		protected DropDownList S1;

		// Token: 0x0400078F RID: 1935
		protected DropDownList S2;

		// Token: 0x04000790 RID: 1936
		protected DropDownList S3;

		// Token: 0x04000791 RID: 1937
		protected DropDownList ddlChildSchool;

		// Token: 0x04000792 RID: 1938
		protected TextBox txtBegin;

		// Token: 0x04000793 RID: 1939
		protected TextBox txtEnd;

		// Token: 0x04000794 RID: 1940
		protected Button btnSearch;

		// Token: 0x04000795 RID: 1941
		protected GridView gvStat;

		// Token: 0x04000796 RID: 1942
		protected HiddenField hidSchoolId;

		// Token: 0x04000797 RID: 1943
		protected HiddenField hidChildSchool;
	}
}
