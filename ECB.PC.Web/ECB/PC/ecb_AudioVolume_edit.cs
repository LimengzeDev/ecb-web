using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000006 RID: 6
	public class ecb_AudioVolume_edit : AdminCommonJC
	{
		// Token: 0x06000019 RID: 25 RVA: 0x00002C94 File Offset: 0x00000E94
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.Id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.Bind();
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002CFC File Offset: 0x00000EFC
		public void Bind()
		{
			this.trtime.Style.Add("display", "none");
			this.trtime1.Style.Add("display", "none");
			this.modelAudioVolume = this.bllAudioVolume.GetModel(this.Id);
			bool flag = this.modelAudioVolume != null;
			if (flag)
			{
				this.ddlConfigType.SelectedValue = this.modelAudioVolume.ConfigType.ToString();
				this.txtVolume.Text = this.modelAudioVolume.Volume.ToString();
				bool flag2 = this.modelAudioVolume.ConfigType == 3;
				if (flag2)
				{
					this.trtime.Style.Add("display", "table-row");
					this.trtime1.Style.Add("display", "table-row");
				}
				bool flag3 = !string.IsNullOrEmpty(this.modelAudioVolume.BootTime.ToString());
				if (flag3)
				{
					this.txtBootTime.Text = this.modelAudioVolume.BootTime.Value.ToString("HH:mm");
				}
				bool flag4 = !string.IsNullOrEmpty(this.modelAudioVolume.OffTime.ToString());
				if (flag4)
				{
					this.txtOffTime.Text = this.modelAudioVolume.OffTime.Value.ToString("HH:mm");
				}
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002EA0 File Offset: 0x000010A0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.modelAudioVolume = this.bllAudioVolume.GetModel(this.Id);
			bool flag = this.modelAudioVolume != null;
			if (flag)
			{
				bool exists = this.GetExists(this.ddlConfigType.SelectedValue);
				if (exists)
				{
					this.modelAudioVolume.Volume = Convert.ToInt32(this.txtVolume.Text);
					bool flag2 = this.ddlConfigType.SelectedValue == "3";
					if (flag2)
					{
						this.modelAudioVolume.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd ") + this.txtBootTime.Text));
						this.modelAudioVolume.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd ") + this.txtOffTime.Text));
					}
					bool flag3 = this.bllAudioVolume.Update(this.modelAudioVolume);
					if (flag3)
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
					bool flag4 = this.ddlConfigType.SelectedValue == "3";
					if (flag4)
					{
						MessageBox.ResponseScript(this, "showMessage('false','时间与其他配置存在冲突！',0)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','已经存在该类型配置！',0)");
					}
				}
			}
			else
			{
				bool exists2 = this.GetExists(this.ddlConfigType.SelectedValue);
				if (exists2)
				{
					this.modelAudioVolume = new ECB.PC.Model.ecb_AudioVolume();
					this.modelAudioVolume.ColumnId = base.modelAreaUser.ColumnID;
					this.modelAudioVolume.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelAudioVolume.ConfigType = Convert.ToInt32(this.ddlConfigType.SelectedValue);
					this.modelAudioVolume.Volume = Convert.ToInt32(this.txtVolume.Text);
					bool flag5 = this.ddlConfigType.SelectedValue == "3";
					if (flag5)
					{
						this.modelAudioVolume.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd ") + this.txtBootTime.Text));
						this.modelAudioVolume.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd ") + this.txtOffTime.Text));
					}
					bool flag6 = this.bllAudioVolume.Add(this.modelAudioVolume);
					if (flag6)
					{
						MessageBox.ResponseScript(this, "showMessage('true','新增成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','新增失败！',0)");
					}
				}
				else
				{
					bool flag7 = this.ddlConfigType.SelectedValue == "3";
					if (flag7)
					{
						MessageBox.ResponseScript(this, "showMessage('false','时间与其他配置存在冲突！',0)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','已经存在该类型配置！',0)");
					}
				}
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000031A0 File Offset: 0x000013A0
		public bool GetExists(string ConfigType)
		{
			bool flag = ConfigType == "3";
			if (flag)
			{
				ECB.PC.BLL.ecb_AudioVolume ecb_AudioVolume = this.bllAudioVolume;
				string[] array = new string[29];
				array[0] = "Id!='";
				int num = 1;
				Guid id = this.Id;
				array[num] = id.ToString();
				array[2] = "' and ColumnId='";
				array[3] = base.modelAreaUser.ColumnID.ToString();
				array[4] = "' and ConfigType=3 AND ((dateadd(day,datediff(day,BootTime,'";
				array[5] = DateTime.Now.ToString("yyyy-MM-dd ");
				array[6] = "') ,BootTime) > '";
				array[7] = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd ") + this.txtBootTime.Text).ToString();
				array[8] = "' AND dateadd(day,datediff(day,BootTime,'";
				array[9] = DateTime.Now.ToString("yyyy-MM-dd ");
				array[10] = "') ,BootTime) <'";
				array[11] = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd ") + this.txtOffTime.Text).ToString();
				array[12] = "') OR (dateadd(day,datediff(day,BootTime,'";
				array[13] = DateTime.Now.ToString("yyyy-MM-dd ");
				array[14] = "') ,BootTime) < '";
				array[15] = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd ") + this.txtBootTime.Text).ToString();
				array[16] = "'AND dateadd(day,datediff(day,OffTime,'";
				array[17] = DateTime.Now.ToString("yyyy-MM-dd ");
				array[18] = "') ,OffTime) >'";
				array[19] = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd ") + this.txtOffTime.Text).ToString();
				array[20] = "') OR (dateadd(day,datediff(day,OffTime,'";
				array[21] = DateTime.Now.ToString("yyyy-MM-dd ");
				array[22] = "') ,OffTime) > '";
				array[23] = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd ") + this.txtBootTime.Text).ToString();
				array[24] = "'AND dateadd(day,datediff(day,OffTime,'";
				array[25] = DateTime.Now.ToString("yyyy-MM-dd ");
				array[26] = "') ,OffTime) <'";
				array[27] = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd ") + this.txtOffTime.Text).ToString();
				array[28] = "'))";
				bool flag2 = ecb_AudioVolume.GetRecordCount(string.Concat(array)) > 0;
				if (flag2)
				{
					return false;
				}
			}
			else
			{
				ECB.PC.BLL.ecb_AudioVolume ecb_AudioVolume2 = this.bllAudioVolume;
				string[] array2 = new string[7];
				array2[0] = "Id!='";
				int num2 = 1;
				Guid id = this.Id;
				array2[num2] = id.ToString();
				array2[2] = "' and ColumnId ='";
				array2[3] = base.modelAreaUser.ColumnID.ToString();
				array2[4] = "' and ConfigType='";
				array2[5] = this.ddlConfigType.SelectedValue;
				array2[6] = "'";
				bool flag3 = ecb_AudioVolume2.GetRecordCount(string.Concat(array2)) > 0;
				if (flag3)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0400002C RID: 44
		private ECB.PC.BLL.ecb_AudioVolume bllAudioVolume = new ECB.PC.BLL.ecb_AudioVolume();

		// Token: 0x0400002D RID: 45
		private ECB.PC.Model.ecb_AudioVolume modelAudioVolume = new ECB.PC.Model.ecb_AudioVolume();

		// Token: 0x0400002E RID: 46
		public Guid Id = Guid.Empty;

		// Token: 0x0400002F RID: 47
		protected HtmlForm form1;

		// Token: 0x04000030 RID: 48
		protected DropDownList ddlConfigType;

		// Token: 0x04000031 RID: 49
		protected TextBox txtVolume;

		// Token: 0x04000032 RID: 50
		protected HtmlTableRow trtime;

		// Token: 0x04000033 RID: 51
		protected TextBox txtBootTime;

		// Token: 0x04000034 RID: 52
		protected HtmlTableRow trtime1;

		// Token: 0x04000035 RID: 53
		protected TextBox txtOffTime;

		// Token: 0x04000036 RID: 54
		protected Button btnSubmit;
	}
}
