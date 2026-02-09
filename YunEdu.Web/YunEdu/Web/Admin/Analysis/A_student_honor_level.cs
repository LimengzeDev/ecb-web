using System;
using System.Configuration;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x020000C7 RID: 199
	public class A_student_honor_level : AdminCommonJC
	{
		// Token: 0x0600056E RID: 1390 RVA: 0x000742BC File Offset: 0x000724BC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (ConfigurationManager.AppSettings["OpenWebFileServer"].ToString().Equals("1"))
			{
				this._openWebFileServerUrl = ConfigurationManager.AppSettings["OpenWebFileServerUrl"].ToString();
			}
			this.GetArea();
			if (!this.Page.IsPostBack)
			{
				this.BindGridview(this.GetStrWhere());
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00074324 File Offset: 0x00072524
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

		// Token: 0x06000570 RID: 1392 RVA: 0x000747D0 File Offset: 0x000729D0
		private void BindGridview(string strWhere)
		{
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "获奖级别统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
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
			dataTable.Columns.Add("国家级");
			dataTable.Columns.Add("省、部委级");
			dataTable.Columns.Add("教育部");
			dataTable.Columns.Add("中央其他部委");
			dataTable.Columns.Add("省（自治区、直辖市）级");
			dataTable.Columns.Add("省部门级、地（市、州）级");
			dataTable.Columns.Add("省级教育行政部门");
			dataTable.Columns.Add("省级其他部门");
			dataTable.Columns.Add("地（市、州）级");
			dataTable.Columns.Add("地（市、州）部门级、县（区、旗）级");
			dataTable.Columns.Add("地级教育行政部门");
			dataTable.Columns.Add("地级其他部门");
			dataTable.Columns.Add("县级");
			dataTable.Columns.Add("县部门级、乡（镇）级");
			dataTable.Columns.Add("县级教育行政部门");
			dataTable.Columns.Add("县级其他部门");
			dataTable.Columns.Add("乡（镇）级");
			dataTable.Columns.Add("学校级");
			dataTable.Columns.Add("国际");
			dataTable.Columns.Add("其他");
			dataTable.Columns.Add("小计");
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			int num12 = 0;
			int num13 = 0;
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			int num18 = 0;
			int num19 = 0;
			int num20 = 0;
			int num21 = 0;
			foreach (object obj in this.bllArea.GetList(text2).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2[0] = dataRow["areaname"].ToString();
				int count = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=10 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["国家级"] = count;
				num2 += count;
				int count2 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=20 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["省、部委级"] = count2;
				num3 += count2;
				int count3 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=21 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["教育部"] = count3;
				num4 += count3;
				int count4 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=22 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["中央其他部委"] = count4;
				num5 += count4;
				int count5 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=23 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["省（自治区、直辖市）级"] = count5;
				num6 += count5;
				int count6 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=30 and  (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["省部门级、地（市、州）级"] = count6;
				num7 += count6;
				int count7 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=31 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["省级教育行政部门"] = count7;
				num8 += count7;
				int count8 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=32 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["省级其他部门"] = count8;
				num9 += count8;
				int count9 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=33 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["地（市、州）级"] = count9;
				num10 += count9;
				int count10 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=40 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["地（市、州）部门级、县（区、旗）级"] = count10;
				num11 += count10;
				int count11 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=41 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["地级教育行政部门"] = count11;
				num12 += count11;
				int count12 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=42 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["地级其他部门"] = count12;
				num13 += count12;
				int count13 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=43 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["县级"] = count13;
				num14 += count13;
				int count14 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=44 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["县部门级、乡（镇）级"] = count14;
				num15 += count14;
				int count15 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=51 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["县级教育行政部门"] = count15;
				num16 += count15;
				int count16 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=52 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["县级其他部门"] = count16;
				num17 += count16;
				int count17 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=53 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["乡（镇）级"] = count17;
				num18 += count17;
				int count18 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=60 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["学校级"] = count18;
				num19 += count18;
				int count19 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=70 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["国际"] = count19;
				num20 += count19;
				int count20 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=99 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["其他"] = count20;
				num21 += count20;
				dataRow2["小计"] = count + count2 + count3 + count4 + count5 + count6 + count7 + count8 + count9 + count10 + count11 + count12 + count13 + count14 + count15 + count16 + count17 + count18 + count19 + count20;
				dataTable.Rows.Add(dataRow2);
			}
			DataRow dataRow3 = dataTable.NewRow();
			num += num2 + num3 + num4 + num5 + num6 + num7 + num8 + num9 + num10 + num11 + num12 + num13 + num14 + num15 + num16 + num17 + num18 + num19 + num20 + num21;
			dataRow3[0] = "合计";
			dataRow3["国家级"] = num2;
			dataRow3["省、部委级"] = num3;
			dataRow3["教育部"] = num4;
			dataRow3["中央其他部委"] = num5;
			dataRow3["省（自治区、直辖市）级"] = num6;
			dataRow3["省部门级、地（市、州）级"] = num7;
			dataRow3["省级教育行政部门"] = num8;
			dataRow3["省级其他部门"] = num9;
			dataRow3["地（市、州）级"] = num10;
			dataRow3["地（市、州）部门级、县（区、旗）级"] = num11;
			dataRow3["地级教育行政部门"] = num12;
			dataRow3["地级其他部门"] = num13;
			dataRow3["县级"] = num14;
			dataRow3["县部门级、乡（镇）级"] = num15;
			dataRow3["县级教育行政部门"] = num16;
			dataRow3["县级其他部门"] = num17;
			dataRow3["乡（镇）级"] = num18;
			dataRow3["学校级"] = num19;
			dataRow3["国际"] = num20;
			dataRow3["其他"] = num21;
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
					text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "获奖级别统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				}
				dataTable = dataTable.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.hlDownload.Text = "获奖级别统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00075914 File Offset: 0x00073B14
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00075922 File Offset: 0x00073B22
		private string GetStrWhere()
		{
			return this.strWhere;
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0007592A File Offset: 0x00073B2A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00075938 File Offset: 0x00073B38
		private string GetUserRole()
		{
			string result = "";
			if (base.User.IsInRole("Visitors"))
			{
				result = "Visitors";
			}
			if (base.User.IsInRole("Teacher"))
			{
				result = "Teacher";
			}
			if (base.User.IsInRole("SchoolAdmin"))
			{
				result = "SchoolAdmin";
			}
			if (base.User.IsInRole("CountyAdmin"))
			{
				result = "CountyAdmin";
			}
			if (base.User.IsInRole("CityAdmin"))
			{
				result = "CityAdmin";
			}
			if (base.User.IsInRole("ProvinceAdmin"))
			{
				result = "ProvinceAdmin";
			}
			if (base.User.IsInRole("Administrator"))
			{
				result = "Administrator";
			}
			return result;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000759F4 File Offset: 0x00073BF4
		public bool CheckLabelDisplay(string role, string depth)
		{
			if (role.Equals("SchoolAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return false;
					}
					if (depth == "3")
					{
						return false;
					}
				}
				return false;
			}
			if (role.Equals("CountyAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return false;
					}
					if (depth == "3")
					{
						return true;
					}
				}
				return false;
			}
			if (role.Equals("CityAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return true;
					}
					if (depth == "3")
					{
						return true;
					}
				}
				return false;
			}
			return !role.Equals("Teacher");
		}

		// Token: 0x04000ADA RID: 2778
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000ADB RID: 2779
		private YunEdu.Model.BM_Areas modelAreaSelect;

		// Token: 0x04000ADC RID: 2780
		private string _openWebFileServerUrl = "";

		// Token: 0x04000ADD RID: 2781
		private string strWhere = "";

		// Token: 0x04000ADE RID: 2782
		protected HtmlForm form1;

		// Token: 0x04000ADF RID: 2783
		protected Panel pnlTips;

		// Token: 0x04000AE0 RID: 2784
		protected DropDownList S1;

		// Token: 0x04000AE1 RID: 2785
		protected DropDownList S2;

		// Token: 0x04000AE2 RID: 2786
		protected DropDownList S3;

		// Token: 0x04000AE3 RID: 2787
		protected DropDownList ddlChildSchool;

		// Token: 0x04000AE4 RID: 2788
		protected CheckBox chxIsGraphic;

		// Token: 0x04000AE5 RID: 2789
		protected Button btnSearch;

		// Token: 0x04000AE6 RID: 2790
		protected HiddenField hdSchoolId;

		// Token: 0x04000AE7 RID: 2791
		protected GridView GridView1;

		// Token: 0x04000AE8 RID: 2792
		protected HtmlGenericControl container;

		// Token: 0x04000AE9 RID: 2793
		protected HyperLink hlDownload;

		// Token: 0x04000AEA RID: 2794
		protected Label lblMessage;
	}
}
