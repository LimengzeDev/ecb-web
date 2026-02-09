using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000123 RID: 291
	public class A_teacher_research_level : AdminCommonJC
	{
		// Token: 0x060007BD RID: 1981 RVA: 0x000AB7A4 File Offset: 0x000A99A4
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
			if (this.hdSchoolId.Value.Equals("0") || this.hdSchoolId.Value.Equals(""))
			{
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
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

		// Token: 0x060007BE RID: 1982 RVA: 0x000ABA78 File Offset: 0x000A9C78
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

		// Token: 0x060007BF RID: 1983 RVA: 0x000ABEF8 File Offset: 0x000AA0F8
		private void BindGridview(string strWhere)
		{
			string text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "科研级别统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("项目");
			string text2 = "issub=0 and columnId=" + this.modelAreaSelect.ColumnID.ToString();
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
			foreach (object obj in this.bllArea.GetList(0, text2, "columnOrder asc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2[0] = dataRow["areaname"].ToString();
				int count = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='10' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["国家级"] = count;
				num += count;
				int count2 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='20' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["省、部委级"] = count2;
				num2 += count2;
				int count3 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='21' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["教育部"] = count3;
				num3 += count3;
				int count4 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='22' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["中央其他部委"] = count4;
				num4 += count4;
				int count5 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='23' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["省（自治区、直辖市）级"] = count5;
				num5 += count5;
				int count6 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='30' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["省部门级、地（市、州）级"] = count6;
				num6 += count6;
				int count7 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='31' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["省级教育行政部门"] = count7;
				num7 += count7;
				int count8 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='32' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["省级其他部门"] = count8;
				num8 += count8;
				int count9 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='33' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["地（市、州）级"] = count9;
				num9 += count9;
				int count10 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='40' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["地（市、州）部门级、县（区、旗）级"] = count10;
				num10 += count10;
				int count11 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='41' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["地级教育行政部门"] = count11;
				num11 += count11;
				int count12 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					"LeveCode='42' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["地级其他部门"] = count12;
				num12 += count12;
				int count13 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='43' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["县级"] = count13;
				num13 += count13;
				int count14 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='50' and  (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["县部门级、乡（镇）级"] = count14;
				num14 += count14;
				int count15 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='51' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["县级教育行政部门"] = count15;
				num15 += count15;
				int count16 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='52' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["县级其他部门"] = count16;
				num16 += count16;
				int count17 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='53' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["乡（镇）级"] = count17;
				num17 += count17;
				int count18 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='60' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["学校级"] = count18;
				num18 += count18;
				int count19 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='70' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["国际"] = count19;
				num19 += count19;
				int count20 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
				{
					" LeveCode='99' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["其他"] = count20;
				num20 += count20;
				dataRow2["小计"] = count + count2 + count3 + count4 + count5 + count6 + count7 + count8 + count9 + count10 + count11 + count12 + count13 + count14 + count15 + count16 + count17 + count18 + count19 + count20;
				dataTable.Rows.Add(dataRow2);
			}
			DataRow dataRow3 = dataTable.NewRow();
			this.AllSum += num + num2 + num3 + num4 + num5 + num6 + num7 + num8 + num9 + num10 + num11 + num12 + num13 + num14 + num15 + num16 + num17 + num18 + num19 + num20;
			dataRow3[0] = "合计";
			dataRow3["国家级"] = num;
			dataRow3["省、部委级"] = num2;
			dataRow3["教育部"] = num3;
			dataRow3["中央其他部委"] = num4;
			dataRow3["省（自治区、直辖市）级"] = num5;
			dataRow3["省部门级、地（市、州）级"] = num6;
			dataRow3["省级教育行政部门"] = num7;
			dataRow3["省级其他部门"] = num8;
			dataRow3["地（市、州）级"] = num9;
			dataRow3["地（市、州）部门级、县（区、旗）级"] = num10;
			dataRow3["地级教育行政部门"] = num11;
			dataRow3["地级其他部门"] = num12;
			dataRow3["县级"] = num13;
			dataRow3["县部门级、乡（镇）级"] = num14;
			dataRow3["县级教育行政部门"] = num15;
			dataRow3["县级其他部门"] = num16;
			dataRow3["乡（镇）级"] = num17;
			dataRow3["学校级"] = num18;
			dataRow3["国际"] = num19;
			dataRow3["其他"] = num20;
			dataRow3["小计"] = this.AllSum;
			dataTable.Rows.Add(dataRow3);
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
					text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "科研级别统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				}
				dataTable = dataTable.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.hlDownload.Text = "科研级别统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x000ACFE0 File Offset: 0x000AB1E0
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x000ACFEE File Offset: 0x000AB1EE
		private string GetStrWhere()
		{
			return this.strWhere;
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x000ACFF6 File Offset: 0x000AB1F6
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x000AD004 File Offset: 0x000AB204
		protected void ddlHeaderXueKe_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x000AD012 File Offset: 0x000AB212
		protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x000AD020 File Offset: 0x000AB220
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x000AD02E File Offset: 0x000AB22E
		protected void DDLSex_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x000AD03C File Offset: 0x000AB23C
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

		// Token: 0x060007C8 RID: 1992 RVA: 0x000AD0C0 File Offset: 0x000AB2C0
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

		// Token: 0x060007C9 RID: 1993 RVA: 0x000AD17C File Offset: 0x000AB37C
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

		// Token: 0x060007CA RID: 1994 RVA: 0x000AD262 File Offset: 0x000AB462
		protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
			}
		}

		// Token: 0x04000E9F RID: 3743
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x04000EA0 RID: 3744
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000EA1 RID: 3745
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000EA2 RID: 3746
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000EA3 RID: 3747
		private YunEdu.BLL.Other_Users bllother = new YunEdu.BLL.Other_Users();

		// Token: 0x04000EA4 RID: 3748
		private YunEdu.Model.Other_Users modelother = new YunEdu.Model.Other_Users();

		// Token: 0x04000EA5 RID: 3749
		private YunEdu.BLL.Train_Infos bllTrainInfo = new YunEdu.BLL.Train_Infos();

		// Token: 0x04000EA6 RID: 3750
		private YunEdu.Model.Train_Infos modelTrainInfo = new YunEdu.Model.Train_Infos();

		// Token: 0x04000EA7 RID: 3751
		private YunEdu.BLL.UserInfo_KaoHes bllKaoHe = new YunEdu.BLL.UserInfo_KaoHes();

		// Token: 0x04000EA8 RID: 3752
		private YunEdu.Model.UserInfo_KaoHes modelKaoHe = new YunEdu.Model.UserInfo_KaoHes();

		// Token: 0x04000EA9 RID: 3753
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04000EAA RID: 3754
		private YunEdu.BLL.Train_Users bllTrainUser = new YunEdu.BLL.Train_Users();

		// Token: 0x04000EAB RID: 3755
		public int AllSum;

		// Token: 0x04000EAC RID: 3756
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000EAD RID: 3757
		private IList<YunEdu.Model.Site_Dictionary> dicts;

		// Token: 0x04000EAE RID: 3758
		private string _id = "";

		// Token: 0x04000EAF RID: 3759
		private string _openWebFileServerUrl = "";

		// Token: 0x04000EB0 RID: 3760
		private string _areaColumnId = "0";

		// Token: 0x04000EB1 RID: 3761
		private string strWhere = "";

		// Token: 0x04000EB2 RID: 3762
		protected HtmlForm form1;

		// Token: 0x04000EB3 RID: 3763
		protected DropDownList ddlPageSize;

		// Token: 0x04000EB4 RID: 3764
		protected DropDownList S1;

		// Token: 0x04000EB5 RID: 3765
		protected DropDownList S2;

		// Token: 0x04000EB6 RID: 3766
		protected DropDownList S3;

		// Token: 0x04000EB7 RID: 3767
		protected DropDownList ddlChildSchool;

		// Token: 0x04000EB8 RID: 3768
		protected HiddenField hdSchoolId;

		// Token: 0x04000EB9 RID: 3769
		protected CheckBox chxIsGraphic;

		// Token: 0x04000EBA RID: 3770
		protected Button btnSearch;

		// Token: 0x04000EBB RID: 3771
		protected GridView GridView1;

		// Token: 0x04000EBC RID: 3772
		protected HtmlGenericControl container;

		// Token: 0x04000EBD RID: 3773
		protected HyperLink hlDownload;

		// Token: 0x04000EBE RID: 3774
		protected Label lblMessage;
	}
}
