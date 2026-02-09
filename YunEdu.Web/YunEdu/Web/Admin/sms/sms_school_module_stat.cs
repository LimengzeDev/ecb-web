using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.sms
{
	// Token: 0x02000093 RID: 147
	public class sms_school_module_stat : AdminCommonJC
	{
		// Token: 0x06000385 RID: 901 RVA: 0x0003E158 File Offset: 0x0003C358
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0003E170 File Offset: 0x0003C370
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
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择县区", "", false);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择学校", "", false);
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

		// Token: 0x06000387 RID: 903 RVA: 0x0003E624 File Offset: 0x0003C824
		protected override void OnInit(EventArgs e)
		{
			EnumDescription[] fieldTexts = EnumDescription.GetFieldTexts(typeof(CodeTable.PaymentModule));
			foreach (EnumDescription enumDescription in fieldTexts)
			{
				BoundField boundField = new BoundField();
				boundField.DataField = enumDescription.EnumValue.ToString();
				boundField.HeaderText = enumDescription.EnumDisplayText;
				this.gvStat.Columns.Add(boundField);
			}
			TemplateField templateField = new TemplateField();
			templateField.ShowHeader = true;
			templateField.HeaderTemplate = new sms_school_module_stat.GridViewTemplate(DataControlRowType.Header, "总计");
			sms_school_module_stat.GridViewTemplate itemTemplate = new sms_school_module_stat.GridViewTemplate(DataControlRowType.DataRow, "lblTotal", "");
			templateField.ItemTemplate = itemTemplate;
			this.gvStat.Columns.Add(templateField);
			base.OnInit(e);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0003E6E8 File Offset: 0x0003C8E8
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
			DataSet statBySchool = this.bll_records.GetStatBySchool(this.modelArea.ColumnPath, begin, end);
			this.gvStat.DataSource = statBySchool;
			this.gvStat.DataBind();
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0003E9F4 File Offset: 0x0003CBF4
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

		// Token: 0x0600038A RID: 906 RVA: 0x0003EC9C File Offset: 0x0003CE9C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0400073A RID: 1850
		private YunEdu.BLL.SMS_Records bll_records = new YunEdu.BLL.SMS_Records();

		// Token: 0x0400073B RID: 1851
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400073C RID: 1852
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400073D RID: 1853
		protected HtmlForm form1;

		// Token: 0x0400073E RID: 1854
		protected Panel pnlArea;

		// Token: 0x0400073F RID: 1855
		protected Panel pnlSchool;

		// Token: 0x04000740 RID: 1856
		protected DropDownList S1;

		// Token: 0x04000741 RID: 1857
		protected DropDownList S2;

		// Token: 0x04000742 RID: 1858
		protected DropDownList S3;

		// Token: 0x04000743 RID: 1859
		protected DropDownList ddlChildSchool;

		// Token: 0x04000744 RID: 1860
		protected TextBox txtBegin;

		// Token: 0x04000745 RID: 1861
		protected TextBox txtEnd;

		// Token: 0x04000746 RID: 1862
		protected Button btnSearch;

		// Token: 0x04000747 RID: 1863
		protected GridView gvStat;

		// Token: 0x04000748 RID: 1864
		protected HiddenField hidSchoolId;

		// Token: 0x04000749 RID: 1865
		protected HiddenField hidChildSchool;

		// Token: 0x02000094 RID: 148
		public class GridViewTemplate : ITemplate
		{
			// Token: 0x0600038C RID: 908 RVA: 0x0003ECCD File Offset: 0x0003CECD
			public GridViewTemplate(DataControlRowType type, string colname)
			{
				this.templateType = type;
				this.columnName = colname;
				this._enumDescriptions = EnumDescription.GetFieldTexts(typeof(CodeTable.PaymentModule));
			}

			// Token: 0x0600038D RID: 909 RVA: 0x0003ECF8 File Offset: 0x0003CEF8
			public GridViewTemplate(DataControlRowType type, string controlID, string colname)
			{
				this.templateType = type;
				this.controlID = controlID;
				this.columnName = colname;
				this._enumDescriptions = EnumDescription.GetFieldTexts(typeof(CodeTable.PaymentModule));
			}

			// Token: 0x0600038E RID: 910 RVA: 0x0003ED2C File Offset: 0x0003CF2C
			public void InstantiateIn(Control container)
			{
				switch (this.templateType)
				{
				case DataControlRowType.Header:
				{
					Literal literal = new Literal();
					literal.Text = "<B>" + this.columnName + "</B>";
					container.Controls.Add(literal);
					return;
				}
				case DataControlRowType.Footer:
					break;
				case DataControlRowType.DataRow:
				{
					Label label = new Label();
					label.DataBinding += this.data_DataBinding;
					container.Controls.Add(label);
					break;
				}
				default:
					return;
				}
			}

			// Token: 0x0600038F RID: 911 RVA: 0x0003EDA8 File Offset: 0x0003CFA8
			private void data_DataBinding(object sender, EventArgs e)
			{
				Label label = (Label)sender;
				GridViewRow gridViewRow = (GridViewRow)label.NamingContainer;
				DataRowView dataRowView = gridViewRow.DataItem as DataRowView;
				int num = 0;
				foreach (EnumDescription enumDescription in this._enumDescriptions)
				{
					if (dataRowView[enumDescription.EnumValue.ToString()] != null && !string.IsNullOrEmpty(dataRowView[enumDescription.EnumValue.ToString()].ToString()))
					{
						num += int.Parse(dataRowView[enumDescription.EnumValue.ToString()].ToString());
					}
				}
				label.Text = num.ToString();
			}

			// Token: 0x0400074A RID: 1866
			private EnumDescription[] _enumDescriptions;

			// Token: 0x0400074B RID: 1867
			private DataControlRowType templateType;

			// Token: 0x0400074C RID: 1868
			private string columnName;

			// Token: 0x0400074D RID: 1869
			private string controlID;
		}
	}
}
