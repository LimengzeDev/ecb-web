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
	// Token: 0x02000073 RID: 115
	public class ecb_Urgent_edit : AdminCommonJC
	{
		// Token: 0x060002D2 RID: 722 RVA: 0x000346F4 File Offset: 0x000328F4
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

		// Token: 0x060002D3 RID: 723 RVA: 0x00034878 File Offset: 0x00032A78
		private void show()
		{
			bool flag = this.Id != Guid.Empty;
			if (flag)
			{
				this.model_message = this.bll_message.GetModel(this.Id);
				this.txtStarDate.Text = Convert.ToDateTime(this.model_message.StarTime).ToString("yyyy-MM-dd HH:mm");
				this.txtEndTime.Text = Convert.ToDateTime(this.model_message.EndTime).ToString("yyyy-MM-dd HH:mm");
				this.rblListRole_time.SelectedIndex = 2;
				this.txtContent.Value = Regex.Replace(this.model_message.MessageContent, "<(.[^>]*)>", string.Empty, RegexOptions.IgnoreCase);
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

		// Token: 0x060002D4 RID: 724 RVA: 0x00034DC4 File Offset: 0x00032FC4
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			this.model_message = new ECB.PC.Model.ecb_welcome_message();
			string messageContent = "<h1 style='text-align: center;line-height: 110px;font-size: 60px;font-family: MicrosoftYaHei;margin: 80px 100px 30px 100px;font-weight: 400;letter-spacing: 5px;'>" + StringHelper.FilterIllegalWords(this.txtContent.Value) + "</h1>";
			this.model_message.MessageContent = messageContent;
			this.model_message.StarTime = new DateTime?(Convert.ToDateTime(this.txtStarDate.Text));
			this.model_message.EndTime = new DateTime?(Convert.ToDateTime(this.txtEndTime.Text));
			this.model_message.Type = new int?(1);
			bool flag = !base.RoleLevel.Contains(4.ToString());
			if (flag)
			{
				this.model_message.SendType = new int?(2);
				ECB.PC.Model.JC_ClassInfos model = new ECB.PC.BLL.JC_ClassInfos().GetModel(new Guid(this.ddlClass.SelectedValue));
				bool flag2 = model != null;
				if (flag2)
				{
					this.model_message.Ids = model.PlaceId.ToString();
				}
			}
			else
			{
				this.model_message.SendType = new int?(Convert.ToInt32(this.rblListRole_school.SelectedValue));
				bool flag3 = this.hidUser.Value != "0";
				if (flag3)
				{
					string text = "";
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
									text = text + dataRow["PlaceId"].ToString() + ",";
								}
							}
						}
						else
						{
							DataTable dataTable2 = new ECB.PC.BLL.ecb_FunctionRoom().GetList(" ID IN ('" + str + "')").Tables[0];
							foreach (object obj2 in dataTable2.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								text = text + dataRow2["PlaceId"].ToString() + ",";
							}
						}
					}
					else
					{
						DataTable dataTable3 = new ECB.PC.BLL.JC_ClassInfos().GetList(" ID IN ('" + str + "')").Tables[0];
						foreach (object obj3 in dataTable3.Rows)
						{
							DataRow dataRow3 = (DataRow)obj3;
							text = text + dataRow3["PlaceId"].ToString() + ",";
						}
					}
					bool flag4 = text != "";
					if (flag4)
					{
						text = text.Substring(0, text.Length - 1).Replace(",", "|");
					}
					this.model_message.Ids = text;
				}
				else
				{
					this.model_message.Ids = "0";
				}
			}
			this.model_message.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
			this.model_message.ColumnPath = this._ac.modelAreaUser.ColumnPath;
			this.model_message.IsEnable = new int?(1);
			bool flag5 = this.Id != Guid.Empty;
			if (flag5)
			{
				this.model_message.Id = this.Id;
				bool flag6 = this.bll_message.Update(this.model_message);
				if (flag6)
				{
					string str2 = "";
					bool flag7 = this.rblListRole_time.SelectedValue == "2";
					if (flag7)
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
				bool flag8 = this.bll_message.Add(this.model_message);
				if (flag8)
				{
					string str3 = "";
					bool flag9 = this.rblListRole_time.SelectedValue == "2";
					if (flag9)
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

		// Token: 0x060002D5 RID: 725 RVA: 0x000353D4 File Offset: 0x000335D4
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

		// Token: 0x040005EB RID: 1515
		private ECB.PC.Model.ecb_welcome_message model_message = new ECB.PC.Model.ecb_welcome_message();

		// Token: 0x040005EC RID: 1516
		private ECB.PC.BLL.ecb_welcome_message bll_message = new ECB.PC.BLL.ecb_welcome_message();

		// Token: 0x040005ED RID: 1517
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x040005EE RID: 1518
		private ECB.PC.BLL.ecb_ClassBrands bllClassBrands = new ECB.PC.BLL.ecb_ClassBrands();

		// Token: 0x040005EF RID: 1519
		private Guid Id = Guid.Empty;

		// Token: 0x040005F0 RID: 1520
		protected HtmlForm form1;

		// Token: 0x040005F1 RID: 1521
		protected ScriptManager ScriptManager1;

		// Token: 0x040005F2 RID: 1522
		protected UpdatePanel UpdatePanel1;

		// Token: 0x040005F3 RID: 1523
		protected HtmlTextArea txtContent;

		// Token: 0x040005F4 RID: 1524
		protected HtmlInputHidden hidcontent;

		// Token: 0x040005F5 RID: 1525
		protected HiddenField hidColumnPath;

		// Token: 0x040005F6 RID: 1526
		protected RadioButtonList rblListRole_time;

		// Token: 0x040005F7 RID: 1527
		protected TextBox txtStarDate;

		// Token: 0x040005F8 RID: 1528
		protected TextBox txtEndTime;

		// Token: 0x040005F9 RID: 1529
		protected HtmlTableRow sendTeacher;

		// Token: 0x040005FA RID: 1530
		protected DropDownList ddlClass;

		// Token: 0x040005FB RID: 1531
		protected HtmlTableRow sendAll;

		// Token: 0x040005FC RID: 1532
		protected RadioButtonList rblListRole_school;

		// Token: 0x040005FD RID: 1533
		protected HtmlTableRow sendUser;

		// Token: 0x040005FE RID: 1534
		protected TextBox txtUser;

		// Token: 0x040005FF RID: 1535
		protected HiddenField hidUser;

		// Token: 0x04000600 RID: 1536
		protected HiddenField hidModel;

		// Token: 0x04000601 RID: 1537
		protected HiddenField hidselectType;

		// Token: 0x04000602 RID: 1538
		protected Button btnsubmit;
	}
}
