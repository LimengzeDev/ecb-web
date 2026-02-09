using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using Wuqi.Webdiyer;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000133 RID: 307
	public class JC_Examineverify_province : AdminCommon
	{
		// Token: 0x0600085C RID: 2140 RVA: 0x000B7AD4 File Offset: 0x000B5CD4
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (!base.IsPostBack)
			{
				this.InitData();
				if (base.Request.QueryString["type"] != null)
				{
					if (base.Request.QueryString["type"] == "SH")
					{
						this.SH();
						return;
					}
					if (base.Request.QueryString["type"] == "SHAll")
					{
						this.SHAll();
						return;
					}
					if (base.Request.QueryString["type"] == "Cancel")
					{
						this.CH();
					}
				}
			}
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x000B7B88 File Offset: 0x000B5D88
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
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择附属学校", "", false);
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

		// Token: 0x0600085E RID: 2142 RVA: 0x000B803C File Offset: 0x000B623C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" IsOrg=0 and IsEnabledEdit=0 and IsPassSchool=1 and IsPassCounty=1 and IsPassCity=1 ");
			stringBuilder.Append(" and IsPassProvince=" + this.ddlIsPass.SelectedValue);
			if (!string.IsNullOrEmpty(this.ddlSubjectHeader.SelectedValue))
			{
				stringBuilder.Append(" and SubjectHeader like '%" + this.ddlSubjectHeader.SelectedValue + "%'");
			}
			if (!string.IsNullOrEmpty(this.ddlEliteTeacher.SelectedValue))
			{
				stringBuilder.Append(" and EliteTeacher like '%" + this.ddlEliteTeacher.SelectedValue + "%'");
			}
			if (!string.IsNullOrEmpty(this.ddlTGTeacher.SelectedValue))
			{
				stringBuilder.Append(" and TGTeacher=" + this.ddlTGTeacher.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.ddlSuperTeacher.SelectedValue))
			{
				stringBuilder.Append(" and IsSuperTeacher=" + this.ddlSuperTeacher.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.ddlGPNCTeacher.SelectedValue))
			{
				stringBuilder.Append(" and GPNCTeacher=" + this.ddlGPNCTeacher.SelectedValue);
			}
			string s = string.Empty;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				s = this.hidChildSchool.Value;
			}
			else
			{
				s = this.hidSchoolId.Value;
			}
			this.modelArea = this.bllArea.GetModel(int.Parse(s));
			if (this.modelArea != null && this.modelArea.ColumnPath != null)
			{
				stringBuilder.Append(" and ColumnPath like '" + this.modelArea.ColumnPath + "%'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x000B81EC File Offset: 0x000B63EC
		private void InitData()
		{
			try
			{
				if (this.ddlIsPass.SelectedValue == "1")
				{
					this.btnSH.Visible = false;
					this.btnSHAll.Visible = false;
					this.btnCancelSH.Visible = true;
				}
				else
				{
					this.btnSH.Visible = true;
					this.btnSHAll.Visible = true;
					this.btnCancelSH.Visible = false;
				}
				string where = this.GetWhere();
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("vw_UserinfoAndTeacher", where, null);
				this.gvData.DataSource = GetRecordByPageOrder.GetList("vw_UserinfoAndTeacher", "UserId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, "UserNo desc", null);
				this.gvData.DataBind();
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x000B82E0 File Offset: 0x000B64E0
		protected void ddlIsPass_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x000B82E8 File Offset: 0x000B64E8
		protected void ddlSubjectHeader_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x000B82F0 File Offset: 0x000B64F0
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x000B82F8 File Offset: 0x000B64F8
		protected void ddlTGTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x000B8300 File Offset: 0x000B6500
		protected void SH()
		{
			try
			{
				string text = base.Request.QueryString["comments"];
				string text2 = base.Request.QueryString["isPass"];
				DateTime now = DateTime.Now;
				string strWhere = base.Request.QueryString["where"];
				string modifyFields;
				string text3;
				if (text2 == "1")
				{
					modifyFields = "IsPassProvince;ProvincePassBy;ProvincePassTime;ProvincePassComments;LastEditBy;LastEditDate";
					text3 = string.Concat(new object[]
					{
						" IsPassProvince=",
						text2,
						",ProvincePassBy='",
						base.UserId,
						"',ProvincePassTime='",
						now,
						"',ProvincePassComments='",
						text,
						"', LastEditBy='",
						base.UserId,
						"',LastEditDate='",
						now,
						"' "
					});
				}
				else
				{
					modifyFields = "IsPassCity;CityPassBy;CitylPassTime;CityPassComments;LastEditBy;LastEditDate";
					text3 = string.Concat(new object[]
					{
						" IsPassCity=",
						text2,
						",CityPassBy='",
						base.UserId,
						"',CitylPassTime='",
						now,
						"',CityPassComments='",
						text,
						"', LastEditBy='",
						base.UserId,
						"',LastEditDate='",
						now,
						"' "
					});
				}
				GetRecordByPageOrder.Update("UserInfos", text3, strWhere, null);
				YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
				site_Logs.Add(new YunEdu.Model.Site_Logs
				{
					TbName = "UserInfos",
					PrimaryKeyValue = "批量",
					OtherKeyValue = "",
					ModifyFields = modifyFields,
					BeforeValue = "无",
					ModifiedValue = text3,
					UserID = new Guid(base.UserId),
					Module = "信息审核（批量）",
					UserIP = base.Request.UserHostAddress
				});
				base.Response.Write("审核成功！");
			}
			catch (Exception ex)
			{
				base.Response.Write(ex.Message);
			}
			base.Response.End();
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x000B857C File Offset: 0x000B677C
		protected void SHAll()
		{
			try
			{
				string text = base.Request.QueryString["comments"];
				string text2 = base.Request.QueryString["isPass"];
				DateTime now = DateTime.Now;
				string strWhere = base.Request.QueryString["where"];
				string modifyFields;
				string text3;
				if (text2 == "1")
				{
					modifyFields = "IsPassProvince;ProvincePassBy;ProvincePassTime;ProvincePassComments;LastEditBy;LastEditDate";
					text3 = string.Concat(new object[]
					{
						" IsPassProvince=",
						text2,
						",ProvincePassBy='",
						base.UserId,
						"',ProvincePassTime='",
						now,
						"',ProvincePassComments='",
						text,
						"', LastEditBy='",
						base.UserId,
						"',LastEditDate='",
						now,
						"' "
					});
				}
				else
				{
					modifyFields = "IsPassCity;CityPassBy;CitylPassTime;CityPassComments;LastEditBy;LastEditDate";
					text3 = string.Concat(new object[]
					{
						" IsPassCity=",
						text2,
						",CityPassBy='",
						base.UserId,
						"',CitylPassTime='",
						now,
						"',CityPassComments='",
						text,
						"', LastEditBy='",
						base.UserId,
						"',LastEditDate='",
						now,
						"' "
					});
				}
				GetRecordByPageOrder.Update("UserInfos", text3, strWhere, null);
				YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
				site_Logs.Add(new YunEdu.Model.Site_Logs
				{
					TbName = "UserInfos",
					PrimaryKeyValue = "批量",
					OtherKeyValue = "",
					ModifyFields = modifyFields,
					BeforeValue = "无",
					ModifiedValue = text3,
					UserID = new Guid(base.UserId),
					Module = "信息审核（全部）",
					UserIP = base.Request.UserHostAddress
				});
				base.Response.Write("审核成功！");
			}
			catch (Exception ex)
			{
				base.Response.Write(ex.Message);
			}
			base.Response.End();
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x000B87F8 File Offset: 0x000B69F8
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x000B8800 File Offset: 0x000B6A00
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				try
				{
					if (this.gvData.EditIndex == -1)
					{
						Label label = (Label)e.Row.FindControl("Label5");
						label.Text = this.bllArea.GetList(" ColumnPath='" + label.Text + "'").Tables[0].Rows[0]["AreaName"].ToString();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(this, ex.Message);
				}
			}
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x000B88B0 File Offset: 0x000B6AB0
		protected void btnExport_Click(object sender, EventArgs e)
		{
			string where = this.GetWhere();
			DataTable dataTable = GetRecordByPageOrder.GetListByVW("vw_UserinfoAndTeacher", 0, "*", where, "UserNo", null).Tables[0];
			dataTable = dataTable.DefaultView.ToTable(false, new string[]
			{
				"UserNo",
				"TName",
				"Sex",
				"SubjectHeader",
				"EliteTeacher",
				"IsSuperTeacher",
				"AreaName",
				"ColumnPath",
				"GPNCTeacher"
			});
			string text = base.UserName + "省级花名册" + DateTime.Now.ToShortTimeString();
			string text2 = ConfigHelper.GetConfigString("FileFolder") + DESEncrypt.Encrypt(text) + ".xls";
			string path = base.Server.MapPath(text2);
			this.excelUrl.NavigateUrl = text2;
			this.excelUrl.Text = "导出成功，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet();
			HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
			hssfrow.CreateCell(0).SetCellValue("编号");
			hssfrow.CreateCell(1).SetCellValue("姓名");
			hssfrow.CreateCell(2).SetCellValue("性别");
			hssfrow.CreateCell(3).SetCellValue("学科带头人");
			hssfrow.CreateCell(4).SetCellValue("骨干教师");
			hssfrow.CreateCell(5).SetCellValue("特级教师");
			hssfrow.CreateCell(6).SetCellValue("所属市");
			hssfrow.CreateCell(7).SetCellValue("所属县");
			hssfrow.CreateCell(8).SetCellValue("所属学校");
			hssfrow.CreateCell(9).SetCellValue("国培计划农村骨干教师");
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				hssfrow = (HSSFRow)hssfsheet.CreateRow(i + 1);
				for (int j = 0; j < 10; j++)
				{
					string text3 = dataTable.Rows[i][7].ToString();
					string[] array = text3.Split(new char[]
					{
						'|'
					});
					if (j == 3)
					{
						string text4 = "";
						if (dataTable.Rows[i][3].ToString().Contains("2"))
						{
							text4 += "省级学科带头人";
						}
						else if (dataTable.Rows[i][3].ToString().Contains("3"))
						{
							text4 += ",市级学科带头人";
						}
						else if (dataTable.Rows[i][3].ToString().Contains("4"))
						{
							text4 += ",县级学科带头人";
						}
						else if (dataTable.Rows[i][3].ToString().Contains("5"))
						{
							text4 += ",校级学科带头人";
						}
						else
						{
							text4 += "-";
						}
						hssfrow.CreateCell(j).SetCellValue(text4);
					}
					else if (j == 4)
					{
						string text5 = "";
						if (dataTable.Rows[i][4].ToString().Contains("2"))
						{
							text5 += "省级骨干教师";
						}
						else if (dataTable.Rows[i][4].ToString().Contains("3"))
						{
							text5 += ",市级骨干教师";
						}
						else if (dataTable.Rows[i][4].ToString().Contains("4"))
						{
							text5 += ",县级骨干教师";
						}
						else if (dataTable.Rows[i][4].ToString().Contains("5"))
						{
							text5 += ",校级骨干教师";
						}
						else
						{
							text5 += "-";
						}
						hssfrow.CreateCell(j).SetCellValue(text5);
					}
					else if (j == 5)
					{
						hssfrow.CreateCell(j).SetCellValue((dataTable.Rows[i][j].ToString() == "False") ? "否" : "是");
					}
					else if (j == 6)
					{
						string str = array[0] + "|" + array[1];
						hssfrow.CreateCell(j).SetCellValue(this.bllArea.GetModelList("ColumnPath='" + str + "'")[0].AreaName);
					}
					else if (j == 7)
					{
						string str2 = string.Concat(new string[]
						{
							array[0],
							"|",
							array[1],
							"|",
							array[2]
						});
						hssfrow.CreateCell(j).SetCellValue(this.bllArea.GetModelList("ColumnPath='" + str2 + "'")[0].AreaName);
					}
					else if (j == 8)
					{
						hssfrow.CreateCell(j).SetCellValue(dataTable.Rows[i][6].ToString());
					}
					else if (j == 9)
					{
						hssfrow.CreateCell(j).SetCellValue((dataTable.Rows[i][8].ToString() == "False") ? "否" : "是");
					}
					else
					{
						hssfrow.CreateCell(j).SetCellValue(dataTable.Rows[i][j].ToString());
					}
				}
			}
			using (new MemoryStream())
			{
				using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
				{
					hssfworkbook.Write(fileStream);
				}
			}
			MessageBox.Show(this, "导出成功，请点击页面下方的链接地址下载！");
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x000B8F24 File Offset: 0x000B7124
		private void CH()
		{
			try
			{
				string text = "撤回审核";
				string text2 = "0";
				DateTime now = DateTime.Now;
				string strWhere = base.Request.QueryString["where"];
				string text3 = "";
				string modifyFields = "";
				if (text2 == "0")
				{
					modifyFields = "IsPassProvince;ProvincePassBy;ProvincePassTime;ProvincePassComments;LastEditBy;LastEditDate";
					text3 = string.Concat(new object[]
					{
						" IsPassProvince=",
						text2,
						",ProvincePassBy='",
						base.UserId,
						"',ProvincePassTime='",
						now,
						"',ProvincePassComments='",
						text,
						"', LastEditBy='",
						base.UserId,
						"',LastEditDate='",
						now,
						"' "
					});
				}
				GetRecordByPageOrder.Update("UserInfos", text3, strWhere, null);
				YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
				site_Logs.Add(new YunEdu.Model.Site_Logs
				{
					TbName = "UserInfos",
					PrimaryKeyValue = "批量",
					OtherKeyValue = "",
					ModifyFields = modifyFields,
					BeforeValue = "无",
					ModifiedValue = text3,
					UserID = new Guid(base.UserId),
					Module = "信息撤回（批量）(省级)",
					UserIP = base.Request.UserHostAddress
				});
				base.Response.Write("撤销审核成功！");
			}
			catch (Exception ex)
			{
				base.Response.Write(ex.Message);
			}
			base.Response.End();
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x000B90EC File Offset: 0x000B72EC
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x000B90F4 File Offset: 0x000B72F4
		protected void ddlSuperTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x000B90FC File Offset: 0x000B72FC
		protected void ddlGPNCTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x04000FC8 RID: 4040
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000FC9 RID: 4041
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000FCA RID: 4042
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000FCB RID: 4043
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000FCC RID: 4044
		protected HtmlForm form1;

		// Token: 0x04000FCD RID: 4045
		protected Panel pnlAdminTop;

		// Token: 0x04000FCE RID: 4046
		protected Panel pnlArea;

		// Token: 0x04000FCF RID: 4047
		protected Panel pnlSchool;

		// Token: 0x04000FD0 RID: 4048
		protected DropDownList S1;

		// Token: 0x04000FD1 RID: 4049
		protected DropDownList S2;

		// Token: 0x04000FD2 RID: 4050
		protected DropDownList S3;

		// Token: 0x04000FD3 RID: 4051
		protected DropDownList ddlChildSchool;

		// Token: 0x04000FD4 RID: 4052
		protected DropDownList ddlIsPass;

		// Token: 0x04000FD5 RID: 4053
		protected DropDownList ddlSubjectHeader;

		// Token: 0x04000FD6 RID: 4054
		protected DropDownList ddlEliteTeacher;

		// Token: 0x04000FD7 RID: 4055
		protected DropDownList ddlTGTeacher;

		// Token: 0x04000FD8 RID: 4056
		protected DropDownList ddlSuperTeacher;

		// Token: 0x04000FD9 RID: 4057
		protected DropDownList ddlGPNCTeacher;

		// Token: 0x04000FDA RID: 4058
		protected Button btnSearch;

		// Token: 0x04000FDB RID: 4059
		protected GridView gvData;

		// Token: 0x04000FDC RID: 4060
		protected AspNetPager AspNetPager1;

		// Token: 0x04000FDD RID: 4061
		protected HtmlInputCheckBox chkAll1;

		// Token: 0x04000FDE RID: 4062
		protected Button btnSH;

		// Token: 0x04000FDF RID: 4063
		protected Button btnSHAll;

		// Token: 0x04000FE0 RID: 4064
		protected Button btnExport;

		// Token: 0x04000FE1 RID: 4065
		protected Button btnCancelSH;

		// Token: 0x04000FE2 RID: 4066
		protected HyperLink excelUrl;

		// Token: 0x04000FE3 RID: 4067
		protected Label Label1;

		// Token: 0x04000FE4 RID: 4068
		protected HiddenField hidSchoolId;

		// Token: 0x04000FE5 RID: 4069
		protected HiddenField hidChildSchool;

		// Token: 0x04000FE6 RID: 4070
		protected HiddenField hidValue;
	}
}
