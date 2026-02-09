using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000051 RID: 81
	public class ecb_reboot_rule_edit : AdminCommonJC
	{
		// Token: 0x06000206 RID: 518 RVA: 0x000265C4 File Offset: 0x000247C4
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
				this.Show();
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0002662C File Offset: 0x0002482C
		public void Show()
		{
			this.txtBeginDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
			this.txtEndDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
			this.modelRule = this.bllRule.GetModel(this.Id);
			this.model_reboot_once = this.bll_reboot_once.GetModel(this.Id);
			bool flag = this.modelRule != null;
			if (flag)
			{
				this.txtRuleName.Text = this.modelRule.RuleName;
				this.hidUser.Value = this.modelRule.Ids;
				bool flag2 = this.modelRule.Ids != "{0}";
				if (flag2)
				{
					this.rblListRole_school.SelectedValue = "1";
					this.txtUser.Text = this.getRange(this.modelRule.Ids);
				}
				DataTable dataTable = this.bllTime.GetList("RuleId='" + this.modelRule.Id.ToString() + "'").Tables[0];
				bool flag3 = dataTable.Rows.Count > 0;
				if (flag3)
				{
					bool flag4 = !string.IsNullOrEmpty(dataTable.Rows[0]["BootTime"].ToString());
					if (flag4)
					{
						this.txtBootTime.Text = Convert.ToDateTime(dataTable.Rows[0]["BootTime"].ToString()).ToString("HH:mm");
					}
					bool flag5 = !string.IsNullOrEmpty(dataTable.Rows[0]["OffTime"].ToString());
					if (flag5)
					{
						this.txtOffTime.Text = Convert.ToDateTime(dataTable.Rows[0]["OffTime"].ToString()).ToString("HH:mm");
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.WeekDay = this.WeekDay + dataRow["WeekId"].ToString() + ",";
					}
				}
			}
			bool flag6 = this.model_reboot_once != null;
			if (flag6)
			{
				this.IsLinShi = "1";
				this.chkIsEnable.Checked = true;
				this.txtRuleName.Text = this.model_reboot_once.RuleName;
				this.hidUser.Value = this.model_reboot_once.Ids;
				bool flag7 = this.model_reboot_once.Ids != "{0}";
				if (flag7)
				{
					this.rblListRole_school.SelectedValue = "1";
					this.txtUser.Text = this.getRange(this.model_reboot_once.Ids);
				}
				DataTable dataTable2 = this.bllTime.GetList("RuleId='" + this.model_reboot_once.id.ToString() + "'").Tables[0];
				bool flag8 = dataTable2.Rows.Count > 0;
				if (flag8)
				{
					bool flag9 = !string.IsNullOrEmpty(dataTable2.Rows[0]["BootTime"].ToString());
					if (flag9)
					{
						this.txtBootTime.Text = Convert.ToDateTime(dataTable2.Rows[0]["BootTime"].ToString()).ToString("HH:mm");
					}
					bool flag10 = !string.IsNullOrEmpty(dataTable2.Rows[0]["OffTime"].ToString());
					if (flag10)
					{
						this.txtOffTime.Text = Convert.ToDateTime(dataTable2.Rows[0]["OffTime"].ToString()).ToString("HH:mm");
					}
				}
				this.txtBeginDate.Text = this.model_reboot_once.BeginDate.Value.ToString("yyyy-MM-dd");
				this.txtEndDate.Text = this.model_reboot_once.EndDate.Value.ToString("yyyy-MM-dd");
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00026AEC File Offset: 0x00024CEC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool @checked = this.chkIsEnable.Checked;
			if (@checked)
			{
				this.model_reboot_once = new ECB.PC.Model.ecb_reboot_once();
				this.model_reboot_once.id = Guid.NewGuid();
				this.model_reboot_once.ColumnID = new int?(base.modelAreaUser.ColumnID);
				this.model_reboot_once.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_reboot_once.RuleName = StringHelper.FilterIllegalWords(this.txtRuleName.Text);
				bool flag = this.rblListRole_school.SelectedValue == "0";
				if (flag)
				{
					this.model_reboot_once.Ids = "{0}";
				}
				else
				{
					this.model_reboot_once.Ids = this.hidUser.Value.ToString();
				}
				this.model_reboot_once.LastEditTime = new DateTime?(DateTime.Now);
				this.model_reboot_once.LastEditor = new Guid(base.UserId);
				this.model_reboot_once.BeginDate = new DateTime?(Convert.ToDateTime(this.txtBeginDate.Text));
				this.model_reboot_once.EndDate = new DateTime?(Convert.ToDateTime(this.txtEndDate.Text));
				bool flag2 = this.txtBeginDate.Text != "" && this.txtEndDate.Text != "" && this.txtBootTime.Text != "" && this.txtOffTime.Text != "";
				if (flag2)
				{
					this.modelTime = new ECB.PC.Model.ecb_reboot_time();
					this.modelTime.RuleId = this.model_reboot_once.id;
					this.modelTime.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime.Text)));
					this.modelTime.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime.Text)));
					this.bllTime.Add(this.modelTime);
				}
				ECB.PC.BLL.ecb_reboot_once ecb_reboot_once = this.bll_reboot_once;
				string[] array = new string[9];
				array[0] = " Id !='";
				array[1] = this.model_reboot_once.id.ToString();
				array[2] = "' AND Id !='";
				int num = 3;
				Guid id = this.Id;
				array[num] = id.ToString();
				array[4] = "'  AND ColumnID='";
				array[5] = base.modelAreaUser.ColumnID.ToString();
				array[6] = "' and RuleName='";
				array[7] = this.model_reboot_once.RuleName;
				array[8] = "'";
				bool flag3 = ecb_reboot_once.GetRecordCount(string.Concat(array)) > 0;
				if (flag3)
				{
					MessageBox.ResponseScript(this, "showMsg('false','规则名称已存在！',0,'')");
				}
				else
				{
					bool flag4 = this.bll_reboot_once.Add(this.model_reboot_once);
					if (flag4)
					{
						string seriaNOs = this.getSeriaNOs(this.model_reboot_once.Ids);
						bool flag5 = this.Id != Guid.Empty;
						if (flag5)
						{
							this.bllRule.Delete(this.Id);
							this.bll_reboot_once.Delete(this.Id);
						}
						MessageBox.ResponseScript(this, "showMsg('true','操作成功！',1,'" + seriaNOs + "')");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMsg('false','操作失败！',0,'')");
					}
				}
			}
			else
			{
				this.modelRule = new ECB.PC.Model.ecb_reboot_rule();
				this.modelRule.Id = Guid.NewGuid();
				this.modelRule.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelRule.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelRule.RuleName = StringHelper.FilterIllegalWords(this.txtRuleName.Text);
				bool flag6 = this.rblListRole_school.SelectedValue == "0";
				if (flag6)
				{
					this.modelRule.Ids = "{0}";
				}
				else
				{
					this.modelRule.Ids = this.hidUser.Value.ToString();
				}
				this.modelRule.LastEditTime = new DateTime?(DateTime.Now);
				this.modelRule.LastEditor = new Guid(base.UserId);
				bool flag7 = !string.IsNullOrEmpty(this.hidWeek.Value);
				if (flag7)
				{
					string[] array2 = this.hidWeek.Value.Substring(0, this.hidWeek.Value.Length - 1).Split(new char[]
					{
						','
					});
					for (int i = 0; i < array2.Length; i++)
					{
						bool flag8 = this.txtBootTime.Text != "" && this.txtOffTime.Text != "";
						if (flag8)
						{
							this.modelTime = new ECB.PC.Model.ecb_reboot_time();
							this.modelTime.RuleId = this.modelRule.Id;
							this.modelTime.WeekId = new int?(Convert.ToInt32(array2[i]));
							this.modelTime.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime.Text)));
							this.modelTime.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime.Text)));
							this.bllTime.Add(this.modelTime);
						}
					}
				}
				ECB.PC.BLL.ecb_reboot_rule ecb_reboot_rule = this.bllRule;
				string[] array3 = new string[9];
				array3[0] = " Id !='";
				array3[1] = this.modelRule.Id.ToString();
				array3[2] = "' AND Id !='";
				int num2 = 3;
				Guid id = this.Id;
				array3[num2] = id.ToString();
				array3[4] = "'  AND ColumnId='";
				array3[5] = base.modelAreaUser.ColumnID.ToString();
				array3[6] = "' and RuleName='";
				array3[7] = this.modelRule.RuleName;
				array3[8] = "'";
				bool flag9 = ecb_reboot_rule.GetRecordCount(string.Concat(array3)) > 0;
				if (flag9)
				{
					MessageBox.ResponseScript(this, "showMsg('false','规则名称已存在！',0,'')");
				}
				else
				{
					bool flag10 = this.bllRule.Add(this.modelRule);
					if (flag10)
					{
						string seriaNOs = this.getSeriaNOs(this.modelRule.Ids);
						bool flag11 = this.Id != Guid.Empty;
						if (flag11)
						{
							this.bllRule.Delete(this.Id);
							this.bll_reboot_once.Delete(this.Id);
						}
						MessageBox.ResponseScript(this, "showMsg('true','操作成功！',1,'" + seriaNOs + "')");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMsg('false','操作失败！',0,'')");
					}
				}
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00027228 File Offset: 0x00025428
		public string getRange(string JsonDate)
		{
			string text = "";
			bool flag = JsonDate == "{0}";
			if (flag)
			{
				text = "全体";
			}
			else
			{
				JObject jobject = (JObject)JsonConvert.DeserializeObject(JsonDate);
				bool flag2 = jobject.Property("1") != null && jobject.Property("1").ToString() != "";
				if (flag2)
				{
					string text2 = jobject["1"].ToString();
					DataSet list = new ECB.PC.BLL.ecb_reboot_rule().GetList("dbo.JC_ClassInfos a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID", "a.*", " A.ID IN('" + text2.Replace("|", "','") + "')", "B.OrderId,A.OrderId");
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string str = text;
						object obj2 = dataRow["ClassName"];
						text = str + ((obj2 != null) ? obj2.ToString() : null) + ",";
					}
				}
				bool flag3 = jobject.Property("2") != null && jobject.Property("2").ToString() != "";
				if (flag3)
				{
					string text3 = jobject["2"].ToString();
					DataSet list2 = new ECB.PC.BLL.ecb_FunctionRoom().GetList("ID IN('" + text3.Replace("|", "','") + "')");
					foreach (object obj3 in list2.Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj3;
						string str2 = text;
						object obj4 = dataRow2["RoomName"];
						text = str2 + ((obj4 != null) ? obj4.ToString() : null) + ",";
					}
				}
				bool flag4 = jobject.Property("3") != null && jobject.Property("3").ToString() != "";
				if (flag4)
				{
					string text4 = jobject["3"].ToString();
					DataSet list3 = new ECB.PC.BLL.ecb_loupai_info().GetList("ID IN('" + text4.Replace("|", "','") + "')");
					foreach (object obj5 in list3.Tables[0].Rows)
					{
						DataRow dataRow3 = (DataRow)obj5;
						string str3 = text;
						object obj6 = dataRow3["Name"];
						text = str3 + ((obj6 != null) ? obj6.ToString() : null) + ",";
					}
				}
				bool flag5 = jobject.Property("4") != null && jobject.Property("4").ToString() != "";
				if (flag5)
				{
					text += "管理看板,";
				}
				bool flag6 = jobject.Property("5") != null && jobject.Property("5").ToString() != "";
				if (flag6)
				{
					text += "门卫牌,";
				}
				bool flag7 = text.Length > 0;
				if (flag7)
				{
					text = text.Substring(0, text.Length - 1);
				}
			}
			return text;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x000275EC File Offset: 0x000257EC
		public string getSeriaNOs(string JsonDate)
		{
			string text = "";
			bool flag = JsonDate == "{0}";
			if (flag)
			{
				DataTable dataTable = new ECB.PC.BLL.ecb_ClassBrands().GetList("ColumnId=" + base.modelAreaUser.ColumnID.ToString()).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string str = text;
					object obj2 = dataRow["SeriaNo"];
					text = str + ((obj2 != null) ? obj2.ToString() : null) + "|";
				}
			}
			else
			{
				JObject jobject = (JObject)JsonConvert.DeserializeObject(JsonDate);
				bool flag2 = jobject.Property("1") != null && jobject.Property("1").ToString() != "";
				if (flag2)
				{
					string text2 = jobject["1"].ToString();
					DataSet brandsList = new ECB.PC.BLL.ecb_ClassBrands().GetBrandsList("JC_ClassInfos a left join ecb_classbrands b on a.ID=b.ClassId OR a.PlaceId=b.PlaceId", " a.ID IN('" + text2.Replace("|", "','") + "') ");
					foreach (object obj3 in brandsList.Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj3;
						string str2 = text;
						object obj4 = dataRow2["SeriaNo"];
						text = str2 + ((obj4 != null) ? obj4.ToString() : null) + "|";
					}
				}
				bool flag3 = jobject.Property("2") != null && jobject.Property("2").ToString() != "";
				if (flag3)
				{
					string text3 = jobject["2"].ToString();
					DataSet brandsList2 = new ECB.PC.BLL.ecb_ClassBrands().GetBrandsList("ecb_FunctionRoom a left join ecb_classbrands b on a.ID=b.ClassId OR a.PlaceId=b.PlaceId", " a.ID IN('" + text3.Replace("|", "','") + "') ");
					foreach (object obj5 in brandsList2.Tables[0].Rows)
					{
						DataRow dataRow3 = (DataRow)obj5;
						string str3 = text;
						object obj6 = dataRow3["SeriaNo"];
						text = str3 + ((obj6 != null) ? obj6.ToString() : null) + "|";
					}
				}
				bool flag4 = jobject.Property("3") != null && jobject.Property("3").ToString() != "";
				if (flag4)
				{
					string text4 = jobject["3"].ToString();
					DataSet brandsList3 = new ECB.PC.BLL.ecb_ClassBrands().GetBrandsList("ecb_loupai_info a left join ecb_classbrands b on a.ID=b.ClassId OR a.PlaceId=b.PlaceId", " a.ID IN('" + text4.Replace("|", "','") + "') ");
					foreach (object obj7 in brandsList3.Tables[0].Rows)
					{
						DataRow dataRow4 = (DataRow)obj7;
						string str4 = text;
						object obj8 = dataRow4["SeriaNo"];
						text = str4 + ((obj8 != null) ? obj8.ToString() : null) + "|";
					}
				}
				bool flag5 = text.Length > 0;
				if (flag5)
				{
					text = text.Substring(0, text.Length - 1);
				}
			}
			return text;
		}

		// Token: 0x0400046E RID: 1134
		private ECB.PC.Model.ecb_reboot_rule modelRule = new ECB.PC.Model.ecb_reboot_rule();

		// Token: 0x0400046F RID: 1135
		private ECB.PC.BLL.ecb_reboot_rule bllRule = new ECB.PC.BLL.ecb_reboot_rule();

		// Token: 0x04000470 RID: 1136
		private ECB.PC.Model.ecb_reboot_once model_reboot_once = new ECB.PC.Model.ecb_reboot_once();

		// Token: 0x04000471 RID: 1137
		private ECB.PC.BLL.ecb_reboot_once bll_reboot_once = new ECB.PC.BLL.ecb_reboot_once();

		// Token: 0x04000472 RID: 1138
		private ECB.PC.Model.ecb_reboot_time modelTime = new ECB.PC.Model.ecb_reboot_time();

		// Token: 0x04000473 RID: 1139
		private ECB.PC.BLL.ecb_reboot_time bllTime = new ECB.PC.BLL.ecb_reboot_time();

		// Token: 0x04000474 RID: 1140
		private List<ECB.PC.Model.ecb_reboot_time> listTime = new List<ECB.PC.Model.ecb_reboot_time>();

		// Token: 0x04000475 RID: 1141
		public Guid Id = Guid.Empty;

		// Token: 0x04000476 RID: 1142
		public string IsLinShi = "0";

		// Token: 0x04000477 RID: 1143
		public string WeekDay = "";

		// Token: 0x04000478 RID: 1144
		protected HtmlForm form1;

		// Token: 0x04000479 RID: 1145
		protected TextBox txtRuleName;

		// Token: 0x0400047A RID: 1146
		protected RadioButtonList rblListRole_school;

		// Token: 0x0400047B RID: 1147
		protected TextBox txtUser;

		// Token: 0x0400047C RID: 1148
		protected HiddenField hidUser;

		// Token: 0x0400047D RID: 1149
		protected CheckBox chkIsEnable;

		// Token: 0x0400047E RID: 1150
		protected HiddenField hidWeek;

		// Token: 0x0400047F RID: 1151
		protected TextBox txtBeginDate;

		// Token: 0x04000480 RID: 1152
		protected TextBox txtEndDate;

		// Token: 0x04000481 RID: 1153
		protected TextBox txtBootTime;

		// Token: 0x04000482 RID: 1154
		protected TextBox txtOffTime;

		// Token: 0x04000483 RID: 1155
		protected Button btnSubmit;
	}
}
