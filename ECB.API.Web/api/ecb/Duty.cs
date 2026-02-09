using System;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000067 RID: 103
	public class Duty
	{
		// Token: 0x06000450 RID: 1104 RVA: 0x00060014 File Offset: 0x0005E214
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getDutyList"))
				{
					if (!(text2 == "AddDuty"))
					{
						if (!(text2 == "CanAdd"))
						{
							if (text2 == "getDutyScore")
							{
								this.getDutyScore(context);
							}
						}
						else
						{
							this.CanAdd(context);
						}
					}
					else
					{
						this.AddDuty(context);
					}
				}
				else
				{
					this.GetDudyList(context);
				}
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0006009C File Offset: 0x0005E29C
		public void GetDudyList(HttpContext context)
		{
			int num = 15;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["classId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["currentPageIndex"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
			}
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				string tblName = " ecb_Duty a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID LEFT JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID ";
				string showField = " DISTINCT a.GradeId,a.ClassId, DutyTime,Arrange,ArrangeTime,b.OrderId bOrderId,c.OrderId cOrderId";
				string orderField = " a.DutyTime DESC, bOrderId,cOrderId ";
				string text4 = string.Format(" a.ClassId='{0}'", guid);
				int recordCount = this.bll_Duty.GetRecordCount(" a ", text4 + " GROUP BY ClassId,DutyTime");
				int pageCount = (int)Math.Ceiling((double)recordCount / (double)num);
				DataTable dataTable = this.bll_Duty.GetList(tblName, num, pageIndex, showField, text4, orderField, null).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					dataTable.Columns.Add("DutyUsers");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text5 = "";
						DataTable dataTable2 = this.bll_Duty.GetList(Convert.ToDateTime(dataRow["DutyTime"].ToString()), new Guid(dataRow["ClassId"].ToString())).Tables[0];
						if (dataTable2 != null && dataTable2.Rows.Count > 0)
						{
							foreach (object obj2 in dataTable2.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								if (dataRow2["StudentName"] != null && !string.IsNullOrEmpty(dataRow2["StudentName"].ToString()))
								{
									text5 = text5 + dataRow2["StudentName"].ToString() + "，";
								}
							}
							if (text5 != "")
							{
								text5 = text5.Substring(0, text5.Length - 1);
							}
							dataRow["DutyUsers"] = text5;
						}
					}
				}
				actionResult.data = dataTable;
				actionResult.pageCount = pageCount;
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00060474 File Offset: 0x0005E674
		public void AddDuty(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			ECB.API.BLL.JC_ClassInfos jc_ClassInfos = new ECB.API.BLL.JC_ClassInfos();
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			DateTime minValue = DateTime.MinValue;
			string text = context.Request.Form["classId"];
			string text2 = context.Request.Form["dutyTime"];
			string text3 = context.Request.Form["userId"];
			string text4 = context.Request.Form["studentIds"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				Guid.TryParse(text3, out empty2);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out minValue);
			}
			if (string.IsNullOrEmpty(text4))
			{
				text4 = "";
			}
			string[] array = text4.Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries);
			if (empty == Guid.Empty || empty2 == Guid.Empty)
			{
				actionResult.code = false;
				actionResult.msg = "登录信息失效,请重新登录";
			}
			else if (minValue == DateTime.MinValue)
			{
				actionResult.code = false;
				actionResult.msg = "请选择值日时间";
			}
			else if (array.Length == 0)
			{
				actionResult.code = false;
				actionResult.msg = "请选择值日生";
			}
			else
			{
				int recordCount = this.bll_Duty.GetRecordCount(string.Concat(new object[]
				{
					"ClassId='",
					empty,
					"' and DutyTime=CAST('",
					minValue.ToString("yyyy-MM-dd 00:00:00"),
					"' AS DATETIME) "
				}));
				if (recordCount > 0)
				{
					actionResult.code = false;
					actionResult.msg = "当前日期已有值日安排";
				}
				else
				{
					ECB.API.Model.JC_ClassInfos model = jc_ClassInfos.GetModel(empty);
					DateTime now = DateTime.Now;
					foreach (string g in array)
					{
						Guid studentId = new Guid(g);
						ECB.API.Model.ecb_Duty ecb_Duty = new ECB.API.Model.ecb_Duty();
						ecb_Duty.ColumnId = int.Parse(model.SchoolId);
						ecb_Duty.ColumnPath = model.SchoolColumnPath;
						ecb_Duty.GradeId = model.GradeId;
						ecb_Duty.ClassId = model.ID;
						ecb_Duty.StudentId = studentId;
						ecb_Duty.DutyTime = DateTime.Parse(minValue.ToString("yyyy-MM-dd 00:00:00"));
						ecb_Duty.Arrange = empty2;
						ecb_Duty.ArrangeTime = now;
						this.bll_Duty.Add(ecb_Duty);
					}
					actionResult.code = true;
					actionResult.msg = "保存成功";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00060790 File Offset: 0x0005E990
		public void CanAdd(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			string input = context.Request.QueryString["classId"];
			string input2 = context.Request.QueryString["userId"];
			if (Guid.TryParse(input2, out empty) && Guid.TryParse(input, out empty2))
			{
				bool flag = new ECB.API.BLL.ecb_ClasscadreConfig().GetList(string.Concat(new object[]
				{
					"StudentId='",
					empty,
					"' and ClassID='",
					empty2,
					"'"
				})).Tables[0].Rows.Count > 0;
				bool flag2 = new ECB.API.BLL.UserInfos().GetModelByUserId(empty) != null;
				actionResult.code = (flag || flag2);
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x000608A4 File Offset: 0x0005EAA4
		private void getDutyScore(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["classid"];
			string text2 = context.Request.QueryString["start"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.Model.JC_ClassInfos model = new ECB.API.BLL.JC_ClassInfos().GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.JC_GradeInfos model2 = new ECB.API.BLL.JC_GradeInfos().GetModel(model.GradeId);
					string[] array = text2.Split(new char[]
					{
						','
					});
					string text3 = DateTime.Parse(array[0]).AddDays(-1.0).ToString("yyyy-MM-dd");
					string text4 = DateTime.Parse(array[1]).ToString("yyyy-MM-dd");
					DataTable dataTable = new ECB.API.BLL.nxwrz_dutys().GetList(string.Concat(new string[]
					{
						"GradeId='",
						model2.ID.ToString(),
						"' and CONVERT(varchar(100),StartTime, 23)>='",
						text3,
						"' and CONVERT(varchar(100),EndTime, 23)<='",
						text4,
						"' "
					})).Tables[0];
					DataTable dataTable2 = new DataTable();
					if (dataTable.Rows.Count > 0)
					{
						dataTable2 = new ECB.API.BLL.nxwrz_records().GetStatWeek(model2.SchoolColumnId.Value, model2.GradeCode, new Guid(dataTable.Rows[0][0].ToString()), "", 0).Tables[0];
					}
					if (dataTable2.Rows.Count > 0)
					{
						actionResult.data = dataTable2;
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x040001E0 RID: 480
		private Interface bllInterface = new Interface();

		// Token: 0x040001E1 RID: 481
		private ECB.API.BLL.ecb_Duty bll_Duty = new ECB.API.BLL.ecb_Duty();

		// Token: 0x040001E2 RID: 482
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x040001E3 RID: 483
		private ECB.API.Model.aspnet_Membership model_Membership = new ECB.API.Model.aspnet_Membership();
	}
}
