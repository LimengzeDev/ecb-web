using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using JsonHelper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200004C RID: 76
	public class ecb_Publicity_edit : AdminCommonJC
	{
		// Token: 0x060001E3 RID: 483 RVA: 0x00023A94 File Offset: 0x00021C94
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

		// Token: 0x060001E4 RID: 484 RVA: 0x00023C18 File Offset: 0x00021E18
		private void show()
		{
			this.model_message = this.bll_message.GetModel(this.Id);
			bool flag = this.model_message != null;
			if (flag)
			{
				this.txtStarDate.Text = Convert.ToDateTime(this.model_message.StarTime).ToString("yyyy-MM-dd HH:mm");
				this.txtEndTime.Text = Convert.ToDateTime(this.model_message.EndTime).ToString("yyyy-MM-dd HH:mm");
				this.rblListRole_time.SelectedIndex = 2;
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
				StringBuilder stringBuilder = new StringBuilder("[");
				JObject jobject = (JObject)JsonConvert.DeserializeObject(this.model_message.MessageContent);
				string text2 = jobject["hengban"][0].ToString();
				string text3 = jobject["shuban"][0].ToString();
				bool flag20 = !string.IsNullOrEmpty(text2);
				if (flag20)
				{
					string[] array2 = text2.Split(new char[]
					{
						'|'
					});
					foreach (string text4 in array2)
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							"{\"Path\":\"",
							text4,
							"\",\"Name\":\"",
							Regex.Split(text4, "//", RegexOptions.IgnoreCase)[0],
							"\",\"type\":0},"
						}));
						int num = text4.LastIndexOf("/") + 1;
						int length = text4.Length - num;
						this.ImgName = this.ImgName + text4.Substring(num, length) + "|";
					}
				}
				bool flag21 = !string.IsNullOrEmpty(text3);
				if (flag21)
				{
					string[] array4 = text3.Split(new char[]
					{
						'|'
					});
					foreach (string text5 in array4)
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							"{\"Path\":\"",
							text5,
							"\",\"Name\":\"",
							Regex.Split(text5, "//", RegexOptions.IgnoreCase)[0],
							"\",\"type\":1},"
						}));
						int num2 = text5.LastIndexOf("/") + 1;
						int length2 = text5.Length - num2;
						this.ImgName = this.ImgName + text5.Substring(num2, length2) + "|";
					}
				}
				bool flag22 = this.ImgName.Length > 0;
				if (flag22)
				{
					this.ImgName.Substring(0, this.ImgName.Length - 1);
					stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
				}
				stringBuilder.Append("]");
				base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + stringBuilder.ToString() + "');</script>");
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x000243B0 File Offset: 0x000225B0
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			this.model_message = new ECB.PC.Model.ecb_welcome_message();
			DataTable dataTable = Json.JsonToDataTable(this.hidUploadFile.Value);
			dataTable.DefaultView.Sort = "Name";
			dataTable = dataTable.DefaultView.ToTable();
			StringBuilder stringBuilder = new StringBuilder("");
			string text = "{\"hengban\":[\"";
			string text2 = "\"shuban\":[\"";
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				bool flag = dataRow["Name"].ToString().IndexOf("h") > -1;
				if (flag)
				{
					string str = text;
					object obj2 = dataRow["Path"];
					text = str + ((obj2 != null) ? obj2.ToString() : null) + "|";
				}
				bool flag2 = dataRow["Name"].ToString().IndexOf("v") > -1;
				if (flag2)
				{
					string str2 = text2;
					object obj3 = dataRow["Path"];
					text2 = str2 + ((obj3 != null) ? obj3.ToString() : null) + "|";
				}
			}
			bool flag3 = text.Contains("|");
			if (flag3)
			{
				text = text.Substring(0, text.LastIndexOf("|"));
			}
			text += "\"],";
			bool flag4 = text2.Contains("|");
			if (flag4)
			{
				text2 = text2.Substring(0, text2.LastIndexOf("|"));
			}
			text2 += "\"]}";
			string messageContent = text.ToString() + text2.ToString();
			this.model_message.MessageContent = messageContent;
			this.model_message.StarTime = new DateTime?(Convert.ToDateTime(this.txtStarDate.Text));
			this.model_message.EndTime = new DateTime?(Convert.ToDateTime(this.txtEndTime.Text));
			this.model_message.Type = new int?(2);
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
					string str3 = this.hidUser.Value.Replace(",", "','");
					string selectedValue = this.rblListRole_school.SelectedValue;
					string a = selectedValue;
					if (!(a == "2"))
					{
						if (!(a == "3"))
						{
							if (a == "4")
							{
								DataTable dataTable2 = new ECB.PC.BLL.ecb_loupai_info().GetList(" ID IN ('" + str3 + "')").Tables[0];
								foreach (object obj4 in dataTable2.Rows)
								{
									DataRow dataRow2 = (DataRow)obj4;
									text3 = text3 + dataRow2["PlaceId"].ToString() + ",";
								}
							}
						}
						else
						{
							DataTable dataTable3 = new ECB.PC.BLL.ecb_FunctionRoom().GetList(" ID IN ('" + str3 + "')").Tables[0];
							foreach (object obj5 in dataTable3.Rows)
							{
								DataRow dataRow3 = (DataRow)obj5;
								text3 = text3 + dataRow3["PlaceId"].ToString() + ",";
							}
						}
					}
					else
					{
						DataTable dataTable4 = new ECB.PC.BLL.JC_ClassInfos().GetList(" ID IN ('" + str3 + "')").Tables[0];
						foreach (object obj6 in dataTable4.Rows)
						{
							DataRow dataRow4 = (DataRow)obj6;
							text3 = text3 + dataRow4["PlaceId"].ToString() + ",";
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
					string str4 = "";
					bool flag11 = this.rblListRole_time.SelectedValue == "2";
					if (flag11)
					{
						str4 = this.GetSeriaNO(this.model_message.SendType.ToString(), this.model_message.ColumnId.ToString(), this.model_message.Ids);
					}
					ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", "showMessage('true','编辑成功！',1,'" + str4 + "')", true);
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
					string str5 = "";
					bool flag13 = this.rblListRole_time.SelectedValue == "2";
					if (flag13)
					{
						str5 = this.GetSeriaNO(this.model_message.SendType.ToString(), this.model_message.ColumnId.ToString(), this.model_message.Ids);
					}
					ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", "showMessage('true','添加成功！',1,'" + str5 + "')", true);
				}
				else
				{
					ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", "showMessage('false','添加失败！',0,'')", true);
				}
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00024B58 File Offset: 0x00022D58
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

		// Token: 0x0400042C RID: 1068
		public string ImgName = "";

		// Token: 0x0400042D RID: 1069
		private ECB.PC.Model.ecb_welcome_message model_message = new ECB.PC.Model.ecb_welcome_message();

		// Token: 0x0400042E RID: 1070
		private ECB.PC.BLL.ecb_welcome_message bll_message = new ECB.PC.BLL.ecb_welcome_message();

		// Token: 0x0400042F RID: 1071
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000430 RID: 1072
		private ECB.PC.BLL.ecb_ClassBrands bllClassBrands = new ECB.PC.BLL.ecb_ClassBrands();

		// Token: 0x04000431 RID: 1073
		private Guid Id = Guid.Empty;

		// Token: 0x04000432 RID: 1074
		protected HtmlForm form1;

		// Token: 0x04000433 RID: 1075
		protected ScriptManager ScriptManager1;

		// Token: 0x04000434 RID: 1076
		protected UpdatePanel UpdatePanel1;

		// Token: 0x04000435 RID: 1077
		protected HiddenField hidUploadFile;

		// Token: 0x04000436 RID: 1078
		protected RadioButtonList rblListRole_time;

		// Token: 0x04000437 RID: 1079
		protected TextBox txtStarDate;

		// Token: 0x04000438 RID: 1080
		protected TextBox txtEndTime;

		// Token: 0x04000439 RID: 1081
		protected HtmlTableRow sendTeacher;

		// Token: 0x0400043A RID: 1082
		protected DropDownList ddlClass;

		// Token: 0x0400043B RID: 1083
		protected HtmlTableRow sendAll;

		// Token: 0x0400043C RID: 1084
		protected RadioButtonList rblListRole_school;

		// Token: 0x0400043D RID: 1085
		protected HtmlTableRow sendUser;

		// Token: 0x0400043E RID: 1086
		protected TextBox txtUser;

		// Token: 0x0400043F RID: 1087
		protected HiddenField hidUser;

		// Token: 0x04000440 RID: 1088
		protected HiddenField hidModel;

		// Token: 0x04000441 RID: 1089
		protected HiddenField hidselectType;

		// Token: 0x04000442 RID: 1090
		protected Button btnsubmit;
	}
}
