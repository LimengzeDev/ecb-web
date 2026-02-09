using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NXWRZ.BLL;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x0200001E RID: 30
	public class nxwrz_stat_day : AdminCommonJC
	{
		// Token: 0x060000BA RID: 186 RVA: 0x00011748 File Offset: 0x0000F948
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.txtDateTime.Text = DateTime.Now.AddDays(-1.0).ToString("yyyy-MM-dd");
				DataTable dataSource = new DataTable();
				if (base.RoleLevel.Contains(4.ToString()))
				{
					dataSource = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString()).Tables[0];
				}
				else
				{
					dataSource = new YunEdu.BLL.JC_Subjects().GetTeachGrade(base.modelAreaUser.ColumnID, base.UserName).Tables[0];
				}
				this.ddlGrade.DataTextField = "GradeName";
				this.ddlGrade.DataValueField = "ID";
				this.ddlGrade.DataSource = dataSource;
				this.ddlGrade.DataBind();
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00011834 File Offset: 0x0000FA34
		protected void btnXE_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Now;
			if (!string.IsNullOrEmpty(this.txtDateTime.Text))
			{
				DateTime.TryParse(this.txtDateTime.Text, out now);
			}
			if (this.bllMonth.GetModel(base.modelAreaUser.ColumnID, now) == null)
			{
				MessageBox.Show(this, "当前月没有数据,请添加值周月！");
				return;
			}
			DataTable dataTable;
			if (base.RoleLevel.Contains(4.ToString()))
			{
				dataTable = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString()).Tables[0];
			}
			else
			{
				dataTable = new YunEdu.BLL.JC_Subjects().GetTeachGrade(base.modelAreaUser.ColumnID, base.UserName).Tables[0];
			}
			DataTable dataTable2 = this.bllRecord.GetList(string.Format("ColumnId='{0}' and convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{1}',120) and ItemScore<>-1", base.modelAreaUser.ColumnID, now.ToString("yyyy-MM-dd"))).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0 && dataTable2.Rows.Count > 0)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + now.ToString("yyyy-MM-dd") + "校务日志日统计表.xls";
				HSSFWorkbook hssfworkbook = new HSSFWorkbook();
				IDataFormat dataFormat = hssfworkbook.CreateDataFormat();
				HSSFCellStyle hssfcellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
				hssfcellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
				hssfcellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
				hssfcellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
				hssfcellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
				hssfcellStyle.VerticalAlignment = VerticalAlignment.CENTER;
				hssfcellStyle.Alignment = HorizontalAlignment.CENTER;
				hssfcellStyle.WrapText = true;
				hssfcellStyle.DataFormat = dataFormat.GetFormat("@");
				HSSFFont hssffont = (HSSFFont)hssfworkbook.CreateFont();
				hssffont.FontHeight = 200.0;
				hssfcellStyle.SetFont(hssffont);
				string teachClassIds = new YunEdu.BLL.JC_Subjects().GetTeachClassIds(base.modelAreaUser.ColumnID, base.UserName, "");
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Guid guid = new Guid(dataRow["ID"].ToString());
					YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(guid);
					string gradeName = model.GradeName;
					NXWRZ.Model.nxwrz_dutys model2 = this.bllDuty.GetModel(guid, now);
					if (model2 != null && dataTable2.Select("GradeId='" + guid + "'").Length > 0)
					{
						ISheet sheet = hssfworkbook.CreateSheet(gradeName);
						DataTable dataTable3;
						if (base.RoleLevel.Contains(7.ToString()))
						{
							dataTable3 = this.bllItems.GetList(0, string.Concat(new object[]
							{
								"(GradeCode='",
								model.GradeCode,
								"' or GradeCode='') and Description<>'请假人数' and Category=0 and ColumnId=",
								model.SchoolColumnId
							}), "OrderId").Tables[0];
						}
						else
						{
							dataTable3 = this.bllItems.GetList(0, string.Concat(new object[]
							{
								"(GradeCode='",
								model.GradeCode,
								"' or GradeCode='') and Category=0 and ColumnId=",
								model.SchoolColumnId
							}), "OrderId").Tables[0];
						}
						bool flag = this.bllDuty_user.GetRecordCount(string.Format("DutyId='{0}' and UserId='{1}'", model2.Id, base.UserId)) > 0;
						int num = dataTable3.Rows.Count + 2;
						for (int i = 0; i < num; i++)
						{
							sheet.SetColumnWidth(i, 5120);
						}
						HSSFRow hssfrow = (HSSFRow)sheet.CreateRow(0);
						for (int j = 0; j < num; j++)
						{
							HSSFCell hssfcell = (HSSFCell)hssfrow.CreateCell(j);
						}
						hssfrow.GetCell(0).SetCellValue(now.ToString("yyyy-MM-dd   ") + gradeName + "校务日志日统计");
						hssfrow.Height = 700;
						sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, num - 1));
						HSSFCellStyle hssfcellStyle2 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
						hssfcellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
						hssfcellStyle2.Alignment = HorizontalAlignment.CENTER;
						HSSFFont hssffont2 = (HSSFFont)hssfworkbook.CreateFont();
						hssffont2.FontHeight = 400.0;
						hssfcellStyle2.SetFont(hssffont2);
						hssfrow.GetCell(0).CellStyle = hssfcellStyle2;
						HSSFRow hssfrow2 = (HSSFRow)sheet.CreateRow(1);
						hssfrow2.Height = 630;
						for (int k = 0; k < num; k++)
						{
							HSSFCell hssfcell2 = (HSSFCell)hssfrow2.CreateCell(k);
							hssfcell2.CellStyle = hssfcellStyle;
						}
						hssfrow2.GetCell(0).SetCellValue("班级");
						hssfrow2.GetCell(1).SetCellValue("总人数");
						for (int l = 0; l < dataTable3.Rows.Count; l++)
						{
							hssfrow2.GetCell(l + 2).SetCellValue(dataTable3.Rows[l]["Description"].ToString());
						}
						DataTable classTables;
						if (base.RoleLevel.Contains(4.ToString()) || flag)
						{
							classTables = this.bllRecord.GetClassTables(guid, now.ToString("yyyy-MM-dd"), "");
						}
						else
						{
							classTables = this.bllRecord.GetClassTables(guid, now.ToString("yyyy-MM-dd"), teachClassIds);
						}
						if (classTables != null)
						{
							for (int m = 0; m < classTables.Rows.Count; m++)
							{
								DataRow dataRow2 = classTables.Rows[m];
								HSSFRow hssfrow3 = (HSSFRow)sheet.CreateRow(m + 2);
								hssfrow3.Height = 360;
								this.CreateCellCustom(hssfrow3, hssfcellStyle, num);
								for (int n = 0; n < num; n++)
								{
									string cellValue = "";
									if (n == 0)
									{
										cellValue = dataRow2["ClassName"].ToString();
									}
									if (n == 1)
									{
										cellValue = dataRow2["TotalCount"].ToString();
									}
									if (n > 1 && n <= dataTable3.Rows.Count + 1)
									{
										DataRow[] array = dataTable2.Select(string.Concat(new object[]
										{
											"ClassId='",
											dataRow2["ClassId"].ToString(),
											"' and ItemId='",
											dataTable3.Rows[n - 2]["Id"],
											"'"
										}));
										if (array.Length > 0)
										{
											cellValue = array[0]["ItemScore"].ToString();
										}
									}
									hssfrow3.GetCell(n).SetCellValue(cellValue);
								}
							}
						}
					}
				}
				string text2 = base.Server.MapPath("/");
				foreach (string text3 in text.Split(new char[]
				{
					'/'
				}))
				{
					if (!text3.Equals("") && !text3.Contains(".") && !text3.Contains(":"))
					{
						text2 = text2 + "\\" + text3;
						if (!Directory.Exists(text2.Replace("\\\\", "\\")))
						{
							Directory.CreateDirectory(text2);
						}
					}
				}
				using (new MemoryStream())
				{
					using (FileStream fileStream = new FileStream((base.Server.MapPath("/") + text.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
					{
						hssfworkbook.Write(fileStream);
					}
				}
				MessageBox.ResponseScript(this, string.Concat(new string[]
				{
					"window.document.location.href='/Admin/download.aspx?path=",
					DESEncrypt.Encrypt(text),
					"&name=",
					DESEncrypt.Encrypt(now.ToString("yyyy-MM-dd") + "校务日志日统计表.xls"),
					"';layer.close();"
				}));
				return;
			}
			MessageBox.Show(this, "当前没有打分数据！");
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00012114 File Offset: 0x00010314
		private void CreateCellCustom(HSSFRow dr, HSSFCellStyle cellStyle, int num)
		{
			for (int i = 0; i < num; i++)
			{
				HSSFCell hssfcell = (HSSFCell)dr.CreateCell(i);
				hssfcell.SetCellType(CellType.STRING);
				hssfcell.CellStyle = cellStyle;
			}
		}

		// Token: 0x04000146 RID: 326
		private NXWRZ.BLL.nxwrz_duty_users bllDuty_user = new NXWRZ.BLL.nxwrz_duty_users();

		// Token: 0x04000147 RID: 327
		private NXWRZ.BLL.nxwrz_items bllItems = new NXWRZ.BLL.nxwrz_items();

		// Token: 0x04000148 RID: 328
		private NXWRZ.BLL.nxwrz_records bllRecord = new NXWRZ.BLL.nxwrz_records();

		// Token: 0x04000149 RID: 329
		private NXWRZ.BLL.nxwrz_dutys bllDuty = new NXWRZ.BLL.nxwrz_dutys();

		// Token: 0x0400014A RID: 330
		private NXWRZ.BLL.nxwrz_months bllMonth = new NXWRZ.BLL.nxwrz_months();

		// Token: 0x0400014B RID: 331
		protected HtmlForm form1;

		// Token: 0x0400014C RID: 332
		protected Panel pnlSearch;

		// Token: 0x0400014D RID: 333
		protected DropDownList ddlGrade;

		// Token: 0x0400014E RID: 334
		protected TextBox txtDateTime;

		// Token: 0x0400014F RID: 335
		protected Button btnXE;
	}
}
