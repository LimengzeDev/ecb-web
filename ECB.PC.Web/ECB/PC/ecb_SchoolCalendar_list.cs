using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000057 RID: 87
	public class ecb_SchoolCalendar_list : AdminCommonJC
	{
		// Token: 0x06000236 RID: 566 RVA: 0x00029A7C File Offset: 0x00027C7C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = new JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID) != null;
			if (flag)
			{
				this.CurrTermId = new JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID).ID;
				ECB.PC.Model.ecb_Record modelByTermId = new ECB.PC.BLL.ecb_Record().GetModelByTermId(this.CurrTermId);
				bool flag2 = modelByTermId != null;
				if (flag2)
				{
					this.content.Style.Add("display", "block");
					this.btnAdd.Style.Add("display", "none");
					this.nodata.Style.Add("display", "none");
				}
				else
				{
					this.content.Style.Add("display", "none");
					this.btnAdd.Style.Add("display", "block");
					this.nodata.Style.Add("display", "block");
				}
			}
			bool flag3 = !base.IsPostBack;
			if (flag3)
			{
				this.Init();
			}
			bool flag4 = !base.RoleLevel.Contains(4.ToString());
			if (flag4)
			{
				this.btnAdd.Style.Add("display", "none");
				this.caozuo.Style.Add("display", "none");
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00029BF8 File Offset: 0x00027DF8
		public new void Init()
		{
			ECB.PC.Model.ecb_Record modelByTermId = new ECB.PC.BLL.ecb_Record().GetModelByTermId(this.CurrTermId);
			bool flag = modelByTermId != null;
			if (flag)
			{
				this.date.InnerText = string.Concat(new string[]
				{
					"[",
					modelByTermId.StaDate.ToString("yyyy年MM月"),
					" - ",
					modelByTermId.EndDate.ToString("yyyy年MM月"),
					"]"
				});
				this.tableTitle.InnerText = modelByTermId.Title;
				int num = 1;
				DateTime dateTime = modelByTermId.StaDate;
				StringBuilder stringBuilder = new StringBuilder();
				int days = modelByTermId.EndDate.Subtract(dateTime).Days;
				int num2 = 0;
				DataTable dataTable = this.bllEvent.GetList("RecordId='" + modelByTermId.Id.ToString() + "'  ORDER BY StaDate").Tables[0];
				while (dateTime <= modelByTermId.EndDate)
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					DateTime dateTime2 = dateTime;
					string str = "";
					stringBuilder2.Append("<tr>");
					bool flag2 = num2 != dateTime2.Month;
					if (flag2)
					{
						stringBuilder2.Append(string.Concat(new string[]
						{
							"<td rowspan='",
							this.NumWeeks(dateTime2, modelByTermId.EndDate).ToString(),
							"'> ",
							dateTime2.Year.ToString(),
							"年<br/>",
							this.NumberToChinese(dateTime2.Month),
							"月 </td>"
						}));
						string text = "";
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							bool flag3 = Convert.ToDateTime(dataRow["StaDate"].ToString()).Month == dateTime2.Month;
							if (flag3)
							{
								bool flag4 = dataRow["Type"].ToString() == "2";
								if (flag4)
								{
									text = string.Concat(new string[]
									{
										text,
										"<p>[",
										Convert.ToDateTime(dataRow["StaDate"].ToString()).ToString("MM月dd日"),
										" 补 ",
										(!string.IsNullOrEmpty(dataRow["EndDate"].ToString())) ? Convert.ToDateTime(dataRow["EndDate"].ToString()).ToString("MM月dd日") : "",
										"的课] ",
										dataRow["Remark"].ToString(),
										"</p>"
									});
								}
								else
								{
									text = string.Concat(new string[]
									{
										text,
										"<p>[",
										Convert.ToDateTime(dataRow["StaDate"].ToString()).ToString("MM月dd日"),
										" ~ ",
										(!string.IsNullOrEmpty(dataRow["EndDate"].ToString())) ? Convert.ToDateTime(dataRow["EndDate"].ToString()).ToString("MM月dd日") : "",
										"] ",
										dataRow["Remark"].ToString(),
										"</p>"
									});
								}
							}
						}
						str = string.Concat(new string[]
						{
							"<td rowspan='",
							this.NumWeeks(dateTime2, modelByTermId.EndDate).ToString(),
							"'><span class='Remark",
							dateTime2.Month.ToString(),
							"'>",
							text,
							"</span></td>"
						});
					}
					bool flag5 = num2 == dateTime2.Month || (dateTime2.DayOfWeek == DayOfWeek.Monday && dateTime2 != modelByTermId.StaDate);
					if (flag5)
					{
						num++;
					}
					stringBuilder2.Append(string.Concat(new string[]
					{
						" <td> 第",
						num.ToString(),
						"周 </td><td class=\"button\"><span>",
						dateTime2.Month.ToString(),
						"月",
						dateTime2.Day.ToString(),
						"日—{0}</span></td>"
					}));
					for (int i = (int)((dateTime.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : dateTime.DayOfWeek); i > 1; i--)
					{
						stringBuilder2.Append("<td></td>");
					}
					int j = (int)((dateTime.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : dateTime.DayOfWeek);
					while (j <= 7 && dateTime <= modelByTermId.EndDate)
					{
						DataRow[] array = dataTable.Select(string.Concat(new string[]
						{
							"StaDate='",
							dateTime.ToString("yyyy-MM-dd"),
							"' OR (StaDate<='",
							dateTime.ToString("yyyy-MM-dd"),
							"' AND EndDate>='",
							dateTime.ToString("yyyy-MM-dd"),
							"' AND Type<>2 )"
						}));
						bool flag6 = array.Length != 0;
						if (flag6)
						{
							bool flag7 = array[0]["Type"].ToString() == "1";
							if (flag7)
							{
								bool flag8 = base.RoleLevel.Contains(4.ToString());
								if (flag8)
								{
									stringBuilder2.Append(string.Concat(new string[]
									{
										"<td class='edit' onclick=\"AddEvent('",
										modelByTermId.Id.ToString(),
										"','",
										dateTime.ToString(),
										"')\"  id=\"",
										dateTime.ToString("yyyy-MM-dd"),
										"\"><span>",
										dateTime.Day.ToString(),
										"</span>"
									}));
								}
								else
								{
									stringBuilder2.Append(string.Concat(new string[]
									{
										"<td class='edit' onclick=\"ShowEvent('",
										array[0]["Remark"].ToString(),
										"','Remark",
										dateTime2.Month.ToString(),
										"')\"  id=\"",
										dateTime.ToString("yyyy-MM-dd"),
										"\"><span>",
										dateTime.Day.ToString(),
										"</span>"
									}));
								}
								stringBuilder2.Append("<span style='color: Red;'>" + array[0]["Remark"].ToString() + " </span>");
							}
							else
							{
								bool flag9 = base.RoleLevel.Contains(4.ToString());
								if (flag9)
								{
									stringBuilder2.Append(string.Concat(new string[]
									{
										"<td class='edit' onclick=\"AddEvent('",
										modelByTermId.Id.ToString(),
										"','",
										dateTime.ToString(),
										"')\"  id=\"",
										dateTime.ToString("yyyy-MM-dd"),
										"\"><span class='other'>",
										dateTime.Day.ToString(),
										"</span>"
									}));
								}
								else
								{
									stringBuilder2.Append(string.Concat(new string[]
									{
										"<td class='edit' onclick=\"ShowEvent('",
										array[0]["Remark"].ToString(),
										"','Remark",
										dateTime2.Month.ToString(),
										"')\"  id=\"",
										dateTime.ToString("yyyy-MM-dd"),
										"\"><span  class='other'>",
										dateTime.Day.ToString(),
										"</span>"
									}));
								}
							}
						}
						else
						{
							bool flag10 = base.RoleLevel.Contains(4.ToString());
							if (flag10)
							{
								stringBuilder2.Append(string.Concat(new string[]
								{
									"<td class='edit' onclick=\"AddEvent('",
									modelByTermId.Id.ToString(),
									"','",
									dateTime.ToString(),
									"')\" id=\"",
									dateTime.ToString("yyyy-MM-dd"),
									"\"><span>",
									dateTime.Day.ToString(),
									"</span>"
								}));
							}
							else
							{
								stringBuilder2.Append(string.Concat(new string[]
								{
									"<td class='edit' onclick=\"ShowEvent('')\"  id=\"",
									dateTime.ToString("yyyy-MM-dd"),
									"\"><span>",
									dateTime.Day.ToString(),
									"</span>"
								}));
							}
							stringBuilder2.Append("");
						}
						stringBuilder2.Append("</td>");
						bool flag11 = dateTime.Day == DateTime.DaysInMonth(dateTime.Year, dateTime.Month) || dateTime == modelByTermId.EndDate;
						if (flag11)
						{
							dateTime = dateTime.AddDays(1.0);
							num2 = dateTime2.Month;
							break;
						}
						dateTime = dateTime.AddDays(1.0);
						j++;
					}
					while (j < 7)
					{
						stringBuilder2.Append("<td></td>");
						j++;
					}
					num2 = dateTime2.Month;
					stringBuilder2.Append(str + "</tr>");
					stringBuilder.Append(string.Format(stringBuilder2.ToString(), dateTime.AddDays(-1.0).Month.ToString() + "月" + dateTime.AddDays(-1.0).Day.ToString() + "日"));
				}
				this.litData.Text = string.Format(stringBuilder.ToString(), new object[0]);
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0002A6BC File Offset: 0x000288BC
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Init();
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0002A6C8 File Offset: 0x000288C8
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + this.Context.Server.UrlEncode("校历模板.xls"));
			string filename = base.Server.MapPath("/ECB.PC/template/校历模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0002A738 File Offset: 0x00028938
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				bool flag = this.fupScore.PostedFile != null && this.fupScore.PostedFile.FileName.Length > 0;
				if (flag)
				{
					bool flag2 = base.Request.Cookies["UserName"] == null;
					if (flag2)
					{
						MessageBox.Show(this, "登录超时请重新！");
						return;
					}
					bool flag3 = !this.fupScore.HasFile;
					if (flag3)
					{
						MessageBox.Show(this, "你没有选择导入的Excel文件！");
						return;
					}
					bool flag4 = Path.GetExtension(this.fupScore.PostedFile.FileName) != ".xls";
					if (flag4)
					{
						MessageBox.Show(this, "请选择Excel文件!");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.Import(excelData));
					this.Init();
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception ex)
			{
				stringBuilder.Append("<li  style='color:red;'>文件内容格式不正确，请按照模板进行填写！或者请检查导入的Excel是否2003版本 " + ex.Message + "</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0002A8B8 File Offset: 0x00028AB8
		private string Import(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string empty = string.Empty;
			bool flag = dt.Columns.Contains("开始时间") && dt.Columns.Contains("结束时间") && dt.Columns.Contains("休假/调课/其他") && dt.Columns.Contains("备注");
			if (flag)
			{
				ECB.PC.Model.ecb_Record modelByTermId = new ECB.PC.BLL.ecb_Record().GetModelByTermId(this.CurrTermId);
				bool flag2 = modelByTermId != null;
				if (flag2)
				{
					this.bllEvent.DeleteByRecord(modelByTermId.Id);
					for (int i = 0; i < dt.Rows.Count; i++)
					{
						bool flag3 = Convert.ToDateTime(dt.Rows[i]["开始时间"].ToString()) < modelByTermId.StaDate || Convert.ToDateTime(dt.Rows[i]["结束时间"].ToString()) > modelByTermId.EndDate;
						if (flag3)
						{
							stringBuilder.AppendLine("Excel第" + (i + 2).ToString() + "行：您选择的时间超出了该校历的时间范围！");
						}
						else
						{
							bool flag4 = string.IsNullOrEmpty(dt.Rows[i]["开始时间"].ToString());
							if (flag4)
							{
								stringBuilder.AppendLine("Excel第" + (i + 2).ToString() + "行：[开始时间] , 不能为空！");
							}
							else
							{
								bool flag5 = string.IsNullOrEmpty(dt.Rows[i]["结束时间"].ToString());
								if (flag5)
								{
									stringBuilder.AppendLine("Excel第" + (i + 2).ToString() + "行：[结束时间] , 不能为空！");
								}
								else
								{
									bool flag6 = string.IsNullOrEmpty(dt.Rows[i]["调课/休假"].ToString());
									if (flag6)
									{
										stringBuilder.AppendLine("Excel第" + (i + 2).ToString() + "行：[休假/调课/其他] , 不能为空！");
									}
									else
									{
										bool flag7 = string.IsNullOrEmpty(dt.Rows[i]["备注"].ToString());
										if (!flag7)
										{
											ECB.PC.BLL.ecb_Event ecb_Event = this.bllEvent;
											string[] array = new string[9];
											array[0] = "Id!='";
											array[1] = Guid.Empty.ToString();
											array[2] = "' and RecordId='";
											array[3] = modelByTermId.Id.ToString();
											array[4] = "'AND StaDate<='";
											int num = 5;
											object obj = dt.Rows[i]["开始时间"];
											array[num] = ((obj != null) ? obj.ToString() : null);
											array[6] = "'AND EndDate>='";
											int num2 = 7;
											object obj2 = dt.Rows[i]["开始时间"];
											array[num2] = ((obj2 != null) ? obj2.ToString() : null);
											array[8] = "'";
											if (ecb_Event.GetRecordCount(string.Concat(array)) > 0)
											{
												goto IL_4A3;
											}
											ECB.PC.BLL.ecb_Event ecb_Event2 = this.bllEvent;
											string[] array2 = new string[9];
											array2[0] = "Id!='";
											array2[1] = Guid.Empty.ToString();
											array2[2] = "' and RecordId='";
											array2[3] = modelByTermId.Id.ToString();
											array2[4] = "'AND StaDate<='";
											int num3 = 5;
											object obj3 = dt.Rows[i]["结束时间"];
											array2[num3] = ((obj3 != null) ? obj3.ToString() : null);
											array2[6] = "'AND EndDate>='";
											int num4 = 7;
											object obj4 = dt.Rows[i]["结束时间"];
											array2[num4] = ((obj4 != null) ? obj4.ToString() : null);
											array2[8] = "'";
											if (ecb_Event2.GetRecordCount(string.Concat(array2)) > 0)
											{
												goto IL_4A3;
											}
											ECB.PC.BLL.ecb_Event ecb_Event3 = this.bllEvent;
											string[] array3 = new string[9];
											array3[0] = "Id!='";
											array3[1] = Guid.Empty.ToString();
											array3[2] = "' and RecordId='";
											array3[3] = modelByTermId.Id.ToString();
											array3[4] = "'AND StaDate>'";
											int num5 = 5;
											object obj5 = dt.Rows[i]["开始时间"];
											array3[num5] = ((obj5 != null) ? obj5.ToString() : null);
											array3[6] = "'AND EndDate<'";
											int num6 = 7;
											object obj6 = dt.Rows[i]["结束时间"];
											array3[num6] = ((obj6 != null) ? obj6.ToString() : null);
											array3[8] = "'";
											bool flag8 = ecb_Event3.GetRecordCount(string.Concat(array3)) > 0;
											IL_4A4:
											bool flag9 = flag8;
											if (flag9)
											{
												StringBuilder stringBuilder2 = stringBuilder;
												string[] array4 = new string[5];
												array4[0] = "<li style='color:red;'>【";
												int num7 = 1;
												object obj7 = dt.Rows[i]["开始时间"];
												array4[num7] = ((obj7 != null) ? obj7.ToString() : null);
												array4[2] = " ~ ";
												int num8 = 3;
												object obj8 = dt.Rows[i]["结束时间"];
												array4[num8] = ((obj8 != null) ? obj8.ToString() : null);
												array4[4] = " 】已存在其它活动！</li>";
												stringBuilder2.AppendLine(string.Concat(array4));
												goto IL_6DE;
											}
											this.modelEvent = new ECB.PC.Model.ecb_Event();
											this.modelEvent.StaDate = Convert.ToDateTime(dt.Rows[i]["开始时间"]);
											this.modelEvent.EndDate = new DateTime?(Convert.ToDateTime(dt.Rows[i]["结束时间"]));
											this.modelEvent.Remark = dt.Rows[i]["备注"].ToString();
											this.modelEvent.RecordId = modelByTermId.Id;
											bool flag10 = dt.Rows[i]["休假/调课/其他"].ToString() == "休假";
											if (flag10)
											{
												this.modelEvent.Type = 1;
											}
											else
											{
												bool flag11 = dt.Rows[i]["休假/调课/其他"].ToString() == "调课";
												if (flag11)
												{
													this.modelEvent.Type = 2;
												}
												else
												{
													bool flag12 = dt.Rows[i]["休假/调课/其他"].ToString() == "其他";
													if (flag12)
													{
														this.modelEvent.Type = 3;
													}
												}
											}
											this.modelEvent.ColumnID = base.modelAreaUser.ColumnID;
											this.modelEvent.ColumnPath = base.modelAreaUser.ColumnPath;
											this.modelEvent.CreateTime = DateTime.Now;
											this.modelEvent.Creator = new Guid(base.UserId);
											this.bllEvent.Add(this.modelEvent);
											goto IL_6DE;
											IL_4A3:
											flag8 = true;
											goto IL_4A4;
										}
										stringBuilder.AppendLine("Excel第" + (i + 2).ToString() + "行：[备注] , 不能为空！");
									}
								}
							}
						}
						IL_6DE:;
					}
				}
				else
				{
					stringBuilder.AppendLine("<li style='color:red;'>请先添加校历！</li>");
				}
			}
			else
			{
				stringBuilder.AppendLine("<li style='color:red;'>请确保列名存在[开始时间]、[结束时间]、[休假/调课/其他]、[备注]</li>");
			}
			bool flag13 = string.IsNullOrEmpty(stringBuilder.ToString());
			if (flag13)
			{
				stringBuilder.AppendLine("<li style='color:red;'>导入成功！</li>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0002B010 File Offset: 0x00029210
		public string NumberToChinese(int number)
		{
			string text = string.Empty;
			string text2 = number.ToString();
			string text3 = text2.Substring(0, 1);
			string text4 = text3;
			string text5 = text4;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text5);
			if (num <= 856466825U)
			{
				if (num <= 822911587U)
				{
					if (num != 806133968U)
					{
						if (num == 822911587U)
						{
							if (text5 == "4")
							{
								text = "四";
								goto IL_1AB;
							}
						}
					}
					else if (text5 == "5")
					{
						text = "五";
						goto IL_1AB;
					}
				}
				else if (num != 839689206U)
				{
					if (num == 856466825U)
					{
						if (text5 == "6")
						{
							text = "六";
							goto IL_1AB;
						}
					}
				}
				else if (text5 == "7")
				{
					text = "七";
					goto IL_1AB;
				}
			}
			else if (num <= 906799682U)
			{
				if (num != 873244444U)
				{
					if (num == 906799682U)
					{
						if (text5 == "3")
						{
							text = "三";
							goto IL_1AB;
						}
					}
				}
				else if (text5 == "1")
				{
					text = "一";
					goto IL_1AB;
				}
			}
			else if (num != 923577301U)
			{
				if (num != 1007465396U)
				{
					if (num == 1024243015U)
					{
						if (text5 == "8")
						{
							text = "八";
							goto IL_1AB;
						}
					}
				}
				else if (text5 == "9")
				{
					text = "九";
					goto IL_1AB;
				}
			}
			else if (text5 == "2")
			{
				text = "二";
				goto IL_1AB;
			}
			text = "零";
			IL_1AB:
			bool flag = text2.Length > 1;
			if (flag)
			{
				switch (text2.Length)
				{
				case 2:
				case 6:
					text += "十";
					break;
				case 3:
				case 7:
					text += "百";
					break;
				case 4:
					text += "千";
					break;
				case 5:
					text += "万";
					break;
				default:
					text = (text ?? "");
					break;
				}
				text += this.NumberToChinese(int.Parse(text2.Substring(1, text2.Length - 1)));
			}
			return text;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0002B278 File Offset: 0x00029478
		protected void btnDel_Click(object sender, EventArgs e)
		{
			ECB.PC.Model.ecb_Record modelByTermId = new ECB.PC.BLL.ecb_Record().GetModelByTermId(this.CurrTermId);
			bool flag = modelByTermId != null;
			if (flag)
			{
				new ECB.PC.BLL.ecb_Record().Delete(modelByTermId.Id);
				new ECB.PC.BLL.ecb_Event().DeleteByRecord(modelByTermId.Id);
				MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
				this.content.Style.Add("display", "none");
				this.btnAdd.Style.Add("display", "block");
				this.nodata.Style.Add("display", "block");
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0002B324 File Offset: 0x00029524
		public int NumWeeks(DateTime dt, DateTime endDate)
		{
			int year = dt.Year;
			int month = dt.Month;
			int day = dt.Day;
			DateTime dateTime = new DateTime(year, month, day);
			DateTime dateTime2 = Convert.ToDateTime(dateTime.ToString("yyyy-MM-" + DateTime.DaysInMonth(dateTime.Year, dateTime.Month).ToString()));
			bool flag = endDate < Convert.ToDateTime(dateTime.ToString("yyyy-MM-" + DateTime.DaysInMonth(dateTime.Year, dateTime.Month).ToString()));
			if (flag)
			{
				dateTime2 = Convert.ToDateTime(endDate.ToString("yyyy-MM-dd"));
			}
			int num = 1;
			int num2 = Convert.ToInt32(dateTime.DayOfWeek.ToString("d"));
			DateTime dateTime3 = (num2 == 0) ? dateTime : dateTime.AddDays((double)(7 - num2));
			while (dateTime3.AddDays(1.0) <= dateTime2)
			{
				num++;
				dateTime = dateTime3.AddDays(1.0);
				dateTime3 = ((dateTime3.AddDays(7.0) > dateTime2) ? dateTime2 : dateTime3.AddDays(7.0));
			}
			return num;
		}

		// Token: 0x040004BC RID: 1212
		private ECB.PC.Model.ecb_Event modelEvent = new ECB.PC.Model.ecb_Event();

		// Token: 0x040004BD RID: 1213
		private ECB.PC.BLL.ecb_Event bllEvent = new ECB.PC.BLL.ecb_Event();

		// Token: 0x040004BE RID: 1214
		public string IsCurrTerm = "";

		// Token: 0x040004BF RID: 1215
		public Guid CurrTermId = Guid.Empty;

		// Token: 0x040004C0 RID: 1216
		protected HtmlForm form1;

		// Token: 0x040004C1 RID: 1217
		protected Button btnSearch;

		// Token: 0x040004C2 RID: 1218
		protected HtmlInputButton btnAdd;

		// Token: 0x040004C3 RID: 1219
		protected HtmlGenericControl content;

		// Token: 0x040004C4 RID: 1220
		protected HtmlGenericControl date;

		// Token: 0x040004C5 RID: 1221
		protected HtmlGenericControl tableTitle;

		// Token: 0x040004C6 RID: 1222
		protected HtmlGenericControl caozuo;

		// Token: 0x040004C7 RID: 1223
		protected Button btnDownload;

		// Token: 0x040004C8 RID: 1224
		protected FileUpload fupScore;

		// Token: 0x040004C9 RID: 1225
		protected Button btnImport;

		// Token: 0x040004CA RID: 1226
		protected HtmlInputButton btnEdit;

		// Token: 0x040004CB RID: 1227
		protected Button btnDelete;

		// Token: 0x040004CC RID: 1228
		protected Literal litData;

		// Token: 0x040004CD RID: 1229
		protected Label lblMessage;

		// Token: 0x040004CE RID: 1230
		protected HtmlGenericControl nodata;
	}
}
