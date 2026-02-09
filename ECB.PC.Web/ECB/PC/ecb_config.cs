using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000016 RID: 22
	public class ecb_config : AdminCommonJC
	{
		// Token: 0x0600006F RID: 111 RVA: 0x0000A480 File Offset: 0x00008680
		protected void Page_Load(object sender, EventArgs e)
		{
			YunEdu.Model.JC_Config model = new YunEdu.BLL.JC_Config().GetModel(base.modelAreaUser.ColumnPath, base.Request.Url.Host);
			bool flag = model != null;
			if (flag)
			{
				this.pcServiceApiUrl = model.ApiUrl;
				bool flag2 = !this.pcServiceApiUrl.Contains("http");
				if (flag2)
				{
					this.pcServiceApiUrl = "http://" + this.pcServiceApiUrl;
				}
			}
			bool flag3 = !base.IsPostBack;
			if (flag3)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=93").Tables[0];
				int num = 0;
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.cboxEnableAttendanceModel.Items.Insert(num, new ListItem(dataRow["DictText"].ToString(), dataRow["DictValue"].ToString()));
					this.cboxEnableAttendanceModel.Items[num].Selected = true;
					num++;
				}
				this.Show();
				this.BindAttend();
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000A5FC File Offset: 0x000087FC
		private void Show()
		{
			this.TeaWorkTime.Text = (this.StuWorkTime.Text = "08:30");
			bool flag = this.bllConfig.GetRecordCount("ColumnPath='" + base.modelAreaUser.ColumnPath + "'") > 0;
			if (flag)
			{
				this.modelConfig = this.bllConfig.GetModel(base.modelAreaUser.ColumnPath);
				this.txtStartPoint.Text = this.modelConfig.StartPoint.ToString();
				CheckBox checkBox = this.cbIsContinuousSignOnce;
				int? isContinuousSignOnce = this.modelConfig.IsContinuousSignOnce;
				int num = 1;
				checkBox.Checked = (isContinuousSignOnce.GetValueOrDefault() == num & isContinuousSignOnce != null);
				this.InClassTitle.Value = this.modelConfig.InClassTitle;
				this.TestTitle.Value = this.modelConfig.TestTitle;
				this.AfterSchoolBanner.Value = this.modelConfig.AfterSchoolBanner;
				this.rbl_video.SelectedValue = this.modelConfig.VideoType.ToString();
				this.TeaWorkTime.Text = this.modelConfig.TeaWorkTime;
				this.txtTimeSpan.Text = this.modelConfig.TimeSpan.ToString();
				this.txtMaxStuCount.Text = this.modelConfig.MaxStuCount.ToString();
				this.StuWorkTime.Text = this.modelConfig.StuWorkTime;
				bool flag2 = !string.IsNullOrEmpty(this.modelConfig.EnableAttedanceMode);
				if (flag2)
				{
					foreach (object obj in this.cboxEnableAttendanceModel.Items)
					{
						ListItem listItem = (ListItem)obj;
						listItem.Selected = false;
					}
					string[] array = this.modelConfig.EnableAttedanceMode.Split(new char[]
					{
						'|'
					});
					foreach (string a in array)
					{
						foreach (object obj2 in this.cboxEnableAttendanceModel.Items)
						{
							ListItem listItem2 = (ListItem)obj2;
							bool flag3 = a == listItem2.Value;
							if (flag3)
							{
								listItem2.Selected = true;
							}
						}
					}
				}
				bool flag4 = this.modelConfig.IsArriveSchoolAttendance == 1;
				if (flag4)
				{
					this.cboxAttend.Checked = true;
					this.divTea.Style.Add("display", "block");
				}
				else
				{
					this.cboxAttend.Checked = false;
					this.divTea.Style.Add("display", "none");
				}
				bool flag5 = this.modelConfig.IsArriveSchoolAttendance_stu == 1;
				if (flag5)
				{
					this.cboxAttend_Okay.Checked = true;
				}
				else
				{
					this.cboxAttend_Not.Checked = true;
				}
				bool flag6 = this.modelConfig.InClassAttendType == 1;
				if (flag6)
				{
					this.cboInClassAttend_Okay.Checked = true;
				}
				else
				{
					this.cboInClassAttend_Not.Checked = true;
				}
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000A99C File Offset: 0x00008B9C
		public void BindAttend()
		{
			int num = 0;
			this.rbl_AttendanceModel.Items.Clear();
			this.modelConfig = this.bllConfig.GetModel(base.modelAreaUser.ColumnPath);
			string text = "";
			foreach (object obj in this.cboxEnableAttendanceModel.Items)
			{
				ListItem listItem = (ListItem)obj;
				bool selected = listItem.Selected;
				if (selected)
				{
					text = text + listItem.Value + "|";
					this.rbl_AttendanceModel.Items.Insert(num, new ListItem(listItem.Text, listItem.Value));
					bool flag = this.modelConfig == null;
					if (flag)
					{
						bool flag2 = listItem.Text == "人脸识别";
						if (flag2)
						{
							this.rbl_AttendanceModel.Items[num].Selected = true;
						}
						else
						{
							bool flag3 = num == 0;
							if (flag3)
							{
								this.rbl_AttendanceModel.Items[0].Selected = true;
							}
						}
					}
					num++;
				}
			}
			bool flag4 = this.modelConfig != null && text != "";
			if (flag4)
			{
				this.modelConfig = this.bllConfig.GetModel(base.modelAreaUser.ColumnPath);
				this.modelConfig.EnableAttedanceMode = text.Substring(0, text.Length - 1);
				bool flag5 = !string.IsNullOrEmpty(this.modelConfig.EnableAttedanceMode) && !string.IsNullOrEmpty(this.modelConfig.AttendanceMode) && this.modelConfig.EnableAttedanceMode.Split(new char[]
				{
					'|'
				}).Contains(this.modelConfig.AttendanceMode);
				if (flag5)
				{
					this.rbl_AttendanceModel.SelectedValue = this.modelConfig.AttendanceMode;
				}
				else
				{
					this.rbl_AttendanceModel.Items[0].Selected = true;
				}
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000ABCC File Offset: 0x00008DCC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.bllConfig.GetRecordCount("ColumnPath='" + base.modelAreaUser.ColumnPath + "'") > 0;
			if (flag)
			{
				this.modelConfig = this.bllConfig.GetModel(base.modelAreaUser.ColumnPath);
				this.modelConfig.AttendanceMode = this.rbl_AttendanceModel.SelectedValue.ToString();
				this.modelConfig.StartPoint = new int?((this.txtStartPoint.Text == "") ? 10 : int.Parse(this.txtStartPoint.Text));
				this.modelConfig.IsContinuousSignOnce = new int?(this.cbIsContinuousSignOnce.Checked ? 1 : 0);
				this.modelConfig.InClassTitle = StringHelper.FilterIllegalWords(this.InClassTitle.Value);
				this.modelConfig.TestTitle = StringHelper.FilterIllegalWords(this.TestTitle.Value);
				this.modelConfig.AfterSchoolBanner = StringHelper.FilterIllegalWords(this.AfterSchoolBanner.Value);
				this.modelConfig.VideoType = Convert.ToInt32(this.rbl_video.SelectedValue);
				bool flag2 = !string.IsNullOrEmpty(this.TeaWorkTime.Text);
				if (flag2)
				{
					this.modelConfig.TeaWorkTime = this.TeaWorkTime.Text;
				}
				bool flag3 = !string.IsNullOrEmpty(this.StuWorkTime.Text);
				if (flag3)
				{
					this.modelConfig.StuWorkTime = this.StuWorkTime.Text;
				}
				this.modelConfig.TimeSpan = ((this.txtTimeSpan.Text == "") ? 2 : int.Parse(this.txtTimeSpan.Text));
				string text = "";
				foreach (object obj in this.cboxEnableAttendanceModel.Items)
				{
					ListItem listItem = (ListItem)obj;
					bool selected = listItem.Selected;
					if (selected)
					{
						text = text + listItem.Value + "|";
					}
				}
				bool flag4 = text != "";
				if (flag4)
				{
					text = text.Substring(0, text.Length - 1);
				}
				this.modelConfig.EnableAttedanceMode = text;
				bool @checked = this.cboxAttend.Checked;
				if (@checked)
				{
					this.modelConfig.IsArriveSchoolAttendance = 1;
				}
				else
				{
					this.modelConfig.IsArriveSchoolAttendance = 0;
				}
				bool checked2 = this.cboxAttend_Okay.Checked;
				if (checked2)
				{
					this.modelConfig.IsArriveSchoolAttendance_stu = 1;
				}
				else
				{
					bool checked3 = this.cboxAttend_Not.Checked;
					if (checked3)
					{
						this.modelConfig.IsArriveSchoolAttendance_stu = 0;
					}
				}
				bool checked4 = this.cboInClassAttend_Okay.Checked;
				if (checked4)
				{
					this.modelConfig.InClassAttendType = 1;
				}
				else
				{
					bool checked5 = this.cboInClassAttend_Not.Checked;
					if (checked5)
					{
						this.modelConfig.InClassAttendType = 0;
					}
				}
				this.modelConfig.MaxStuCount = ((this.txtMaxStuCount.Text == "") ? 0 : int.Parse(this.txtMaxStuCount.Text));
				bool flag5 = this.bllConfig.Update(this.modelConfig);
				if (flag5)
				{
					MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
					this.Show();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','保存失败！',0)");
				}
			}
			else
			{
				this.modelConfig = new ECB.PC.Model.ecb_config();
				this.modelConfig.ColumnId = this._ac.modelAreaUser.ColumnID;
				this.modelConfig.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				this.modelConfig.AttendanceMode = this.rbl_AttendanceModel.SelectedValue.ToString();
				this.modelConfig.StartPoint = new int?((this.txtStartPoint.Text == "") ? 10 : int.Parse(this.txtStartPoint.Text));
				this.modelConfig.IsContinuousSignOnce = new int?(this.cbIsContinuousSignOnce.Checked ? 1 : 0);
				this.modelConfig.InClassTitle = StringHelper.FilterIllegalWords(this.InClassTitle.Value);
				this.modelConfig.TestTitle = StringHelper.FilterIllegalWords(this.TestTitle.Value);
				this.modelConfig.AfterSchoolBanner = StringHelper.FilterIllegalWords(this.AfterSchoolBanner.Value);
				this.modelConfig.VideoType = Convert.ToInt32(this.rbl_video.SelectedValue);
				bool flag6 = !string.IsNullOrEmpty(this.TeaWorkTime.Text);
				if (flag6)
				{
					this.modelConfig.TeaWorkTime = this.TeaWorkTime.Text;
				}
				bool flag7 = !string.IsNullOrEmpty(this.StuWorkTime.Text);
				if (flag7)
				{
					this.modelConfig.StuWorkTime = this.StuWorkTime.Text;
				}
				this.modelConfig.TimeSpan = ((this.txtTimeSpan.Text == "") ? 2 : int.Parse(this.txtTimeSpan.Text));
				string text2 = "";
				foreach (object obj2 in this.cboxEnableAttendanceModel.Items)
				{
					ListItem listItem2 = (ListItem)obj2;
					bool selected2 = listItem2.Selected;
					if (selected2)
					{
						text2 = text2 + listItem2.Value + "|";
					}
				}
				bool flag8 = text2 != "";
				if (flag8)
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
				bool checked6 = this.cboxAttend.Checked;
				if (checked6)
				{
					this.modelConfig.IsArriveSchoolAttendance = 1;
				}
				else
				{
					this.modelConfig.IsArriveSchoolAttendance = 0;
				}
				bool checked7 = this.cboxAttend_Okay.Checked;
				if (checked7)
				{
					this.modelConfig.IsArriveSchoolAttendance_stu = 1;
				}
				else
				{
					this.modelConfig.IsArriveSchoolAttendance_stu = 0;
				}
				bool checked8 = this.cboInClassAttend_Okay.Checked;
				if (checked8)
				{
					this.modelConfig.InClassAttendType = 1;
				}
				else
				{
					this.modelConfig.InClassAttendType = 0;
				}
				this.modelConfig.EnableAttedanceMode = text2;
				this.modelConfig.MaxStuCount = ((this.txtMaxStuCount.Text == "") ? 0 : int.Parse(this.txtMaxStuCount.Text));
				bool flag9 = this.bllConfig.Add(this.modelConfig);
				if (flag9)
				{
					MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
					this.Show();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','保存失败！',0)");
				}
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000B304 File Offset: 0x00009504
		protected void cboxEnableAttendanceModel_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindAttend();
		}

		// Token: 0x04000124 RID: 292
		private ECB.PC.Model.ecb_config modelConfig = new ECB.PC.Model.ecb_config();

		// Token: 0x04000125 RID: 293
		private ECB.PC.BLL.ecb_config bllConfig = new ECB.PC.BLL.ecb_config();

		// Token: 0x04000126 RID: 294
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000127 RID: 295
		public string pcServiceApiUrl = "";

		// Token: 0x04000128 RID: 296
		protected HtmlForm form1;

		// Token: 0x04000129 RID: 297
		protected Panel pnlSearch;

		// Token: 0x0400012A RID: 298
		protected Area_Basic Area_Basic;

		// Token: 0x0400012B RID: 299
		protected Panel Panel1;

		// Token: 0x0400012C RID: 300
		protected CheckBox cbIsContinuousSignOnce;

		// Token: 0x0400012D RID: 301
		protected TextBox txtStartPoint;

		// Token: 0x0400012E RID: 302
		protected RegularExpressionValidator RegularExpressionValidator2;

		// Token: 0x0400012F RID: 303
		protected CheckBoxList cboxEnableAttendanceModel;

		// Token: 0x04000130 RID: 304
		protected RadioButtonList rbl_AttendanceModel;

		// Token: 0x04000131 RID: 305
		protected RadioButton cboxAttend_Okay;

		// Token: 0x04000132 RID: 306
		protected RadioButton cboxAttend_Not;

		// Token: 0x04000133 RID: 307
		protected TextBox StuWorkTime;

		// Token: 0x04000134 RID: 308
		protected RadioButton cboInClassAttend_Okay;

		// Token: 0x04000135 RID: 309
		protected RadioButton cboInClassAttend_Not;

		// Token: 0x04000136 RID: 310
		protected CheckBox cboxAttend;

		// Token: 0x04000137 RID: 311
		protected HtmlGenericControl divTea;

		// Token: 0x04000138 RID: 312
		protected TextBox TeaWorkTime;

		// Token: 0x04000139 RID: 313
		protected TextBox txtTimeSpan;

		// Token: 0x0400013A RID: 314
		protected RegularExpressionValidator RegularExpressionValidator1;

		// Token: 0x0400013B RID: 315
		protected TextBox txtMaxStuCount;

		// Token: 0x0400013C RID: 316
		protected RegularExpressionValidator RegularExpressionValidator3;

		// Token: 0x0400013D RID: 317
		protected Panel Panel2;

		// Token: 0x0400013E RID: 318
		protected HtmlTextArea InClassTitle;

		// Token: 0x0400013F RID: 319
		protected HtmlTextArea TestTitle;

		// Token: 0x04000140 RID: 320
		protected HtmlTextArea AfterSchoolBanner;

		// Token: 0x04000141 RID: 321
		protected Panel Panel3;

		// Token: 0x04000142 RID: 322
		protected RadioButtonList rbl_video;

		// Token: 0x04000143 RID: 323
		protected Button btnSubmit;
	}
}
