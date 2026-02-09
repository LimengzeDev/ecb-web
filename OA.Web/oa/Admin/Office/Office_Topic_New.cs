using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000095 RID: 149
	public class Office_Topic_New : AdminCommonJC
	{
		// Token: 0x06000327 RID: 807 RVA: 0x0003ECE7 File Offset: 0x0003CEE7
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this._menuId = base.Request.QueryString["MenuId"];
				this.DefaultDataBound();
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0003ED14 File Offset: 0x0003CF14
		private void DefaultDataBound()
		{
			this.queryOfType.DataSource = this.bllTopic_Type.GetList("AreaPath Like '" + base.modelAreaUser.ColumnPath + "%'");
			this.queryOfType.DataValueField = "ID";
			this.queryOfType.DataTextField = "Name";
			this.queryOfType.DataBind();
			this.queryOfType.SelectedIndex = 0;
			this.queryOfLevel.DataSource = this.bllTopic_Level.GetList("AreaPath Like '" + base.modelAreaUser.ColumnPath + "%'");
			this.queryOfLevel.DataValueField = "ID";
			this.queryOfLevel.DataTextField = "Name";
			this.queryOfLevel.DataBind();
			this.queryOfLevel.SelectedIndex = 0;
			if (base.RoleLevel.Contains(4.ToString()))
			{
				this.a2.Visible = true;
				this.a1.Visible = true;
				return;
			}
			this.a2.Visible = false;
			this.a1.Visible = true;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0003EE38 File Offset: 0x0003D038
		protected void btnExcel_Click(object sender, EventArgs e)
		{
			string str = "";
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet("我的课题");
			HSSFCellStyle hssfcellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
			hssfcellStyle.FillForegroundColor = 47;
			hssfcellStyle.FillPattern = 1;
			hssfcellStyle.FillBackgroundColor = 9;
			hssfcellStyle.VerticalAlignment = VerticalAlignment.CENTER;
			hssfcellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BottomBorderColor = 22;
			hssfcellStyle.TopBorderColor = 22;
			hssfcellStyle.LeftBorderColor = 22;
			hssfcellStyle.RightBorderColor = 22;
			HSSFFont hssffont = (HSSFFont)hssfworkbook.CreateFont();
			hssffont.FontHeightInPoints = 11;
			hssfcellStyle.SetFont(hssffont);
			HSSFCellStyle hssfcellStyle2 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
			hssfcellStyle2.FillForegroundColor = 9;
			hssfcellStyle2.FillPattern = 1;
			hssfcellStyle2.FillBackgroundColor = 9;
			hssfcellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
			hssfcellStyle2.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.BottomBorderColor = 22;
			hssfcellStyle2.TopBorderColor = 22;
			hssfcellStyle2.LeftBorderColor = 22;
			hssfcellStyle2.RightBorderColor = 22;
			hssfsheet.SetColumnWidth(0, 2560);
			hssfsheet.SetColumnWidth(1, 2048);
			hssfsheet.SetColumnWidth(2, 23040);
			hssfsheet.SetColumnWidth(3, 10240);
			hssfsheet.SetColumnWidth(4, 7680);
			hssfsheet.SetColumnWidth(5, 2560);
			hssfsheet.SetColumnWidth(6, 1536);
			hssfsheet.SetColumnWidth(7, 1536);
			hssfsheet.SetColumnWidth(8, 2560);
			hssfsheet.SetColumnWidth(9, 2560);
			hssfsheet.SetColumnWidth(10, 4096);
			IRow row = hssfsheet.CreateRow(0);
			row.HeightInPoints = 30f;
			row.CreateCell(0).SetCellValue("课题编号");
			row.CreateCell(1).SetCellValue("作者");
			row.CreateCell(2).SetCellValue("课题名称");
			row.CreateCell(3).SetCellValue("课题类型");
			row.CreateCell(4).SetCellValue("课题级别");
			row.CreateCell(5).SetCellValue("结项年份");
			row.CreateCell(6).SetCellValue("排名");
			row.CreateCell(7).SetCellValue("角色");
			row.CreateCell(8).SetCellValue("是否横向");
			row.CreateCell(9).SetCellValue("科目类型");
			row.CreateCell(10).SetCellValue("经费（万元）");
			for (int i = 0; i < 11; i++)
			{
				row.GetCell(i).CellStyle = hssfcellStyle;
			}
			int num = 1;
			foreach (object obj in this.bllTopic_New.GetList("Author='" + base.UserId + "'").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				row = hssfsheet.CreateRow(num);
				row.HeightInPoints = 28f;
				row.CreateCell(0).SetCellValue(dataRow["Topic_Number"].ToString());
				row.CreateCell(1).SetCellValue(dataRow["AuthorName"].ToString());
				str = dataRow["AuthorName"].ToString();
				row.CreateCell(2).SetCellValue(dataRow["Name"].ToString());
				row.CreateCell(3).SetCellValue(dataRow["Topic_Type_Name"].ToString());
				row.CreateCell(4).SetCellValue(dataRow["LevelName"].ToString());
				row.CreateCell(5).SetCellValue(dataRow["End_Year"].ToString());
				row.CreateCell(6).SetCellValue(dataRow["Order"].ToString());
				row.CreateCell(7).SetCellValue(dataRow["Role"].ToString());
				row.CreateCell(8).SetCellValue(Convert.ToBoolean(dataRow["Is_H"]) ? "是" : "否");
				row.CreateCell(9).SetCellValue(dataRow["Subject_Name"].ToString());
				row.CreateCell(10).SetCellValue(dataRow["Fee"].ToString());
				for (int j = 0; j < 11; j++)
				{
					row.GetCell(j).CellStyle = hssfcellStyle2;
				}
				num++;
			}
			MemoryStream memoryStream = new MemoryStream();
			hssfworkbook.Write(memoryStream);
			memoryStream.Flush();
			memoryStream.Close();
			base.Response.Clear();
			base.Response.Charset = string.Empty;
			base.Response.ContentType = "application/ms-excel/msword";
			base.Response.AddHeader("Content-Disposition", "attachment; filename=" + HttpUtility.UrlEncode(str + "的课题.xls", Encoding.UTF8));
			base.Response.AddHeader("Content-Length", memoryStream.GetBuffer().Length.ToString());
			base.Response.BinaryWrite(memoryStream.GetBuffer());
			base.Response.Flush();
			base.Response.Close();
		}

		// Token: 0x04000770 RID: 1904
		private OA.BLL.OA_Topic_Type bllTopic_Type = new OA.BLL.OA_Topic_Type();

		// Token: 0x04000771 RID: 1905
		private OA.Model.OA_Topic_Type modelTopic_Type = new OA.Model.OA_Topic_Type();

		// Token: 0x04000772 RID: 1906
		private OA.BLL.OA_Topic_Level bllTopic_Level = new OA.BLL.OA_Topic_Level();

		// Token: 0x04000773 RID: 1907
		private OA.Model.OA_Topic_Level modelTopic_Level = new OA.Model.OA_Topic_Level();

		// Token: 0x04000774 RID: 1908
		private OA.BLL.OA_Topic_New bllTopic_New = new OA.BLL.OA_Topic_New();

		// Token: 0x04000775 RID: 1909
		private OA.Model.OA_Topic_New modelTopic_New = new OA.Model.OA_Topic_New();

		// Token: 0x04000776 RID: 1910
		public string _menuId = string.Empty;

		// Token: 0x04000777 RID: 1911
		protected HtmlForm form1;

		// Token: 0x04000778 RID: 1912
		protected Panel Panel1;

		// Token: 0x04000779 RID: 1913
		protected HtmlSelect Select1;

		// Token: 0x0400077A RID: 1914
		protected HtmlInputText Text1;

		// Token: 0x0400077B RID: 1915
		protected Panel Panel2;

		// Token: 0x0400077C RID: 1916
		protected DropDownList queryOfType;

		// Token: 0x0400077D RID: 1917
		protected DropDownList queryOfLevel;

		// Token: 0x0400077E RID: 1918
		protected DropDownList queryOfSubject;

		// Token: 0x0400077F RID: 1919
		protected DropDownList queryOfRole;

		// Token: 0x04000780 RID: 1920
		protected Literal ltOnline;

		// Token: 0x04000781 RID: 1921
		protected HtmlGenericControl a1;

		// Token: 0x04000782 RID: 1922
		protected Button btnExcel;

		// Token: 0x04000783 RID: 1923
		protected HtmlGenericControl a2;
	}
}
