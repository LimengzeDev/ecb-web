using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using SC.BLL;
using SC.Model;
using YunEdu.Authority;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace SC.Web.SC
{
	// Token: 0x02000003 RID: 3
	public class SC_Calendar_show : AdminCommonJC
	{
		// Token: 0x06000005 RID: 5 RVA: 0x000021C8 File Offset: 0x000003C8
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["RecordId"].ToString(), out this.RecordId);
			if (!base.IsPostBack)
			{
				this.Init();
			}
			if (base.ControlList.Contains("btnEvent"))
			{
				string script = string.Concat(new string[]
				{
					"$(function () {$('.edit').click(function () {layer.open({type: 2,title: '校历活动',skin: 'layui-layer-rim',area: ['680px', '500px'],shift: 7,closeBtn: 0,content: 'SC_Event_edit.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&MenuId=",
					base.Request.QueryString["MenuId"],
					"&ctlId=btnEvent&RecordId=",
					base.Request.QueryString["RecordId"],
					"&date=' + this.id});});});"
				});
				MessageBox.ResponseScript(this, script);
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000022B0 File Offset: 0x000004B0
		private new void Init()
		{
			SC.Model.SC_Record model = new SC.BLL.SC_Record().GetModel(this.RecordId);
			if (model != null)
			{
				this.tableTitle.InnerText = model.Title;
				this.tableSubtitle.InnerText = model.SubTitle;
				int num = 0;
				DateTime dateTime = model.BeginDate.Value;
				StringBuilder stringBuilder = new StringBuilder();
				while (dateTime <= model.EndDate)
				{
					num++;
					StringBuilder stringBuilder2 = new StringBuilder();
					DateTime value = dateTime;
					stringBuilder2.Append(string.Concat(new object[]
					{
						"<tr><td>",
						num,
						"</td><td class=\"button\"><span>",
						value.Month,
						"月",
						value.Day,
						"日—{0}</span></td>"
					}));
					string str = "";
					if (num == 1)
					{
						for (int i = (int)((dateTime.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : dateTime.DayOfWeek); i > 1; i--)
						{
							stringBuilder2.Append("<td></td>");
						}
						str = "<td rowspan={0}>" + model.Remark + "</td>";
					}
					int j = (int)((dateTime.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : dateTime.DayOfWeek);
					while (j <= 7 && dateTime <= model.EndDate)
					{
						dateTime = dateTime.AddDays(1.0);
						stringBuilder2.Append(string.Concat(new object[]
						{
							"<td class=\"edit",
							(dateTime.Month % 2 == 0) ? " odd" : "",
							"\" id=\"",
							dateTime.ToString("yyyy-MM-dd"),
							"\"><span>",
							dateTime.Day,
							"</span>"
						}));
						stringBuilder2.Append((this.bllEvent.GetRecordCount(string.Concat(new object[]
						{
							"RecordId='",
							model.Id,
							"'AND BeginDate<='",
							dateTime.ToString(),
							"'AND EndDate>='",
							dateTime.ToString(),
							"'"
						})) > 0) ? "<i></i>" : "");
						stringBuilder2.Append("</td>");
						j++;
					}
					while (j <= 7)
					{
						stringBuilder2.Append("<td></td>");
						j++;
					}
					stringBuilder2.Append(str + "</tr>");
					stringBuilder.Append(string.Format(stringBuilder2.ToString(), string.Concat(new object[]
					{
						dateTime.Month,
						"月",
						dateTime.Day,
						"日"
					})));
					if (this.bllWeek.GetRecordCount(string.Concat(new object[]
					{
						"RecordId='",
						model.Id,
						"'AND WeekNo=",
						num
					})) == 0)
					{
						SC.Model.SC_Week sc_Week = new SC.Model.SC_Week();
						sc_Week.ColumnID = model.ColumnID;
						sc_Week.ColumnPath = model.ColumnPath;
						sc_Week.RecordId = model.Id;
						sc_Week.BeginDate = new DateTime?(value);
						sc_Week.EndDate = new DateTime?(dateTime);
						sc_Week.WeekNo = num;
						this.bllWeek.Add(sc_Week);
					}
				}
				this.litData.Text = string.Format(stringBuilder.ToString(), num);
			}
		}

		// Token: 0x04000002 RID: 2
		private SC.BLL.SC_Week bllWeek = new SC.BLL.SC_Week();

		// Token: 0x04000003 RID: 3
		private SC.BLL.SC_Event bllEvent = new SC.BLL.SC_Event();

		// Token: 0x04000004 RID: 4
		private Guid RecordId = Guid.Empty;

		// Token: 0x04000005 RID: 5
		protected HtmlForm form1;

		// Token: 0x04000006 RID: 6
		protected HtmlGenericControl tableTitle;

		// Token: 0x04000007 RID: 7
		protected HtmlGenericControl tableSubtitle;

		// Token: 0x04000008 RID: 8
		protected Literal litData;
	}
}
