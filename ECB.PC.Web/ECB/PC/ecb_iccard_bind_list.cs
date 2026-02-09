using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200002C RID: 44
	public class ecb_iccard_bind_list : AdminCommonJC
	{
		// Token: 0x060000EF RID: 239 RVA: 0x00014C5C File Offset: 0x00012E5C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				bool flag2 = !base.RoleLevel.Contains(4.ToString());
				if (flag2)
				{
					this.Area_Class.UserId = base.UserId;
					this.Area_Class.RoleLevel = base.RoleLevel;
				}
				this.Area_Class.IsTermEnable = false;
				DataTable dataSource = new YunEdu.BLL.JC_Department().GetList("Columnpath+'|' LIKE '" + base.modelAreaUser.ColumnPath + "|%'").Tables[0];
				this.ddlDept.DataSource = dataSource;
				this.ddlDept.DataTextField = "DeptName";
				this.ddlDept.DataValueField = "ID";
				this.ddlDept.DataBind();
				this.ddlDept.Items.Insert(0, new ListItem("==请选择==", "-1"));
				this.Bind();
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00014D74 File Offset: 0x00012F74
		private void Bind()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = this.blliccard.List(where).Tables[0].Rows.Count;
			this.gvInfo.DataSource = this.blliccard.List(where, (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00014E0C File Offset: 0x0001300C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'");
			bool flag = !string.IsNullOrEmpty(this.Area_Class.ClassId);
			if (flag)
			{
				stringBuilder.AppendFormat(" and A.ClassID='{0}' ", DataSecurity.FilteSQLStrAll(this.Area_Class.ClassId));
			}
			bool flag2 = !string.IsNullOrEmpty(this.Area_Class.GradeId);
			if (flag2)
			{
				stringBuilder.AppendFormat(" and A.GradeId='{0}' ", DataSecurity.FilteSQLStrAll(this.Area_Class.GradeId));
			}
			bool flag3 = this.ddlDept.SelectedValue != "-1";
			if (flag3)
			{
				stringBuilder.AppendFormat(" and A.DeptId='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlDept.SelectedValue));
			}
			bool flag4 = this.txtSearch.Text.Trim() != "";
			if (flag4)
			{
				stringBuilder.AppendFormat(" and (A.CardNo like '%{0}%' or A.CName like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			bool flag5 = this.ddlRole.SelectedValue != "-1";
			if (flag5)
			{
				stringBuilder.AppendFormat(" and A.shenfn='{0}' ", (this.ddlRole.SelectedValue == "0") ? "学生" : "教师");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00014F80 File Offset: 0x00013180
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00014F80 File Offset: 0x00013180
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00014F8C File Offset: 0x0001318C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				this.modeliccard = this.blliccard.GetModel(dataRowView["CardNo"].ToString());
				Label label = (Label)e.Row.FindControl("lblUpdateTime");
				label.Text = this.modeliccard.UpdateTime.Value.ToString("yyyy-MM-dd");
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00015020 File Offset: 0x00013220
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null && checkBox.Checked;
				if (flag)
				{
					string cardNo = this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString();
					this.modeliccard = this.blliccard.GetModel(cardNo);
					bool flag2 = this.modeliccard != null;
					if (flag2)
					{
						bool flag3 = this.blliccard.Delete(cardNo);
						if (flag3)
						{
							MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
						}
					}
				}
			}
			this.Bind();
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00015128 File Offset: 0x00013328
		protected void btnDownloadTemplete_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("IC卡绑定模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/ECB.PC/template/IC卡绑定模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0001519C File Offset: 0x0001339C
		protected void btnDaoRu_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				bool flag = this.fuExcel.PostedFile != null && this.fuExcel.PostedFile.FileName.Length > 0;
				if (flag)
				{
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuExcel, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					int num = 0;
					DataTable excelData = DataToExcel.getExcelData(uploadFileInfo.AbsolutePath, out num);
					bool flag2 = excelData.Columns.IndexOf("姓名") < 0;
					if (flag2)
					{
						stringBuilder.Append("表格中不包含列标题【姓名】!");
					}
					bool flag3 = excelData.Columns.IndexOf(this.CardNo) < 0;
					if (flag3)
					{
						stringBuilder.Append("表格中不包含列标题【" + this.CardNo + "】!");
					}
					bool flag4 = excelData.Columns.IndexOf("卡号") < 0;
					if (flag4)
					{
						stringBuilder.Append("表格中不包含列标题【卡号】!");
					}
					bool flag5 = stringBuilder.Length > 0;
					if (flag5)
					{
						this.lblMessage.Text = stringBuilder.ToString();
					}
					else
					{
						this.ImportData(excelData);
					}
				}
				else
				{
					MessageBox.Show(this, "请选择xls格式的Excel文件!");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00015314 File Offset: 0x00013514
		private void ImportData(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			bool flag = dt.Columns.Contains("导入结果");
			if (flag)
			{
				dt.Columns.Remove("导入结果");
			}
			dt.Columns.Add("导入结果");
			for (int i = dt.Rows.Count - 1; i >= 0; i--)
			{
				DataRow dataRow = dt.Rows[i];
				Guid guid = Guid.Empty;
				bool flag2 = dataRow["卡号"].ToString().Length == 0;
				if (flag2)
				{
					dataRow["导入结果"] = "卡号为空";
				}
				else
				{
					YunEdu.Model.aspnet_Membership modelByIdCardNo = this.bllMembership.GetModelByIdCardNo(dataRow[this.CardNo].ToString().Trim().ToUpper());
					YunEdu.Model.JC_StudentInfos modelByUserName = this.bllStudent.GetModelByUserName(dataRow[this.CardNo].ToString().Trim());
					bool flag3 = modelByIdCardNo != null;
					if (flag3)
					{
						guid = modelByIdCardNo.UserId;
					}
					else
					{
						bool flag4 = modelByUserName != null;
						if (flag4)
						{
							guid = modelByUserName.ID;
						}
						else
						{
							bool flag5 = dt.Columns.Contains("班级");
							if (flag5)
							{
								DataTable dataTable = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new string[]
								{
									" ClassID in (select ID from JC_ClassInfos where ClassName='",
									dataRow["班级"].ToString(),
									"' and  SchoolId='",
									base.modelAreaUser.ColumnID.ToString(),
									"' and SchoolYear='",
									new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID).SchoolYear,
									"') AND StudentName='",
									dataRow["姓名"].ToString(),
									"'"
								})).Tables[0];
								bool flag6 = dataTable.Rows.Count == 1;
								if (flag6)
								{
									guid = new Guid(dataTable.Rows[0]["ID"].ToString());
								}
							}
						}
					}
					bool flag7 = guid == Guid.Empty;
					if (flag7)
					{
						dataRow["导入结果"] = string.Concat(new string[]
						{
							"系统中不存在",
							dataRow["姓名"].ToString(),
							"[",
							this.CardNo,
							"]"
						});
					}
					else
					{
						this.blliccard.Delete(guid);
						string text = dataRow["卡号"].ToString().Trim();
						string text2 = "";
						bool @checked = this.cboxQF.Checked;
						if (@checked)
						{
							long num2;
							bool flag8 = long.TryParse(text, out num2);
							if (flag8)
							{
								text = num2.ToString("X");
							}
							bool flag9 = text.Length % 2 != 0;
							if (flag9)
							{
								text = "0" + text;
							}
							for (int j = text.Length / 2; j > 0; j--)
							{
								text2 += text.Substring(j * 2 - 2, 2);
							}
							text2 = Convert.ToInt64(text2, 16).ToString();
						}
						else
						{
							long num3;
							bool flag10 = long.TryParse(text, out num3);
							if (flag10)
							{
								text2 = num3.ToString();
							}
							else
							{
								text2 = Convert.ToInt64(text, 16).ToString();
							}
						}
						string cardNo = text2;
						this.blliccard.Delete(cardNo);
						ECB.PC.Model.ecb_iccard_bind ecb_iccard_bind = new ECB.PC.Model.ecb_iccard_bind();
						ecb_iccard_bind.CardNo = cardNo;
						ecb_iccard_bind.ColumnId = base.modelAreaUser.ColumnID;
						ecb_iccard_bind.ColumnPath = base.modelAreaUser.ColumnPath;
						ecb_iccard_bind.Id = Guid.NewGuid();
						ecb_iccard_bind.UpdateTime = new DateTime?(DateTime.Now);
						ecb_iccard_bind.UpdateUser = new Guid(base.UserId);
						ecb_iccard_bind.UserId = guid;
						bool flag11 = this.blliccard.Add(ecb_iccard_bind);
						if (flag11)
						{
							dt.Rows.RemoveAt(i);
							num++;
						}
					}
				}
			}
			this.Bind();
			bool flag12 = num > 0;
			if (flag12)
			{
				this.lblMessage.Text = "导入成功" + num.ToString() + "条";
			}
			else
			{
				this.lblMessage.Text = "导入失败";
			}
			bool flag13 = dt.Rows.Count > 0;
			if (flag13)
			{
				string text3 = string.Concat(new string[]
				{
					"/UserFiles/Temp/",
					base.UserName,
					"/批量绑定结果",
					DateTime.Now.ToString().Trim().Replace("-", "_").Replace(":", "_").Replace(" ", "_"),
					".xls"
				});
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dt, "", text3, rootPath);
				this.hlDownload.Text = "批量绑定结果，请点击链接下载";
				this.hlDownload.NavigateUrl = text3;
				MessageBox.ResponseScript(this, "layer.msg('请点击链接地址下载批量绑定结果！')");
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00015894 File Offset: 0x00013A94
		protected void btnExport_Click(object sender, EventArgs e)
		{
			DataTable dataTable = this.blliccard.ExportList(this.GetWhere()).Tables[0];
			bool flag = dataTable.Rows.Count > 0;
			if (flag)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "IC卡号列表.xls";
				DataToExcel.ExportEasy(dataTable, "绑定人,卡号,班级(部门)", text, base.Server.MapPath("/"));
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("IC卡号列表.xls"));
				base.Response.TransmitFile(base.Server.MapPath(text));
			}
			else
			{
				MessageBox.Show(this, "没有可导出的数据!");
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0001597C File Offset: 0x00013B7C
		public bool IsHexadecimal(string str)
		{
			return Regex.IsMatch(str, "([A-F][a-f][0-9])+$");
		}

		// Token: 0x0400026E RID: 622
		private ECB.PC.Model.ecb_iccard_bind modeliccard = new ECB.PC.Model.ecb_iccard_bind();

		// Token: 0x0400026F RID: 623
		private ECB.PC.BLL.ecb_iccard_bind blliccard = new ECB.PC.BLL.ecb_iccard_bind();

		// Token: 0x04000270 RID: 624
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000271 RID: 625
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000272 RID: 626
		private string CardNo = "身份证号/学籍号";

		// Token: 0x04000273 RID: 627
		protected HtmlForm form1;

		// Token: 0x04000274 RID: 628
		protected Panel pnlPage;

		// Token: 0x04000275 RID: 629
		protected Panel Panel1;

		// Token: 0x04000276 RID: 630
		protected Area_Class Area_Class;

		// Token: 0x04000277 RID: 631
		protected HiddenField hidClassId;

		// Token: 0x04000278 RID: 632
		protected HiddenField hidGradeId;

		// Token: 0x04000279 RID: 633
		protected DropDownList ddlRole;

		// Token: 0x0400027A RID: 634
		protected DropDownList ddlDept;

		// Token: 0x0400027B RID: 635
		protected TextBox txtSearch;

		// Token: 0x0400027C RID: 636
		protected Button btnSearch;

		// Token: 0x0400027D RID: 637
		protected HtmlInputButton btnAdd;

		// Token: 0x0400027E RID: 638
		protected Button btnDelete;

		// Token: 0x0400027F RID: 639
		protected CheckBox cboxQF;

		// Token: 0x04000280 RID: 640
		protected Button btnDownloadTemplete;

		// Token: 0x04000281 RID: 641
		protected FileUpload fuExcel;

		// Token: 0x04000282 RID: 642
		protected Button btnDaoRu;

		// Token: 0x04000283 RID: 643
		protected Button btnExport;

		// Token: 0x04000284 RID: 644
		protected GridView gvInfo;

		// Token: 0x04000285 RID: 645
		protected AspNetPager AspNetPager1;

		// Token: 0x04000286 RID: 646
		protected Label lblMessage;

		// Token: 0x04000287 RID: 647
		protected HyperLink hlDownload;
	}
}
