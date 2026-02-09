using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using SC.BLL;
using SC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace SC.Web.SC
{
	// Token: 0x02000004 RID: 4
	public class SC_Event_edit : AdminCommonJC
	{
		// Token: 0x06000008 RID: 8 RVA: 0x0000272C File Offset: 0x0000092C
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid empty = Guid.Empty;
			Guid.TryParse(base.Request.QueryString["RecordId"], out empty);
			this.modelRecord = new SC.BLL.SC_Record().GetModel(empty);
			if (this.modelRecord == null)
			{
				this.Session["SiteError"] = "校历不存在或已删除";
				base.Response.Redirect("/error.aspx");
			}
			else
			{
				DateTime date;
				DateTime.TryParse(base.Request.QueryString["date"], out date);
				this.modelEvent = this.bllEvent.GetModel(this.modelRecord.Id, date);
				this.dtBegin = this.modelRecord.BeginDate.Value;
				this.dtEnd = this.modelRecord.EndDate.Value;
				if (!base.IsPostBack)
				{
					if (this.modelEvent != null)
					{
						this.txtDate.Text = this.modelEvent.BeginDate.Value.ToString("yyyy-MM-dd") + " - " + this.modelEvent.EndDate.Value.ToString("yyyy-MM-dd");
						this.rblHoliday.SelectedValue = this.modelEvent.IsHoliday.ToString();
						this.txtTitle.Text = this.modelEvent.RemindTitle;
						this.rblPush.SelectedValue = this.modelEvent.IsNeedRemind.ToString();
						if (this.modelEvent.IsNeedRemind == 1)
						{
							this.trPushDay.Style.Remove("display");
							this.trPushTitle.Style.Remove("display");
							this.trPushContent.Style.Remove("display");
						}
						if ("1,3,7".Contains(this.modelEvent.AdvanceTimeSpan.ToString()))
						{
							this.rblPushDay.SelectedValue = this.modelEvent.AdvanceTimeSpan.ToString();
						}
						else
						{
							this.rblPushDay.SelectedValue = "";
							this.txtPushDay.Text = this.modelEvent.AdvanceTimeSpan.ToString();
						}
						this.txtContents.Text = this.modelEvent.SendContents;
						this.txtRemark.Text = this.modelEvent.Remark;
						this.btnDel.Visible = true;
					}
				}
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002A09 File Offset: 0x00000C09
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.container.Enabled = this.btnSave.Visible;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002A2C File Offset: 0x00000C2C
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (this.modelEvent == null)
			{
				if (this.txtDate.Text.IndexOf(" - ") <= 0 || !DateTime.TryParse(this.txtDate.Text.Substring(0, this.txtDate.Text.IndexOf(" - ")), out this.dtBegin) || !DateTime.TryParse(this.txtDate.Text.Substring(this.txtDate.Text.LastIndexOf(" - ") + 3), out this.dtEnd))
				{
					MessageBox.ResponseScript(this, "layer.msg('设置时间周期，格式不正确！');");
					return;
				}
				if (this.rblPush.SelectedValue == "1" && this.rblPushDay.SelectedValue == "" && (DataValidator.IsNumber(this.txtPushDay.Text) || string.IsNullOrEmpty(this.txtPushDay.Text)))
				{
					MessageBox.ResponseScript(this, "layer.msg('请选择推送时间！');");
					return;
				}
				if (this.bllEvent.GetRecordCount(string.Concat(new object[]
				{
					"RecordId='",
					this.modelRecord.Id,
					"'AND BeginDate<='",
					this.dtBegin,
					"'AND EndDate>='",
					this.dtBegin,
					"'"
				})) > 0 || this.bllEvent.GetRecordCount(string.Concat(new object[]
				{
					"RecordId='",
					this.modelRecord.Id,
					"'AND BeginDate<='",
					this.dtEnd,
					"'AND EndDate>='",
					this.dtEnd,
					"'"
				})) > 0 || this.bllEvent.GetRecordCount(string.Concat(new object[]
				{
					"RecordId='",
					this.modelRecord.Id,
					"'AND BeginDate>'",
					this.dtBegin,
					"'AND EndDate<'",
					this.dtEnd,
					"'"
				})) > 0)
				{
					this.dtBegin = this.modelRecord.BeginDate.Value;
					this.dtEnd = this.modelRecord.EndDate.Value;
					MessageBox.ResponseScript(this, "layer.msg('保存失败！您选择的时间周期已存在其它活动。');");
					return;
				}
				this.modelEvent = new SC.Model.SC_Event();
				this.modelEvent.ColumnID = this.modelRecord.ColumnID;
				this.modelEvent.ColumnPath = this.modelRecord.ColumnPath;
				this.modelEvent.RecordId = this.modelRecord.Id;
				this.modelEvent.BeginDate = new DateTime?(this.dtBegin);
				this.modelEvent.EndDate = new DateTime?(this.dtEnd);
				this.modelEvent.IsHoliday = ((this.rblHoliday.SelectedValue == "1") ? 1 : 0);
				this.modelEvent.RemindTitle = this.txtTitle.Text;
				this.modelEvent.IsNeedRemind = ((this.rblPush.SelectedValue == "1") ? 1 : 0);
				if (this.rblPushDay.SelectedValue != "")
				{
					this.modelEvent.AdvanceTimeSpan = new int?(int.Parse(this.rblPushDay.SelectedValue));
				}
				else
				{
					this.modelEvent.AdvanceTimeSpan = new int?(int.Parse(this.txtPushDay.Text));
				}
				this.modelEvent.CustomAdvanceTimeSpan = this.modelEvent.AdvanceTimeSpan * 24 * 60;
				this.modelEvent.SendContents = this.txtContents.Text;
				this.modelEvent.Remark = this.txtRemark.Text;
				this.bllEvent.Add(this.modelEvent);
			}
			else
			{
				if (this.txtDate.Text.IndexOf(" - ") <= 0 || !DateTime.TryParse(this.txtDate.Text.Substring(0, this.txtDate.Text.IndexOf(" - ")), out this.dtBegin) || !DateTime.TryParse(this.txtDate.Text.Substring(this.txtDate.Text.LastIndexOf(" - ") + 3), out this.dtEnd))
				{
					MessageBox.ResponseScript(this, "layer.msg('设置时间周期，格式不正确！');");
					return;
				}
				if (this.rblPush.SelectedValue == "1" && this.rblPushDay.SelectedValue == "" && (DataValidator.IsNumber(this.txtPushDay.Text) || string.IsNullOrEmpty(this.txtPushDay.Text)))
				{
					MessageBox.ResponseScript(this, "layer.msg('请选择推送时间！');");
					return;
				}
				if (this.bllEvent.GetRecordCount(string.Concat(new object[]
				{
					"RecordId='",
					this.modelRecord.Id,
					"'AND BeginDate<='",
					this.dtBegin,
					"'AND EndDate>='",
					this.dtBegin,
					"'AND Id!='",
					this.modelEvent.Id,
					"'"
				})) > 0 || this.bllEvent.GetRecordCount(string.Concat(new object[]
				{
					"RecordId='",
					this.modelRecord.Id,
					"'AND BeginDate<='",
					this.dtEnd,
					"'AND EndDate>='",
					this.dtEnd,
					"'AND Id!='",
					this.modelEvent.Id,
					"'"
				})) > 0 || this.bllEvent.GetRecordCount(string.Concat(new object[]
				{
					"RecordId='",
					this.modelRecord.Id,
					"'AND BeginDate>'",
					this.dtBegin,
					"'AND EndDate<'",
					this.dtEnd,
					"'AND Id!='",
					this.modelEvent.Id,
					"'"
				})) > 0)
				{
					this.dtBegin = this.modelRecord.BeginDate.Value;
					this.dtEnd = this.modelRecord.EndDate.Value;
					MessageBox.ResponseScript(this, "layer.msg('保存失败！您选择的时间周期已存在其它活动。');");
					return;
				}
				this.modelEvent.IsHoliday = ((this.rblHoliday.SelectedValue == "1") ? 1 : 0);
				this.modelEvent.RemindTitle = this.txtTitle.Text;
				this.modelEvent.IsNeedRemind = ((this.rblPush.SelectedValue == "1") ? 1 : 0);
				if (this.rblPushDay.SelectedValue != "")
				{
					this.modelEvent.AdvanceTimeSpan = new int?(int.Parse(this.rblPushDay.SelectedValue));
				}
				else
				{
					this.modelEvent.AdvanceTimeSpan = new int?(int.Parse(this.txtPushDay.Text));
				}
				this.modelEvent.CustomAdvanceTimeSpan = this.modelEvent.AdvanceTimeSpan * 24 * 60;
				this.modelEvent.SendContents = this.txtContents.Text;
				this.modelEvent.Remark = this.txtRemark.Text;
				this.bllEvent.Update(this.modelEvent);
			}
			MessageBox.ResponseScript(this, "parent.Load('保存成功！',window.name);");
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00003344 File Offset: 0x00001544
		protected void btnDel_Click(object sender, EventArgs e)
		{
			if (this.modelEvent != null)
			{
				this.bllEvent.Delete(this.modelEvent.Id);
			}
			MessageBox.ResponseScript(this, "parent.Load('删除成功！',window.name);");
		}

		// Token: 0x04000009 RID: 9
		public DateTime dtBegin;

		// Token: 0x0400000A RID: 10
		public DateTime dtEnd;

		// Token: 0x0400000B RID: 11
		private SC.Model.SC_Record modelRecord = new SC.Model.SC_Record();

		// Token: 0x0400000C RID: 12
		private SC.Model.SC_Event modelEvent = new SC.Model.SC_Event();

		// Token: 0x0400000D RID: 13
		private SC.BLL.SC_Event bllEvent = new SC.BLL.SC_Event();

		// Token: 0x0400000E RID: 14
		protected HtmlForm form1;

		// Token: 0x0400000F RID: 15
		protected Panel container;

		// Token: 0x04000010 RID: 16
		protected TextBox txtDate;

		// Token: 0x04000011 RID: 17
		protected RadioButtonList rblHoliday;

		// Token: 0x04000012 RID: 18
		protected TextBox txtRemark;

		// Token: 0x04000013 RID: 19
		protected RadioButtonList rblPush;

		// Token: 0x04000014 RID: 20
		protected HtmlTableRow trPushDay;

		// Token: 0x04000015 RID: 21
		protected RadioButtonList rblPushDay;

		// Token: 0x04000016 RID: 22
		protected TextBox txtPushDay;

		// Token: 0x04000017 RID: 23
		protected HtmlTableRow trPushTitle;

		// Token: 0x04000018 RID: 24
		protected TextBox txtTitle;

		// Token: 0x04000019 RID: 25
		protected HtmlTableRow trPushContent;

		// Token: 0x0400001A RID: 26
		protected TextBox txtContents;

		// Token: 0x0400001B RID: 27
		protected Button btnSave;

		// Token: 0x0400001C RID: 28
		protected Button btnDel;
	}
}
