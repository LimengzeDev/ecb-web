using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200002E RID: 46
	public class GetDutyWeeks : IHttpHandler
	{
		// Token: 0x06000219 RID: 537 RVA: 0x00027538 File Offset: 0x00025738
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "GetItem":
					this.GetItem(context);
					break;
				case "GetScore":
					this.GetScore(context);
					break;
				case "SaveFile":
					this.SaveFile(context);
					break;
				case "ShowFile":
					this.ShowFile(context);
					break;
				case "SaveScore":
					this.SaveScore(context);
					break;
				case "GetCurrentGrade":
					this.GetCurrentGrade(context);
					break;
				case "autoSave":
					this.autoSave(context);
					break;
				case "GetPadScore":
					this.GetPadScore(context);
					break;
				case "GetClassByUserId":
					this.GetClassByUserId(context);
					break;
				case "GetScoreByClass":
					this.GetScoreByClass(context);
					break;
				case "SaveScoreClass":
					this.SaveScoreClass(context);
					break;
				case "GetClassByGrade":
					this.GetClassByGrade(context);
					break;
				}
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x000276E8 File Offset: 0x000258E8
		private void GetPadScore(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["columnId"];
			string input = context.Request.Form["itemId"];
			string input2 = context.Request.Form["gradeId"];
			string s = context.Request.Form["date"];
			string text2 = context.Request.Form["RoleLevel"];
			Guid userId;
			Guid.TryParse(context.Request.QueryString["userid"], out userId);
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				Guid id;
				Guid guid;
				DateTime dateTime;
				if (Guid.TryParse(input, out id) && Guid.TryParse(input2, out guid) && DateTime.TryParse(s, out dateTime) && dateTime <= DateTime.Now)
				{
					bool flag = false;
					ECB.API.Model.nxwrz_items model = this.bllItems.GetModel(id);
					ECB.API.Model.nxwrz_dutys model2 = this.bllDuty.GetModel(guid, dateTime);
					if (model != null && model2 != null)
					{
						if (model.Description.Contains("到校考勤"))
						{
							flag = true;
						}
						DataTable classTable = this.bllRecord.GetClassTable(guid);
						DataTable dataTable = this.bllRecord.GetList(string.Format("ItemId='{0}' and ColumnId={1}  and convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{2}',120) AND ItemScore<>-1 ", model.Id, num, dateTime.ToString("yyyy-MM-dd"))).Tables[0];
						if (classTable.Rows.Count > 0)
						{
							stringBuilder.Append("<div class='mui-row' style='border-top: 1px solid #D2D2D2;border-left: 1px solid #D2D2D2;''>");
							int num2 = -999;
							int num3 = 999;
							if (!string.IsNullOrEmpty(model.MinValue.ToString()))
							{
								num2 = model.MinValue;
							}
							if (!string.IsNullOrEmpty(model.MaxValue.ToString()))
							{
								num3 = model.MaxValue;
							}
							foreach (object obj in classTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								int num4 = 0;
								int.TryParse(dataRow["TotalCount"].ToString(), out num4);
								stringBuilder.AppendFormat("<div class='classScore mui-col-sm-6 mui-col-xs-12'><span>{0}</span>", dataRow["ClassName"]);
								DataRow[] array = dataTable.Select("ClassId='" + dataRow["ClassId"].ToString() + "'");
								string text3 = "";
								if ((model2.StartTime <= DateTime.Now && model2.EndTime >= DateTime.Now) || text2.Contains(4.ToString()))
								{
									if (array.Length > 0)
									{
										if (model.ItemType == 2.ToString())
										{
											if (array[0]["ItemValue"].ToString() == "优")
											{
												stringBuilder.AppendFormat(" <div class='Other' classid='{0}'><div class='mui-input-row'><div class='mui-switch mui-active mui-switch-blue'><div class='mui-switch-handle'></div></div></div></div>", dataRow["ClassId"]);
											}
											else if (array[0]["ItemValue"].ToString() == "良")
											{
												stringBuilder.AppendFormat("<div class='Other' classid='{0}'><div class='mui-input-row'><div class='mui-switch  mui-switch-blue'><div class='mui-switch-handle'></div></div></div></div>", dataRow["ClassId"]);
											}
											else
											{
												stringBuilder.AppendFormat("<div class='Other' classid='{0}'><div class='mui-input-row'><div class='mui-switch  mui-switch-blue'><div class='mui-switch-handle'></div></div></div></div>", dataRow["ClassId"]);
											}
										}
										else if (model.ItemType == 0.ToString())
										{
											decimal d;
											if (decimal.TryParse(array[0]["ItemScore"].ToString(), out d))
											{
												text3 = ((int)Math.Round(d, 0)).ToString();
											}
											stringBuilder.AppendFormat("<div  class='socre'><div class='mui-numbox' data-numbox-step='1' data-numbox-min='{2}' data-numbox-max='{3}'><button class='mui-btn mui-btn-numbox-minus' type='button'>-</button><input class='mui-input-numbox' classid='{1}' type='number'  value='{0}'/><button class='mui-btn mui-btn-numbox-plus' type='button'>+</button></div></div>", new object[]
											{
												text3,
												dataRow["ClassId"],
												num2,
												num3
											});
										}
										else
										{
											text3 = array[0]["ItemScore"].ToString();
											stringBuilder.AppendFormat("<div class='socre'><div class='mui-numbox' data-numbox-step='1' data-numbox-min='{2}' data-numbox-max='{3}'><button class='mui-btn mui-btn-numbox-minus' type='button'>-</button><input class='mui-input-numbox' classid='{1}' type='number'  value='{0}'/><button class='mui-btn mui-btn-numbox-plus' type='button'>+</button></div></div>", new object[]
											{
												text3,
												dataRow["ClassId"],
												num2,
												num3
											});
										}
									}
									else if (model.ItemType == 2.ToString())
									{
										stringBuilder.AppendFormat("<div class='Other' classid='{0}'><div class='mui-input-row'><div class='mui-switch mui-active mui-switch-blue'><div class='mui-switch-handle'></div></div></div></div>", dataRow["ClassId"]);
									}
									else
									{
										if (flag)
										{
											int num5 = int.Parse(GetRecordByPageOrder.GetListByVW("api_kq_inout", 1, "count(1)", string.Format("ClassId='{0}' AND ReadDateTime>'{1}' AND ReadDateTime<'{2}' AND AttendanceType=1 AND AttendanceStatus=1", dataRow["ClassId"], dateTime, dateTime.AddDays(1.0)), "", null).Tables[0].Rows[0][0].ToString());
											int num6 = int.Parse(GetRecordByPageOrder.GetListByVW("JC_StudentInfos", 1, "count(1)", string.Format("ClassId='{0}' and ID not in(select userid from api_kq_inout where ClassId='{0}' AND ReadDateTime>'{1}' AND ReadDateTime<'{2}')", dataRow["ClassId"], dateTime, dateTime.AddDays(1.0)), "", null).Tables[0].Rows[0][0].ToString());
											text3 = (-(num5 + num6 * 2)).ToString();
										}
										else if (model.ItemType == 0.ToString())
										{
											text3 = model.DefaultValue.ToString();
										}
										else
										{
											text3 = model.DefaultValue.ToString();
										}
										stringBuilder.AppendFormat("<div class='socre'><div class='mui-numbox' data-numbox-step='1' data-numbox-min='{2}' data-numbox-max='{3}'><button class='mui-btn mui-btn-numbox-minus' type='button'>-</button><input class='mui-input-numbox' classid='{1}' type='number'  value='{0}'/><button class='mui-btn mui-btn-numbox-plus' type='button'>+</button></div></div>", new object[]
										{
											text3,
											dataRow["ClassId"],
											num2,
											num3
										});
									}
									stringBuilder.AppendFormat("<span class='file' classid='{0}' ><i class='icon iconfont icon-fujian'></i></span></div>", dataRow["ClassId"]);
								}
								else
								{
									if (array.Length > 0)
									{
										if (model.ItemType == 2.ToString())
										{
											text3 = array[0]["ItemValue"].ToString();
										}
										else if (model.ItemType == 0.ToString())
										{
											decimal d;
											if (decimal.TryParse(array[0]["ItemScore"].ToString(), out d))
											{
												text3 = ((int)Math.Round(d, 0)).ToString();
											}
										}
										else
										{
											text3 = array[0]["ItemScore"].ToString();
										}
										stringBuilder.AppendFormat("<div style='line-height:40px;' class='socre'>{0}</div>", text3);
									}
									else
									{
										stringBuilder.AppendFormat("<div style='line-height:40px;'  class='socre'>0</div>", new object[0]);
									}
									stringBuilder.AppendFormat("<span class='file' classid='{0}' ><i class='icon iconfont icon-fujian'></i></span></div>", dataRow["ClassId"]);
								}
							}
							stringBuilder.Append("</div>");
						}
						if ((!(model2.StartTime <= DateTime.Now) || !(model2.EndTime >= DateTime.Now)) && !text2.Contains(4.ToString()))
						{
							DataTable dataTable2 = this.bllDuty_user.GetDutyGrade(userId, dateTime).Tables[0];
							if (dataTable2.Select("GradeId='" + guid + "'").Length <= 0)
							{
								context.Response.Write("");
								return;
							}
						}
					}
					else
					{
						stringBuilder.Append("<span>无值周信息</span>");
					}
				}
			}
			context.Response.Write(stringBuilder);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00028040 File Offset: 0x00026240
		public void GetClassByUserId(HttpContext context)
		{
			string text = context.Request.QueryString["RoleLevel"];
			string text2 = context.Request.QueryString["ColumnId"];
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			Guid userId;
			if (Guid.TryParse(context.Request.QueryString["userid"], out userId))
			{
				DataTable dataTable = new DataTable();
				if (text.Contains(4.ToString()))
				{
					DataTable dataTable2 = new ECB.API.BLL.JC_GradeInfos().GetGradeBySchoolId(text2).Tables[0];
					DataTable dataTable3 = dataTable2.Clone();
					if (dataTable2.Rows.Count > 0)
					{
						DataRow dataRow = dataTable2.AsEnumerable().First<DataRow>();
						dataTable3.Rows.Add(dataRow.ItemArray);
						dataTable = new ECB.API.BLL.JC_ClassInfos().GetList(0, "GradeId='" + dataTable3.Rows[0]["ID"].ToString() + "'", "OrderId").Tables[0];
						dataTable.Columns.Add("ClassId");
						if (dataTable.Rows.Count > 0)
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow2 = (DataRow)obj;
								dataRow2["ClassId"] = dataRow2["ID"];
							}
						}
						actionResult.data = dataTable;
						actionResult.code = (dataTable.Rows.Count > 0);
					}
				}
				else
				{
					dataTable = this.bllDuty_user.GetDutyClass(userId, DateTime.Now, text2).Tables[0];
					actionResult.data = dataTable;
					actionResult.code = (dataTable.Rows.Count > 0);
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00028298 File Offset: 0x00026498
		private void GetCurrentGrade(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["RoleLevel"];
			string g = context.Request.QueryString["UserId"];
			string schoolId = context.Request.QueryString["ColumnId"];
			DataTable dataTable = new DataTable();
			if (text.Contains(4.ToString()))
			{
				dataTable = new ECB.API.BLL.JC_GradeInfos().GetGradeBySchoolId(schoolId).Tables[0];
				dataTable.Columns.Add("GradeId");
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["GradeId"] = dataRow["ID"];
					}
				}
			}
			else
			{
				dataTable = this.bll_dutyweekuser.GetDutyGrade(new Guid(g), DateTime.Now).Tables[0];
			}
			DataTable dataTable2 = dataTable.Clone();
			if (dataTable.Rows.Count > 0)
			{
				DataRow dataRow2 = dataTable.AsEnumerable().First<DataRow>();
				dataTable2.Rows.Add(dataRow2.ItemArray);
				actionResult.data = dataTable2;
				actionResult.code = true;
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未安排值周人员";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000284A0 File Offset: 0x000266A0
		private void GetItem(HttpContext context)
		{
			string text = context.Request.QueryString["RoleLevel"];
			string input = context.Request.QueryString["gradeId"];
			ActionResult actionResult = new ActionResult();
			DataTable dataTable = new DataTable();
			Guid id;
			if (Guid.TryParse(input, out id))
			{
				ECB.API.Model.JC_GradeInfos model = new ECB.API.BLL.JC_GradeInfos().GetModel(id);
				if (model != null)
				{
					if (text.Contains(7.ToString()))
					{
						dataTable = this.bllItems.GetList(0, string.Concat(new object[]
						{
							"(GradeCode='",
							model.GradeCode,
							"' or GradeCode='') and Description<>'请假人数' and Category=0 and ColumnId=",
							model.SchoolColumnId
						}), "OrderId").Tables[0];
					}
					else
					{
						dataTable = this.bllItems.GetList(0, string.Concat(new object[]
						{
							"(GradeCode='",
							model.GradeCode,
							"' or GradeCode='') and Category=0 and ColumnId=",
							model.SchoolColumnId
						}), "OrderId").Tables[0];
					}
					if (dataTable.Rows.Count > 0)
					{
						actionResult.data = dataTable;
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "年级id有误";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "年级id有误";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00028690 File Offset: 0x00026890
		private void GetScore(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["columnId"];
			string input = context.Request.Form["itemId"];
			string input2 = context.Request.Form["gradeId"];
			string s = context.Request.Form["date"];
			string text2 = context.Request.Form["RoleLevel"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				Guid id;
				Guid gradeId;
				DateTime dateTime;
				if (Guid.TryParse(input, out id) && Guid.TryParse(input2, out gradeId) && DateTime.TryParse(s, out dateTime) && dateTime <= DateTime.Now)
				{
					bool flag = false;
					ECB.API.Model.nxwrz_items model = this.bllItems.GetModel(id);
					ECB.API.Model.nxwrz_dutys model2 = this.bllDuty.GetModel(gradeId, dateTime);
					if (model != null && model2 != null)
					{
						if (model.Description.Contains("到校考勤"))
						{
							flag = true;
						}
						DataTable classTable = this.bllRecord.GetClassTable(gradeId);
						DataTable dataTable = this.bllRecord.GetList(string.Format("ItemId='{0}' and ColumnId={1}  and convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{2}',120) AND ItemScore<>-1 ", model.Id, num, dateTime.ToString("yyyy-MM-dd"))).Tables[0];
						if (classTable.Rows.Count > 0)
						{
							stringBuilder.Append("<table><tr>");
							int num2 = -999;
							int num3 = 999;
							if (!string.IsNullOrEmpty(model.MinValue.ToString()))
							{
								num2 = model.MinValue;
							}
							if (!string.IsNullOrEmpty(model.MaxValue.ToString()))
							{
								num3 = model.MaxValue;
							}
							foreach (object obj in classTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								stringBuilder.AppendFormat("<tr><td>{0}</td>", dataRow["ClassName"]);
								DataRow[] array = dataTable.Select("ClassId='" + dataRow["ClassId"].ToString() + "'");
								string text3 = "";
								if ((model2.StartTime <= DateTime.Now && model2.EndTime >= DateTime.Now) || text2.Contains(4.ToString()))
								{
									if (array.Length > 0)
									{
										if (model.ItemType == 2.ToString())
										{
											if (array[0]["ItemValue"].ToString() == "优")
											{
												stringBuilder.AppendFormat("<td> <div class='Other' classid='{0}'><div class='mui-input-row'><div class='mui-switch mui-active mui-switch-blue'><div class='mui-switch-handle'></div></div></div></div></td>", dataRow["ClassId"]);
											}
											else if (array[0]["ItemValue"].ToString() == "良")
											{
												stringBuilder.AppendFormat("<td><div class='Other' classid='{0}'><div class='mui-input-row'><div class='mui-switch  mui-switch-blue'><div class='mui-switch-handle'></div></div></div></div></td>", dataRow["ClassId"]);
											}
											else
											{
												stringBuilder.AppendFormat("<td><div class='Other' classid='{0}'><div class='mui-input-row'><div class='mui-switch  mui-switch-blue'><div class='mui-switch-handle'></div></div></div></div></td>", dataRow["ClassId"]);
											}
										}
										else if (model.ItemType == 0.ToString())
										{
											decimal d;
											if (decimal.TryParse(array[0]["ItemScore"].ToString(), out d))
											{
												text3 = ((int)Math.Round(d, 0)).ToString();
											}
											stringBuilder.AppendFormat("<td class='socre'><div ><div class='mui-numbox' data-numbox-step='1' data-numbox-min='{2}' data-numbox-max='{3}'><button class='mui-btn mui-btn-numbox-minus' type='button'>-</button><input class='mui-input-numbox' classid='{1}' type='number'  value='{0}'/><button class='mui-btn mui-btn-numbox-plus' type='button'>+</button></div></div></td>", new object[]
											{
												text3,
												dataRow["ClassId"],
												num2,
												num3
											});
										}
										else
										{
											text3 = array[0]["ItemScore"].ToString();
											stringBuilder.AppendFormat("<td class='socre'><div ><div class='mui-numbox' data-numbox-step='1' data-numbox-min='{2}' data-numbox-max='{3}'><button class='mui-btn mui-btn-numbox-minus' type='button'>-</button><input class='mui-input-numbox' classid='{1}' type='number'  value='{0}'/><button class='mui-btn mui-btn-numbox-plus' type='button'>+</button></div></div></td>", new object[]
											{
												text3,
												dataRow["ClassId"],
												num2,
												num3
											});
										}
									}
									else if (model.ItemType == 2.ToString())
									{
										stringBuilder.AppendFormat("<td><div class='Other' classid='{0}'><div class='mui-input-row'><div class='mui-switch mui-active mui-switch-blue'><div class='mui-switch-handle'></div></div></div></div></td>", dataRow["ClassId"]);
									}
									else
									{
										if (flag)
										{
											int num4 = int.Parse(GetRecordByPageOrder.GetListByVW("api_kq_inout", 1, "count(1)", string.Format("ClassId='{0}' AND ReadDateTime>'{1}' AND ReadDateTime<'{2}' AND AttendanceType=1 AND AttendanceStatus=1", dataRow["ClassId"], dateTime, dateTime.AddDays(1.0)), "", null).Tables[0].Rows[0][0].ToString());
											int num5 = int.Parse(GetRecordByPageOrder.GetListByVW("JC_StudentInfos", 1, "count(1)", string.Format("ClassId='{0}' and ID not in(select userid from api_kq_inout where ClassId='{0}' AND ReadDateTime>'{1}' AND ReadDateTime<'{2}')", dataRow["ClassId"], dateTime, dateTime.AddDays(1.0)), "", null).Tables[0].Rows[0][0].ToString());
											text3 = (-(num4 + num5 * 2)).ToString();
										}
										else if (model.ItemType == 0.ToString())
										{
											text3 = model.DefaultValue.ToString();
										}
										else
										{
											text3 = model.DefaultValue.ToString();
										}
										stringBuilder.AppendFormat("<td class='socre'><div ><div class='mui-numbox' data-numbox-step='1' data-numbox-min='{2}' data-numbox-max='{3}'><button class='mui-btn mui-btn-numbox-minus' type='button'>-</button><input class='mui-input-numbox' classid='{1}' type='number'  value='{0}'/><button class='mui-btn mui-btn-numbox-plus' type='button'>+</button></div></div></td>", new object[]
										{
											text3,
											dataRow["ClassId"],
											num2,
											num3
										});
									}
									stringBuilder.AppendFormat("<td><span class='file' classid='{0}' ><i class='icon iconfont icon-fujian'></i></span></td></tr>", dataRow["ClassId"]);
								}
								else
								{
									if (array.Length > 0)
									{
										if (model.ItemType == 2.ToString())
										{
											text3 = array[0]["ItemValue"].ToString();
										}
										else if (model.ItemType == 0.ToString())
										{
											decimal d;
											if (decimal.TryParse(array[0]["ItemScore"].ToString(), out d))
											{
												text3 = ((int)Math.Round(d, 0)).ToString();
											}
										}
										else
										{
											text3 = array[0]["ItemScore"].ToString();
										}
										stringBuilder.AppendFormat("<td class='socre'><div >{0}</div></td>", text3);
									}
									else
									{
										stringBuilder.AppendFormat("<td class='socre'><div >0</div></td>", new object[0]);
									}
									stringBuilder.AppendFormat("<td><span class='file' classid='{0}' ><i class='icon iconfont icon-fujian'></i></span></td></tr>", dataRow["ClassId"]);
								}
							}
							stringBuilder.Append("</table>");
						}
					}
					else
					{
						stringBuilder.Append("<span>无值周信息</span>");
					}
				}
			}
			context.Response.Write(stringBuilder);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00028ED8 File Offset: 0x000270D8
		private void SaveFile(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string g = context.Request.QueryString["itemId"];
			string g2 = context.Request.QueryString["ClassId"];
			string s = context.Request.QueryString["date"];
			string comment = context.Request.Form["Comment"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.BM_Areas model2 = bm_Areas.GetModel(model.ColumnID);
					ECB.API.Model.nxwrz_records_img nxwrz_records_img = this.bllImg.GetModel(DateTime.Parse(s), new Guid(g), new Guid(g2));
					ECB.API.Model.nxwrz_records nxwrz_records = this.bllRecord.GetModel(DateTime.Parse(s), new Guid(g), new Guid(g2));
					ECB.API.Model.JC_ClassInfos model3 = new ECB.API.BLL.JC_ClassInfos().GetModel(new Guid(g2));
					ECB.API.Model.nxwrz_dutys model4 = this.bllDuty.GetModel(model3.GradeId, DateTime.Parse(s));
					string text2 = "";
					string[] array = new string[context.Request.Files.Count];
					string text3 = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}", new object[]
					{
						CodeTable.FileType.images,
						model.ColumnID,
						text,
						DateTime.Now.ToString("yyyy"),
						DateTime.Now.ToString("MM")
					});
					string text4 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), text3);
					for (int i = 0; i < context.Request.Files.Count; i++)
					{
						HttpPostedFile httpPostedFile = context.Request.Files[i];
						if (httpPostedFile != null)
						{
							if (!Directory.Exists(text4))
							{
								Directory.CreateDirectory(text4);
							}
							array[i] = text2;
							httpPostedFile.SaveAs(text4 + httpPostedFile.FileName);
							text2 = text2 + (text3 + httpPostedFile.FileName).Replace(context.Server.MapPath("/"), "") + "|";
						}
					}
					if (nxwrz_records != null)
					{
						nxwrz_records.Comment = comment;
						if (this.bllRecord.Update(nxwrz_records))
						{
							actionResult.code = true;
							actionResult.msg = "保存成功";
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = "保存失败";
						}
					}
					else
					{
						nxwrz_records = new ECB.API.Model.nxwrz_records();
						nxwrz_records.Id = Guid.NewGuid();
						if (nxwrz_records_img != null)
						{
							nxwrz_records.Id = nxwrz_records_img.RecordId;
						}
						nxwrz_records.ItemId = new Guid(g);
						nxwrz_records.UserId = new Guid(text);
						nxwrz_records.CreateTime = new DateTime?(DateTime.Parse(s));
						nxwrz_records.Week = model4.WeekNum;
						nxwrz_records.DutyId = model4.Id;
						nxwrz_records.ClassId = new Guid(g2);
						nxwrz_records.ColumnId = new int?(model2.ColumnID);
						nxwrz_records.ColumnPath = model2.ColumnPath;
						nxwrz_records.GradeId = model3.GradeId;
						nxwrz_records.Comment = comment;
						nxwrz_records.ItemScore = -1;
						if (this.bllRecord.Add(nxwrz_records))
						{
							actionResult.code = true;
							actionResult.msg = "保存成功";
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = "保存失败";
						}
					}
					if (context.Request.Files.Count != 0)
					{
						text2 = text2.Substring(0, text2.Length - 1);
						if (nxwrz_records_img != null)
						{
							nxwrz_records_img.ImgUrl = text2;
							this.bllImg.Update(nxwrz_records_img);
						}
						else
						{
							nxwrz_records_img = new ECB.API.Model.nxwrz_records_img();
							nxwrz_records_img.Id = Guid.NewGuid();
							nxwrz_records_img.ColumnId = new int?(model2.ColumnID);
							nxwrz_records_img.ColumnPath = model2.ColumnPath;
							nxwrz_records_img.RecordId = nxwrz_records.Id;
							nxwrz_records_img.ImgUrl = text2;
							nxwrz_records_img.UserId = new Guid(text);
							nxwrz_records_img.UploadTime = new DateTime?(DateTime.Parse(s));
							nxwrz_records_img.ClassId = new Guid(g2);
							nxwrz_records_img.ItemId = new Guid(g);
							this.bllImg.Add(nxwrz_records_img);
						}
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "权限不足";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00029418 File Offset: 0x00027618
		private void ShowFile(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string g = context.Request.QueryString["itemId"];
			string g2 = context.Request.QueryString["ClassId"];
			string s = context.Request.QueryString["date"];
			ECB.API.Model.nxwrz_records_img model = this.bllImg.GetModel(DateTime.Parse(s), new Guid(g), new Guid(g2));
			ECB.API.Model.nxwrz_records model2 = this.bllRecord.GetModel(DateTime.Parse(s), new Guid(g), new Guid(g2));
			if (model != null || model2 != null)
			{
				actionResult.code = true;
				if (model2 != null)
				{
					actionResult.data = model2;
				}
				if (model != null)
				{
					actionResult.obj = model;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "没有数据";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00029548 File Offset: 0x00027748
		private void SaveScore(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.Form["userId"];
			string text2 = context.Request.Form["Values"];
			string g = context.Request.Form["itemId"];
			string g2 = context.Request.Form["gradeId"];
			string s = context.Request.Form["date"];
			string text3 = context.Request.Form["RoleLevel"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.BM_Areas model2 = bm_Areas.GetModel(model.ColumnID);
					ECB.API.Model.nxwrz_items model3 = this.bllItems.GetModel(new Guid(g));
					ECB.API.Model.nxwrz_dutys model4 = this.bllDuty.GetModel(new Guid(g2), DateTime.Parse(s));
					if (model3.Description.Contains("晨跑终点缺席") || model3.Description.Contains("晨跑起点缺席"))
					{
						ECB.API.Model.nxwrz_items model5 = this.bllItems.GetModel(new Guid(g2), "晨跑应到人数");
						if (model5 != null && this.bllRecord.GetRecordCount(string.Format("CreateTime='{0}' AND ItemId='{1}' AND GradeId='{2}'", DateTime.Parse(s).ToString("yyyy-MM-dd"), model5.Id, new Guid(g2))) == 0)
						{
							this.bllRecord.SaveYDNum(new Guid(g2), model5.Id, DateTime.Parse(s), model4, new Guid(text));
						}
					}
					foreach (string text4 in text2.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries))
					{
						string[] array2 = text4.Split(new char[]
						{
							'|'
						}, StringSplitOptions.RemoveEmptyEntries);
						Guid classId;
						if (array2.Length == 2 && Guid.TryParse(array2[0], out classId))
						{
							if (this.bllRecord.Score(model4, model3, new Guid(g2), classId, array2[1], DateTime.Parse(s), new Guid(text), text3.Contains(4.ToString())))
							{
								num++;
							}
						}
						actionResult.code = true;
						actionResult.msg = "保存成功";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "权限不足";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00029858 File Offset: 0x00027A58
		private void autoSave(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["values"];
			Guid userId;
			Guid id;
			DateTime dateTime;
			int num;
			if (Guid.TryParse(context.Request.Form["userId"], out userId) && Guid.TryParse(context.Request.Form["key"], out id) && DateTime.TryParse(context.Request.Form["date"], out dateTime) && int.TryParse(context.Request.Form["type"], out num) && !string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(userId);
				int num2 = 0;
				if (model != null)
				{
					ECB.API.Model.BM_Areas model2 = bm_Areas.GetModel(model.ColumnID);
					string roleLevel = new ECB.API.BLL.aspnet_Roles().GetRoleLevel(userId);
					if (num == 1)
					{
						ECB.API.Model.nxwrz_items model3 = this.bllItems.GetModel(id);
						foreach (string text2 in text.Split(new char[]
						{
							','
						}, StringSplitOptions.RemoveEmptyEntries))
						{
							string[] array2 = text2.Split(new char[]
							{
								'|'
							}, StringSplitOptions.RemoveEmptyEntries);
							Guid guid;
							if (array2.Length == 2 && Guid.TryParse(array2[0], out guid))
							{
								ECB.API.Model.JC_ClassInfos model4 = this.bll_ClassInfos.GetModel(guid);
								ECB.API.Model.nxwrz_dutys model5 = this.bllDuty.GetModel(model4.GradeId, dateTime);
								if (this.bllRecord.Score(model5, model3, model4.GradeId, guid, array2[1], dateTime, userId, roleLevel.Contains(4.ToString())))
								{
									num2++;
								}
							}
						}
					}
					else if (num == 2)
					{
						ECB.API.Model.JC_ClassInfos model4 = this.bll_ClassInfos.GetModel(id);
						ECB.API.Model.nxwrz_dutys model5 = this.bllDuty.GetModel(model4.GradeId, dateTime);
						foreach (string text2 in text.Split(new char[]
						{
							','
						}, StringSplitOptions.RemoveEmptyEntries))
						{
							string[] array3 = text2.Split(new char[]
							{
								'|'
							}, StringSplitOptions.RemoveEmptyEntries);
							Guid id2;
							if (array3.Length == 2 && Guid.TryParse(array3[0], out id2))
							{
								ECB.API.Model.nxwrz_items model6 = this.bllItems.GetModel(id2);
								if (model5 != null && model6 != null && this.bllRecord.Score(model5, model6, model4.GradeId, model4.ID, array3[1], dateTime, userId, roleLevel.Contains(4.ToString())))
								{
									num2++;
								}
							}
						}
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "类型有误";
					}
					if (num2 > 0)
					{
						actionResult.code = true;
						actionResult.msg = "保存成功";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "userid有误";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "参数有误";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00029BF8 File Offset: 0x00027DF8
		private void GetScoreByClass(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DateTime dateTime = DateTime.Now.Date;
			string text = context.Request.Form["columnId"];
			string input = context.Request.Form["classId"];
			if (!string.IsNullOrEmpty(context.Request.Form["date"]))
			{
				dateTime = DateTime.Parse(context.Request.Form["date"]);
			}
			string text2 = context.Request.Form["RoleLevel"];
			string input2 = context.Request.Form["userid"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				Guid guid;
				Guid userId;
				if (Guid.TryParse(input, out guid) && Guid.TryParse(input2, out userId) && dateTime <= DateTime.Now)
				{
					bool flag = false;
					DataTable dataTable = new DataTable();
					ECB.API.Model.JC_ClassInfos model = this.bll_ClassInfos.GetModel(guid);
					if (model != null)
					{
						this.model_GradeInfos = this.bll_GradeInfos.GetModel(model.GradeId);
						if (this.model_GradeInfos != null)
						{
							if (text2.Contains(4.ToString()))
							{
								dataTable = this.bllDuty_user.GetDutyGrade(int.Parse(this.model_GradeInfos.SchoolColumnId.ToString()), this.model_GradeInfos.SchoolYear).Tables[0];
							}
							else
							{
								dataTable = this.bllDuty_user.GetDutyGrade(userId, dateTime).Tables[0];
							}
							if (dataTable.Select("GradeId='" + this.model_GradeInfos.ID + "'").Length > 0)
							{
								DataTable dataTable2 = this.bllItems.GetList(0, string.Concat(new object[]
								{
									"(GradeCode='",
									this.model_GradeInfos.GradeCode,
									"' or GradeCode='') and Category=0 and ColumnId=",
									this.model_GradeInfos.SchoolColumnId
								}), "OrderId").Tables[0];
								ECB.API.Model.nxwrz_dutys model2 = this.bllDuty.GetModel(this.model_GradeInfos.ID, dateTime);
								DataTable dataTable3 = this.bllRecord.GetList(string.Format("ClassId='{0}' and convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{1}',120) AND ItemScore<>-1 ", guid, dateTime.ToString("yyyy-MM-dd"))).Tables[0];
								DataTable classTable = this.bllRecord.GetClassTable(this.model_GradeInfos.ID);
								if (classTable.Rows.Count > 0)
								{
									stringBuilder.Append("<table><tr>");
									foreach (object obj in dataTable2.Rows)
									{
										DataRow dataRow = (DataRow)obj;
										string text3 = dataRow["Description"].ToString();
										string a = dataRow["ItemType"].ToString();
										string text4 = dataRow["DefaultValue"].ToString();
										int num2 = -999;
										int num3 = 999;
										if (!string.IsNullOrEmpty(dataRow["MinValue"].ToString()))
										{
											num2 = int.Parse(dataRow["MinValue"].ToString());
										}
										if (!string.IsNullOrEmpty(dataRow["MaxValue"].ToString()))
										{
											num3 = int.Parse(dataRow["MaxValue"].ToString());
										}
										if (text3.Contains("到校考勤"))
										{
											flag = true;
										}
										stringBuilder.AppendFormat("<tr><td>{0}</td>", text3);
										DataRow[] array = dataTable3.Select("ItemId='" + dataRow["Id"].ToString() + "'");
										string text5 = "";
										if ((model2.StartTime <= DateTime.Now && model2.EndTime >= DateTime.Now) || text2.Contains(4.ToString()))
										{
											if (array.Length > 0)
											{
												if (a == 2.ToString())
												{
													if (array[0]["ItemValue"].ToString() == "优")
													{
														stringBuilder.AppendFormat("<td> <div class='Other' itemid='{0}'><div class='mui-input-row'><div class='mui-switch mui-active mui-switch-blue'><div class='mui-switch-handle'></div></div></div></div></td>", dataRow["Id"]);
													}
													else if (array[0]["ItemValue"].ToString() == "良")
													{
														stringBuilder.AppendFormat("<td><div class='Other' itemid='{0}'><div class='mui-input-row'><div class='mui-switch  mui-switch-blue'><div class='mui-switch-handle'></div></div></div></div></td>", dataRow["Id"]);
													}
													else
													{
														stringBuilder.AppendFormat("<td><div class='Other' itemid='{0}'><div class='mui-input-row'><div class='mui-switch  mui-switch-blue'><div class='mui-switch-handle'></div></div></div></div></td>", dataRow["Id"]);
													}
												}
												else if (a == 0.ToString())
												{
													decimal d;
													if (decimal.TryParse(array[0]["ItemScore"].ToString(), out d))
													{
														text5 = ((int)Math.Round(d, 0)).ToString();
													}
													stringBuilder.AppendFormat("<td class='socre'><div ><div class='mui-numbox' data-numbox-step='1' data-numbox-min='{2}' data-numbox-max='{3}'><button class='mui-btn mui-btn-numbox-minus' type='button'>-</button><input class='mui-input-numbox' itemid='{1}' type='number'  value='{0}'/><button class='mui-btn mui-btn-numbox-plus' type='button'>+</button></div></div></td>", new object[]
													{
														text5,
														dataRow["Id"],
														num2,
														num3
													});
												}
												else
												{
													text5 = array[0]["ItemScore"].ToString();
													stringBuilder.AppendFormat("<td class='socre'><div ><div class='mui-numbox' data-numbox-step='1' data-numbox-min='{2}' data-numbox-max='{3}'><button class='mui-btn mui-btn-numbox-minus' type='button'>-</button><input class='mui-input-numbox' itemid='{1}' type='number'  value='{0}'/><button class='mui-btn mui-btn-numbox-plus' type='button'>+</button></div></div></td>", new object[]
													{
														text5,
														dataRow["Id"],
														num2,
														num3
													});
												}
											}
											else if (a == 2.ToString())
											{
												stringBuilder.AppendFormat("<td><div class='Other' itemid='{0}'><div class='mui-input-row'><div class='mui-switch mui-active mui-switch-blue'><div class='mui-switch-handle'></div></div></div></div></td>", dataRow["Id"]);
											}
											else
											{
												if (flag)
												{
													int num4 = int.Parse(GetRecordByPageOrder.GetListByVW("api_kq_inout", 1, "count(1)", string.Format("ClassId='{0}' AND ReadDateTime>'{1}' AND ReadDateTime<'{2}' AND AttendanceType=1 AND AttendanceStatus=1", model.ID, dateTime, dateTime.AddDays(1.0)), "", null).Tables[0].Rows[0][0].ToString());
													int num5 = int.Parse(GetRecordByPageOrder.GetListByVW("JC_StudentInfos", 1, "count(1)", string.Format("ClassId='{0}' and ID not in(select userid from api_kq_inout where ClassId='{0}' AND ReadDateTime>'{1}' AND ReadDateTime<'{2}')", model.ID, dateTime, dateTime.AddDays(1.0)), "", null).Tables[0].Rows[0][0].ToString());
													text5 = (-(num4 + num5 * 2)).ToString();
												}
												else if (a == 0.ToString())
												{
													text5 = text4;
												}
												else
												{
													text5 = text4;
												}
												stringBuilder.AppendFormat("<td class='socre'><div ><div class='mui-numbox' data-numbox-step='1' data-numbox-min='{2}' data-numbox-max='{3}'><button class='mui-btn mui-btn-numbox-minus' type='button'>-</button><input class='mui-input-numbox' itemid='{1}' type='number'  value='{0}'/><button class='mui-btn mui-btn-numbox-plus' type='button'>+</button></div></div></td>", new object[]
												{
													text5,
													dataRow["Id"],
													num2,
													num3
												});
											}
											stringBuilder.AppendFormat("<td><span class='file' itemid='{0}' ><i class='icon iconfont icon-fujian'></i></span></td></tr>", dataRow["Id"]);
										}
										else
										{
											if (array.Length > 0)
											{
												if (a == 2.ToString())
												{
													text5 = array[0]["ItemValue"].ToString();
												}
												else if (a == 0.ToString())
												{
													decimal d;
													if (decimal.TryParse(array[0]["ItemScore"].ToString(), out d))
													{
														text5 = ((int)Math.Round(d, 0)).ToString();
													}
												}
												else
												{
													text5 = array[0]["ItemScore"].ToString();
												}
												stringBuilder.AppendFormat("<td class='socre'><div >{0}</div></td>", text5);
											}
											else
											{
												stringBuilder.AppendFormat("<td class='socre'><div >0</div></td>", new object[0]);
											}
											stringBuilder.AppendFormat("<td><span class='file' itemid='{0}' ><i class='icon iconfont icon-fujian'></i></span></td></tr>", dataRow["Id"]);
										}
									}
									stringBuilder.Append("</table>");
								}
							}
							else
							{
								stringBuilder.Append("<span>无值周信息</span>");
							}
						}
					}
				}
			}
			context.Response.Write(stringBuilder);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0002A5C8 File Offset: 0x000287C8
		private void SaveScoreClass(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.Form["Values"];
			DateTime dateTime = DateTime.Now.Date;
			string text2 = context.Request.Form["columnId"];
			string input = context.Request.Form["classId"];
			if (!string.IsNullOrEmpty(context.Request.Form["date"]))
			{
				dateTime = DateTime.Parse(context.Request.Form["date"]);
			}
			string text3 = context.Request.Form["RoleLevel"];
			string text4 = context.Request.Form["userid"];
			int num2;
			if (!string.IsNullOrEmpty(text2) && int.TryParse(text2, out num2))
			{
				Guid id;
				Guid guid;
				if (Guid.TryParse(input, out id) && Guid.TryParse(text4, out guid) && dateTime <= DateTime.Now)
				{
					ECB.API.Model.JC_ClassInfos model = this.bll_ClassInfos.GetModel(id);
					ECB.API.Model.nxwrz_dutys model2 = this.bllDuty.GetModel(model.GradeId, dateTime);
					foreach (string text5 in text.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries))
					{
						string[] array2 = text5.Split(new char[]
						{
							'|'
						}, StringSplitOptions.RemoveEmptyEntries);
						Guid id2;
						if (array2.Length == 2 && Guid.TryParse(array2[0], out id2))
						{
							this.modelItems = this.bllItems.GetModel(id2);
							if (this.modelItems != null)
							{
								if (this.modelItems.Description.Contains("晨跑终点缺席") || this.modelItems.Description.Contains("晨跑起点缺席"))
								{
									ECB.API.Model.nxwrz_items model3 = this.bllItems.GetModel(model.GradeId, "晨跑应到人数");
									if (model3 != null && this.bllRecord.GetRecordCount(string.Format("CreateTime='{0}' AND ItemId='{1}' AND GradeId='{2}'", dateTime.ToString("yyyy-MM-dd"), model3.Id, model.GradeId)) == 0)
									{
										this.bllRecord.SaveYDNum(model.GradeId, model3.Id, dateTime, model2, new Guid(text4));
									}
								}
								if (this.bllRecord.Score(model2, this.modelItems, model.GradeId, model.ID, array2[1], dateTime, new Guid(text4), text3.Contains(4.ToString())))
								{
									num++;
								}
							}
						}
						actionResult.code = true;
						actionResult.msg = "保存成功";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "权限不足";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0002A938 File Offset: 0x00028B38
		public void GetClassByGrade(HttpContext context)
		{
			string text = context.Request.QueryString["RoleLevel"];
			string text2 = context.Request.QueryString["ColumnId"];
			string text3 = context.Request.QueryString["GradeId"];
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			Guid userId;
			if (Guid.TryParse(context.Request.QueryString["userid"], out userId))
			{
				if (!string.IsNullOrEmpty(text3))
				{
					DataTable dataTable = new DataTable();
					if (text.Contains(4.ToString()))
					{
						dataTable = new ECB.API.BLL.JC_ClassInfos().GetList(0, "GradeId='" + text3 + "'", "OrderId").Tables[0];
						dataTable.Columns.Add("ClassId");
						if (dataTable.Rows.Count > 0)
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								dataRow["ClassId"] = dataRow["ID"];
							}
						}
						actionResult.data = dataTable;
						actionResult.code = (dataTable.Rows.Count > 0);
					}
					else
					{
						dataTable = this.bllDuty_user.GetDutyClass(userId, DateTime.Now, new Guid(text3)).Tables[0];
						actionResult.data = dataTable;
						actionResult.code = (dataTable.Rows.Count > 0);
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000226 RID: 550 RVA: 0x0002AB48 File Offset: 0x00028D48
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000F8 RID: 248
		private ECB.API.BLL.nxwrz_duty_users bllDuty_user = new ECB.API.BLL.nxwrz_duty_users();

		// Token: 0x040000F9 RID: 249
		private ECB.API.BLL.nxwrz_items bllItems = new ECB.API.BLL.nxwrz_items();

		// Token: 0x040000FA RID: 250
		private ECB.API.Model.nxwrz_items modelItems = new ECB.API.Model.nxwrz_items();

		// Token: 0x040000FB RID: 251
		private ECB.API.BLL.nxwrz_records bllRecord = new ECB.API.BLL.nxwrz_records();

		// Token: 0x040000FC RID: 252
		private ECB.API.BLL.nxwrz_dutys bllDuty = new ECB.API.BLL.nxwrz_dutys();

		// Token: 0x040000FD RID: 253
		private ECB.API.BLL.nxwrz_records_img bllImg = new ECB.API.BLL.nxwrz_records_img();

		// Token: 0x040000FE RID: 254
		private ECB.API.BLL.nxwrz_duty_users bll_dutyweekuser = new ECB.API.BLL.nxwrz_duty_users();

		// Token: 0x040000FF RID: 255
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x04000100 RID: 256
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x04000101 RID: 257
		private ECB.API.BLL.JC_GradeInfos bll_GradeInfos = new ECB.API.BLL.JC_GradeInfos();

		// Token: 0x04000102 RID: 258
		private ECB.API.Model.JC_GradeInfos model_GradeInfos = new ECB.API.Model.JC_GradeInfos();
	}
}
