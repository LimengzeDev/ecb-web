using System;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000077 RID: 119
	public class ecb_welcome_message_edit : AdminCommonJC
	{
		// Token: 0x060002ED RID: 749 RVA: 0x00036BA8 File Offset: 0x00034DA8
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.Id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
				bool flag3 = curTerm != null;
				if (flag3)
				{
					DataTable dataSource = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new string[]
					{
						"TeacherNo='",
						base.UserName,
						"' and SchoolYear='",
						curTerm.SchoolYear,
						"'"
					}), "*", "OrderId").Tables[0];
					this.ddlClass.DataSource = dataSource;
					this.ddlClass.DataValueField = "ID";
					this.ddlClass.DataTextField = "ClassName";
					this.ddlClass.DataBind();
				}
				bool flag4 = !base.RoleLevel.Contains(4.ToString());
				if (flag4)
				{
					this.sendTeacher.Style.Clear();
					this.sendAll.Style.Add("display", "none");
				}
				bool flag5 = this.Id != Guid.Empty;
				if (flag5)
				{
					this.show();
				}
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00036D2C File Offset: 0x00034F2C
		private void show()
		{
			this.model_message = this.bll_message.GetModel(this.Id);
			bool flag = this.model_message != null;
			if (flag)
			{
				this.txtStarDate.Text = Convert.ToDateTime(this.model_message.StarTime).ToString("yyyy-MM-dd HH:mm");
				this.txtEndTime.Text = Convert.ToDateTime(this.model_message.EndTime).ToString("yyyy-MM-dd HH:mm");
				this.rblListRole_time.SelectedIndex = 2;
				this.txtContent.Value = Regex.Replace(this.model_message.MessageContent, "<(.[^>]*)>", "", RegexOptions.IgnoreCase);
				bool flag2 = !base.RoleLevel.Contains(4.ToString());
				if (flag2)
				{
					this.ddlClass.SelectedValue = this.model_message.Ids;
				}
				else
				{
					this.hidUser.Value = this.model_message.Ids;
					this.rblListRole_school.SelectedValue = this.model_message.SendType.ToString();
					string a = this.model_message.SendType.ToString();
					bool flag3 = a == "0";
					if (flag3)
					{
						this.txtUser.Text = "全校";
					}
					else
					{
						this.sendUser.Attributes.Add("style", "display:contents");
						bool flag4 = this.model_message.Ids.Split(new char[]
						{
							'|'
						}).Length != 0;
						if (flag4)
						{
							foreach (string text in this.model_message.Ids.Split(new char[]
							{
								'|'
							}))
							{
								bool flag5 = text != "";
								if (flag5)
								{
									Guid guid;
									bool flag6 = Guid.TryParse(text, out guid);
									if (flag6)
									{
										bool flag7 = a == "1";
										if (flag7)
										{
											YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(guid);
											bool flag8 = model != null;
											if (flag8)
											{
												TextBox textBox = this.txtUser;
												textBox.Text = textBox.Text + model.GradeName + ",";
												this.hidModel.Value = "student";
												this.hidselectType.Value = "grade";
											}
										}
										bool flag9 = a == "2";
										if (flag9)
										{
											ECB.PC.Model.JC_ClassInfos modelByPlaceId = new ECB.PC.BLL.JC_ClassInfos().GetModelByPlaceId(guid);
											bool flag10 = modelByPlaceId != null;
											if (flag10)
											{
												TextBox textBox2 = this.txtUser;
												textBox2.Text = textBox2.Text + modelByPlaceId.ClassName + ",";
												this.hidModel.Value = "student";
												this.hidselectType.Value = "class";
											}
										}
										bool flag11 = a == "3";
										if (flag11)
										{
											ECB.PC.Model.ecb_FunctionRoom modelByPlace = new ECB.PC.BLL.ecb_FunctionRoom().GetModelByPlace(guid);
											bool flag12 = modelByPlace != null;
											if (flag12)
											{
												TextBox textBox3 = this.txtUser;
												textBox3.Text = textBox3.Text + modelByPlace.RoomName + ",";
												this.hidModel.Value = "functionRoom";
												this.hidselectType.Value = "functionRoom";
											}
										}
										bool flag13 = a == "4";
										if (flag13)
										{
											ECB.PC.Model.ecb_loupai_info modelByPlace2 = new ECB.PC.BLL.ecb_loupai_info().GetModelByPlace(guid);
											bool flag14 = modelByPlace2 != null;
											if (flag14)
											{
												TextBox textBox4 = this.txtUser;
												textBox4.Text = textBox4.Text + modelByPlace2.Name + ",";
												this.hidModel.Value = "loupai";
												this.hidselectType.Value = "loupai";
											}
										}
									}
								}
							}
						}
						bool flag15 = this.model_message.Ids == "0";
						if (flag15)
						{
							bool flag16 = a == "1";
							if (flag16)
							{
								this.txtUser.Text = "全体年级";
								this.hidModel.Value = "student";
								this.hidselectType.Value = "grade";
							}
							bool flag17 = a == "2";
							if (flag17)
							{
								this.txtUser.Text = "全体班牌";
								this.hidModel.Value = "student";
								this.hidselectType.Value = "class";
							}
							bool flag18 = a == "3";
							if (flag18)
							{
								this.txtUser.Text = "全体功能室";
								this.hidModel.Value = "functionRoom";
								this.hidselectType.Value = "functionRoom";
							}
							bool flag19 = a == "4";
							if (flag19)
							{
								this.txtUser.Text = "全体楼牌";
								this.hidModel.Value = "loupai";
								this.hidselectType.Value = "loupai";
							}
						}
					}
				}
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00037270 File Offset: 0x00035470
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			this.model_message = new ECB.PC.Model.ecb_welcome_message();
			string text = StringHelper.FilterIllegalWords(this.txtContent.InnerText);
			text = text.Replace("\r\n", "|");
			int num = 15;
			bool flag = text.Length > 33;
			if (flag)
			{
				num = 5;
			}
			string text2 = "<div style='text-align: center;margin: " + num.ToString() + "% 0;font-weight: bold;line-height: 160px;'>";
			bool flag2 = text.Split(new char[]
			{
				'|'
			}).Length > 1;
			if (flag2)
			{
				for (int i = 0; i < text.Split(new char[]
				{
					'|'
				}).Length; i++)
				{
					int num2 = int.Parse(Math.Ceiling(Convert.ToDouble(text.Split(new char[]
					{
						'|'
					})[i].Length) / Convert.ToDouble(11)).ToString());
					for (int j = 0; j < num2; j++)
					{
						int num3 = j * 11;
						int num4 = (j + 1) * 11;
						bool flag3 = num4 > text.Split(new char[]
						{
							'|'
						})[i].Length;
						if (flag3)
						{
							num4 = text.Split(new char[]
							{
								'|'
							})[i].Length - num3;
						}
						else
						{
							num4 = 11;
						}
						text2 = text2 + "<span style='font-size: 140px; font-family: 宋体, SimSun;'>" + text.Split(new char[]
						{
							'|'
						})[i].Substring(num3, num4) + "</span><br/>";
					}
				}
			}
			else
			{
				int num5 = int.Parse(Math.Ceiling(Convert.ToDouble(text.Length) / Convert.ToDouble(11)).ToString());
				for (int k = 0; k < num5; k++)
				{
					int num6 = k * 11;
					int num7 = (k + 1) * 11;
					bool flag4 = num7 > text.Length;
					if (flag4)
					{
						num7 = text.Length - num6;
					}
					else
					{
						num7 = 11;
					}
					text2 = text2 + "<span style='font-size: 140px; font-family: 宋体, SimSun;'>" + text.Substring(num6, num7) + "</span><br/>";
				}
			}
			text2 += "</div>";
			this.model_message.MessageContent = text2;
			this.model_message.StarTime = new DateTime?(Convert.ToDateTime(this.txtStarDate.Text));
			this.model_message.EndTime = new DateTime?(Convert.ToDateTime(this.txtEndTime.Text));
			this.model_message.Type = new int?(0);
			bool flag5 = !base.RoleLevel.Contains(4.ToString());
			if (flag5)
			{
				this.model_message.SendType = new int?(2);
				ECB.PC.Model.JC_ClassInfos model = new ECB.PC.BLL.JC_ClassInfos().GetModel(new Guid(this.ddlClass.SelectedValue));
				bool flag6 = model != null;
				if (flag6)
				{
					this.model_message.Ids = model.PlaceId.ToString();
				}
			}
			else
			{
				this.model_message.SendType = new int?(Convert.ToInt32(this.rblListRole_school.SelectedValue));
				bool flag7 = this.hidUser.Value != "0";
				if (flag7)
				{
					string text3 = "";
					string str = this.hidUser.Value.Replace(",", "','");
					string selectedValue = this.rblListRole_school.SelectedValue;
					string a = selectedValue;
					if (!(a == "2"))
					{
						if (!(a == "3"))
						{
							if (a == "4")
							{
								DataTable dataTable = new ECB.PC.BLL.ecb_loupai_info().GetList(" ID IN ('" + str + "')").Tables[0];
								foreach (object obj in dataTable.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									text3 = text3 + dataRow["PlaceId"].ToString() + ",";
								}
							}
						}
						else
						{
							DataTable dataTable2 = new ECB.PC.BLL.ecb_FunctionRoom().GetList(" ID IN ('" + str + "')").Tables[0];
							foreach (object obj2 in dataTable2.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								text3 = text3 + dataRow2["PlaceId"].ToString() + ",";
							}
						}
					}
					else
					{
						DataTable dataTable3 = new ECB.PC.BLL.JC_ClassInfos().GetList(" ID IN ('" + str + "')").Tables[0];
						foreach (object obj3 in dataTable3.Rows)
						{
							DataRow dataRow3 = (DataRow)obj3;
							text3 = text3 + dataRow3["PlaceId"].ToString() + ",";
						}
					}
					bool flag8 = text3 != "";
					if (flag8)
					{
						text3 = text3.Substring(0, text3.Length - 1).Replace(",", "|");
					}
					this.model_message.Ids = text3;
				}
				else
				{
					this.model_message.Ids = "0";
				}
			}
			this.model_message.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
			this.model_message.ColumnPath = this._ac.modelAreaUser.ColumnPath;
			this.model_message.IsEnable = new int?(1);
			bool flag9 = this.Id != Guid.Empty;
			if (flag9)
			{
				this.model_message.Id = this.Id;
				bool flag10 = this.bll_message.Update(this.model_message);
				if (flag10)
				{
					string str2 = "";
					bool flag11 = this.rblListRole_time.SelectedValue == "2";
					if (flag11)
					{
						str2 = this.GetSeriaNO(this.model_message.SendType.ToString(), this.model_message.ColumnId.ToString(), this.model_message.Ids);
					}
					ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", "showMessage('true','编辑成功！',1,'" + str2 + "')", true);
				}
				else
				{
					ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", "showMessage('false','编辑失败！',0,''); ", true);
				}
			}
			else
			{
				bool flag12 = this.bll_message.Add(this.model_message);
				if (flag12)
				{
					string str3 = "";
					bool flag13 = this.rblListRole_time.SelectedValue == "2";
					if (flag13)
					{
						str3 = this.GetSeriaNO(this.model_message.SendType.ToString(), this.model_message.ColumnId.ToString(), this.model_message.Ids);
					}
					ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", "showMessage('true','添加成功！',1,'" + str3 + "')", true);
				}
				else
				{
					ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", "showMessage('false','添加失败！',0,'')", true);
				}
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00037A8C File Offset: 0x00035C8C
		protected string GetSeriaNO(string sendType, string ColumnId, string ids)
		{
			int num = int.Parse(sendType);
			string text = string.Empty;
			string str = string.Empty;
			string strWhere = "";
			bool flag = sendType == "0";
			if (flag)
			{
				DataTable dataTable = this.bllClassBrands.GetList("ColumnId='" + ColumnId + "' ").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string str2 = text;
					object obj2 = dataRow["SeriaNO"];
					text = str2 + ((obj2 != null) ? obj2.ToString() : null) + "|";
				}
			}
			else
			{
				bool flag2 = sendType == "2";
				if (flag2)
				{
					bool flag3 = !string.IsNullOrEmpty(ids) && ids != "0";
					if (flag3)
					{
						str = ids.Replace("|", "','");
						bool flag4 = sendType == "2";
						if (flag4)
						{
							strWhere = " PlaceId in ('" + str + "')";
						}
					}
					else
					{
						bool flag5 = sendType == "1" || sendType == "2";
						if (flag5)
						{
							strWhere = " PlaceId IN (SELECT PlaceId FROM dbo.JC_ClassInfos WHERE ColumnId='" + ColumnId + "') ";
						}
					}
					DataTable dataTable2 = this.bllClassBrands.GetList(strWhere).Tables[0];
					foreach (object obj3 in dataTable2.Rows)
					{
						DataRow dataRow2 = (DataRow)obj3;
						string str3 = text;
						object obj4 = dataRow2["SeriaNO"];
						text = str3 + ((obj4 != null) ? obj4.ToString() : null) + "|";
					}
				}
				else
				{
					bool flag6 = sendType == "3";
					if (flag6)
					{
						bool flag7 = !string.IsNullOrEmpty(ids) && ids != "0";
						if (flag7)
						{
							str = ids.Replace("|", "','");
							strWhere = "PlaceId in ('" + str + "')";
						}
						else
						{
							strWhere = " PlaceId IN (SELECT  PlaceId FROM dbo.ecb_FunctionRoom WHERE ColumnId='" + ColumnId + "') ";
						}
						DataTable dataTable2 = this.bllClassBrands.GetList(strWhere).Tables[0];
						foreach (object obj5 in dataTable2.Rows)
						{
							DataRow dataRow3 = (DataRow)obj5;
							string str4 = text;
							object obj6 = dataRow3["SeriaNO"];
							text = str4 + ((obj6 != null) ? obj6.ToString() : null) + "|";
						}
					}
					else
					{
						bool flag8 = sendType == "4";
						if (flag8)
						{
							bool flag9 = !string.IsNullOrEmpty(ids) && ids != "0";
							if (flag9)
							{
								str = ids.Replace("|", "','");
								strWhere = "PlaceId in ('" + str + "')";
							}
							else
							{
								strWhere = " PlaceId IN (SELECT  PlaceId FROM dbo.ecb_loupai_info WHERE ColumnId='" + ColumnId + "') ";
							}
							DataTable dataTable2 = this.bllClassBrands.GetList(strWhere).Tables[0];
							foreach (object obj7 in dataTable2.Rows)
							{
								DataRow dataRow4 = (DataRow)obj7;
								string str5 = text;
								object obj8 = dataRow4["SeriaNO"];
								text = str5 + ((obj8 != null) ? obj8.ToString() : null) + "|";
							}
						}
					}
				}
			}
			bool flag10 = text.Length > 0;
			if (flag10)
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x04000629 RID: 1577
		private ECB.PC.Model.ecb_welcome_message model_message = new ECB.PC.Model.ecb_welcome_message();

		// Token: 0x0400062A RID: 1578
		private ECB.PC.BLL.ecb_welcome_message bll_message = new ECB.PC.BLL.ecb_welcome_message();

		// Token: 0x0400062B RID: 1579
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400062C RID: 1580
		private ECB.PC.BLL.ecb_ClassBrands bllClassBrands = new ECB.PC.BLL.ecb_ClassBrands();

		// Token: 0x0400062D RID: 1581
		private Guid Id = Guid.Empty;

		// Token: 0x0400062E RID: 1582
		protected HtmlForm form1;

		// Token: 0x0400062F RID: 1583
		protected ScriptManager ScriptManager1;

		// Token: 0x04000630 RID: 1584
		protected UpdatePanel UpdatePanel1;

		// Token: 0x04000631 RID: 1585
		protected HtmlTextArea txtContent;

		// Token: 0x04000632 RID: 1586
		protected HtmlInputHidden hidcontent;

		// Token: 0x04000633 RID: 1587
		protected HiddenField hidColumnPath;

		// Token: 0x04000634 RID: 1588
		protected RadioButtonList rblListRole_time;

		// Token: 0x04000635 RID: 1589
		protected TextBox txtStarDate;

		// Token: 0x04000636 RID: 1590
		protected TextBox txtEndTime;

		// Token: 0x04000637 RID: 1591
		protected HtmlTableRow sendTeacher;

		// Token: 0x04000638 RID: 1592
		protected DropDownList ddlClass;

		// Token: 0x04000639 RID: 1593
		protected HtmlTableRow sendAll;

		// Token: 0x0400063A RID: 1594
		protected RadioButtonList rblListRole_school;

		// Token: 0x0400063B RID: 1595
		protected HtmlTableRow sendUser;

		// Token: 0x0400063C RID: 1596
		protected TextBox txtUser;

		// Token: 0x0400063D RID: 1597
		protected HiddenField hidUser;

		// Token: 0x0400063E RID: 1598
		protected HiddenField hidModel;

		// Token: 0x0400063F RID: 1599
		protected HiddenField hidselectType;

		// Token: 0x04000640 RID: 1600
		protected Button btnsubmit;
	}
}
