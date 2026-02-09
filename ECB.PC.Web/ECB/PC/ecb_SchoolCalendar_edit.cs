using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000056 RID: 86
	public class ecb_SchoolCalendar_edit : AdminCommonJC
	{
		// Token: 0x06000231 RID: 561 RVA: 0x000291B4 File Offset: 0x000273B4
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Show();
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000291D8 File Offset: 0x000273D8
		public void Show()
		{
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
			bool flag = curTerm != null;
			if (flag)
			{
				this.txtStartTime.Text = curTerm.BeginDate.ToString("yyyy-MM-dd");
				this.txtEndTime.Text = curTerm.EndDate.ToString("yyyy-MM-dd");
				ECB.PC.Model.ecb_Record modelByTermId = new ECB.PC.BLL.ecb_Record().GetModelByTermId(curTerm.ID);
				bool flag2 = modelByTermId != null;
				if (flag2)
				{
					this.txtTitle.Text = modelByTermId.Title;
					this.txtStartTime.Text = modelByTermId.StaDate.ToString("yyyy-MM-dd");
					this.txtEndTime.Text = modelByTermId.EndDate.ToString("yyyy-MM-dd");
				}
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x000292B4 File Offset: 0x000274B4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			ECB.PC.Model.ecb_Record ecb_Record = new ECB.PC.BLL.ecb_Record().GetModelByTermId(new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID).ID);
			bool flag = ecb_Record != null;
			if (flag)
			{
				bool flag2 = ecb_Record.StaDate < Convert.ToDateTime(this.txtStartTime.Text);
				if (flag2)
				{
					new ECB.PC.BLL.ecb_Event().Delete(ecb_Record.Id, "StaDate>'" + Convert.ToDateTime(this.txtStartTime.Text).ToString() + "'");
				}
				bool flag3 = ecb_Record.EndDate > Convert.ToDateTime(this.txtEndTime.Text);
				if (flag3)
				{
					new ECB.PC.BLL.ecb_Event().Delete(ecb_Record.Id, "EndDate<'" + Convert.ToDateTime(this.txtEndTime.Text).ToString() + "'");
				}
				ecb_Record.Title = StringHelper.FilterIllegalWords(this.txtTitle.Text);
				ecb_Record.StaDate = Convert.ToDateTime(this.txtStartTime.Text);
				ecb_Record.EndDate = Convert.ToDateTime(this.txtEndTime.Text);
				ecb_Record.TermId = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID).ID;
				ecb_Record.Creator = new Guid(base.UserId);
				ecb_Record.CreateTime = DateTime.Now;
				ecb_Record.ColumnID = base.modelAreaUser.ColumnID;
				ecb_Record.ColumnPath = base.modelAreaUser.ColumnPath;
				bool flag4 = this.bllRecord.Update(ecb_Record);
				if (flag4)
				{
					MessageBox.ResponseScript(this, "showMessage('true','编辑成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','编辑失败！',0)");
				}
			}
			else
			{
				ecb_Record = new ECB.PC.Model.ecb_Record();
				ecb_Record.Id = Guid.NewGuid();
				ecb_Record.Title = StringHelper.FilterIllegalWords(this.txtTitle.Text);
				ecb_Record.StaDate = Convert.ToDateTime(this.txtStartTime.Text);
				ecb_Record.EndDate = Convert.ToDateTime(this.txtEndTime.Text);
				ecb_Record.TermId = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID).ID;
				ecb_Record.Creator = new Guid(base.UserId);
				ecb_Record.CreateTime = DateTime.Now;
				ecb_Record.ColumnID = base.modelAreaUser.ColumnID;
				ecb_Record.ColumnPath = base.modelAreaUser.ColumnPath;
				bool flag5 = this.bllRecord.Add(ecb_Record);
				if (flag5)
				{
					ecb_SchoolCalendar_edit.AddEvent(ecb_Record.StaDate.Year);
					bool flag6 = new ECB.PC.BLL.ecb_HolidayInfo().GetRecordCount("Years='" + ecb_Record.StaDate.Year.ToString() + "'") > 0;
					if (flag6)
					{
						DataTable dataTable = new ECB.PC.BLL.ecb_HolidayInfo().GetList(string.Concat(new string[]
						{
							"Years='",
							ecb_Record.StaDate.Year.ToString(),
							"' AND holiday>='",
							ecb_Record.StaDate.ToString(),
							"' AND holiday<='",
							ecb_Record.EndDate.ToString(),
							"' ORDER BY holiday"
						})).Tables[0];
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							bool flag7 = new ECB.PC.BLL.ecb_Event().GetRecordCount(string.Concat(new string[]
							{
								"RecordId='",
								ecb_Record.Id.ToString(),
								"' AND StaDate<='",
								dataRow["Holiday"].ToString(),
								"' AND EndDate>='",
								dataRow["Holiday"].ToString(),
								"'"
							})) <= 0;
							if (flag7)
							{
								ECB.PC.Model.ecb_Event ecb_Event = new ECB.PC.Model.ecb_Event();
								ecb_Event.ColumnID = base.modelAreaUser.ColumnID;
								ecb_Event.ColumnPath = base.modelAreaUser.ColumnPath;
								ecb_Event.RecordId = ecb_Record.Id;
								ecb_Event.StaDate = Convert.ToDateTime(dataRow["Holiday"].ToString());
								bool flag8 = dataRow["Type"].ToString() == "1";
								if (flag8)
								{
									string maxHoliDay = new ECB.PC.BLL.ecb_HolidayInfo().GetMaxHoliDay(dataRow["Remark"].ToString(), ecb_Record.StaDate.Year);
									bool flag9 = maxHoliDay != "";
									if (flag9)
									{
										ecb_Event.EndDate = new DateTime?(Convert.ToDateTime(maxHoliDay));
									}
								}
								ecb_Event.Remark = dataRow["Remark"].ToString();
								ecb_Event.Type = Convert.ToInt32(dataRow["Type"].ToString());
								ecb_Event.Creator = new Guid(base.UserId);
								ecb_Event.CreateTime = DateTime.Now;
								new ECB.PC.BLL.ecb_Event().Add(ecb_Event);
							}
						}
					}
					MessageBox.ResponseScript(this, "showMessage('true','新增成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','新增失败！',0)");
				}
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00029864 File Offset: 0x00027A64
		public static void AddEvent(int Years)
		{
			bool flag = new ECB.PC.BLL.ecb_HolidayInfo().GetRecordCount("Years='" + Years.ToString() + "'") <= 0;
			if (flag)
			{
				try
				{
					string address = "http://timor.tech/api/holiday/year/" + Years.ToString();
					string value = new WebClient
					{
						Encoding = Encoding.UTF8
					}.DownloadString(address);
					JObject jobject = (JObject)JsonConvert.DeserializeObject(value);
					bool flag2 = jobject["code"].ToString() == "0";
					if (flag2)
					{
						JObject jobject2 = (JObject)JsonConvert.DeserializeObject(jobject["holiday"].ToString());
						IEnumerable<JProperty> enumerable = jobject2.Properties();
						foreach (JProperty jproperty in enumerable)
						{
							JObject jobject3 = (JObject)JsonConvert.DeserializeObject(jproperty.Value.ToString());
							bool flag3 = jobject3 != null;
							if (flag3)
							{
								ECB.PC.Model.ecb_HolidayInfo ecb_HolidayInfo = new ECB.PC.Model.ecb_HolidayInfo();
								ecb_HolidayInfo.Holiday = Convert.ToDateTime(jobject3["date"].ToString());
								ecb_HolidayInfo.Remark = jobject3["name"].ToString();
								ecb_HolidayInfo.Years = Years;
								bool flag4 = Convert.ToBoolean(jobject3["holiday"].ToString());
								if (flag4)
								{
									ecb_HolidayInfo.Type = 1;
								}
								else
								{
									ecb_HolidayInfo.Type = 2;
								}
								new ECB.PC.BLL.ecb_HolidayInfo().Add(ecb_HolidayInfo);
							}
						}
					}
				}
				catch (Exception ex)
				{
					string message = ex.Message;
				}
			}
		}

		// Token: 0x040004B3 RID: 1203
		private ECB.PC.BLL.ecb_Record bllRecord = new ECB.PC.BLL.ecb_Record();

		// Token: 0x040004B4 RID: 1204
		private ECB.PC.Model.ecb_Record modelRecord = new ECB.PC.Model.ecb_Record();

		// Token: 0x040004B5 RID: 1205
		protected HtmlForm form1;

		// Token: 0x040004B6 RID: 1206
		protected TextBox txtTitle;

		// Token: 0x040004B7 RID: 1207
		protected HtmlTableRow trBeginDate;

		// Token: 0x040004B8 RID: 1208
		protected TextBox txtStartTime;

		// Token: 0x040004B9 RID: 1209
		protected HtmlTableRow trEndDate;

		// Token: 0x040004BA RID: 1210
		protected TextBox txtEndTime;

		// Token: 0x040004BB RID: 1211
		protected Button btnSubmit;
	}
}
