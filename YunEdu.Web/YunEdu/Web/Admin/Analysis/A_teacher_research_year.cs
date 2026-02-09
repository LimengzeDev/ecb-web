using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000126 RID: 294
	public class A_teacher_research_year : AdminCommonJC
	{
		// Token: 0x060007EA RID: 2026 RVA: 0x000B0EF8 File Offset: 0x000AF0F8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["Id"] != null)
			{
				this._id = base.Request.QueryString["Id"].ToString();
			}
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

		// Token: 0x060007EB RID: 2027 RVA: 0x000B14CC File Offset: 0x000AF6CC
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

		// Token: 0x060007EC RID: 2028 RVA: 0x000B1A64 File Offset: 0x000AFC64
		private void BindGridview(string strWhere)
		{
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "教师科研年度结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
			string text2 = base.Server.MapPath(text);
			if (File.Exists(text2) && strWhere.Equals("") && this.modelAreaSelect.ColumnID == this.ac.modelAreaUser.ColumnID)
			{
				int num = 0;
				DataTable excelData = DataToExcel.getExcelData(text2, out num);
				this.GridView1.DataSource = excelData;
				this.GridView1.DataBind();
				this.hlDownload.Text = "教师科研年度结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("项目");
			string text3;
			if (this.modelAreaSelect.ChildNum == 0)
			{
				text3 = "columnId=" + this.modelAreaSelect.ColumnID.ToString();
			}
			else
			{
				text3 = "IsSub=0 and ParentId=" + this.modelAreaSelect.ColumnID.ToString();
			}
			dataTable.Columns.Add("2011年");
			dataTable.Columns.Add("2012年");
			dataTable.Columns.Add("2013年");
			dataTable.Columns.Add("2014年");
			dataTable.Columns.Add("2015年");
			dataTable.Columns.Add("2016年");
			dataTable.Columns.Add("小计");
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			foreach (object obj in this.bllArea.GetList(0, text3, "columnOrder asc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2[0] = dataRow["areaname"].ToString();
				int count = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" year(AwardsDate)=2011 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["2011年"] = count;
				num3 += count;
				int count2 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" year(AwardsDate)=2012  and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["2012年"] = count2;
				num4 += count2;
				int count3 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" year(AwardsDate)=2013  and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["2013年"] = count3;
				num5 += count3;
				int count4 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" year(AwardsDate)=2014  and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["2014年"] = count4;
				num6 += count4;
				int count5 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" year(AwardsDate)=2015  and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["2015年"] = count5;
				num7 += count5;
				int count6 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" year(AwardsDate)=2016 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["2016年"] = count6;
				num8 += count6;
				dataRow2["小计"] = count + count2 + count3 + count4 + count5 + count6;
				dataTable.Rows.Add(dataRow2);
			}
			DataRow dataRow3 = dataTable.NewRow();
			num2 += num3 + num4 + num5 + num6 + num7 + num8;
			dataRow3[0] = "合计";
			dataRow3["2011年"] = num3;
			dataRow3["2012年"] = num4;
			dataRow3["2013年"] = num5;
			dataRow3["2014年"] = num6;
			dataRow3["2015年"] = num7;
			dataRow3["2016年"] = num8;
			dataRow3["小计"] = num2;
			dataTable.Rows.Add(dataRow3);
			this.GridView1.DataSource = dataTable;
			this.GridView1.DataBind();
			if (dataTable.Rows.Count > 0)
			{
				if (!strWhere.Equals("") && this.modelAreaSelect.ColumnID != this.ac.modelAreaUser.ColumnID)
				{
					text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "教师科研年度" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				}
				dataTable = dataTable.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.hlDownload.Text = "教师科研年度下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x000B21B8 File Offset: 0x000B03B8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x000B21C6 File Offset: 0x000B03C6
		private string GetStrWhere()
		{
			return this.strWhere;
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x000B21CE File Offset: 0x000B03CE
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x000B21DC File Offset: 0x000B03DC
		protected void ddlHeaderXueKe_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x000B21EA File Offset: 0x000B03EA
		protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x000B21F8 File Offset: 0x000B03F8
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x000B2206 File Offset: 0x000B0406
		protected void DDLSex_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x000B2214 File Offset: 0x000B0414
		protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"admin_UserInfo_show.aspx?id=",
				this.GridView1.DataKeys[e.NewEditIndex].Value.ToString(),
				"&returnurl=",
				base.Request.Url.ToString(),
				"&strwhere=",
				DESEncrypt.Encrypt(this.GetStrWhere())
			}));
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x000B2298 File Offset: 0x000B0498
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

		// Token: 0x060007F6 RID: 2038 RVA: 0x000B2354 File Offset: 0x000B0554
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

		// Token: 0x060007F7 RID: 2039 RVA: 0x000B243A File Offset: 0x000B063A
		protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
			}
		}

		// Token: 0x04000EFC RID: 3836
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x04000EFD RID: 3837
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000EFE RID: 3838
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000EFF RID: 3839
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000F00 RID: 3840
		private YunEdu.BLL.Other_Users bllother = new YunEdu.BLL.Other_Users();

		// Token: 0x04000F01 RID: 3841
		private YunEdu.Model.Other_Users modelother = new YunEdu.Model.Other_Users();

		// Token: 0x04000F02 RID: 3842
		private YunEdu.BLL.Train_Infos bllTrainInfo = new YunEdu.BLL.Train_Infos();

		// Token: 0x04000F03 RID: 3843
		private YunEdu.Model.Train_Infos modelTrainInfo = new YunEdu.Model.Train_Infos();

		// Token: 0x04000F04 RID: 3844
		private YunEdu.BLL.UserInfo_KaoHes bllKaoHe = new YunEdu.BLL.UserInfo_KaoHes();

		// Token: 0x04000F05 RID: 3845
		private YunEdu.Model.UserInfo_KaoHes modelKaoHe = new YunEdu.Model.UserInfo_KaoHes();

		// Token: 0x04000F06 RID: 3846
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04000F07 RID: 3847
		private YunEdu.BLL.Train_Users bllTrainUser = new YunEdu.BLL.Train_Users();

		// Token: 0x04000F08 RID: 3848
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000F09 RID: 3849
		private IList<YunEdu.Model.Site_Dictionary> dicts;

		// Token: 0x04000F0A RID: 3850
		private string _id = "";

		// Token: 0x04000F0B RID: 3851
		private string _openWebFileServerUrl = "";

		// Token: 0x04000F0C RID: 3852
		private string _areaColumnId = "0";

		// Token: 0x04000F0D RID: 3853
		private string strWhere = "";

		// Token: 0x04000F0E RID: 3854
		protected HtmlForm form1;

		// Token: 0x04000F0F RID: 3855
		protected Panel pnlTips;

		// Token: 0x04000F10 RID: 3856
		protected DropDownList ddlPageSize;

		// Token: 0x04000F11 RID: 3857
		protected DropDownList S1;

		// Token: 0x04000F12 RID: 3858
		protected DropDownList S2;

		// Token: 0x04000F13 RID: 3859
		protected DropDownList S3;

		// Token: 0x04000F14 RID: 3860
		protected HiddenField hdSchoolId;

		// Token: 0x04000F15 RID: 3861
		protected Button btnSearch;

		// Token: 0x04000F16 RID: 3862
		protected GridView GridView1;

		// Token: 0x04000F17 RID: 3863
		protected HyperLink hlDownload;

		// Token: 0x04000F18 RID: 3864
		protected Label lblMessage;
	}
}
