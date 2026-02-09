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
	// Token: 0x0200011F RID: 287
	public class A_teacher_honor_rank : AdminCommonJC
	{
		// Token: 0x060007A2 RID: 1954 RVA: 0x000A70B8 File Offset: 0x000A52B8
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (!this.Page.IsPostBack)
			{
				if (base.Request.QueryString["columnId"] != null)
				{
					YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
					bm_Areas = this.bllArea.GetModel(int.Parse(base.Request.QueryString["columnId"].ToString()));
					if (bm_Areas != null)
					{
						if (bm_Areas.ColumnDepth >= 4)
						{
							this.S3.SelectedValue = base.Request.QueryString["columnId"].ToString();
						}
						else if (bm_Areas.ColumnDepth == 3)
						{
							this.S2.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.S1.SelectedValue = bm_Areas.ParentID.ToString();
							this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + this.S2.SelectedValue + " and IsDelete=0 ", 2, this.S3, "", true, "请选择学校");
						}
						else
						{
							this.S1.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + this.S1.SelectedValue + " and IsDelete=0 ", 2, this.S2, "", true, "请选择县区");
						}
						this.hdSchoolId.Value = bm_Areas.ColumnID.ToString();
					}
				}
				this.BindGridview(this.GetStrWhere());
			}
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x000A7268 File Offset: 0x000A5468
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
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

		// Token: 0x060007A4 RID: 1956 RVA: 0x000A7708 File Offset: 0x000A5908
		private void BindGridview(string strWhere)
		{
			string text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "获奖等级统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
			base.Server.MapPath(text);
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("项目");
			string text2 = "issub=0 and columnId=" + this.modelAreaSelect.ColumnID.ToString();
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
			foreach (object obj in this.bllArea.GetList(text2).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2[0] = dataRow["areaname"].ToString();
				int count = GetRecordByPageOrder.GetCount("JC_TeacherHonors", string.Concat(new string[]
				{
					"RankCode=1 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["特等"] = count;
				num += count;
				int count2 = GetRecordByPageOrder.GetCount("JC_TeacherHonors", string.Concat(new string[]
				{
					"RankCode=2 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["一等"] = count2;
				num2 += count2;
				int count3 = GetRecordByPageOrder.GetCount("JC_TeacherHonors", string.Concat(new string[]
				{
					"RankCode=3 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["二等"] = count3;
				num3 += count3;
				int count4 = GetRecordByPageOrder.GetCount("JC_TeacherHonors", string.Concat(new string[]
				{
					"RankCode=4 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["三等"] = count4;
				num4 += count4;
				int count5 = GetRecordByPageOrder.GetCount("JC_TeacherHonors", string.Concat(new string[]
				{
					"RankCode=5 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["四等"] = count5;
				num5 += count5;
				int count6 = GetRecordByPageOrder.GetCount("JC_TeacherHonors", string.Concat(new string[]
				{
					"RankCode=6 and  (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["未评等级"] = count6;
				num6 += count6;
				dataRow2["小计"] = count + count2 + count3 + count4 + count5 + count6;
				dataTable.Rows.Add(dataRow2);
			}
			DataRow dataRow3 = dataTable.NewRow();
			this.AllSum += num + num2 + num3 + num4 + num5 + num6;
			dataRow3[0] = "合计";
			dataRow3["特等"] = num;
			dataRow3["一等"] = num2;
			dataRow3["二等"] = num3;
			dataRow3["三等"] = num4;
			dataRow3["四等"] = num5;
			dataRow3["未评等级"] = num6;
			dataRow3["小计"] = this.AllSum;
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
					text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "获奖等级统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				}
				dataTable = dataTable.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.hlDownload.Text = "获奖等级统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x000A7E70 File Offset: 0x000A6070
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x000A7E7E File Offset: 0x000A607E
		private string GetStrWhere()
		{
			return this.strWhere;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x000A7E86 File Offset: 0x000A6086
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x04000E69 RID: 3689
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x04000E6A RID: 3690
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04000E6B RID: 3691
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000E6C RID: 3692
		private string strWhere = "";

		// Token: 0x04000E6D RID: 3693
		public int AllSum;

		// Token: 0x04000E6E RID: 3694
		protected HtmlForm form1;

		// Token: 0x04000E6F RID: 3695
		protected DropDownList S1;

		// Token: 0x04000E70 RID: 3696
		protected DropDownList S2;

		// Token: 0x04000E71 RID: 3697
		protected DropDownList S3;

		// Token: 0x04000E72 RID: 3698
		protected DropDownList ddlChildSchool;

		// Token: 0x04000E73 RID: 3699
		protected CheckBox chxIsGraphic;

		// Token: 0x04000E74 RID: 3700
		protected Button btnSearch;

		// Token: 0x04000E75 RID: 3701
		protected HiddenField hdSchoolId;

		// Token: 0x04000E76 RID: 3702
		protected GridView GridView1;

		// Token: 0x04000E77 RID: 3703
		protected HtmlGenericControl container;

		// Token: 0x04000E78 RID: 3704
		protected HyperLink hlDownload;

		// Token: 0x04000E79 RID: 3705
		protected Label lblMessage;
	}
}
