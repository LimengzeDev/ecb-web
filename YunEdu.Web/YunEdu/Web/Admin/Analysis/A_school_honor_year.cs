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
	// Token: 0x020000C3 RID: 195
	public class A_school_honor_year : AdminCommonJC
	{
		// Token: 0x06000550 RID: 1360 RVA: 0x0006FC24 File Offset: 0x0006DE24
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["areaColumnId"] != null)
			{
				this._areaColumnId = base.Request.QueryString["areaColumnId"].ToString();
				this.hdSchoolId.Value = this._areaColumnId;
			}
			if (this.hdSchoolId.Value.Equals("0"))
			{
				this.hdSchoolId.Value = this.ac.modelAreaUser.ColumnID.ToString();
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
			}
			if (ConfigurationManager.AppSettings["OpenWebFileServer"].ToString().Equals("1"))
			{
				this._openWebFileServerUrl = ConfigurationManager.AppSettings["OpenWebFileServerUrl"].ToString();
			}
			if (!this.hdSchoolId.Value.Equals("0"))
			{
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
				if (this.modelAreaSelect != null)
				{
					string[] array = this.modelAreaSelect.ColumnPath.Split(new char[]
					{
						'|'
					});
					if (this.modelAreaSelect.ColumnDepth == 2 && !string.IsNullOrEmpty(array[1]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array[1] + " and IsDelete=0", "columnOrder asc", this.S2, "", true, "==选择县区==");
					}
					if (this.modelAreaSelect.ColumnDepth == 3 && !string.IsNullOrEmpty(array[2]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array[1] + " and IsDelete=0", "columnOrder asc", this.S2, array[2], true, "==选择县区==");
						YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
						bm_Areas = this.bllArea.GetModel(int.Parse(array[2]));
						if (bm_Areas != null)
						{
							GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,columndepth", "areaName", "columnId", 4, "columndepth", "columnpath like '" + bm_Areas.ColumnPath + "|%' and IsDelete=0 ", "CusTomOrderId asc,ColumnOrder asc", this.S3, "", true, "==选择学校==");
						}
					}
					if (this.modelAreaSelect.ColumnDepth == 4 && !string.IsNullOrEmpty(array[3]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array[1] + " and IsDelete=0", "columnOrder asc", this.S2, array[2], true, "==选择县区==");
						YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
						bm_Areas2 = this.bllArea.GetModel(int.Parse(array[2]));
						if (bm_Areas2 != null)
						{
							GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,columndepth", "areaName", "columnId", 4, "columndepth", "columnpath like '" + bm_Areas2.ColumnPath + "|%' and IsDelete=0 ", "CusTomOrderId asc,ColumnOrder asc", this.S3, array[3], true, "==选择学校==");
						}
					}
					if (this.modelAreaSelect.ColumnDepth >= 5 && !string.IsNullOrEmpty(array[4]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array[1] + " and IsDelete=0", "columnOrder asc", this.S2, array[2], true, "==选择县区==");
						YunEdu.Model.BM_Areas bm_Areas3 = new YunEdu.Model.BM_Areas();
						bm_Areas3 = this.bllArea.GetModel(int.Parse(array[2]));
						if (bm_Areas3 != null)
						{
							GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,columndepth", "areaName", "columnId", 4, "columndepth", "columnpath like '" + bm_Areas3.ColumnPath + "|%' and IsDelete=0 ", "CusTomOrderId asc,ColumnOrder asc", this.S3, array[4], true, "==选择学校==");
						}
					}
				}
			}
			if (!this.Page.IsPostBack)
			{
				this.InitControls();
				if (base.Request.QueryString["columnId"] != null)
				{
					YunEdu.Model.BM_Areas bm_Areas4 = new YunEdu.Model.BM_Areas();
					bm_Areas4 = this.bllArea.GetModel(int.Parse(base.Request.QueryString["columnId"].ToString()));
					if (bm_Areas4 != null)
					{
						if (bm_Areas4.ColumnDepth >= 4)
						{
							this.S3.SelectedValue = base.Request.QueryString["columnId"].ToString();
						}
						else if (bm_Areas4.ColumnDepth == 3)
						{
							this.S2.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.S1.SelectedValue = bm_Areas4.ParentID.ToString();
							this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + this.S2.SelectedValue + " and IsDelete=0 ", 2, this.S3, "", true, "请选择学校");
						}
						else
						{
							this.S1.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + this.S1.SelectedValue + " and IsDelete=0 ", 2, this.S2, "", true, "请选择县区");
						}
						this.hdSchoolId.Value = bm_Areas4.ColumnID.ToString();
					}
				}
				this.BindGridview(this.GetStrWhere());
			}
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x000701C4 File Offset: 0x0006E3C4
		private void InitControls()
		{
			switch (this.ac.modelAreaUser.ColumnDepth)
			{
			case 1:
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, "", true, "==选择地市==");
				return;
			case 2:
				this.S1.Enabled = false;
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, this.ac.modelAreaUser.ColumnID.ToString(), true, "==选择地市==");
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + this.ac.modelAreaUser.ColumnID.ToString() + " and IsDelete=0 ", 2, this.S2, "", true, "请选择县区");
				return;
			case 3:
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, this.ac.modelAreaUser.ParentID.ToString(), true, "==选择地市==");
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + this.ac.modelAreaUser.ParentID.ToString() + " and IsDelete=0 ", 2, this.S2, this.ac.modelAreaUser.ColumnID.ToString(), true, "请选择县区");
				if (!this.hdSchoolId.Value.Equals(this.ac.modelAreaUser.ColumnID.ToString()))
				{
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,ColumnDepth", "areaName", "columnId", 4, "ColumnDepth", "columnpath like '" + this.ac.modelAreaUser.ColumnPath + "|%' and IsDelete=0", "customOrderId asc,ColumnOrder asc", this.S3, this.hdSchoolId.Value, true, "==选择学校==");
					return;
				}
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,ColumnDepth", "areaName", "columnId", 4, "ColumnDepth", "columnpath like '" + this.ac.modelAreaUser.ColumnPath + "|%' and IsDelete=0", "customOrderId asc,ColumnOrder asc", this.S3, "", true, "==选择学校==");
				return;
			case 4:
			{
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				this.S3.Enabled = true;
				YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
				bm_Areas = this.bllArea.GetModel(int.Parse(this.ac.modelAreaUser.ParentID.ToString()));
				if (bm_Areas != null)
				{
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, bm_Areas.ParentID.ToString(), true, "==选择地市==");
				}
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + bm_Areas.ParentID.ToString() + " and IsDelete=0 ", 2, this.S2, this.ac.modelAreaUser.ParentID.ToString(), true, "请选择县区");
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,ColumnDepth", "areaName", "columnId", 4, "ColumnDepth", string.Concat(new string[]
				{
					"(columnId=",
					this.ac.modelAreaUser.ColumnID.ToString(),
					" or columnpath like '",
					this.ac.modelAreaUser.ColumnPath,
					"|%')  and IsDelete=0"
				}), "customOrderId asc,ColumnOrder asc", this.S3, this.hdSchoolId.Value, false, "==选择学校==");
				return;
			}
			case 5:
			{
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				this.S3.Enabled = false;
				string[] array = this.ac.modelAreaUser.ColumnPath.Split(new char[]
				{
					'|'
				});
				YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
				bm_Areas2 = this.bllArea.GetModel(int.Parse(array[2]));
				if (bm_Areas2 != null)
				{
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, bm_Areas2.ParentID.ToString(), true, "==选择地市==");
					this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + bm_Areas2.ParentID.ToString() + " and IsDelete=0 ", 3, this.S2, bm_Areas2.ColumnID.ToString(), true, "请选择县区");
				}
				this.bllArea.BindColumnList("parentId=" + this.ac.modelAreaUser.ParentID.ToString() + " and IsDelete=0 ", 4, this.S3, this.ac.modelAreaUser.ColumnID.ToString(), true, "请选择学校");
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0007075C File Offset: 0x0006E95C
		private void BindGridview(string strWhere)
		{
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "获奖年度统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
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
			dataTable.Columns.Add("2011年");
			dataTable.Columns.Add("2012年");
			dataTable.Columns.Add("2013年");
			dataTable.Columns.Add("2014年");
			dataTable.Columns.Add("2015年");
			dataTable.Columns.Add("2016年");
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
				int count = GetRecordByPageOrder.GetCount("JC_TeacherHonors", string.Concat(new string[]
				{
					" year(AwardsDate)=2011 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["2011年"] = count;
				num2 += count;
				int count2 = GetRecordByPageOrder.GetCount("JC_TeacherHonors", string.Concat(new string[]
				{
					" year(AwardsDate)=2012  and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["2012年"] = count2;
				num3 += count2;
				int count3 = GetRecordByPageOrder.GetCount("JC_TeacherHonors", string.Concat(new string[]
				{
					" year(AwardsDate)=2013  and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["2013年"] = count3;
				num4 += count3;
				int count4 = GetRecordByPageOrder.GetCount("JC_TeacherHonors", string.Concat(new string[]
				{
					" year(AwardsDate)=2014  and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["2014年"] = count4;
				num5 += count4;
				int count5 = GetRecordByPageOrder.GetCount("JC_TeacherHonors", string.Concat(new string[]
				{
					" year(AwardsDate)=2015  and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["2015年"] = count5;
				num6 += count5;
				int count6 = GetRecordByPageOrder.GetCount("JC_TeacherHonors", string.Concat(new string[]
				{
					" year(AwardsDate)=2016 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["2016年"] = count6;
				num7 += count6;
				dataRow2["小计"] = count + count2 + count3 + count4 + count5 + count6;
				dataTable.Rows.Add(dataRow2);
			}
			DataRow dataRow3 = dataTable.NewRow();
			num += num2 + num3 + num4 + num5 + num6 + num7;
			dataRow3[0] = "合计";
			dataRow3["2011年"] = num2;
			dataRow3["2012年"] = num3;
			dataRow3["2013年"] = num4;
			dataRow3["2014年"] = num5;
			dataRow3["2015年"] = num6;
			dataRow3["2016年"] = num7;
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
				if (!strWhere.Equals("") && this.modelAreaSelect.ColumnID != this.ac.modelAreaUser.ColumnID)
				{
					text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "获奖年度统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				}
				dataTable = dataTable.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.hlDownload.Text = "获奖年度统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00070F04 File Offset: 0x0006F104
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00070F12 File Offset: 0x0006F112
		private string GetStrWhere()
		{
			return this.strWhere;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00070F1A File Offset: 0x0006F11A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00070F28 File Offset: 0x0006F128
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

		// Token: 0x06000557 RID: 1367 RVA: 0x00070FE4 File Offset: 0x0006F1E4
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

		// Token: 0x04000A98 RID: 2712
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x04000A99 RID: 2713
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04000A9A RID: 2714
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000A9B RID: 2715
		private string _openWebFileServerUrl = "";

		// Token: 0x04000A9C RID: 2716
		private string _areaColumnId = "0";

		// Token: 0x04000A9D RID: 2717
		private string strWhere = "";

		// Token: 0x04000A9E RID: 2718
		protected HtmlForm form1;

		// Token: 0x04000A9F RID: 2719
		protected Panel pnlTips;

		// Token: 0x04000AA0 RID: 2720
		protected DropDownList S1;

		// Token: 0x04000AA1 RID: 2721
		protected DropDownList S2;

		// Token: 0x04000AA2 RID: 2722
		protected DropDownList S3;

		// Token: 0x04000AA3 RID: 2723
		protected Button btnSearch;

		// Token: 0x04000AA4 RID: 2724
		protected HiddenField hdSchoolId;

		// Token: 0x04000AA5 RID: 2725
		protected CheckBox chxIsGraphic;

		// Token: 0x04000AA6 RID: 2726
		protected GridView GridView1;

		// Token: 0x04000AA7 RID: 2727
		protected HtmlGenericControl container;

		// Token: 0x04000AA8 RID: 2728
		protected HyperLink hlDownload;

		// Token: 0x04000AA9 RID: 2729
		protected Label lblMessage;
	}
}
