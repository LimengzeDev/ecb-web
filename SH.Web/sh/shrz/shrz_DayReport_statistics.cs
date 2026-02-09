using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using SH.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace SH.Web.sh.shrz
{
	// Token: 0x02000004 RID: 4
	public class shrz_DayReport_statistics : AdminCommonJC
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00006DE8 File Offset: 0x00004FE8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
				if (jc_TermInfos != null)
				{
					this.ddlGrade.DataSource = new YunEdu.BLL.JC_GradeInfos().GetList(string.Concat(new object[]
					{
						"SchoolColumnId=",
						jc_TermInfos.SchoolColumnId,
						" AND SchoolYear='",
						jc_TermInfos.SchoolYear,
						"'order by orderid"
					})).Tables[0];
					this.ddlGrade.DataTextField = "GradeName";
					this.ddlGrade.DataValueField = "Id";
					this.ddlGrade.DataBind();
				}
				this.ddlGrade.Items.Insert(0, new ListItem("==请选择年级==", ""));
				this.txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00006EF8 File Offset: 0x000050F8
		protected void btnDay_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Now;
			DateTime.TryParse(this.txtDate.Text, out now);
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue) && now != DateTime.MinValue)
			{
				DataTable dataTable = GetRecordByPageOrder.GetModel("sh_room INNER JOIN sh_users ON sh_users.RoomId=sh_room.Id INNER JOIN JC_StudentInfos ON JC_StudentInfos.ID=sh_users.UserId INNER JOIN sh_building ON sh_room.BuildingId=sh_building.Id", "BuildingId,sh_users.RoomId,sh_room.Name,sh_building.Name buildingname", string.Concat(new object[]
				{
					"Chatacter='",
					1,
					"'and JC_StudentInfos.GradeID='",
					this.ddlGrade.SelectedValue,
					"'GROUP BY sh_room.BuildingId,sh_users.RoomId,sh_building.OrderId,sh_room.OrderId,sh_room.Name,sh_building.Name ORDER BY sh_building.OrderId,sh_building.Name,sh_room.OrderId,sh_room.Name"
				}), null).Tables[0];
				DataTable dataTable2 = new NXWRZ.BLL.nxwrz_items().GetList(string.Concat(new object[]
				{
					"Category='",
					1,
					"'AND GradeCode=''AND IsSta=1 AND ColumnId=",
					base.modelAreaUser.ColumnID,
					" ORDER BY OrderId"
				})).Tables[0];
				Guid empty = Guid.Empty;
				Guid.TryParse(GetRecordByPageOrder.GetModelField("nxwrz_dutys", "Id", string.Concat(new object[]
				{
					"StartTime<='",
					now,
					"'AND EndTime>='",
					now,
					"'AND GradeId='",
					this.ddlGrade.SelectedValue,
					"'"
				})), out empty);
				DataTable dataTable3 = new shrz_records().GetList(string.Concat(new object[]
				{
					"GradeId='",
					this.ddlGrade.SelectedValue,
					"'AND DutyId='",
					empty,
					"'AND Week=",
					(int)now.DayOfWeek
				})).Tables[0];
				stringBuilder.Append("<table>");
				stringBuilder.AppendLine(string.Concat(new object[]
				{
					"<tr><th rowspan='2'></th><th rowspan='2'>室号</th><th colspan='",
					dataTable2.Rows.Count,
					"'>",
					now.Year,
					".",
					now.Month,
					".",
					now.Day,
					"</th><th rowspan='2' style='color:red;'>合计</th></tr>"
				}));
				stringBuilder.Append("<tr>");
				if (dataTable2.Rows.Count == 0)
				{
					stringBuilder.Append("<th></th>");
				}
				foreach (object obj in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("<th>" + dataRow["Description"] + "</th>");
				}
				stringBuilder.Append("</tr>");
				DataTable dataTable4 = dataTable.DefaultView.ToTable();
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					stringBuilder.Append("<tr>");
					dataTable4.DefaultView.RowFilter = "BuildingId='" + dataRow2["BuildingId"] + "'";
					if (dataTable4.DefaultView.Count > 0)
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							"<th rowspan='",
							dataTable4.DefaultView.Count,
							"'>",
							dataRow2["buildingname"],
							"</th>"
						}));
						dataTable4.DefaultView.RowFilter = "BuildingId <>'" + dataRow2["BuildingId"] + "'";
						dataTable4 = dataTable4.DefaultView.ToTable();
					}
					int num = 0;
					stringBuilder.Append("<td>" + dataRow2["Name"] + "</td>");
					if (dataTable2.Rows.Count == 0)
					{
						stringBuilder.Append("<td></td>");
					}
					foreach (object obj3 in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj3;
						dataTable3.DefaultView.RowFilter = string.Concat(new object[]
						{
							"RoomId='",
							dataRow2["RoomId"],
							"'AND ItemId='",
							dataRow["Id"],
							"'"
						});
						if (dataTable3.DefaultView.Count > 0)
						{
							if (dataRow["ItemType"].ToString() != 2.ToString())
							{
								decimal num2 = 0m;
								foreach (object obj4 in dataTable3.DefaultView.ToTable().Rows)
								{
									DataRow dataRow3 = (DataRow)obj4;
									num2 += decimal.Parse(dataRow3["ItemScore"].ToString());
								}
								num2 = decimal.Round(num2);
								if (dataRow["ItemType"].ToString() == 1.ToString())
								{
									num += decimal.ToInt32(num2);
								}
								stringBuilder.Append("<td>" + decimal.ToInt32(num2) + "</td>");
							}
							else
							{
								stringBuilder.Append("<td>" + dataTable3.DefaultView.ToTable().Rows[0]["ItemValue"] + "</td>");
							}
						}
						else
						{
							stringBuilder.Append("<td></td>");
						}
					}
					stringBuilder.Append("<td style='color:red;'>" + num + "</td>");
					stringBuilder.AppendLine("</tr>");
				}
				stringBuilder.Append("</table>");
			}
			this.Literal1.Text = stringBuilder.ToString();
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00007684 File Offset: 0x00005884
		protected void btnWeekday_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue))
			{
				DateTime dtTime = default(DateTime);
				DateTime.TryParse(this.txtDate.Text, out dtTime);
				NXWRZ.Model.nxwrz_dutys model = new NXWRZ.BLL.nxwrz_dutys().GetModel(new Guid(this.ddlGrade.SelectedValue), dtTime);
				if (model != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<table>");
					DataTable dataTable = GetRecordByPageOrder.GetModel("sh_room INNER JOIN sh_users ON sh_users.RoomId=sh_room.Id INNER JOIN JC_StudentInfos ON JC_StudentInfos.ID=sh_users.UserId INNER JOIN sh_building ON sh_room.BuildingId=sh_building.Id", "BuildingId,sh_users.RoomId,sh_room.Name,sh_building.Name buildingname", string.Format("Chatacter='{0}'and JC_StudentInfos.GradeID='{1}'GROUP BY sh_room.BuildingId,sh_users.RoomId,sh_building.OrderId,sh_room.OrderId,sh_room.Name,sh_building.Name ORDER BY sh_building.OrderId,sh_building.Name,sh_room.OrderId,sh_room.Name", 1, model.GradeId), null).Tables[0];
					DataTable dataTable2 = new NXWRZ.BLL.nxwrz_items().GetList(string.Concat(new object[]
					{
						"Category='",
						1,
						"'AND GradeCode=''AND IsSta=1 AND ColumnId=",
						base.modelAreaUser.ColumnID,
						" ORDER BY OrderId"
					})).Tables[0];
					stringBuilder.AppendLine("<tr><th rowspan='2'></th><th rowspan='2'>室号</th>");
					StringBuilder stringBuilder2 = new StringBuilder();
					DateTime t = model.StartTime.Value;
					DateTime value = model.EndTime.Value;
					while (t <= value)
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							"<th colspan='",
							dataTable2.Rows.Count,
							"'>",
							t.Year,
							".",
							t.Month,
							".",
							t.Day,
							"</th>"
						}));
						if (dataTable2.Rows.Count == 0)
						{
							stringBuilder2.Append("<th></th>");
						}
						foreach (object obj in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							stringBuilder2.Append("<th>" + dataRow["Description"] + "</th>");
						}
						t = t.AddDays(1.0);
					}
					stringBuilder.Append("<th rowspan='2' style='color:red;'>总计</th></tr>");
					stringBuilder.Append("<tr>" + stringBuilder2.ToString() + "</tr>");
					stringBuilder.Append("</tr>");
					DataTable dataTable3 = dataTable.DefaultView.ToTable();
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						stringBuilder.Append("<tr>");
						dataTable3.DefaultView.RowFilter = "BuildingId='" + dataRow2["BuildingId"] + "'";
						if (dataTable3.DefaultView.Count > 0)
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								"<th rowspan='",
								dataTable3.DefaultView.Count,
								"'>",
								dataRow2["buildingname"],
								"</th>"
							}));
							dataTable3.DefaultView.RowFilter = "BuildingId <>'" + dataRow2["BuildingId"] + "'";
							dataTable3 = dataTable3.DefaultView.ToTable();
						}
						int num = 0;
						stringBuilder.Append("<td>" + dataRow2["Name"] + "</td>");
						t = model.StartTime.Value;
						value = model.EndTime.Value;
						while (t <= value)
						{
							DataTable dataTable4 = new shrz_records().GetList(string.Concat(new object[]
							{
								"RoomId='",
								dataRow2["RoomId"],
								"'AND GradeId='",
								model.GradeId,
								"'AND DutyId='",
								model.Id,
								"'AND Week=",
								(int)t.DayOfWeek
							})).Tables[0];
							if (dataTable2.Rows.Count == 0)
							{
								stringBuilder.Append("<td></td>");
							}
							else
							{
								foreach (object obj3 in dataTable2.Rows)
								{
									DataRow dataRow = (DataRow)obj3;
									dataTable4.DefaultView.RowFilter = "ItemId='" + dataRow["Id"] + "'";
									if (dataTable4.DefaultView.Count > 0)
									{
										if (dataRow["ItemType"].ToString() != 2.ToString())
										{
											decimal num2 = 0m;
											foreach (object obj4 in dataTable4.DefaultView.ToTable().Rows)
											{
												DataRow dataRow3 = (DataRow)obj4;
												num2 += decimal.Parse(dataRow3["ItemScore"].ToString());
											}
											num2 = decimal.Round(num2);
											if (dataRow["ItemType"].ToString() == 1.ToString())
											{
												num += decimal.ToInt32(num2);
											}
											stringBuilder.Append("<td>" + decimal.ToInt32(num2) + "</td>");
										}
										else
										{
											stringBuilder.Append("<td>" + dataTable4.DefaultView.ToTable().Rows[0]["ItemValue"] + "</td>");
										}
									}
									else
									{
										stringBuilder.Append("<td></td>");
									}
								}
							}
							t = t.AddDays(1.0);
						}
						stringBuilder.Append("<td style='color:red;'>" + num + "</td>");
						stringBuilder.AppendLine("</tr>");
					}
					stringBuilder.Append("</table>");
					this.Literal1.Text = stringBuilder.ToString();
				}
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00007E58 File Offset: 0x00006058
		protected void btnPush_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			NXWRZ.BLL.nxwrz_dutys nxwrz_dutys = new NXWRZ.BLL.nxwrz_dutys();
			NXWRZ.BLL.nxwrz_push_users nxwrz_push_users = new NXWRZ.BLL.nxwrz_push_users();
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(this.ddlGrade.SelectedValue));
			try
			{
				int num = 0;
				DateTime now = DateTime.Now;
				DateTime.TryParse(this.txtDate.Text, out now);
				NXWRZ.Model.nxwrz_dutys model2 = new NXWRZ.BLL.nxwrz_dutys().GetModel(model.ID, now);
				if (model != null && model2 != null)
				{
					DateTime value = model2.StartTime.Value;
					DateTime value2 = model2.EndTime.Value;
					StringBuilder stringBuilder = new StringBuilder();
					string url = string.Concat(new object[]
					{
						HttpContext.Current.Request.Url.Authority,
						"/sh/shrz/wx/shrz_weekReport.html?GradeID=",
						model.ID,
						"&currentDay=",
						now
					});
					DataSet pushUsers = nxwrz_push_users.GetPushUsers(base.modelAreaUser.ColumnID, 1.ToString(), 2.ToString());
					int num2 = pushUsers.Tables[0].Rows.Count;
					foreach (object obj in pushUsers.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow["UserName"].ToString();
						DataSet gradeByTeacher = new YunEdu.BLL.JC_Subjects().GetGradeByTeacher(base.modelAreaUser.ColumnID, text);
						if (gradeByTeacher != null && gradeByTeacher.Tables[0].Rows.Count > 0 && gradeByTeacher.Tables[0].Select("ID='" + model.ID + "'").Count<DataRow>() > 0)
						{
							num++;
							stringBuilder.Append(text);
							stringBuilder.Append("|");
							if (num % 100 == 0 || num == num2)
							{
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = model.GradeName + "周报表统计";
								qyArticlesNews.description = value.ToString("yyyy-MM-dd") + "至" + value2.ToString("yyyy-MM-dd") + " 点击查看详情";
								qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/classlog.jpg";
								qyArticlesNews.url = url;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
								qyNewsMessage.touser = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
								stringBuilder.Clear();
							}
						}
						else
						{
							num2--;
						}
					}
				}
				if (num > 0)
				{
					MessageBox.ResponseScript(this, "layer.msg('推送成功！');");
				}
				else
				{
					MessageBox.ResponseScript(this, "layer.msg('未找到需要推送的用户，请确认是否有相关配置！');");
				}
			}
			catch (Exception)
			{
				MessageBox.ResponseScript(this, "layer.msg('推送失败！');");
			}
		}

		// Token: 0x04000009 RID: 9
		protected HtmlForm form1;

		// Token: 0x0400000A RID: 10
		protected DropDownList ddlGrade;

		// Token: 0x0400000B RID: 11
		protected TextBox txtDate;

		// Token: 0x0400000C RID: 12
		protected Button btnDay;

		// Token: 0x0400000D RID: 13
		protected Button btnWeekday;

		// Token: 0x0400000E RID: 14
		protected Button btnPush;

		// Token: 0x0400000F RID: 15
		protected Literal Literal1;
	}
}
