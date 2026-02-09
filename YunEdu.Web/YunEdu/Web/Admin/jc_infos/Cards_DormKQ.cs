using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000058 RID: 88
	public class Cards_DormKQ : AdminCommonJC
	{
		// Token: 0x0600021E RID: 542 RVA: 0x000290D8 File Offset: 0x000272D8
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (!base.IsPostBack)
			{
				this.txtDate.Text = DateTime.Now.AddDays(-1.0).ToString("yyyy-MM-dd");
				this.InitDormKQ();
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00029128 File Offset: 0x00027328
		private void InitDormKQ()
		{
			DateTime date;
			if (DateTime.TryParse(this.txtDate.Text, out date))
			{
				DataTable dataTable = this.bllSendConfig.GetList(string.Format("IsSendSS=1 and TeacherNo='{0}'", base.UserName)).Tables[0];
				DataTable daysSendInfos = this.bllDormKq.GetDaysSendInfos(Convert.ToInt32(this.hidSchoolId.Value), date);
				DataTable dataTable2 = daysSendInfos.Clone();
				foreach (object obj in daysSendInfos.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataTable.Select(string.Format("GradeId='{0}' or GradeId='00000000-0000-0000-0000-000000000000'", dataRow["GradeId"])).Length > 0 || dataRow["TeacherNo"].ToString() == base.UserName || base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString()))
					{
						DataTable dataTable3 = JsonConvert.DeserializeObject<DataTable>(dataRow["Students"].ToString());
						if (dataTable3.Columns.Contains("Floor") && dataTable3.Columns.Contains("Room"))
						{
							DataView defaultView = dataTable3.DefaultView;
							defaultView.Sort = "Floor,Room";
							dataTable3 = defaultView.ToTable();
						}
						if (dataTable3.Rows.Count > 0)
						{
							StringBuilder stringBuilder = new StringBuilder();
							foreach (object obj2 in dataTable3.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								stringBuilder.Append(dataRow2["Name"]);
								if (dataTable3.Columns.Contains("Floor"))
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"(",
										dataRow2["Floor"].ToString(),
										"栋",
										dataRow2["Room"].ToString(),
										")"
									}));
								}
								stringBuilder.Append(",");
							}
							dataRow["Students"] = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
						}
						dataTable2.Rows.Add(dataRow.ItemArray);
					}
				}
				object obj3 = daysSendInfos.Compute("Sum(SendNum)", "");
				if (daysSendInfos.Rows.Count > 1)
				{
					this.lblTotal.Visible = true;
					this.lblTotal.Text = string.Concat(new object[]
					{
						date.Year,
						"年",
						date.Month,
						"月",
						date.Day,
						"日 共",
						obj3.ToString(),
						"人宿舍未归。"
					});
				}
				else
				{
					this.lblTotal.Visible = false;
				}
				this.gvInfo.DataSource = dataTable2;
				this.gvInfo.DataBind();
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x000294F8 File Offset: 0x000276F8
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				this.hidColumnPath.Value = base.modelAreaUser.ColumnPath;
			}
			else if (string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				this.hidColumnPath.Value = base.modelAreaUser.ColumnPath;
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modelArea == null)
				{
					return;
				}
				columnPath = this.modelArea.ColumnPath;
				this.hidColumnPath.Value = columnPath;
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
				else if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
					return;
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

		// Token: 0x06000221 RID: 545 RVA: 0x000299F9 File Offset: 0x00027BF9
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitDormKQ();
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00029A04 File Offset: 0x00027C04
		public string GetCName(string TeacherNo)
		{
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			YunEdu.Model.UserInfos modelByUserNo = userInfos.GetModelByUserNo(TeacherNo);
			if (modelByUserNo != null)
			{
				return modelByUserNo.TName;
			}
			return "";
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00029A30 File Offset: 0x00027C30
		protected void btnExport_Click(object sender, EventArgs e)
		{
			DataTable dataTable = this.ExportData(this.txtBeginDate.Text, this.txtEndDate.Text);
			if (dataTable.Rows.Count > 0)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "/宿舍考勤表.xls";
				string rootPath = base.Server.MapPath("/");
				this.ExportEasy(dataTable, text, rootPath);
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("宿舍考勤表.xls"));
				string filename = base.Server.MapPath(text);
				base.Response.TransmitFile(filename);
				return;
			}
			MessageBox.Show(this, "没有数据可以导出,请重新选择时间段！");
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00029B08 File Offset: 0x00027D08
		private DataTable ExportData(string strBegin, string strEnd)
		{
			DataTable dataTable = new DataTable();
			if (string.IsNullOrEmpty(strBegin) || string.IsNullOrEmpty(strEnd))
			{
				return dataTable;
			}
			DataTable dataTable2 = this.bllSendConfig.GetList(string.Format("IsSendSS=1 and TeacherNo='{0}'", base.UserName)).Tables[0];
			DataTable daysSendInfos = this.bllDormKq.GetDaysSendInfos(Convert.ToInt32(this.hidSchoolId.Value), Convert.ToDateTime(strBegin), Convert.ToDateTime(strEnd).AddDays(1.0));
			dataTable = daysSendInfos.Clone();
			foreach (object obj in daysSendInfos.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataTable2.Select(string.Format("GradeId='{0}' or GradeId='00000000-0000-0000-0000-000000000000'", dataRow["GradeId"])).Length > 0 || dataRow["TeacherNo"].ToString() == base.UserName || base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString()))
				{
					DataTable dataTable3 = JsonConvert.DeserializeObject<DataTable>(dataRow["Students"].ToString());
					if (dataTable3.Rows.Count > 0)
					{
						StringBuilder stringBuilder = new StringBuilder();
						foreach (object obj2 in dataTable3.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							stringBuilder.Append(dataRow2["Name"]);
							stringBuilder.Append(",");
						}
						dataRow["Students"] = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
					}
					dataTable.Rows.Add(dataRow.ItemArray);
				}
			}
			return dataTable;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00029D6C File Offset: 0x00027F6C
		private void ExportEasy(DataTable Data, string strFileName, string rootPath)
		{
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			HSSFCellStyle hssfcellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
			hssfcellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.VerticalAlignment = VerticalAlignment.CENTER;
			hssfcellStyle.Alignment = HorizontalAlignment.LEFT;
			hssfcellStyle.WrapText = true;
			HSSFFont hssffont = (HSSFFont)hssfworkbook.CreateFont();
			hssffont.FontHeight = 289.0;
			DataTable dataTable = this.bllClass.GetListByOrder(this.hidSchoolId.Value).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow[] array = Data.Select(string.Format("ClassID='{0}'", dataRow["ClassID"]));
				if (array.Length > 0)
				{
					HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet(dataRow["ClassName"].ToString());
					hssfsheet.SetColumnWidth(0, 3072);
					hssfsheet.SetColumnWidth(1, 23040);
					hssfsheet.SetColumnWidth(2, 1536);
					HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
					hssfrow.Height = 520;
					hssfrow.CreateCell(0).SetCellValue(dataRow["ClassName"].ToString() + "宿舍考勤统计");
					hssfsheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, 2));
					HSSFCellStyle hssfcellStyle2 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
					hssfcellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
					hssfcellStyle2.Alignment = HorizontalAlignment.CENTER;
					HSSFFont hssffont2 = (HSSFFont)hssfworkbook.CreateFont();
					hssffont2.FontHeight = 480.0;
					hssffont2.Boldweight = 700;
					hssfcellStyle2.SetFont(hssffont2);
					hssfrow.GetCell(0).CellStyle = hssfcellStyle2;
					for (int i = 0; i < array.Length; i++)
					{
						HSSFRow hssfrow2 = (HSSFRow)hssfsheet.CreateRow(i + 1);
						hssfrow2.Height = 600;
						DateTime dateTime;
						if (DateTime.TryParse(array[i]["SendTime"].ToString(), out dateTime))
						{
							hssfrow2.CreateCell(0).SetCellValue(dateTime.ToString("yyyy-MM-dd"));
						}
						else
						{
							hssfrow2.CreateCell(0).SetCellValue("未知日期");
						}
						HSSFCell hssfcell = (HSSFCell)hssfrow2.GetCell(0);
						hssfcell.CellStyle = hssfcellStyle;
						hssfrow2.CreateCell(1).SetCellValue(array[i]["Students"].ToString());
						HSSFCell hssfcell2 = (HSSFCell)hssfrow2.GetCell(1);
						hssfcell2.CellStyle = hssfcellStyle;
						hssfrow2.CreateCell(2).SetCellValue(array[i]["SendNum"].ToString() + "个");
						HSSFCell hssfcell3 = (HSSFCell)hssfrow2.GetCell(2);
						hssfcell3.CellStyle = hssfcellStyle;
					}
				}
			}
			string text = rootPath;
			foreach (string text2 in strFileName.Split(new char[]
			{
				'/'
			}))
			{
				if (!text2.Equals("") && !text2.Contains(".") && !text2.Contains(":"))
				{
					text = text + "\\" + text2;
					if (!Directory.Exists(text.Replace("\\\\", "\\")))
					{
						Directory.CreateDirectory(text);
					}
				}
			}
			using (new MemoryStream())
			{
				using (FileStream fileStream = new FileStream((rootPath + strFileName.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
				{
					hssfworkbook.Write(fileStream);
				}
			}
		}

		// Token: 0x0400044D RID: 1101
		private YunEdu.BLL.Cards_DormKQ bllDormKq = new YunEdu.BLL.Cards_DormKQ();

		// Token: 0x0400044E RID: 1102
		private YunEdu.BLL.Cards_SendConfig bllSendConfig = new YunEdu.BLL.Cards_SendConfig();

		// Token: 0x0400044F RID: 1103
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000450 RID: 1104
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000451 RID: 1105
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000452 RID: 1106
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000453 RID: 1107
		protected HtmlForm form1;

		// Token: 0x04000454 RID: 1108
		protected Panel pnlAdminTop;

		// Token: 0x04000455 RID: 1109
		protected Panel pnlSchool;

		// Token: 0x04000456 RID: 1110
		protected DropDownList S1;

		// Token: 0x04000457 RID: 1111
		protected DropDownList S2;

		// Token: 0x04000458 RID: 1112
		protected DropDownList S3;

		// Token: 0x04000459 RID: 1113
		protected DropDownList ddlChildSchool;

		// Token: 0x0400045A RID: 1114
		protected TextBox txtDate;

		// Token: 0x0400045B RID: 1115
		protected Button btnSearch;

		// Token: 0x0400045C RID: 1116
		protected Panel pnlExport;

		// Token: 0x0400045D RID: 1117
		protected TextBox txtBeginDate;

		// Token: 0x0400045E RID: 1118
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x0400045F RID: 1119
		protected TextBox txtEndDate;

		// Token: 0x04000460 RID: 1120
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000461 RID: 1121
		protected Button btnExport;

		// Token: 0x04000462 RID: 1122
		protected HyperLink excelUrl;

		// Token: 0x04000463 RID: 1123
		protected Label lblTotal;

		// Token: 0x04000464 RID: 1124
		protected GridView gvInfo;

		// Token: 0x04000465 RID: 1125
		protected HiddenField hidSchoolId;

		// Token: 0x04000466 RID: 1126
		protected HiddenField hidChildSchool;

		// Token: 0x04000467 RID: 1127
		protected HiddenField hidColumnPath;
	}
}
