using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200001C RID: 28
	public class ecb_Event : AdminCommonJC
	{
		// Token: 0x06000094 RID: 148 RVA: 0x0000CF5C File Offset: 0x0000B15C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["date"]);
			if (flag)
			{
				DateTime.TryParse(base.Request.QueryString["date"], out this.date);
			}
			bool flag2 = !string.IsNullOrEmpty(base.Request.QueryString["RecordId"]);
			if (flag2)
			{
				Guid.TryParse(base.Request.QueryString["RecordId"], out this.recordId);
			}
			this.modelRecord = this.bllRecord.GetModel(this.recordId);
			bool flag3 = this.modelRecord != null;
			if (flag3)
			{
				this.minDate = this.modelRecord.StaDate.ToString("yyyy-MM-dd");
				this.maxDate = this.modelRecord.EndDate.ToString("yyyy-MM-dd");
			}
			bool flag4 = !base.IsPostBack;
			if (flag4)
			{
				this.Show();
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000D068 File Offset: 0x0000B268
		public void Show()
		{
			this.txtRestStaTime.Text = (this.txtStartTime.Text = this.date.ToString("yyyy-MM-dd"));
			this.txtRestEndTime.Text = (this.txtEndTime.Text = this.date.ToString("yyyy-MM-dd"));
			this.modelEvent = this.bllEvent.GetModel(this.recordId, this.date);
			bool flag = this.modelEvent != null;
			if (flag)
			{
				bool flag2 = this.modelEvent.Type == 2;
				if (flag2)
				{
					this.isRest = "1";
				}
				this.txtRestStaTime.Text = (this.txtStartTime.Text = this.modelEvent.StaDate.ToString("yyyy-MM-dd"));
				bool flag3 = !string.IsNullOrEmpty(this.modelEvent.EndDate.ToString());
				if (flag3)
				{
					this.txtRestEndTime.Text = (this.txtEndTime.Text = this.modelEvent.EndDate.Value.ToString("yyyy-MM-dd"));
				}
				bool flag4 = this.modelEvent.Type == 1;
				if (flag4)
				{
					this.cboxHoliday.Checked = true;
				}
				bool flag5 = this.modelEvent.Type == 2;
				if (flag5)
				{
					this.cboxRest.Checked = true;
				}
				bool flag6 = this.modelEvent.Type == 3;
				if (flag6)
				{
					this.cboxOther.Checked = true;
				}
				this.txtRemark.Text = this.modelEvent.Remark;
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000D234 File Offset: 0x0000B434
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.modelRecord = this.bllRecord.GetModel(this.recordId);
			bool flag = this.modelRecord != null;
			if (flag)
			{
				bool flag2 = Convert.ToDateTime(this.txtStartTime.Text) < this.modelRecord.StaDate || Convert.ToDateTime(this.txtStartTime.Text) > this.modelRecord.EndDate || Convert.ToDateTime(this.txtEndTime.Text) > this.modelRecord.EndDate || Convert.ToDateTime(this.txtEndTime.Text) < this.modelRecord.StaDate;
				if (flag2)
				{
					MessageBox.ResponseScript(this, "layer.msg('您选择的时间超出了该校历的时间范围。');");
					return;
				}
			}
			this.modelEvent = this.bllEvent.GetModel(this.recordId, this.date);
			bool flag3 = this.modelEvent != null;
			if (flag3)
			{
				bool @checked = this.cboxRest.Checked;
				if (@checked)
				{
					bool flag4 = this.bllEvent.GetRecordCount(string.Concat(new string[]
					{
						"RecordId='",
						this.modelEvent.RecordId.ToString(),
						"' AND Id!='",
						this.modelEvent.Id.ToString(),
						"' AND Type=2 AND (StaDate='",
						this.txtRestStaTime.Text,
						"' OR EndDate='",
						this.txtRestEndTime.Text,
						"')"
					})) > 0;
					if (flag4)
					{
						MessageBox.ResponseScript(this, "layer.msg('保存失败！您选择的日期已存在其它补课。');");
						return;
					}
				}
				else
				{
					ECB.PC.BLL.ecb_Event ecb_Event = this.bllEvent;
					string[] array = new string[9];
					array[0] = "Id!='";
					array[1] = this.modelEvent.Id.ToString();
					array[2] = "' AND Type!=2 and RecordId='";
					int num = 3;
					Guid guid = this.recordId;
					array[num] = guid.ToString();
					array[4] = "'AND StaDate<='";
					array[5] = this.txtStartTime.Text;
					array[6] = "'AND EndDate>='";
					array[7] = this.txtStartTime.Text;
					array[8] = "'";
					bool flag5;
					if (ecb_Event.GetRecordCount(string.Concat(array)) <= 0)
					{
						ECB.PC.BLL.ecb_Event ecb_Event2 = this.bllEvent;
						string[] array2 = new string[9];
						array2[0] = "Id!='";
						array2[1] = this.modelEvent.Id.ToString();
						array2[2] = "'  AND Type!=2 and RecordId='";
						int num2 = 3;
						guid = this.recordId;
						array2[num2] = guid.ToString();
						array2[4] = "'AND StaDate<='";
						array2[5] = this.txtEndTime.Text;
						array2[6] = "'AND EndDate>='";
						array2[7] = this.txtEndTime.Text;
						array2[8] = "'";
						if (ecb_Event2.GetRecordCount(string.Concat(array2)) <= 0)
						{
							ECB.PC.BLL.ecb_Event ecb_Event3 = this.bllEvent;
							string[] array3 = new string[9];
							array3[0] = "Id!='";
							array3[1] = this.modelEvent.Id.ToString();
							array3[2] = "'  AND Type!=2 and RecordId='";
							int num3 = 3;
							guid = this.recordId;
							array3[num3] = guid.ToString();
							array3[4] = "'AND StaDate>'";
							array3[5] = this.txtStartTime.Text;
							array3[6] = "'AND EndDate<'";
							array3[7] = this.txtEndTime.Text;
							array3[8] = "'";
							flag5 = (ecb_Event3.GetRecordCount(string.Concat(array3)) > 0);
							goto IL_383;
						}
					}
					flag5 = true;
					IL_383:
					bool flag6 = flag5;
					if (flag6)
					{
						MessageBox.ResponseScript(this, "layer.msg('保存失败！您选择的日期已存在其它活动。');");
						return;
					}
				}
				this.modelEvent.Remark = StringHelper.FilterIllegalWords(this.txtRemark.Text);
				bool checked2 = this.cboxHoliday.Checked;
				if (checked2)
				{
					this.modelEvent.Type = 1;
					this.modelEvent.StaDate = Convert.ToDateTime(this.txtStartTime.Text);
					this.modelEvent.EndDate = new DateTime?(Convert.ToDateTime(this.txtEndTime.Text));
				}
				bool checked3 = this.cboxRest.Checked;
				if (checked3)
				{
					this.modelEvent.Type = 2;
					this.modelEvent.StaDate = Convert.ToDateTime(this.txtRestStaTime.Text);
					this.modelEvent.EndDate = new DateTime?(Convert.ToDateTime(this.txtRestEndTime.Text));
				}
				bool checked4 = this.cboxOther.Checked;
				if (checked4)
				{
					this.modelEvent.Type = 3;
					this.modelEvent.StaDate = Convert.ToDateTime(this.txtStartTime.Text);
					this.modelEvent.EndDate = new DateTime?(Convert.ToDateTime(this.txtEndTime.Text));
				}
				this.modelEvent.CreateTime = DateTime.Now;
				this.modelEvent.Creator = new Guid(base.UserId);
				bool flag7 = this.bllEvent.Update(this.modelEvent);
				if (flag7)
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
				bool checked5 = this.cboxRest.Checked;
				if (checked5)
				{
					ECB.PC.BLL.ecb_Event ecb_Event4 = this.bllEvent;
					string[] array4 = new string[9];
					array4[0] = "RecordId='";
					int num4 = 1;
					Guid guid = this.recordId;
					array4[num4] = guid.ToString();
					array4[2] = "' AND Id!='";
					array4[3] = Guid.Empty.ToString();
					array4[4] = "' AND Type=2 AND (StaDate='";
					array4[5] = this.txtRestStaTime.Text;
					array4[6] = "' OR EndDate='";
					array4[7] = this.txtRestEndTime.Text;
					array4[8] = "')";
					bool flag8 = ecb_Event4.GetRecordCount(string.Concat(array4)) > 0;
					if (flag8)
					{
						MessageBox.ResponseScript(this, "layer.msg('保存失败！您选择的日期已存在其它补课。');");
						return;
					}
				}
				else
				{
					ECB.PC.BLL.ecb_Event ecb_Event5 = this.bllEvent;
					string[] array5 = new string[9];
					array5[0] = "Id!='";
					array5[1] = Guid.Empty.ToString();
					array5[2] = "' AND Type!=2 and RecordId='";
					int num5 = 3;
					Guid guid = this.recordId;
					array5[num5] = guid.ToString();
					array5[4] = "'AND StaDate<='";
					array5[5] = this.txtStartTime.Text;
					array5[6] = "'AND EndDate>='";
					array5[7] = this.txtStartTime.Text;
					array5[8] = "'";
					bool flag9;
					if (ecb_Event5.GetRecordCount(string.Concat(array5)) <= 0)
					{
						ECB.PC.BLL.ecb_Event ecb_Event6 = this.bllEvent;
						string[] array6 = new string[9];
						array6[0] = "Id!='";
						array6[1] = Guid.Empty.ToString();
						array6[2] = "'  AND Type!=2 and RecordId='";
						int num6 = 3;
						guid = this.recordId;
						array6[num6] = guid.ToString();
						array6[4] = "'AND StaDate<='";
						array6[5] = this.txtEndTime.Text;
						array6[6] = "'AND EndDate>='";
						array6[7] = this.txtEndTime.Text;
						array6[8] = "'";
						if (ecb_Event6.GetRecordCount(string.Concat(array6)) <= 0)
						{
							ECB.PC.BLL.ecb_Event ecb_Event7 = this.bllEvent;
							string[] array7 = new string[9];
							array7[0] = "Id!='";
							array7[1] = Guid.Empty.ToString();
							array7[2] = "'  AND Type!=2 and RecordId='";
							int num7 = 3;
							guid = this.recordId;
							array7[num7] = guid.ToString();
							array7[4] = "'AND StaDate>'";
							array7[5] = this.txtStartTime.Text;
							array7[6] = "'AND EndDate<'";
							array7[7] = this.txtEndTime.Text;
							array7[8] = "'";
							flag9 = (ecb_Event7.GetRecordCount(string.Concat(array7)) > 0);
							goto IL_7A4;
						}
					}
					flag9 = true;
					IL_7A4:
					bool flag10 = flag9;
					if (flag10)
					{
						MessageBox.ResponseScript(this, "layer.msg('保存失败！您选择的日期已存在其它活动。');");
						return;
					}
				}
				this.modelEvent = new ECB.PC.Model.ecb_Event();
				this.modelEvent.StaDate = Convert.ToDateTime(this.txtStartTime.Text);
				this.modelEvent.EndDate = new DateTime?(Convert.ToDateTime(this.txtEndTime.Text));
				this.modelEvent.Remark = this.txtRemark.Text;
				this.modelEvent.RecordId = this.recordId;
				bool checked6 = this.cboxHoliday.Checked;
				if (checked6)
				{
					this.modelEvent.Type = 1;
					this.modelEvent.StaDate = Convert.ToDateTime(this.txtStartTime.Text);
					this.modelEvent.EndDate = new DateTime?(Convert.ToDateTime(this.txtEndTime.Text));
				}
				bool checked7 = this.cboxRest.Checked;
				if (checked7)
				{
					this.modelEvent.Type = 2;
					this.modelEvent.StaDate = Convert.ToDateTime(this.txtRestStaTime.Text);
					this.modelEvent.EndDate = new DateTime?(Convert.ToDateTime(this.txtRestEndTime.Text));
				}
				bool checked8 = this.cboxOther.Checked;
				if (checked8)
				{
					this.modelEvent.Type = 3;
					this.modelEvent.StaDate = Convert.ToDateTime(this.txtStartTime.Text);
					this.modelEvent.EndDate = new DateTime?(Convert.ToDateTime(this.txtEndTime.Text));
				}
				this.modelEvent.ColumnID = base.modelAreaUser.ColumnID;
				this.modelEvent.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelEvent.CreateTime = DateTime.Now;
				this.modelEvent.Creator = new Guid(base.UserId);
				bool flag11 = this.bllEvent.Add(this.modelEvent);
				if (flag11)
				{
					MessageBox.ResponseScript(this, "showMessage('true','新增成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','新增失败！',0)");
				}
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000DC14 File Offset: 0x0000BE14
		protected void btnDel_Click(object sender, EventArgs e)
		{
			this.modelEvent = this.bllEvent.GetModel(this.recordId, this.date);
			bool flag = this.modelEvent != null;
			if (flag)
			{
				this.bllEvent.Delete(this.modelEvent.Id);
				MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
			}
		}

		// Token: 0x0400017E RID: 382
		private ECB.PC.BLL.ecb_Record bllRecord = new ECB.PC.BLL.ecb_Record();

		// Token: 0x0400017F RID: 383
		private ECB.PC.Model.ecb_Record modelRecord = new ECB.PC.Model.ecb_Record();

		// Token: 0x04000180 RID: 384
		public Guid recordId = Guid.Empty;

		// Token: 0x04000181 RID: 385
		public DateTime date;

		// Token: 0x04000182 RID: 386
		private ECB.PC.Model.ecb_Event modelEvent = new ECB.PC.Model.ecb_Event();

		// Token: 0x04000183 RID: 387
		private ECB.PC.BLL.ecb_Event bllEvent = new ECB.PC.BLL.ecb_Event();

		// Token: 0x04000184 RID: 388
		public string isRest = "";

		// Token: 0x04000185 RID: 389
		public string minDate = "";

		// Token: 0x04000186 RID: 390
		public string maxDate = "";

		// Token: 0x04000187 RID: 391
		protected HtmlForm form1;

		// Token: 0x04000188 RID: 392
		protected RadioButton cboxHoliday;

		// Token: 0x04000189 RID: 393
		protected RadioButton cboxRest;

		// Token: 0x0400018A RID: 394
		protected RadioButton cboxOther;

		// Token: 0x0400018B RID: 395
		protected TextBox txtStartTime;

		// Token: 0x0400018C RID: 396
		protected TextBox txtEndTime;

		// Token: 0x0400018D RID: 397
		protected TextBox txtRestStaTime;

		// Token: 0x0400018E RID: 398
		protected TextBox txtRestEndTime;

		// Token: 0x0400018F RID: 399
		protected TextBox txtRemark;

		// Token: 0x04000190 RID: 400
		protected Button btnSubmit;

		// Token: 0x04000191 RID: 401
		protected Button btnDel;
	}
}
