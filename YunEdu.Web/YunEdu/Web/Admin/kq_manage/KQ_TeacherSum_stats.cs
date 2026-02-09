using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using YunEdu.Authority;
using YunEdu.Common;

namespace YunEdu.Web.Admin.kq_manage
{
	// Token: 0x0200006F RID: 111
	public class KQ_TeacherSum_stats : AdminCommonJC
	{
		// Token: 0x060002B6 RID: 694 RVA: 0x0003180C File Offset: 0x0002FA0C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.txtStart.Text = DateTime.Now.ToString("yyyy-MM-") + "01";
				this.txtEnd.Text = DateTime.Now.ToString("yyyy-MM-dd");
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00031865 File Offset: 0x0002FA65
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00031870 File Offset: 0x0002FA70
		protected void Button1_Click(object sender, EventArgs e)
		{
			this.lblTitle.Text = this.txtStart.Text + "至" + this.txtEnd.Text + this.Button1.Text;
			DateTime t = DateTime.Parse(this.txtStart.Text);
			DateTime t2 = DateTime.Parse(this.txtEnd.Text);
			StringBuilder stringBuilder = new StringBuilder("<table class=\"table\">");
			stringBuilder.AppendLine("<thead><tr><th>姓名</th><th>点到次数</th><th>旷工次数</th>");
			DataTable dataTable = GetRecordByPageOrder.GetModel("UserInfos", "TName,UserID", "UserStatus=0 AND ColumnId=" + base.modelAreaUser.ColumnID, null).Tables[0];
			DataTable dataTable2 = GetRecordByPageOrder.GetModel("KQ_Records  INNER JOIN UserInfos ON UserInfos.ColumnId=KQ_Records.ColumnId AND UserInfos.UserID=KQ_Records.UserId", "KQ_Records.UserId,Convert(DATETIME,KQ_Time)KQ_Time", string.Concat(new object[]
			{
				"KQ_Time>='",
				t.ToString("yyyy-MM-dd"),
				" 00:00:00'AND KQ_Time<='",
				t2.ToString("yyyy-MM-dd"),
				" 23:59:59'AND KQ_Records.ColumnId=",
				base.modelAreaUser.ColumnID
			}), null).Tables[0];
			DataTable dataTable3 = GetRecordByPageOrder.GetModel("JC_HoliDay", "Holiday", string.Concat(new object[]
			{
				"GradeId='",
				Guid.Empty,
				"'AND ColumnId=",
				base.modelAreaUser.ColumnID
			}), null).Tables[0];
			stringBuilder.AppendLine("</tr></thead>");
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("<tr><td>" + dataRow["TName"] + "</td>");
				t = DateTime.Parse(this.txtStart.Text);
				t2 = DateTime.Parse(this.txtEnd.Text);
				int num = 0;
				int num2 = 0;
				while (t <= t2)
				{
					dataTable3.DefaultView.RowFilter = "Holiday='" + t.Date.ToString() + "'";
					if (dataTable3.DefaultView.Count <= 0 && t.DayOfWeek != DayOfWeek.Saturday && t.DayOfWeek != DayOfWeek.Sunday && !(t.Date >= DateTime.Now))
					{
						dataTable2.DefaultView.RowFilter = string.Concat(new object[]
						{
							"((KQ_Time>='",
							new DateTime(t.Year, t.Month, t.Day, 6, 30, 0),
							"'AND KQ_Time<='",
							new DateTime(t.Year, t.Month, t.Day, 9, 0, 0),
							"')OR(KQ_Time>='",
							new DateTime(t.Year, t.Month, t.Day, 12, 30, 0),
							"'AND KQ_Time<='",
							new DateTime(t.Year, t.Month, t.Day, 15, 0, 0),
							"'))AND UserId='",
							dataRow["UserID"],
							"'"
						});
						if (dataTable2.DefaultView.Count > 0)
						{
							num++;
						}
						else
						{
							num2++;
						}
					}
					t = t.AddDays(1.0);
				}
				stringBuilder.AppendLine(string.Concat(new object[]
				{
					"<td>",
					num,
					"</td><td>",
					num2,
					"</td></tr>"
				}));
			}
			stringBuilder.Append("</table>");
			this.Literal1.Text = stringBuilder.ToString();
			this.btnImport.Visible = true;
			this.Button1.CommandName = "1";
			this.Button2.CommandName = "";
			this.Button3.CommandName = "";
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00031D04 File Offset: 0x0002FF04
		protected void Button2_Click(object sender, EventArgs e)
		{
			this.lblTitle.Text = this.txtStart.Text + "至" + this.txtEnd.Text + this.Button2.Text;
			DateTime t = DateTime.Parse(this.txtStart.Text);
			DateTime t2 = DateTime.Parse(this.txtEnd.Text);
			StringBuilder stringBuilder = new StringBuilder("<table class=\"table\">");
			stringBuilder.AppendLine("<thead><tr><th>姓名</th><th>点到次数</th><th>旷工次数</th></tr></thead>");
			DataTable dataTable = GetRecordByPageOrder.GetModel("UserInfos INNER JOIN JC_ClassInfos ON TeacherNo=UserNo AND SchoolId=ColumnId", "TName,UserID", "UserStatus=0 AND ColumnId=" + base.modelAreaUser.ColumnID, null).Tables[0];
			DataTable dataTable2 = GetRecordByPageOrder.GetModel("KQ_Records INNER JOIN UserInfos ON UserInfos.ColumnId=KQ_Records.ColumnId AND UserInfos.UserID=KQ_Records.UserId INNER JOIN JC_ClassInfos ON TeacherNo=UserNo AND SchoolId=UserInfos.ColumnId", "KQ_Records.UserId,Convert(DATETIME,KQ_Time)KQ_Time", string.Concat(new object[]
			{
				"KQ_Time>='",
				t.ToString("yyyy-MM-dd"),
				" 00:00:00'AND KQ_Time<='",
				t2.ToString("yyyy-MM-dd"),
				" 23:59:59'AND KQ_Records.ColumnId=",
				base.modelAreaUser.ColumnID
			}), null).Tables[0];
			DataTable dataTable3 = GetRecordByPageOrder.GetModel("JC_HoliDay", "Holiday", string.Concat(new object[]
			{
				"GradeId='",
				Guid.Empty,
				"'AND ColumnId=",
				base.modelAreaUser.ColumnID
			}), null).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("<tr><td>" + dataRow["TName"] + "</td>");
				int num = 0;
				int num2 = 0;
				while (t <= t2)
				{
					dataTable3.DefaultView.RowFilter = "Holiday='" + t.ToString("yyyy-MM-dd") + "'";
					if (dataTable3.DefaultView.Count <= 0 && t.DayOfWeek != DayOfWeek.Saturday && t.DayOfWeek != DayOfWeek.Sunday && !(t.Date >= DateTime.Now))
					{
						dataTable2.DefaultView.RowFilter = string.Concat(new object[]
						{
							"((KQ_Time>='",
							new DateTime(t.Year, t.Month, t.Day, 6, 30, 0),
							"'AND KQ_Time<='",
							new DateTime(t.Year, t.Month, t.Day, 9, 0, 0),
							"')OR(KQ_Time>='",
							new DateTime(t.Year, t.Month, t.Day, 12, 30, 0),
							"'AND KQ_Time<='",
							new DateTime(t.Year, t.Month, t.Day, 15, 0, 0),
							"'))AND UserId='",
							dataRow["UserID"],
							"'"
						});
						if (dataTable2.DefaultView.Count > 1)
						{
							num += 2;
						}
						else if (dataTable2.DefaultView.Count == 1)
						{
							num++;
						}
						else
						{
							num2++;
						}
					}
					t = t.AddDays(1.0);
				}
				stringBuilder.AppendLine(string.Concat(new object[]
				{
					"<td>",
					num,
					"</td><td>",
					num2,
					"</td></tr>"
				}));
				t = DateTime.Parse(this.txtStart.Text);
				t2 = DateTime.Parse(this.txtEnd.Text);
			}
			stringBuilder.Append("</table>");
			this.Literal1.Text = stringBuilder.ToString();
			this.btnImport.Visible = true;
			this.Button1.CommandName = "";
			this.Button2.CommandName = "1";
			this.Button3.CommandName = "";
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0003219C File Offset: 0x0003039C
		protected void Button3_Click(object sender, EventArgs e)
		{
			this.lblTitle.Text = this.txtStart.Text + "至" + this.txtEnd.Text + this.Button3.Text;
			DateTime t = DateTime.Parse(this.txtStart.Text);
			DateTime t2 = DateTime.Parse(this.txtEnd.Text);
			StringBuilder stringBuilder = new StringBuilder("<table class=\"table\">");
			stringBuilder.AppendLine("<thead><tr><th>姓名</th><th>点到次数</th><th>旷工次数</th></tr></thead>");
			DataTable dataTable = GetRecordByPageOrder.GetModel("UserInfos", "TName,UserID", "UserStatus=0 AND UserNo NOT IN(SELECT TeacherNo FROM JC_ClassInfos WHERE SchoolId=ColumnId AND TeacherNo IS NOT NULL) AND ColumnId=" + base.modelAreaUser.ColumnID, null).Tables[0];
			DataTable dataTable2 = GetRecordByPageOrder.GetModel("KQ_Records INNER JOIN UserInfos ON UserInfos.ColumnId=KQ_Records.ColumnId AND UserInfos.UserID=KQ_Records.UserId", "KQ_Records.UserId,Convert(DATETIME,KQ_Time)KQ_Time", string.Concat(new object[]
			{
				"KQ_Time>='",
				t.ToString("yyyy-MM-dd"),
				" 00:00:00'AND KQ_Time<='",
				t2.ToString("yyyy-MM-dd"),
				" 23:59:59'AND KQ_Records.ColumnId=",
				base.modelAreaUser.ColumnID
			}), null).Tables[0];
			DataTable dataTable3 = GetRecordByPageOrder.GetModel("JC_HoliDay", "Holiday", string.Concat(new object[]
			{
				"GradeId='",
				Guid.Empty,
				"'AND ColumnId=",
				base.modelAreaUser.ColumnID
			}), null).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("<tr><td>" + dataRow["TName"] + "</td>");
				t = DateTime.Parse(this.txtStart.Text);
				t2 = DateTime.Parse(this.txtEnd.Text);
				int num = 0;
				int num2 = 0;
				while (t <= t2)
				{
					dataTable3.DefaultView.RowFilter = "Holiday='" + t.ToString("yyyy-MM-dd") + "'";
					if (dataTable3.DefaultView.Count <= 0 && t.DayOfWeek != DayOfWeek.Saturday && t.DayOfWeek != DayOfWeek.Sunday && !(t.Date >= DateTime.Now))
					{
						dataTable2.DefaultView.RowFilter = string.Concat(new object[]
						{
							"((KQ_Time>='",
							new DateTime(t.Year, t.Month, t.Day, 6, 30, 0),
							"'AND KQ_Time<='",
							new DateTime(t.Year, t.Month, t.Day, 9, 0, 0),
							"')OR(KQ_Time>='",
							new DateTime(t.Year, t.Month, t.Day, 12, 30, 0),
							"'AND KQ_Time<='",
							new DateTime(t.Year, t.Month, t.Day, 15, 0, 0),
							"'))AND UserId='",
							dataRow["UserID"],
							"'"
						});
						if (dataTable2.DefaultView.Count > 0)
						{
							num++;
						}
						else
						{
							num2++;
						}
					}
					t = t.AddDays(1.0);
				}
				stringBuilder.AppendLine(string.Concat(new object[]
				{
					"<td>",
					num,
					"</td><td>",
					num2,
					"</td></tr>"
				}));
			}
			stringBuilder.Append("</table>");
			this.Literal1.Text = stringBuilder.ToString();
			this.btnImport.Visible = true;
			this.Button1.CommandName = "";
			this.Button2.CommandName = "";
			this.Button3.CommandName = "1";
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0003261C File Offset: 0x0003081C
		protected void btnImport_Click(object sender, EventArgs e)
		{
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			ISheet sheet = hssfworkbook.CreateSheet("Sheet1");
			IRow row = sheet.CreateRow(0);
			row.CreateCell(0).SetCellValue("姓名");
			row.CreateCell(1).SetCellValue("点到次数");
			row.CreateCell(2).SetCellValue("旷工次数");
			ICellStyle cellStyle = hssfworkbook.CreateCellStyle();
			cellStyle.VerticalAlignment = VerticalAlignment.CENTER;
			cellStyle.Alignment = HorizontalAlignment.CENTER;
			IFont font = hssfworkbook.CreateFont();
			font.IsBold = true;
			cellStyle.SetFont(font);
			row.GetCell(0).CellStyle = cellStyle;
			row.GetCell(1).CellStyle = cellStyle;
			row.GetCell(2).CellStyle = cellStyle;
			string str = "";
			if (this.Button1.CommandName == "1")
			{
				str = this.txtStart.Text + "至" + this.txtEnd.Text + this.Button1.Text;
				DateTime t = DateTime.Parse(this.txtStart.Text);
				DateTime t2 = DateTime.Parse(this.txtEnd.Text);
				DataTable dataTable = GetRecordByPageOrder.GetModel("UserInfos", "TName,UserID", "UserStatus=0 AND ColumnId=" + base.modelAreaUser.ColumnID, null).Tables[0];
				DataTable dataTable2 = GetRecordByPageOrder.GetModel("KQ_Records  INNER JOIN UserInfos ON UserInfos.ColumnId=KQ_Records.ColumnId AND UserInfos.UserID=KQ_Records.UserId", "KQ_Records.UserId,Convert(DATETIME,KQ_Time)KQ_Time", string.Concat(new object[]
				{
					"KQ_Time>='",
					t.ToString("yyyy-MM-dd"),
					" 00:00:00'AND KQ_Time<='",
					t2.ToString("yyyy-MM-dd"),
					" 23:59:59'AND KQ_Records.ColumnId=",
					base.modelAreaUser.ColumnID
				}), null).Tables[0];
				DataTable dataTable3 = GetRecordByPageOrder.GetModel("JC_HoliDay", "Holiday", string.Concat(new object[]
				{
					"GradeId='",
					Guid.Empty,
					"'AND ColumnId=",
					base.modelAreaUser.ColumnID
				}), null).Tables[0];
				using (IEnumerator enumerator = dataTable.Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DataRow dataRow = (DataRow)obj;
						IRow row2 = sheet.CreateRow(sheet.PhysicalNumberOfRows);
						row2.CreateCell(0).SetCellValue(dataRow["TName"].ToString());
						t = DateTime.Parse(this.txtStart.Text);
						t2 = DateTime.Parse(this.txtEnd.Text);
						int num = 0;
						int num2 = 0;
						while (t <= t2)
						{
							dataTable3.DefaultView.RowFilter = "Holiday='" + t.Date.ToString() + "'";
							if (dataTable3.DefaultView.Count <= 0 && t.DayOfWeek != DayOfWeek.Saturday && t.DayOfWeek != DayOfWeek.Sunday && !(t.Date >= DateTime.Now))
							{
								dataTable2.DefaultView.RowFilter = string.Concat(new object[]
								{
									"((KQ_Time>='",
									new DateTime(t.Year, t.Month, t.Day, 6, 30, 0),
									"'AND KQ_Time<='",
									new DateTime(t.Year, t.Month, t.Day, 9, 0, 0),
									"')OR(KQ_Time>='",
									new DateTime(t.Year, t.Month, t.Day, 12, 30, 0),
									"'AND KQ_Time<='",
									new DateTime(t.Year, t.Month, t.Day, 15, 0, 0),
									"'))AND UserId='",
									dataRow["UserID"],
									"'"
								});
								if (dataTable2.DefaultView.Count > 0)
								{
									num++;
								}
								else
								{
									num2++;
								}
							}
							t = t.AddDays(1.0);
						}
						row2.CreateCell(1).SetCellValue((double)num);
						row2.CreateCell(2).SetCellValue((double)num2);
					}
					goto IL_C75;
				}
			}
			if (this.Button2.CommandName == "1")
			{
				str = this.txtStart.Text + "至" + this.txtEnd.Text + this.Button2.Text;
				DateTime t3 = DateTime.Parse(this.txtStart.Text);
				DateTime t4 = DateTime.Parse(this.txtEnd.Text);
				DataTable dataTable4 = GetRecordByPageOrder.GetModel("UserInfos INNER JOIN JC_ClassInfos ON TeacherNo=UserNo AND SchoolId=ColumnId", "TName,UserID", "UserStatus=0 AND ColumnId=" + base.modelAreaUser.ColumnID, null).Tables[0];
				DataTable dataTable5 = GetRecordByPageOrder.GetModel("KQ_Records INNER JOIN UserInfos ON UserInfos.ColumnId=KQ_Records.ColumnId AND UserInfos.UserID=KQ_Records.UserId INNER JOIN JC_ClassInfos ON TeacherNo=UserNo AND SchoolId=UserInfos.ColumnId", "KQ_Records.UserId,Convert(DATETIME,KQ_Time)KQ_Time", string.Concat(new object[]
				{
					"KQ_Time>='",
					t3.ToString("yyyy-MM-dd"),
					" 00:00:00'AND KQ_Time<='",
					t4.ToString("yyyy-MM-dd"),
					" 23:59:59'AND KQ_Records.ColumnId=",
					base.modelAreaUser.ColumnID
				}), null).Tables[0];
				DataTable dataTable6 = GetRecordByPageOrder.GetModel("JC_HoliDay", "Holiday", string.Concat(new object[]
				{
					"GradeId='",
					Guid.Empty,
					"'AND ColumnId=",
					base.modelAreaUser.ColumnID
				}), null).Tables[0];
				using (IEnumerator enumerator2 = dataTable4.Rows.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						DataRow dataRow2 = (DataRow)obj2;
						IRow row3 = sheet.CreateRow(sheet.PhysicalNumberOfRows);
						row3.CreateCell(0).SetCellValue(dataRow2["TName"].ToString());
						int num3 = 0;
						int num4 = 0;
						while (t3 <= t4)
						{
							dataTable6.DefaultView.RowFilter = "Holiday='" + t3.ToString("yyyy-MM-dd") + "'";
							if (dataTable6.DefaultView.Count <= 0 && t3.DayOfWeek != DayOfWeek.Saturday && t3.DayOfWeek != DayOfWeek.Sunday && !(t3.Date >= DateTime.Now))
							{
								dataTable5.DefaultView.RowFilter = string.Concat(new object[]
								{
									"((KQ_Time>='",
									new DateTime(t3.Year, t3.Month, t3.Day, 6, 30, 0),
									"'AND KQ_Time<='",
									new DateTime(t3.Year, t3.Month, t3.Day, 9, 0, 0),
									"')OR(KQ_Time>='",
									new DateTime(t3.Year, t3.Month, t3.Day, 12, 30, 0),
									"'AND KQ_Time<='",
									new DateTime(t3.Year, t3.Month, t3.Day, 15, 0, 0),
									"'))AND UserId='",
									dataRow2["UserID"],
									"'"
								});
								if (dataTable5.DefaultView.Count > 1)
								{
									num3 += 2;
								}
								else if (dataTable5.DefaultView.Count == 1)
								{
									num3++;
								}
								else
								{
									num4++;
								}
							}
							t3 = t3.AddDays(1.0);
						}
						row3.CreateCell(1).SetCellValue((double)num3);
						row3.CreateCell(2).SetCellValue((double)num4);
						t3 = DateTime.Parse(this.txtStart.Text);
						t4 = DateTime.Parse(this.txtEnd.Text);
					}
					goto IL_C75;
				}
			}
			if (this.Button3.CommandName == "1")
			{
				str = this.txtStart.Text + "至" + this.txtEnd.Text + this.Button3.Text;
				DateTime t5 = DateTime.Parse(this.txtStart.Text);
				DateTime t6 = DateTime.Parse(this.txtEnd.Text);
				DataTable dataTable7 = GetRecordByPageOrder.GetModel("UserInfos", "TName,UserID", "UserStatus=0 AND UserNo NOT IN(SELECT TeacherNo FROM JC_ClassInfos WHERE SchoolId=ColumnId AND TeacherNo IS NOT NULL) AND ColumnId=" + base.modelAreaUser.ColumnID, null).Tables[0];
				DataTable dataTable8 = GetRecordByPageOrder.GetModel("KQ_Records INNER JOIN UserInfos ON UserInfos.ColumnId=KQ_Records.ColumnId AND UserInfos.UserID=KQ_Records.UserId", "KQ_Records.UserId,Convert(DATETIME,KQ_Time)KQ_Time", string.Concat(new object[]
				{
					"KQ_Time>='",
					t5.ToString("yyyy-MM-dd"),
					" 00:00:00'AND KQ_Time<='",
					t6.ToString("yyyy-MM-dd"),
					" 23:59:59'AND KQ_Records.ColumnId=",
					base.modelAreaUser.ColumnID
				}), null).Tables[0];
				DataTable dataTable9 = GetRecordByPageOrder.GetModel("JC_HoliDay", "Holiday", string.Concat(new object[]
				{
					"GradeId='",
					Guid.Empty,
					"'AND ColumnId=",
					base.modelAreaUser.ColumnID
				}), null).Tables[0];
				foreach (object obj3 in dataTable7.Rows)
				{
					DataRow dataRow3 = (DataRow)obj3;
					IRow row4 = sheet.CreateRow(sheet.PhysicalNumberOfRows);
					row4.CreateCell(0).SetCellValue(dataRow3["TName"].ToString());
					t5 = DateTime.Parse(this.txtStart.Text);
					t6 = DateTime.Parse(this.txtEnd.Text);
					int num5 = 0;
					int num6 = 0;
					while (t5 <= t6)
					{
						dataTable9.DefaultView.RowFilter = "Holiday='" + t5.ToString("yyyy-MM-dd") + "'";
						if (dataTable9.DefaultView.Count <= 0 && t5.DayOfWeek != DayOfWeek.Saturday && t5.DayOfWeek != DayOfWeek.Sunday && !(t5.Date >= DateTime.Now))
						{
							dataTable8.DefaultView.RowFilter = string.Concat(new object[]
							{
								"((KQ_Time>='",
								new DateTime(t5.Year, t5.Month, t5.Day, 6, 30, 0),
								"'AND KQ_Time<='",
								new DateTime(t5.Year, t5.Month, t5.Day, 9, 0, 0),
								"')OR(KQ_Time>='",
								new DateTime(t5.Year, t5.Month, t5.Day, 12, 30, 0),
								"'AND KQ_Time<='",
								new DateTime(t5.Year, t5.Month, t5.Day, 15, 0, 0),
								"'))AND UserId='",
								dataRow3["UserID"],
								"'"
							});
							if (dataTable8.DefaultView.Count > 0)
							{
								num5++;
							}
							else
							{
								num6++;
							}
						}
						t5 = t5.AddDays(1.0);
					}
					row4.CreateCell(1).SetCellValue((double)num5);
					row4.CreateCell(2).SetCellValue((double)num6);
				}
			}
			IL_C75:
			MemoryStream memoryStream = new MemoryStream();
			hssfworkbook.Write(memoryStream);
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(str + ".xls"));
			base.Response.BinaryWrite(memoryStream.ToArray());
		}

		// Token: 0x04000580 RID: 1408
		protected HtmlForm form1;

		// Token: 0x04000581 RID: 1409
		protected TextBox txtStart;

		// Token: 0x04000582 RID: 1410
		protected TextBox txtEnd;

		// Token: 0x04000583 RID: 1411
		protected Button Button1;

		// Token: 0x04000584 RID: 1412
		protected Button Button2;

		// Token: 0x04000585 RID: 1413
		protected Button Button3;

		// Token: 0x04000586 RID: 1414
		protected Button btnImport;

		// Token: 0x04000587 RID: 1415
		protected Panel Panel2;

		// Token: 0x04000588 RID: 1416
		protected Label lblTitle;

		// Token: 0x04000589 RID: 1417
		protected Literal Literal1;
	}
}
