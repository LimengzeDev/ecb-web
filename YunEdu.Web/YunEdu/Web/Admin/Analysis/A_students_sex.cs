using System;
using System.Collections;
using System.Collections.Generic;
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
	// Token: 0x02000115 RID: 277
	public class A_students_sex : AdminCommonJC
	{
		// Token: 0x06000763 RID: 1891 RVA: 0x000A0848 File Offset: 0x0009EA48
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
							this.bllArea.BindAreaDropDown(this.S3, this.S2.SelectedValue, base.IsPostBack, "", "请选择学校", "", false);
						}
						else
						{
							this.S1.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.bllArea.BindAreaDropDown(this.S2, this.S1.SelectedValue, base.IsPostBack, "", "请选择县区", "", false);
						}
						this.hdSchoolId.Value = bm_Areas.ColumnID.ToString();
					}
				}
				if (base.modelAreaUser.ColumnDepth > 3)
				{
					this.S1.Visible = (this.S2.Visible = (this.S3.Visible = false));
				}
				this.BindGridview();
			}
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x000A0B30 File Offset: 0x0009ED30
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
			bool isEdit = true;
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", isEdit);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择县区", "", isEdit);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择学校", "", isEdit);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择附属学校", "", isEdit);
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", isEdit);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", isEdit);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", isEdit);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", isEdit);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", isEdit);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Visible = true;
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hdSchoolId.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hdSchoolId.Value;
						return;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", isEdit);
				this.ddlChildSchool.Visible = true;
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", isEdit);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				break;
			default:
				return;
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x000A0FC8 File Offset: 0x0009F1C8
		private void BindGridview()
		{
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "学生性别统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
			base.Server.MapPath(text);
			DataTable dataTable = this.bllDictionary.GetList("DictTypeId=40").Tables[0];
			DataTable dataTable2 = new DataTable();
			string strWhere = "";
			dataTable2.Columns.Add("项目");
			if (this.modelAreaSelect.ColumnDepth > 3)
			{
				strWhere = "columnId=" + this.modelAreaSelect.ColumnID.ToString();
			}
			else
			{
				strWhere = "IsSub=0 and ParentId=" + this.modelAreaSelect.ColumnID.ToString();
			}
			new ArrayList();
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataTable2.Columns.Add(dataRow["DictText"].ToString() + "男");
				dataTable2.Columns.Add(dataRow["DictText"].ToString() + "女");
				arrayList.Add(0);
				arrayList2.Add(0);
				arrayList.Add(0);
				arrayList2.Add(0);
			}
			dataTable2.Columns.Add("小计");
			int num = 0;
			foreach (object obj2 in this.bllArea.GetList(0, strWhere, "columnOrder asc").Tables[0].Rows)
			{
				DataRow dataRow2 = (DataRow)obj2;
				DataRow dataRow3 = dataTable2.NewRow();
				dataRow3["小计"] = 0;
				dataRow3[0] = dataRow2["areaname"].ToString();
				int num2 = 0;
				foreach (object obj3 in dataTable.Rows)
				{
					DataRow dataRow4 = (DataRow)obj3;
					arrayList[num2] = GetRecordByPageOrder.GetCount("JC_StudentInfos a left join JC_GradeInfos b on a.GradeID=b.ID", string.Concat(new string[]
					{
						" Sex=1 and b.GradeCode=",
						dataRow4["DictValue"].ToString(),
						" and (columnpath like '",
						dataRow2["columnPath"].ToString(),
						"|%' or ColumnId=",
						dataRow2["columnId"].ToString(),
						")"
					}), null);
					dataRow3[dataRow4["DictText"].ToString() + "男"] = arrayList[num2];
					arrayList2[num2] = int.Parse(arrayList2[num2].ToString()) + int.Parse(arrayList[num2].ToString());
					num2++;
					arrayList[num2] = GetRecordByPageOrder.GetCount("JC_StudentInfos a left join JC_GradeInfos b on a.GradeID=b.ID", string.Concat(new string[]
					{
						" Sex=2 and  b.GradeCode=",
						dataRow4["DictValue"].ToString(),
						" and (columnpath like '",
						dataRow2["columnPath"].ToString(),
						"|%' or  ColumnId=",
						dataRow2["columnId"].ToString(),
						")"
					}), null);
					dataRow3[dataRow4["DictText"].ToString() + "女"] = arrayList[num2];
					arrayList2[num2] = int.Parse(arrayList2[num2].ToString()) + int.Parse(arrayList[num2].ToString());
					num2++;
				}
				for (int i = 0; i < dataTable.Rows.Count * 2; i++)
				{
					dataRow3["小计"] = int.Parse(dataRow3["小计"].ToString()) + int.Parse(arrayList[i].ToString());
				}
				dataTable2.Rows.Add(dataRow3);
			}
			DataRow dataRow5 = dataTable2.NewRow();
			dataRow5[0] = "合计";
			for (int j = 1; j <= dataTable.Rows.Count * 2; j++)
			{
				dataRow5[j] = int.Parse(arrayList2[j - 1].ToString());
			}
			for (int k = 0; k < arrayList2.Count; k++)
			{
				num += int.Parse(arrayList2[k].ToString());
			}
			dataRow5["小计"] = num;
			dataTable2.Rows.Add(dataRow5);
			if (this.chxIsGraphic.Checked)
			{
				if (dataTable2.Columns.IndexOf("小计") > 0)
				{
					dataTable2.Columns.Remove("小计");
				}
				if (dataTable2.Rows[dataTable2.Rows.Count - 1]["项目"].ToString() == "合计")
				{
					dataTable2.Rows.RemoveAt(dataTable2.Rows.Count - 1);
				}
				this.container.Visible = true;
				this.GridView1.Style["display"] = "none";
			}
			else
			{
				this.GridView1.Style["display"] = "table";
				this.container.Visible = false;
			}
			this.GridView1.DataSource = dataTable2;
			this.GridView1.DataBind();
			if (dataTable2.Rows.Count > 0)
			{
				if (this.modelAreaSelect.ColumnID != base.modelAreaUser.ColumnID)
				{
					text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "学生性别统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				}
				dataTable2 = dataTable2.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable2, "", text, rootPath);
				this.hlDownload.Text = "学生性别统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x000A1730 File Offset: 0x0009F930
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview();
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x000A1738 File Offset: 0x0009F938
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview();
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x000A1740 File Offset: 0x0009F940
		protected void ddlHeaderXueKe_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview();
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x000A1748 File Offset: 0x0009F948
		protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview();
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x000A1750 File Offset: 0x0009F950
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview();
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x000A1758 File Offset: 0x0009F958
		protected void DDLSex_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview();
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x000A1760 File Offset: 0x0009F960
		protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
		{
			base.Response.Redirect("admin_UserInfo_show.aspx?id=" + this.GridView1.DataKeys[e.NewEditIndex].Value.ToString() + "&returnurl=" + base.Request.Url.ToString());
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x000A17B8 File Offset: 0x0009F9B8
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

		// Token: 0x0600076E RID: 1902 RVA: 0x000A1874 File Offset: 0x0009FA74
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

		// Token: 0x0600076F RID: 1903 RVA: 0x000A195A File Offset: 0x0009FB5A
		protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
			}
		}

		// Token: 0x04000DED RID: 3565
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x04000DEE RID: 3566
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000DEF RID: 3567
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000DF0 RID: 3568
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000DF1 RID: 3569
		private YunEdu.BLL.Other_Users bllother = new YunEdu.BLL.Other_Users();

		// Token: 0x04000DF2 RID: 3570
		private YunEdu.Model.Other_Users modelother = new YunEdu.Model.Other_Users();

		// Token: 0x04000DF3 RID: 3571
		private YunEdu.BLL.Train_Infos bllTrainInfo = new YunEdu.BLL.Train_Infos();

		// Token: 0x04000DF4 RID: 3572
		private YunEdu.Model.Train_Infos modelTrainInfo = new YunEdu.Model.Train_Infos();

		// Token: 0x04000DF5 RID: 3573
		private YunEdu.BLL.UserInfo_KaoHes bllKaoHe = new YunEdu.BLL.UserInfo_KaoHes();

		// Token: 0x04000DF6 RID: 3574
		private YunEdu.Model.UserInfo_KaoHes modelKaoHe = new YunEdu.Model.UserInfo_KaoHes();

		// Token: 0x04000DF7 RID: 3575
		private YunEdu.BLL.Train_Users bllTrainUser = new YunEdu.BLL.Train_Users();

		// Token: 0x04000DF8 RID: 3576
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04000DF9 RID: 3577
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000DFA RID: 3578
		private IList<YunEdu.Model.Site_Dictionary> dicts;

		// Token: 0x04000DFB RID: 3579
		private string _id = "";

		// Token: 0x04000DFC RID: 3580
		private string _openWebFileServerUrl = "";

		// Token: 0x04000DFD RID: 3581
		private string _areaColumnId = "0";

		// Token: 0x04000DFE RID: 3582
		protected HtmlForm form1;

		// Token: 0x04000DFF RID: 3583
		protected DropDownList ddlPageSize;

		// Token: 0x04000E00 RID: 3584
		protected DropDownList S1;

		// Token: 0x04000E01 RID: 3585
		protected DropDownList S2;

		// Token: 0x04000E02 RID: 3586
		protected DropDownList S3;

		// Token: 0x04000E03 RID: 3587
		protected DropDownList ddlChildSchool;

		// Token: 0x04000E04 RID: 3588
		protected HiddenField hdSchoolId;

		// Token: 0x04000E05 RID: 3589
		protected CheckBox chxIsGraphic;

		// Token: 0x04000E06 RID: 3590
		protected Button btnSearch;

		// Token: 0x04000E07 RID: 3591
		protected GridView GridView1;

		// Token: 0x04000E08 RID: 3592
		protected HtmlGenericControl container;

		// Token: 0x04000E09 RID: 3593
		protected HyperLink hlDownload;

		// Token: 0x04000E0A RID: 3594
		protected Label lblMessage;
	}
}
