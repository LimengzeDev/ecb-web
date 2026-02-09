using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200003C RID: 60
	public class ecb_New_Duty_edit : AdminCommonJC
	{
		// Token: 0x06000166 RID: 358 RVA: 0x0001A604 File Offset: 0x00018804
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Time"]);
			if (flag)
			{
				DateTime.TryParse(base.Request.QueryString["Time"], out this.Time);
			}
			bool flag2 = !string.IsNullOrEmpty(base.Request.QueryString["ClassId"]);
			if (flag2)
			{
				Guid.TryParse(base.Request.QueryString["ClassId"], out this.ClassId);
			}
			bool flag3 = !base.IsPostBack;
			if (flag3)
			{
				this.BindSelect();
				ECB.PC.BLL.ecb_DutyItems ecb_DutyItems = new ECB.PC.BLL.ecb_DutyItems();
				string[] array = new string[5];
				array[0] = "ColumnID='";
				array[1] = base.modelAreaUser.ColumnID.ToString();
				array[2] = "' AND ClassId='";
				int num = 3;
				Guid classId = this.ClassId;
				array[num] = classId.ToString();
				array[4] = "' ORDER BY OrderId";
				DataTable value = ecb_DutyItems.GetList(string.Concat(array)).Tables[0];
				this.hidadditems.Value = JsonConvert.SerializeObject(value);
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0001A72C File Offset: 0x0001892C
		public void BindSelect()
		{
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
			bool flag = curTerm != null;
			if (flag)
			{
				DataTable dataSource = new YunEdu.BLL.JC_GradeInfos().GetList(string.Concat(new string[]
				{
					" SchoolColumnId='",
					base.modelAreaUser.ColumnID.ToString(),
					"' AND SchoolYear='",
					curTerm.SchoolYear,
					"' ORDER BY OrderId"
				})).Tables[0];
				this.ddlGrade.DataSource = dataSource;
				this.ddlGrade.DataValueField = "ID";
				this.ddlGrade.DataTextField = "GradeName";
				this.ddlGrade.DataBind();
			}
			DataTable dataTable = new YunEdu.BLL.JC_ClassInfos().GetList(" GradeId='" + this.ddlGrade.SelectedValue + "'", "*", "OrderId").Tables[0];
			this.ddlClass.DataSource = dataTable;
			this.ddlClass.DataValueField = "ID";
			this.ddlClass.DataTextField = "ClassName";
			this.ddlClass.DataBind();
			bool flag2 = dataTable.Rows.Count > 0;
			if (flag2)
			{
				this.ClassId = new Guid(dataTable.Rows[0]["ID"].ToString());
				this.hidstuNum.Value = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new string[]
				{
					"ClassID='",
					this.ddlClass.SelectedValue,
					"' and ID not in (select  StudentId from ecb_Duty where ClassId='",
					this.ddlClass.SelectedValue,
					"' and Status=0)"
				})).Tables[0].Rows.Count.ToString();
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0001A918 File Offset: 0x00018B18
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(this.hidItems.Value);
			if (flag)
			{
				try
				{
					string str = "新增";
					YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
					bool flag2 = curTerm != null;
					if (flag2)
					{
						bool flag3 = !string.IsNullOrEmpty(this.ddlClass.SelectedValue);
						if (flag3)
						{
							new ECB.PC.BLL.ecb_DutyItems().DeleteByClassId(new Guid(this.ddlClass.SelectedValue));
							string[] array = this.hidItems.Value.Substring(0, this.hidItems.Value.Length - 1).Split(new char[]
							{
								'|'
							});
							for (int i = 0; i < array.Length; i++)
							{
								ECB.PC.Model.ecb_DutyItems ecb_DutyItems = new ECB.PC.Model.ecb_DutyItems();
								ecb_DutyItems.ColumnID = new int?(base.modelAreaUser.ColumnID);
								ecb_DutyItems.ColumnPath = base.modelAreaUser.ColumnPath;
								ecb_DutyItems.ClassId = new Guid(this.ddlClass.SelectedValue);
								ecb_DutyItems.id = new Guid(array[i].Split(new char[]
								{
									','
								})[0]);
								ecb_DutyItems.Num = new int?(Convert.ToInt32(array[i].Split(new char[]
								{
									','
								})[1]));
								ecb_DutyItems.ItemName = array[i].Split(new char[]
								{
									','
								})[2].ToString();
								ecb_DutyItems.OrderId = new int?(i);
								new ECB.PC.BLL.ecb_DutyItems().Add(ecb_DutyItems);
							}
							DataTable dataTable = new ECB.PC.BLL.ecb_Event().GetList("Type=1  AND  RecordId=(SELECT TOP 1 Id FROM  dbo.ecb_Record WHERE TermId='" + curTerm.ID.ToString() + "')").Tables[0];
							DataTable dataTable2 = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new string[]
							{
								"ClassID='",
								this.ddlClass.SelectedValue,
								"' and ID not in (select  StudentId from ecb_Duty where ClassId='",
								this.ddlClass.SelectedValue,
								"' and Status=0)"
							})).Tables[0];
							DateTime now = DateTime.Now;
							DateTime dateTime = curTerm.BeginDate;
							bool flag4 = now >= dateTime;
							if (flag4)
							{
								dateTime = now;
							}
							string text = "";
							foreach (object obj in this.cblweek.Items)
							{
								ListItem listItem = (ListItem)obj;
								bool selected = listItem.Selected;
								if (selected)
								{
									text = text + listItem.Value + ",";
								}
							}
							int num = 0;
							bool flag5 = this.ddlzhiri.SelectedValue == "1";
							if (flag5)
							{
								this.bll_Duty.Delete(curTerm.ID, new Guid(this.ddlClass.SelectedValue), 1, "DutyDate>='" + DateTime.Now.ToString("yyyy-MM-dd") + "'");
								DateTime dateTime2 = dateTime;
								while (dateTime2 < curTerm.EndDate.AddDays(1.0))
								{
									int num2 = Convert.ToInt32(dateTime2.DayOfWeek);
									bool flag6 = num2 == 0;
									if (flag6)
									{
										num2 = 7;
									}
									bool flag7 = !text.Contains(num2.ToString());
									if (!flag7)
									{
										bool flag8 = dataTable.Select(string.Concat(new string[]
										{
											"StaDate<='",
											dateTime2.ToString(),
											"' and EndDate>='",
											dateTime2.ToString(),
											"'"
										})).Length != 0;
										if (!flag8)
										{
											for (int j = 0; j < array.Length; j++)
											{
												for (int k = 0; k < Convert.ToInt32(array[j].Split(new char[]
												{
													','
												})[1]); k++)
												{
													this.model_Duty = new ECB.PC.Model.ecb_Duty();
													this.model_Duty.ColumnId = base.modelAreaUser.ColumnID;
													this.model_Duty.ColumnPath = base.modelAreaUser.ColumnPath;
													this.model_Duty.GradeId = new Guid(dataTable2.Rows[num]["GradeID"].ToString());
													this.model_Duty.ClassId = new Guid(dataTable2.Rows[num]["ClassID"].ToString());
													this.model_Duty.StudentId = new Guid(dataTable2.Rows[num]["ID"].ToString());
													this.model_Duty.DutyDate = dateTime2;
													this.model_Duty.ItemId = new Guid(array[j].Split(new char[]
													{
														','
													})[0]);
													this.model_Duty.Status = new int?(1);
													this.model_Duty.TermId = curTerm.ID;
													this.model_Duty.LastEditor = new Guid(base.UserId);
													this.model_Duty.LastEditTime = new DateTime?(now);
													this.model_Duty.Mark = "天";
													bool flag9 = this.bll_Duty.Add(this.model_Duty);
													if (flag9)
													{
														num++;
														bool flag10 = num == dataTable2.Rows.Count;
														if (flag10)
														{
															num = 0;
														}
													}
												}
											}
										}
									}
									dateTime2 = dateTime2.AddDays(1.0);
								}
							}
							else
							{
								this.bll_Duty.Delete(curTerm.ID, new Guid(this.ddlClass.SelectedValue), 1, "DutyDate>='" + DateTime.Now.ToString("yyyy-MM-dd") + "'");
								DateTime t = dateTime;
								while (t < curTerm.EndDate.AddDays(1.0))
								{
									for (int l = 0; l < array.Length; l++)
									{
										for (int m = 0; m < Convert.ToInt32(array[l].Split(new char[]
										{
											','
										})[1]); m++)
										{
											this.model_Duty = new ECB.PC.Model.ecb_Duty();
											this.model_Duty.ColumnId = base.modelAreaUser.ColumnID;
											this.model_Duty.ColumnPath = base.modelAreaUser.ColumnPath;
											this.model_Duty.GradeId = new Guid(dataTable2.Rows[num]["GradeID"].ToString());
											this.model_Duty.ClassId = new Guid(dataTable2.Rows[num]["ClassID"].ToString());
											this.model_Duty.StudentId = new Guid(dataTable2.Rows[num]["ID"].ToString());
											this.model_Duty.ItemId = new Guid(array[l].Split(new char[]
											{
												','
											})[0]);
											this.model_Duty.Status = new int?(1);
											this.model_Duty.TermId = curTerm.ID;
											this.model_Duty.LastEditor = new Guid(base.UserId);
											this.model_Duty.LastEditTime = new DateTime?(now);
											this.model_Duty.Mark = "周";
											for (int n = 0; n < 7; n++)
											{
												int num3 = Convert.ToInt32(t.AddDays((double)n).DayOfWeek);
												bool flag11 = num3 == 0;
												if (flag11)
												{
													num3 = 7;
												}
												bool flag12 = !text.Contains(num3.ToString());
												if (!flag12)
												{
													bool flag13 = dataTable.Select(string.Concat(new string[]
													{
														"StaDate<='",
														t.AddDays((double)n).ToString(),
														"' and EndDate>='",
														t.AddDays((double)n).ToString(),
														"'"
													})).Length != 0;
													if (!flag13)
													{
														this.model_Duty.DutyDate = t.AddDays((double)n);
														this.bll_Duty.Add(this.model_Duty);
													}
												}
											}
											num++;
											bool flag14 = num == dataTable2.Rows.Count;
											if (flag14)
											{
												num = 0;
											}
										}
									}
									t = t.AddDays(7.0);
								}
							}
						}
					}
					MessageBox.ResponseScript(this, "showMessage('true','" + str + "成功！',1)");
				}
				catch (Exception ex)
				{
					MessageBox.ResponseScript(this, "showMessage('false','失败！操作有误,请重试',0)");
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('false','请检查填写项是否全部完成！',0)");
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0001B2DC File Offset: 0x000194DC
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			DataTable dataSource = new YunEdu.BLL.JC_ClassInfos().GetList(" GradeId='" + this.ddlGrade.SelectedValue + "'", "*", "OrderId").Tables[0];
			this.ddlClass.DataSource = dataSource;
			this.ddlClass.DataValueField = "ID";
			this.ddlClass.DataTextField = "ClassName";
			this.ddlClass.DataBind();
			this.hidstuNum.Value = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new string[]
			{
				"ClassID='",
				this.ddlClass.SelectedValue,
				"' and ID not in (select  StudentId from ecb_Duty where ClassId='",
				this.ddlClass.SelectedValue,
				"' and Status=0)"
			})).Tables[0].Rows.Count.ToString();
			DataTable value = new ECB.PC.BLL.ecb_DutyItems().GetList(string.Concat(new string[]
			{
				"ColumnID='",
				base.modelAreaUser.ColumnID.ToString(),
				"' AND ClassId='",
				this.ddlClass.SelectedValue,
				"' ORDER BY OrderId"
			})).Tables[0];
			this.hidadditems.Value = JsonConvert.SerializeObject(value);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0001B440 File Offset: 0x00019640
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.hidstuNum.Value = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new string[]
			{
				"ClassID='",
				this.ddlClass.SelectedValue,
				"' and ID not in (select  StudentId from ecb_Duty where ClassId='",
				this.ddlClass.SelectedValue,
				"' and Status=0)"
			})).Tables[0].Rows.Count.ToString();
			DataTable value = new ECB.PC.BLL.ecb_DutyItems().GetList(string.Concat(new string[]
			{
				"ColumnID='",
				base.modelAreaUser.ColumnID.ToString(),
				"' AND ClassId='",
				this.ddlClass.SelectedValue,
				"' ORDER BY OrderId"
			})).Tables[0];
			this.hidadditems.Value = JsonConvert.SerializeObject(value);
		}

		// Token: 0x04000330 RID: 816
		public DateTime Time = Convert.ToDateTime("1991-1-1");

		// Token: 0x04000331 RID: 817
		public Guid ClassId = Guid.Empty;

		// Token: 0x04000332 RID: 818
		private ECB.PC.Model.ecb_Duty model_Duty = new ECB.PC.Model.ecb_Duty();

		// Token: 0x04000333 RID: 819
		private ECB.PC.BLL.ecb_Duty bll_Duty = new ECB.PC.BLL.ecb_Duty();

		// Token: 0x04000334 RID: 820
		protected HtmlForm form1;

		// Token: 0x04000335 RID: 821
		protected DropDownList ddlGrade;

		// Token: 0x04000336 RID: 822
		protected DropDownList ddlClass;

		// Token: 0x04000337 RID: 823
		protected HiddenField hidstuNum;

		// Token: 0x04000338 RID: 824
		protected DropDownList ddlzhiri;

		// Token: 0x04000339 RID: 825
		protected CheckBoxList cblweek;

		// Token: 0x0400033A RID: 826
		protected CheckBox cbxallweek;

		// Token: 0x0400033B RID: 827
		protected HiddenField hidItems;

		// Token: 0x0400033C RID: 828
		protected HiddenField hidadditems;

		// Token: 0x0400033D RID: 829
		protected Button btnsubmit;

		// Token: 0x0400033E RID: 830
		protected Button btncancel;
	}
}
