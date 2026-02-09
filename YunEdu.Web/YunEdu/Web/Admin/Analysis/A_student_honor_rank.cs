using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x020000C8 RID: 200
	public class A_student_honor_rank : AdminCommonJC
	{
		// Token: 0x06000577 RID: 1399 RVA: 0x00075B03 File Offset: 0x00073D03
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (!this.Page.IsPostBack)
			{
				this.BindGridview(this.GetStrWhere());
			}
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00075B24 File Offset: 0x00073D24
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				this.modelAreaSelect = base.modelAreaUser;
			}
			else if (string.IsNullOrEmpty(this.hdSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
				if (this.modelAreaSelect == null)
				{
					return;
				}
				columnPath = this.modelAreaSelect.ColumnPath;
			}
			this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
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
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hdSchoolId.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hdSchoolId.Value;
						return;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				break;
			default:
				return;
			}
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00075FD0 File Offset: 0x000741D0
		private void BindGridview(string strWhere)
		{
			string text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "获奖等级统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
			base.Server.MapPath(text);
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("项目");
			string text2;
			if (this.modelAreaSelect.ChildNum == 0)
			{
				text2 = "columnId=" + this.modelAreaSelect.ColumnID.ToString();
			}
			else
			{
				text2 = "IsSub=0 and ParentId=" + this.modelAreaSelect.ColumnID.ToString();
			}
			dataTable.Columns.Add("特等");
			dataTable.Columns.Add("一等");
			dataTable.Columns.Add("二等");
			dataTable.Columns.Add("三等");
			dataTable.Columns.Add("四等");
			dataTable.Columns.Add("未评等级");
			dataTable.Columns.Add("小计");
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			foreach (object obj in this.bllArea.GetList(text2).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2[0] = dataRow["areaname"].ToString();
				int count = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"RankCode=1 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["特等"] = count;
				num2 += count;
				int count2 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"RankCode=2 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["一等"] = count2;
				num3 += count2;
				int count3 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"RankCode=3 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["二等"] = count3;
				num4 += count3;
				int count4 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"RankCode=4 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["三等"] = count4;
				num5 += count4;
				int count5 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"RankCode=5 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["四等"] = count5;
				num6 += count5;
				int count6 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"RankCode=6 and  (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["未评等级"] = count6;
				num7 += count6;
				dataRow2["小计"] = count + count2 + count3 + count4 + count5 + count6;
				dataTable.Rows.Add(dataRow2);
			}
			DataRow dataRow3 = dataTable.NewRow();
			num += num2 + num3 + num4 + num5 + num6 + num7;
			dataRow3[0] = "合计";
			dataRow3["特等"] = num2;
			dataRow3["一等"] = num3;
			dataRow3["二等"] = num4;
			dataRow3["三等"] = num5;
			dataRow3["四等"] = num6;
			dataRow3["未评等级"] = num7;
			dataRow3["小计"] = num;
			dataTable.Rows.Add(dataRow3);
			this.GridView1.DataSource = dataTable;
			this.GridView1.DataBind();
			if (this.chxIsGraphic.Checked)
			{
				if (dataTable.Columns.IndexOf("小计") > 0)
				{
					dataTable.Columns.Remove("小计");
				}
				if (dataTable.Rows[dataTable.Rows.Count - 1]["项目"].ToString() == "合计")
				{
					dataTable.Rows.RemoveAt(dataTable.Rows.Count - 1);
				}
				this.container.Visible = true;
				this.GridView1.Style["display"] = "none";
			}
			else
			{
				this.GridView1.Style["display"] = "table";
				this.container.Visible = false;
			}
			this.GridView1.DataSource = dataTable;
			this.GridView1.DataBind();
			if (dataTable.Rows.Count > 0)
			{
				if (!strWhere.Equals("") && this.modelAreaSelect.ColumnID != base.modelAreaUser.ColumnID)
				{
					text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "获奖等级统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				}
				dataTable = dataTable.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.hlDownload.Text = "获奖等级统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00076774 File Offset: 0x00074974
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00076782 File Offset: 0x00074982
		private string GetStrWhere()
		{
			return this.strWhere;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0007678A File Offset: 0x0007498A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x04000AEB RID: 2795
		private YunEdu.Model.BM_Areas modelAreaSelect;

		// Token: 0x04000AEC RID: 2796
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000AED RID: 2797
		private string strWhere = "";

		// Token: 0x04000AEE RID: 2798
		protected HtmlForm form1;

		// Token: 0x04000AEF RID: 2799
		protected Panel pnlTips;

		// Token: 0x04000AF0 RID: 2800
		protected DropDownList S1;

		// Token: 0x04000AF1 RID: 2801
		protected DropDownList S2;

		// Token: 0x04000AF2 RID: 2802
		protected DropDownList S3;

		// Token: 0x04000AF3 RID: 2803
		protected DropDownList ddlChildSchool;

		// Token: 0x04000AF4 RID: 2804
		protected CheckBox chxIsGraphic;

		// Token: 0x04000AF5 RID: 2805
		protected Button btnSearch;

		// Token: 0x04000AF6 RID: 2806
		protected HiddenField hdSchoolId;

		// Token: 0x04000AF7 RID: 2807
		protected GridView GridView1;

		// Token: 0x04000AF8 RID: 2808
		protected HtmlGenericControl container;

		// Token: 0x04000AF9 RID: 2809
		protected HyperLink hlDownload;

		// Token: 0x04000AFA RID: 2810
		protected Label lblMessage;
	}
}
