using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000B1 RID: 177
	public class admin_teachers_stat_year : AdminCommonJC
	{
		// Token: 0x06000485 RID: 1157 RVA: 0x00055684 File Offset: 0x00053884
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
				if (base.modelAreaUser.ColumnDepth > 3)
				{
					this.ddlXingZhi.Visible = false;
					this.S1.Visible = (this.S2.Visible = (this.S3.Visible = false));
				}
				this.BindGridview(this.GetStrWhere());
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00055968 File Offset: 0x00053B68
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
			}
			else if (string.IsNullOrEmpty(this.hdSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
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

		// Token: 0x06000487 RID: 1159 RVA: 0x00055E2C File Offset: 0x0005402C
		private void BindGridview(string strWhere)
		{
			new StringBuilder();
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "年龄统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
			base.Server.MapPath(text);
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("项目");
			string text2 = "issub=0 and columnId=" + this.modelAreaSelect.ColumnID.ToString();
			new ArrayList();
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			dataTable.Columns.Add("20岁以下");
			arrayList.Add(0);
			arrayList2.Add(0);
			for (int i = 21; i <= 60; i += 4)
			{
				dataTable.Columns.Add(i.ToString() + "~" + (i + 4).ToString());
				arrayList.Add(0);
				arrayList2.Add(0);
				i++;
			}
			dataTable.Columns.Add("60岁以上");
			arrayList.Add(0);
			arrayList2.Add(0);
			dataTable.Columns.Add("小计");
			foreach (object obj in this.bllArea.GetList(0, text2, "columnOrder asc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2["小计"] = 0;
				dataRow2[0] = dataRow["areaname"].ToString();
				if (dataRow["ChildNum"].ToString().Equals("0"))
				{
					arrayList[0] = GetRecordByPageOrder.GetCount("userinfos", string.Concat(new string[]
					{
						"birthday>='",
						DateTime.Now.AddYears(-20).ToString(),
						"' and columnId=",
						dataRow["columnId"].ToString(),
						" and userStatus=0 ",
						strWhere
					}), null);
				}
				else
				{
					arrayList[0] = GetRecordByPageOrder.GetCount("userinfos", string.Concat(new string[]
					{
						"birthday>='",
						DateTime.Now.AddYears(-20).ToString(),
						"' and (columnpath like '",
						dataRow["columnPath"].ToString(),
						"|%' or columnId=",
						dataRow["columnId"].ToString(),
						") and userStatus=0 ",
						strWhere
					}), null);
				}
				dataRow2["20岁以下"] = arrayList[0];
				arrayList2[0] = int.Parse(arrayList2[0].ToString()) + int.Parse(arrayList[0].ToString());
				int num = 1;
				for (int j = 21; j <= 60; j += 4)
				{
					if (dataRow["ChildNum"].ToString().Equals("0"))
					{
						arrayList[num] = GetRecordByPageOrder.GetCount("userinfos", string.Concat(new string[]
						{
							"birthday<'",
							DateTime.Now.AddYears(-j + 1).ToString(),
							"' and birthday>='",
							DateTime.Now.AddYears(-j - 4).ToString(),
							"' and columnId=",
							dataRow["columnId"].ToString(),
							" and userStatus=0 ",
							strWhere
						}), null);
					}
					else
					{
						arrayList[num] = GetRecordByPageOrder.GetCount("userinfos", string.Concat(new string[]
						{
							"birthday<'",
							DateTime.Now.AddYears(-j + 1).ToString(),
							"' and birthday>='",
							DateTime.Now.AddYears(-j - 4).ToString(),
							"' and (columnpath like '",
							dataRow["columnPath"].ToString(),
							"|%' or columnId=",
							dataRow["columnId"].ToString(),
							") and userStatus=0 ",
							strWhere
						}), null);
					}
					dataRow2[j.ToString() + "~" + (j + 4).ToString()] = arrayList[num];
					arrayList2[num] = int.Parse(arrayList2[num].ToString()) + int.Parse(arrayList[num].ToString());
					num++;
					j++;
				}
				if (dataRow["ChildNum"].ToString().Equals("0"))
				{
					arrayList[arrayList.Count - 1] = GetRecordByPageOrder.GetCount("userinfos", string.Concat(new string[]
					{
						"birthday<='",
						DateTime.Now.AddYears(-60).ToString(),
						"' and columnId=",
						dataRow["columnId"].ToString(),
						" and userStatus=0 ",
						strWhere
					}), null);
				}
				else
				{
					arrayList[arrayList.Count - 1] = GetRecordByPageOrder.GetCount("userinfos", string.Concat(new string[]
					{
						"birthday<='",
						DateTime.Now.AddYears(-60).ToString(),
						"' and (columnpath like '",
						dataRow["columnPath"].ToString(),
						"|%' or columnId=",
						dataRow["columnId"].ToString(),
						") and userStatus=0 ",
						strWhere
					}), null);
				}
				dataRow2["60岁以上"] = arrayList[arrayList.Count - 1];
				arrayList2[arrayList.Count - 1] = int.Parse(arrayList2[arrayList.Count - 1].ToString()) + int.Parse(arrayList[arrayList.Count - 1].ToString());
				dataRow2["小计"] = int.Parse(dataRow2["小计"].ToString()) + int.Parse(arrayList[0].ToString());
				int num2 = 1;
				for (int k = 21; k <= 60; k += 4)
				{
					dataRow2["小计"] = int.Parse(dataRow2["小计"].ToString()) + int.Parse(arrayList[num2].ToString());
					num2++;
					k++;
				}
				dataRow2["小计"] = int.Parse(dataRow2["小计"].ToString()) + int.Parse(arrayList[arrayList.Count - 1].ToString());
				dataTable.Rows.Add(dataRow2);
			}
			DataRow dataRow3 = dataTable.NewRow();
			dataRow3[0] = "合计";
			dataRow3["20岁以下"] = arrayList2[0];
			int num3 = 1;
			for (int l = 21; l <= 60; l += 4)
			{
				dataRow3[l.ToString() + "~" + (l + 4).ToString()] = int.Parse(arrayList2[num3].ToString());
				num3++;
				l++;
			}
			dataRow3["60岁以上"] = int.Parse(arrayList2[arrayList.Count - 1].ToString());
			for (int m = 0; m < arrayList2.Count; m++)
			{
				this.AllSum += int.Parse(arrayList2[m].ToString());
			}
			dataRow3["小计"] = this.AllSum;
			int count = GetRecordByPageOrder.GetCount("userinfos", string.Concat(new object[]
			{
				"birthday<='",
				DateTime.Now.AddYears(-45).ToString(),
				"' and (columnpath like '",
				this.modelAreaSelect.ColumnPath,
				"|%' or columnId=",
				this.modelAreaSelect.ColumnID,
				") and userStatus=0 ",
				strWhere
			}), null);
			this.Title = "其中45岁以上占比" + Math.Round((double)count * 100.0 / (double)this.AllSum, 2) + "%";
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
					text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "年龄统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				}
				dataTable = dataTable.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.hlDownload.Text = "年龄统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x000569F4 File Offset: 0x00054BF4
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00056A04 File Offset: 0x00054C04
		private string GetStrWhere()
		{
			if (this.DDLSex.SelectedValue != "-1")
			{
				this.strWhere = this.strWhere + " and Sex = '" + this.DDLSex.SelectedValue + "'";
			}
			if (this.ddlTj.SelectedValue != "-1")
			{
				this.strWhere = this.strWhere + " and IsPassSchool=1 and userid in (select userid from userinfos_teacher where IsSuperTeacher=" + this.ddlTj.SelectedValue + ")";
			}
			if (this.ddlXingZhi.SelectedValue != "-1")
			{
				this.strWhere = this.strWhere + " and IsMinBan=" + this.ddlXingZhi.SelectedValue;
			}
			return this.strWhere;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00056AC9 File Offset: 0x00054CC9
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00056AD7 File Offset: 0x00054CD7
		protected void ddlHeaderXueKe_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00056AE5 File Offset: 0x00054CE5
		protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00056AF3 File Offset: 0x00054CF3
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00056B01 File Offset: 0x00054D01
		protected void DDLSex_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00056B10 File Offset: 0x00054D10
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

		// Token: 0x06000490 RID: 1168 RVA: 0x00056B94 File Offset: 0x00054D94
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

		// Token: 0x06000491 RID: 1169 RVA: 0x00056C50 File Offset: 0x00054E50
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

		// Token: 0x06000492 RID: 1170 RVA: 0x00056D36 File Offset: 0x00054F36
		protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
			}
		}

		// Token: 0x04000923 RID: 2339
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x04000924 RID: 2340
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000925 RID: 2341
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000926 RID: 2342
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000927 RID: 2343
		private YunEdu.BLL.Other_Users bllother = new YunEdu.BLL.Other_Users();

		// Token: 0x04000928 RID: 2344
		private YunEdu.Model.Other_Users modelother = new YunEdu.Model.Other_Users();

		// Token: 0x04000929 RID: 2345
		private YunEdu.BLL.Train_Infos bllTrainInfo = new YunEdu.BLL.Train_Infos();

		// Token: 0x0400092A RID: 2346
		private YunEdu.Model.Train_Infos modelTrainInfo = new YunEdu.Model.Train_Infos();

		// Token: 0x0400092B RID: 2347
		private YunEdu.BLL.UserInfo_KaoHes bllKaoHe = new YunEdu.BLL.UserInfo_KaoHes();

		// Token: 0x0400092C RID: 2348
		private YunEdu.Model.UserInfo_KaoHes modelKaoHe = new YunEdu.Model.UserInfo_KaoHes();

		// Token: 0x0400092D RID: 2349
		private YunEdu.BLL.Train_Users bllTrainUser = new YunEdu.BLL.Train_Users();

		// Token: 0x0400092E RID: 2350
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400092F RID: 2351
		private IList<YunEdu.Model.Site_Dictionary> dicts;

		// Token: 0x04000930 RID: 2352
		private string _id = "";

		// Token: 0x04000931 RID: 2353
		private string _openWebFileServerUrl = "";

		// Token: 0x04000932 RID: 2354
		private string _areaColumnId = "0";

		// Token: 0x04000933 RID: 2355
		private string strWhere = "";

		// Token: 0x04000934 RID: 2356
		public string xData = "";

		// Token: 0x04000935 RID: 2357
		public int AllSum;

		// Token: 0x04000936 RID: 2358
		public new string Title;

		// Token: 0x04000937 RID: 2359
		protected HtmlForm form1;

		// Token: 0x04000938 RID: 2360
		protected DropDownList ddlPageSize;

		// Token: 0x04000939 RID: 2361
		protected DropDownList S1;

		// Token: 0x0400093A RID: 2362
		protected DropDownList S2;

		// Token: 0x0400093B RID: 2363
		protected DropDownList S3;

		// Token: 0x0400093C RID: 2364
		protected DropDownList ddlChildSchool;

		// Token: 0x0400093D RID: 2365
		protected HiddenField hdSchoolId;

		// Token: 0x0400093E RID: 2366
		protected DropDownList ddlTj;

		// Token: 0x0400093F RID: 2367
		protected DropDownList DDLSex;

		// Token: 0x04000940 RID: 2368
		protected DropDownList ddlXingZhi;

		// Token: 0x04000941 RID: 2369
		protected CheckBox chxIsGraphic;

		// Token: 0x04000942 RID: 2370
		protected Button btnSearch;

		// Token: 0x04000943 RID: 2371
		protected GridView GridView1;

		// Token: 0x04000944 RID: 2372
		protected HtmlGenericControl container;

		// Token: 0x04000945 RID: 2373
		protected HyperLink hlDownload;

		// Token: 0x04000946 RID: 2374
		protected Label lblMessage;
	}
}
