using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000081 RID: 129
	public class JC_HomeworksPost_list : AdminCommonJC
	{
		// Token: 0x06000346 RID: 838 RVA: 0x0003EF8C File Offset: 0x0003D18C
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class.UserId = base.UserId;
			this.Area_Class.RoleLevel = base.RoleLevel;
			this.Area_Class.IsTermEnable = false;
			base.CheckIsHistory(this.Area_Class.IsHistory);
			bool flag = !base.IsPostBack;
			if (flag)
			{
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0003F004 File Offset: 0x0003D204
		private void InitData()
		{
			string fileName = "a.UserID,e.StudentCode,e.StudentName,f.ClassName,COUNT(1) PostNum ";
			string text = " dbo.JC_Homework_NoPost a LEFT JOIN dbo.JC_Homeworks_Check b ON a.HomeworkID=b.ID  LEFT JOIN dbo.Site_Dictionary c ON b.SubjectCode=c.DictValue LEFT JOIN dbo.JC_Subjects d ON b.SubjectCode=d.SubjectCode AND b.ClassID=d.ClassID LEFT JOIN dbo.JC_StudentInfos e ON a.UserID=e.ID LEFT JOIN dbo.JC_ClassInfos f ON a.ClassID=f.ID";
			string str = " GROUP BY a.UserID,e.StudentCode,e.StudentName,f.ClassName";
			this.AspNetPager1.RecordCount = this.bllHomework_NoPost.GetRecordCount(text, this.GetWhere().ToString() + str);
			DataSet listByPage = this.bllHomework_NoPost.GetListByPage(fileName, text, this.GetWhere().ToString() + str, "", Convert.ToInt32(Convert.ToInt32(this.AspNetPager1.CurrentPageIndex) - 1) * this.AspNetPager1.PageSize + 1, Convert.ToInt32(Convert.ToInt32(this.AspNetPager1.CurrentPageIndex)) * this.AspNetPager1.PageSize);
			this.gvInfo.DataSource = listByPage;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0003F0D0 File Offset: 0x0003D2D0
		private string GetWhere()
		{
			string text = " c.DictTypeId=28 and d.StatusCode=1 ";
			bool flag = this.hidClassId.Value != "";
			if (flag)
			{
				this.modelClass = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.hidClassId.Value));
				bool flag2 = this.modelClass != null;
				if (flag2)
				{
					text = text + " and a.ClassID='" + this.modelClass.ID.ToString() + "'";
				}
			}
			bool flag3 = base.RoleLevel.Contains(6.ToString());
			if (flag3)
			{
				bool flag4 = this.modelClass.TeacherNo != base.UserName;
				if (flag4)
				{
					text = text + " and d.TeacherNo='" + base.UserName + "'";
				}
			}
			else
			{
				bool flag5 = base.RoleLevel.Contains(8.ToString());
				if (flag5)
				{
					text = text + " and a.UserID='" + base.StudentId.ToString() + "'";
				}
			}
			bool flag6 = this.txtBeginDate.Text != "";
			if (flag6)
			{
				text = text + " and a.CreateTime>='" + Convert.ToDateTime(this.txtBeginDate.Text).ToString("yyyy-MM-dd 00:00") + "'";
			}
			bool flag7 = this.txtEndDate.Text != "";
			if (flag7)
			{
				text = text + " and a.CreateTime<='" + Convert.ToDateTime(this.txtEndDate.Text).ToString("yyyy-MM-dd 23:59") + "'";
			}
			return text;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0003F28D File Offset: 0x0003D48D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0003F28D File Offset: 0x0003D48D
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0003F298 File Offset: 0x0003D498
		protected void btnExport_Click(object sender, EventArgs e)
		{
			DataTable dataTable = this.bllHomework_NoPost.ExecelOut(this.GetWhere()).Tables[0];
			bool flag = dataTable.Rows.Count > 0;
			if (flag)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "学生上交作业情况表.xls";
				int count = dataTable.Columns.Count;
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
				HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet("Sheet1");
				for (int i = 0; i < count; i++)
				{
					hssfsheet.SetColumnWidth(i, 6400);
				}
				HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
				for (int j = 0; j < count; j++)
				{
					HSSFCell hssfcell = (HSSFCell)hssfrow.CreateCell(j);
				}
				string empty = string.Empty;
				hssfrow.GetCell(0).SetCellValue("学生上交作业情况表");
				hssfrow.Height = 700;
				hssfsheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, count - 1));
				HSSFCellStyle hssfcellStyle2 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
				hssfcellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
				hssfcellStyle2.Alignment = HorizontalAlignment.CENTER;
				HSSFFont hssffont2 = (HSSFFont)hssfworkbook.CreateFont();
				hssffont2.FontHeight = 400.0;
				hssfcellStyle2.SetFont(hssffont2);
				hssfrow.GetCell(0).CellStyle = hssfcellStyle2;
				HSSFRow hssfrow2 = (HSSFRow)hssfsheet.CreateRow(1);
				hssfrow2.Height = 360;
				for (int k = 0; k < count; k++)
				{
					HSSFCell hssfcell2 = (HSSFCell)hssfrow2.CreateCell(k);
					hssfcell2.SetCellValue(dataTable.Columns[k].ColumnName);
					hssfcell2.CellStyle = hssfcellStyle;
				}
				HSSFCellStyle hssfcellStyle3 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
				hssfcellStyle3.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
				hssfcellStyle3.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
				hssfcellStyle3.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
				hssfcellStyle3.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
				hssfcellStyle3.VerticalAlignment = VerticalAlignment.CENTER;
				hssfcellStyle3.Alignment = HorizontalAlignment.CENTER;
				hssfcellStyle3.WrapText = true;
				hssfcellStyle3.DataFormat = dataFormat.GetFormat("@");
				HSSFFont hssffont3 = (HSSFFont)hssfworkbook.CreateFont();
				hssffont3.FontHeight = 200.0;
				hssfcellStyle3.SetFont(hssffont3);
				for (int l = 0; l < dataTable.Rows.Count; l++)
				{
					DataRow dataRow = dataTable.Rows[l];
					HSSFRow hssfrow3 = (HSSFRow)hssfsheet.CreateRow(l + 2);
					hssfrow3.Height = 360;
					JC_HomeworksPost_list.CreateCellCustom(hssfrow3, hssfcellStyle3, count);
					for (int m = 0; m < count; m++)
					{
						hssfrow3.GetCell(m).SetCellValue(dataRow[m].ToString());
					}
				}
				string text2 = base.Server.MapPath("/");
				foreach (string text3 in text.Split(new char[]
				{
					'/'
				}))
				{
					bool flag2 = !text3.Equals("") && !text3.Contains(".") && !text3.Contains(":");
					if (flag2)
					{
						text2 = text2 + "\\" + text3;
						bool flag3 = !Directory.Exists(text2.Replace("\\\\", "\\"));
						if (flag3)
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
					DESEncrypt.Encrypt("学生上交作业情况表.xls"),
					"';layer.close();"
				}));
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0003F7AC File Offset: 0x0003D9AC
		private static void CreateCellCustom(HSSFRow dr, HSSFCellStyle cellStyle, int num)
		{
			for (int i = 0; i < num; i++)
			{
				HSSFCell hssfcell = (HSSFCell)dr.CreateCell(i);
				hssfcell.SetCellType(CellType.STRING);
				hssfcell.CellStyle = cellStyle;
			}
		}

		// Token: 0x040006F4 RID: 1780
		private JC_Homework_NoPost bllHomework_NoPost = new JC_Homework_NoPost();

		// Token: 0x040006F5 RID: 1781
		private YunEdu.Model.JC_ClassInfos modelClass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x040006F6 RID: 1782
		protected HtmlForm form1;

		// Token: 0x040006F7 RID: 1783
		protected Panel pnlButtons;

		// Token: 0x040006F8 RID: 1784
		protected Area_Class Area_Class;

		// Token: 0x040006F9 RID: 1785
		protected HiddenField hidClassId;

		// Token: 0x040006FA RID: 1786
		protected Label lblmsg;

		// Token: 0x040006FB RID: 1787
		protected TextBox txtBeginDate;

		// Token: 0x040006FC RID: 1788
		protected TextBox txtEndDate;

		// Token: 0x040006FD RID: 1789
		protected Button btnSearch;

		// Token: 0x040006FE RID: 1790
		protected Button btnExport;

		// Token: 0x040006FF RID: 1791
		protected UpdatePanel UpdatePanel3;

		// Token: 0x04000700 RID: 1792
		protected GridView gvInfo;

		// Token: 0x04000701 RID: 1793
		protected Panel pnlPage;

		// Token: 0x04000702 RID: 1794
		protected AspNetPager AspNetPager1;
	}
}
