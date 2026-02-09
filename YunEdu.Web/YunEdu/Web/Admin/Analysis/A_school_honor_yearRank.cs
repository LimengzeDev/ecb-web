using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x020000C4 RID: 196
	public class A_school_honor_yearRank : AdminCommonJC
	{
		// Token: 0x06000559 RID: 1369 RVA: 0x00071124 File Offset: 0x0006F324
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["areaColumnId"] != null)
			{
				this._areaColumnId = base.Request.QueryString["areaColumnId"].ToString();
				this.hdSchoolId.Value = this._areaColumnId;
			}
			if (this.hdSchoolId.Value.Equals("0"))
			{
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			if (ConfigurationManager.AppSettings["OpenWebFileServer"].ToString().Equals("1"))
			{
				this._openWebFileServerUrl = ConfigurationManager.AppSettings["OpenWebFileServerUrl"].ToString();
			}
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

		// Token: 0x0600055A RID: 1370 RVA: 0x0007138C File Offset: 0x0006F58C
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

		// Token: 0x0600055B RID: 1371 RVA: 0x0007182C File Offset: 0x0006FA2C
		private void BindGridview(string strWhere)
		{
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "获奖级别统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
			string text2 = base.Server.MapPath(text);
			this.lblShowArea.Text = this.bllArea.GetList("columnId=" + this.hdSchoolId.Value).Tables[0].Rows[0]["AreaName"].ToString();
			if (File.Exists(text2) && strWhere.Equals("") && this.modelAreaSelect.ColumnID == base.modelAreaUser.ColumnID)
			{
				int num = 0;
				DataTable excelData = DataToExcel.getExcelData(text2, out num);
				this.GridView1.DataSource = excelData;
				this.GridView1.DataBind();
				this.hlDownload.Text = "获奖级别统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("项目");
			if (this.modelAreaSelect.ChildNum == 0)
			{
				"columnId=" + this.modelAreaSelect.ColumnID.ToString();
			}
			else
			{
				"IsSub=0 and ParentId=" + this.modelAreaSelect.ColumnID.ToString();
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
			int num22 = 0;
			this.hidearea.Visible = true;
			this.hlDownload.Visible = true;
			if (this.bllArea.GetList("ColumnId=" + this.hdSchoolId.Value).Tables[0].Rows.Count < 1)
			{
				this.hlDownload.Visible = false;
				this.hidearea.Visible = false;
				this.GridView1.DataSource = null;
				this.GridView1.DataBind();
				return;
			}
			DataRow dataRow = this.bllArea.GetList("ColumnId=" + this.hdSchoolId.Value).Tables[0].Rows[0];
			DataSet model = GetRecordByPageOrder.GetModel("JC_TeacherHonors", "DISTINCT year(AwardsDate) as AwardsYear", string.Concat(new string[]
			{
				"(columnId=",
				dataRow["columnId"].ToString(),
				" or columnPath like '",
				dataRow["columnPath"].ToString(),
				"|%') and AwardsDate is not null ",
				strWhere,
				"order by year(AwardsDate) "
			}), null);
			if (model.Tables[0].Rows.Count < 1)
			{
				this.hlDownload.Visible = false;
				this.hidearea.Visible = false;
				this.GridView1.DataSource = null;
				this.GridView1.DataBind();
				return;
			}
			foreach (object obj in model.Tables[0].Rows)
			{
				DataRow dataRow2 = (DataRow)obj;
				DataRow dataRow3 = dataTable.NewRow();
				dataRow3[0] = dataRow2["AwardsYear"].ToString() + "年";
				int count = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=10 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["国家级"] = count;
				num3 += count;
				int count2 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=20 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["省、部委级"] = count2;
				num4 += count2;
				int count3 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=21 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["教育部"] = count3;
				num5 += count3;
				int count4 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=22 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["中央其他部委"] = count4;
				num6 += count4;
				int count5 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=23 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["省（自治区、直辖市）级"] = count5;
				num7 += count5;
				int count6 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=30 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and  (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["省部门级、地（市、州）级"] = count6;
				num8 += count6;
				int count7 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=31 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["省级教育行政部门"] = count7;
				num9 += count7;
				int count8 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=32 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["省级其他部门"] = count8;
				num10 += count8;
				int count9 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=33 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["地（市、州）级"] = count9;
				num11 += count9;
				int count10 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=40 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["地（市、州）部门级、县（区、旗）级"] = count10;
				num12 += count10;
				int count11 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=41 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["地（市、州）部门级、县（区、旗）级"] = count11;
				num13 += count11;
				int count12 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=42 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["地级其他部门"] = count12;
				num14 += count12;
				int count13 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=43 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["县级"] = count13;
				num15 += count13;
				int count14 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=44 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["县部门级、乡（镇）级"] = count14;
				num16 += count14;
				int count15 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=51 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["县级教育行政部门"] = count15;
				num17 += count15;
				int count16 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=52 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["县级其他部门"] = count16;
				num18 += count16;
				int count17 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=53 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["乡（镇）级"] = count17;
				num19 += count17;
				int count18 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=60 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["学校级"] = count18;
				num20 += count18;
				int count19 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=70 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["国际"] = count19;
				num21 += count19;
				int count20 = GetRecordByPageOrder.GetCount("JC_SchoolHonors", string.Concat(new object[]
				{
					"LeveCode=99 and year(AwardsDate)=",
					dataRow2["AwardsYear"],
					" and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow3["其他"] = count20;
				num22 += count20;
				dataRow3["小计"] = count + count2 + count3 + count4 + count5 + count6 + count7 + count8 + count9 + count10 + count11 + count12 + count13 + count14 + count15 + count16 + count17 + count18 + count19 + count20;
				dataTable.Rows.Add(dataRow3);
			}
			DataRow dataRow4 = dataTable.NewRow();
			num2 += num3 + num4 + num5 + num6 + num7 + num8 + num9 + num10 + num11 + num12 + num13 + num14 + num15 + num16 + num17 + num18 + num19 + num20 + num21 + num22;
			dataRow4[0] = "合计";
			dataRow4["国家级"] = num3;
			dataRow4["省、部委级"] = num4;
			dataRow4["教育部"] = num5;
			dataRow4["中央其他部委"] = num6;
			dataRow4["省（自治区、直辖市）级"] = num7;
			dataRow4["省部门级、地（市、州）级"] = num8;
			dataRow4["省级教育行政部门"] = num9;
			dataRow4["省级其他部门"] = num10;
			dataRow4["地（市、州）级"] = num11;
			dataRow4["地（市、州）部门级、县（区、旗）级"] = num12;
			dataRow4["地级教育行政部门"] = num13;
			dataRow4["地级其他部门"] = num14;
			dataRow4["县级"] = num15;
			dataRow4["县部门级、乡（镇）级"] = num16;
			dataRow4["县级教育行政部门"] = num17;
			dataRow4["县级其他部门"] = num18;
			dataRow4["乡（镇）级"] = num19;
			dataRow4["学校级"] = num20;
			dataRow4["国际"] = num21;
			dataRow4["其他"] = num22;
			dataRow4["小计"] = num2;
			dataTable.Rows.Add(dataRow4);
			this.GridView1.DataSource = dataTable;
			this.GridView1.DataBind();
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

		// Token: 0x0600055C RID: 1372 RVA: 0x00072CE8 File Offset: 0x00070EE8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00072CF6 File Offset: 0x00070EF6
		private string GetStrWhere()
		{
			return this.strWhere;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00072CFE File Offset: 0x00070EFE
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00072D0C File Offset: 0x00070F0C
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

		// Token: 0x06000560 RID: 1376 RVA: 0x00072DC8 File Offset: 0x00070FC8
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

		// Token: 0x04000AAA RID: 2730
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x04000AAB RID: 2731
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000AAC RID: 2732
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04000AAD RID: 2733
		private string _openWebFileServerUrl = "";

		// Token: 0x04000AAE RID: 2734
		private string _areaColumnId = "0";

		// Token: 0x04000AAF RID: 2735
		private string strWhere = "";

		// Token: 0x04000AB0 RID: 2736
		protected HtmlForm form1;

		// Token: 0x04000AB1 RID: 2737
		protected Panel pnlTips;

		// Token: 0x04000AB2 RID: 2738
		protected DropDownList S1;

		// Token: 0x04000AB3 RID: 2739
		protected DropDownList S2;

		// Token: 0x04000AB4 RID: 2740
		protected DropDownList S3;

		// Token: 0x04000AB5 RID: 2741
		protected DropDownList ddlChildSchool;

		// Token: 0x04000AB6 RID: 2742
		protected Button btnSearch;

		// Token: 0x04000AB7 RID: 2743
		protected HiddenField hdSchoolId;

		// Token: 0x04000AB8 RID: 2744
		protected HtmlGenericControl hidearea;

		// Token: 0x04000AB9 RID: 2745
		protected Label lblShowArea;

		// Token: 0x04000ABA RID: 2746
		protected GridView GridView1;

		// Token: 0x04000ABB RID: 2747
		protected HyperLink hlDownload;

		// Token: 0x04000ABC RID: 2748
		protected Label lblMessage;
	}
}
