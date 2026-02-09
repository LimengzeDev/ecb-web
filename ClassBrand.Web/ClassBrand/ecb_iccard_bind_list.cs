using System;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x0200000D RID: 13
	public class ecb_iccard_bind_list : AdminCommonJC
	{
		// Token: 0x0600004B RID: 75 RVA: 0x00006C50 File Offset: 0x00004E50
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00006C74 File Offset: 0x00004E74
		private void Bind()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = this.blliccard.List(where).Tables[0].Rows.Count;
			this.gvInfo.DataSource = this.blliccard.List(where, (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00006D0C File Offset: 0x00004F0C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (this.ddlPosition.SelectedValue == "1")
			{
				stringBuilder.AppendFormat(" and A.Position='学生' ", new object[0]);
			}
			if (this.ddlPosition.SelectedValue == "2")
			{
				stringBuilder.AppendFormat(" and A.Position='教师' ", new object[0]);
			}
			if (this.txtSearch.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" and A.CardNo='{0}' or A.UpdateUser='{0}' or charindex('{0}',A.Dep)>0 ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00006DD3 File Offset: 0x00004FD3
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00006DDD File Offset: 0x00004FDD
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00006DE8 File Offset: 0x00004FE8
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				this.modeliccard = this.blliccard.GetModel(dataRowView["CardNo"].ToString());
				Label label = (Label)e.Row.FindControl("lblUpdateTime");
				label.Text = this.modeliccard.UpdateTime.Value.ToString("yyyy-MM-dd");
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00006E80 File Offset: 0x00005080
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					string cardNo = this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString();
					this.modeliccard = this.blliccard.GetModel(cardNo);
					if (this.modeliccard != null)
					{
						if (this.blliccard.Delete(cardNo))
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

		// Token: 0x06000052 RID: 82 RVA: 0x00006F9C File Offset: 0x0000519C
		protected void btnDownloadTemplete_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("IC卡绑定模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/ClassBrand/template/IC卡绑定模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00007010 File Offset: 0x00005210
		protected void btnDaoRu_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuExcel.PostedFile != null && this.fuExcel.PostedFile.FileName.Length > 0)
				{
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuExcel, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					int num = 0;
					DataTable excelData = DataToExcel.getExcelData(uploadFileInfo.AbsolutePath, out num);
					if (excelData.Columns.IndexOf("姓名") < 0)
					{
						stringBuilder.Append("表格中不包含列标题【姓名】!");
					}
					if (excelData.Columns.IndexOf(this.CardNo) < 0)
					{
						stringBuilder.Append("表格中不包含列标题【" + this.CardNo + "】!");
					}
					if (excelData.Columns.IndexOf("卡号") < 0)
					{
						stringBuilder.Append("表格中不包含列标题【卡号】!");
					}
					if (stringBuilder.Length > 0)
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

		// Token: 0x06000054 RID: 84 RVA: 0x0000719C File Offset: 0x0000539C
		private void ImportData(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			if (dt.Columns.Contains("导入结果"))
			{
				dt.Columns.Remove("导入结果");
			}
			dt.Columns.Add("导入结果");
			for (int i = dt.Rows.Count - 1; i >= 0; i--)
			{
				DataRow dataRow = dt.Rows[i];
				Guid guid = Guid.Empty;
				if (dataRow[this.CardNo].ToString().Length == 0)
				{
					dataRow["导入结果"] = this.CardNo + "为空";
				}
				else if (dataRow["卡号"].ToString().Length == 0)
				{
					dataRow["导入结果"] = "卡号为空";
				}
				else
				{
					YunEdu.Model.aspnet_Membership modelByIdCardNo = this.bllMembership.GetModelByIdCardNo(dataRow[this.CardNo].ToString().Trim().ToUpper());
					if (modelByIdCardNo != null)
					{
						guid = modelByIdCardNo.UserId;
					}
					else
					{
						YunEdu.Model.JC_StudentInfos modelByUserName = this.bllStudent.GetModelByUserName(dataRow[this.CardNo].ToString().Trim());
						if (modelByUserName != null)
						{
							guid = modelByUserName.ID;
						}
					}
					if (guid == Guid.Empty)
					{
						dataRow["导入结果"] = "系统中不存在" + this.CardNo;
					}
					else if (!Regex.IsMatch(dataRow["卡号"].ToString().Trim(), "^[0-9]*$"))
					{
						dataRow["导入结果"] = "卡号有误";
					}
					else
					{
						this.blliccard.Delete(guid);
						this.blliccard.Delete(dataRow["卡号"].ToString().Trim());
						ClassBrand.Model.ecb_iccard_bind ecb_iccard_bind = new ClassBrand.Model.ecb_iccard_bind();
						ecb_iccard_bind.CardNo = dataRow["卡号"].ToString().Trim();
						ecb_iccard_bind.ColumnId = base.modelAreaUser.ColumnID;
						ecb_iccard_bind.ColumnPath = base.modelAreaUser.ColumnPath;
						ecb_iccard_bind.Id = Guid.NewGuid();
						ecb_iccard_bind.UpdateTime = new DateTime?(DateTime.Now);
						ecb_iccard_bind.UpdateUser = new Guid(base.UserId);
						ecb_iccard_bind.UserId = guid;
						if (this.blliccard.Add(ecb_iccard_bind))
						{
							dt.Rows.RemoveAt(i);
							num++;
						}
					}
				}
			}
			this.Bind();
			if (num > 0)
			{
				this.lblMessage.Text = "导入成功" + num + "条";
			}
			else
			{
				this.lblMessage.Text = "导入失败";
			}
			if (dt.Rows.Count > 0)
			{
				string text = string.Concat(new string[]
				{
					"/UserFiles/Temp/",
					base.UserName,
					"/批量绑定结果",
					DateTime.Now.ToString().Trim().Replace("-", "_").Replace(":", "_").Replace(" ", "_"),
					".xls"
				});
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dt, "", text, rootPath);
				this.hlDownload.Text = "批量绑定结果，请点击链接下载";
				this.hlDownload.NavigateUrl = text;
				MessageBox.ResponseScript(this, "layer.msg('请点击链接地址下载批量绑定结果！')");
			}
		}

		// Token: 0x04000091 RID: 145
		private ClassBrand.Model.ecb_iccard_bind modeliccard = new ClassBrand.Model.ecb_iccard_bind();

		// Token: 0x04000092 RID: 146
		private ClassBrand.BLL.ecb_iccard_bind blliccard = new ClassBrand.BLL.ecb_iccard_bind();

		// Token: 0x04000093 RID: 147
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000094 RID: 148
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000095 RID: 149
		private string CardNo = "身份证号/学籍号";

		// Token: 0x04000096 RID: 150
		protected HtmlForm form1;

		// Token: 0x04000097 RID: 151
		protected Panel pnlPage;

		// Token: 0x04000098 RID: 152
		protected Panel Panel1;

		// Token: 0x04000099 RID: 153
		protected DropDownList ddlPosition;

		// Token: 0x0400009A RID: 154
		protected TextBox txtSearch;

		// Token: 0x0400009B RID: 155
		protected Button btnSearch;

		// Token: 0x0400009C RID: 156
		protected HtmlInputButton btnAdd;

		// Token: 0x0400009D RID: 157
		protected Button btnDelete;

		// Token: 0x0400009E RID: 158
		protected Button btnDownloadTemplete;

		// Token: 0x0400009F RID: 159
		protected FileUpload fuExcel;

		// Token: 0x040000A0 RID: 160
		protected Button btnDaoRu;

		// Token: 0x040000A1 RID: 161
		protected GridView gvInfo;

		// Token: 0x040000A2 RID: 162
		protected AspNetPager AspNetPager1;

		// Token: 0x040000A3 RID: 163
		protected Label lblMessage;

		// Token: 0x040000A4 RID: 164
		protected HyperLink hlDownload;
	}
}
