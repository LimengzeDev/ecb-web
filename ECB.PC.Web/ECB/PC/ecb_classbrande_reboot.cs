using System;
using System.Data;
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
	// Token: 0x02000008 RID: 8
	public class ecb_classbrande_reboot : AdminCommonJC
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00003D08 File Offset: 0x00001F08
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
				this.modelClassBrande = this.bllClassBrande.GetModel(this.Id);
				bool flag3 = this.modelClassBrande != null;
				if (flag3)
				{
					this.lblSeria.Text = this.modelClassBrande.SeriaNo;
					DataTable dataTable = this.bllReboot.GetList("ClassId='" + this.modelClassBrande.ClassId.ToString() + "' ORDER BY WeekId").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num = Convert.ToInt32(dataRow["WeekId"].ToString());
						string text = "";
						string text2 = "";
						bool flag4 = !string.IsNullOrEmpty(dataRow["BootTime"].ToString());
						if (flag4)
						{
							text = Convert.ToDateTime(dataRow["BootTime"].ToString()).ToString("HH:mm");
						}
						bool flag5 = !string.IsNullOrEmpty(dataRow["OffTime"].ToString());
						if (flag5)
						{
							text2 = Convert.ToDateTime(dataRow["OffTime"].ToString()).ToString("HH:mm");
						}
						bool flag6 = num == 1;
						if (flag6)
						{
							this.txtBootTime1.Text = text;
							this.txtOffTime1.Text = text2;
						}
						bool flag7 = num == 2;
						if (flag7)
						{
							this.txtBootTime2.Text = text;
							this.txtOffTime2.Text = text2;
						}
						bool flag8 = num == 3;
						if (flag8)
						{
							this.txtBootTime3.Text = text;
							this.txtOffTime3.Text = text2;
						}
						bool flag9 = num == 4;
						if (flag9)
						{
							this.txtBootTime4.Text = text;
							this.txtOffTime4.Text = text2;
						}
						bool flag10 = num == 5;
						if (flag10)
						{
							this.txtBootTime5.Text = text;
							this.txtOffTime5.Text = text2;
						}
						bool flag11 = num == 6;
						if (flag11)
						{
							this.txtBootTime6.Text = text;
							this.txtOffTime6.Text = text2;
						}
						bool flag12 = num == 7;
						if (flag12)
						{
							this.txtBootTime7.Text = text;
							this.txtOffTime7.Text = text2;
						}
					}
					YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(this.modelClassBrande.ClassId);
					bool flag13 = model != null;
					if (flag13)
					{
						this.lblClass.Text = model.ClassName;
					}
					this.divAllBrande.Style.Add("display", "none");
					this.divTitle.Style.Add("display", "block");
				}
				else
				{
					this.divAllBrande.Style.Add("display", "block");
					this.divTitle.Style.Add("display", "none");
				}
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000040C8 File Offset: 0x000022C8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.modelClassBrande = this.bllClassBrande.GetModel(this.Id);
			bool flag = this.modelClassBrande != null;
			if (flag)
			{
				this.bllReboot.DeleteClass(this.modelClassBrande.ClassId);
				for (int i = 1; i <= 7; i++)
				{
					bool flag2 = false;
					ECB.PC.Model.ecb_reboot_config ecb_reboot_config = new ECB.PC.Model.ecb_reboot_config();
					ecb_reboot_config.ColumnId = this.modelClassBrande.ColumnId;
					ecb_reboot_config.ColumnPath = this.modelClassBrande.ColumnPath;
					ecb_reboot_config.GradeId = Guid.Empty;
					YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(this.modelClassBrande.ClassId);
					bool flag3 = model != null;
					if (flag3)
					{
						ecb_reboot_config.GradeId = model.GradeId;
					}
					ecb_reboot_config.ClassId = this.modelClassBrande.ClassId;
					ecb_reboot_config.IsEnable = 1;
					ecb_reboot_config.SeriaNo = "";
					ecb_reboot_config.WeekId = i;
					bool flag4 = i == 1;
					if (flag4)
					{
						bool flag5 = this.txtBootTime1.Text.Trim() != "";
						if (flag5)
						{
							ecb_reboot_config.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime1.Text)));
							flag2 = true;
						}
						bool flag6 = this.txtOffTime1.Text.Trim() != "";
						if (flag6)
						{
							ecb_reboot_config.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime1.Text)));
							flag2 = true;
						}
					}
					else
					{
						bool flag7 = i == 2;
						if (flag7)
						{
							bool flag8 = this.txtBootTime2.Text.Trim() != "";
							if (flag8)
							{
								ecb_reboot_config.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime2.Text)));
								flag2 = true;
							}
							bool flag9 = this.txtOffTime2.Text.Trim() != "";
							if (flag9)
							{
								ecb_reboot_config.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime2.Text)));
								flag2 = true;
							}
						}
						else
						{
							bool flag10 = i == 3;
							if (flag10)
							{
								bool flag11 = this.txtBootTime3.Text.Trim() != "";
								if (flag11)
								{
									ecb_reboot_config.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime3.Text)));
									flag2 = true;
								}
								bool flag12 = this.txtOffTime3.Text.Trim() != "";
								if (flag12)
								{
									ecb_reboot_config.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime3.Text)));
									flag2 = true;
								}
							}
							else
							{
								bool flag13 = i == 4;
								if (flag13)
								{
									bool flag14 = this.txtBootTime4.Text.Trim() != "";
									if (flag14)
									{
										ecb_reboot_config.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime4.Text)));
										flag2 = true;
									}
									bool flag15 = this.txtOffTime4.Text.Trim() != "";
									if (flag15)
									{
										ecb_reboot_config.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime4.Text)));
										flag2 = true;
									}
								}
								else
								{
									bool flag16 = i == 5;
									if (flag16)
									{
										bool flag17 = this.txtBootTime5.Text.Trim() != "";
										if (flag17)
										{
											ecb_reboot_config.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime5.Text)));
											flag2 = true;
										}
										bool flag18 = this.txtOffTime5.Text.Trim() != "";
										if (flag18)
										{
											ecb_reboot_config.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime5.Text)));
											flag2 = true;
										}
									}
									else
									{
										bool flag19 = i == 6;
										if (flag19)
										{
											bool flag20 = this.txtBootTime6.Text.Trim() != "";
											if (flag20)
											{
												ecb_reboot_config.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime6.Text)));
												flag2 = true;
											}
											bool flag21 = this.txtOffTime6.Text.Trim() != "";
											if (flag21)
											{
												ecb_reboot_config.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime6.Text)));
												flag2 = true;
											}
										}
										else
										{
											bool flag22 = i == 7;
											if (flag22)
											{
												bool flag23 = this.txtBootTime7.Text.Trim() != "";
												if (flag23)
												{
													ecb_reboot_config.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime7.Text)));
													flag2 = true;
												}
												bool flag24 = this.txtOffTime7.Text.Trim() != "";
												if (flag24)
												{
													ecb_reboot_config.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime7.Text)));
													flag2 = true;
												}
											}
										}
									}
								}
							}
						}
					}
					bool flag25 = flag2;
					if (flag25)
					{
						bool flag26 = this.bllReboot.Add(ecb_reboot_config);
						if (flag26)
						{
							MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
						}
					}
				}
			}
			else
			{
				try
				{
					DataTable dataTable = new DataTable();
					bool flag27 = this.rblListRole_school.SelectedValue == "0";
					if (flag27)
					{
						dataTable = this.bllReboot.GetList("a.*,ISNULL(b.GradeId,'" + Guid.Empty.ToString() + "') GradeId", "dbo.ecb_classbrands a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID", " a.ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'").Tables[0];
					}
					else
					{
						bool flag28 = this.rblListRole_school.SelectedValue == "2";
						if (flag28)
						{
							bool flag29 = this.hidUser.Value != "0";
							if (flag29)
							{
								string text = this.hidUser.Value.Replace(",", "','");
								dataTable = this.bllReboot.GetList("a.*,ISNULL(b.GradeId,'" + Guid.Empty.ToString() + "') GradeId", "dbo.ecb_classbrands a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID", string.Concat(new string[]
								{
									" a.ColumnId='",
									base.modelAreaUser.ColumnID.ToString(),
									"' AND ClassId IN ('",
									text,
									"') AND b.Id IS NOT NULL"
								})).Tables[0];
							}
							else
							{
								dataTable = this.bllReboot.GetList("a.*,ISNULL(b.GradeId,'" + Guid.Empty.ToString() + "') GradeId", "dbo.ecb_classbrands a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID", " a.ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "' AND b.Id IS NOT NULL").Tables[0];
							}
						}
						else
						{
							bool flag30 = this.rblListRole_school.SelectedValue == "3";
							if (flag30)
							{
								bool flag31 = this.hidUser.Value != "0";
								if (flag31)
								{
									string text2 = this.hidUser.Value.Replace(",", "','");
									dataTable = this.bllReboot.GetList("a.*,'" + Guid.Empty.ToString() + "' GradeId", "dbo.ecb_classbrands a LEFT JOIN dbo.ecb_FunctionRoom b ON a.ClassId=b.ID", string.Concat(new string[]
									{
										" a.ColumnId='",
										base.modelAreaUser.ColumnID.ToString(),
										"' AND ClassId IN ('",
										text2,
										"') AND b.Id IS NOT NULL"
									})).Tables[0];
								}
								else
								{
									dataTable = this.bllReboot.GetList("a.*,'" + Guid.Empty.ToString() + "' GradeId", "dbo.ecb_classbrands a LEFT JOIN dbo.ecb_FunctionRoom b ON a.ClassId=b.ID", " a.ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "' AND b.Id IS NOT NULL").Tables[0];
								}
							}
							else
							{
								bool flag32 = this.rblListRole_school.SelectedValue == "4";
								if (flag32)
								{
									bool flag33 = this.hidUser.Value != "0";
									if (flag33)
									{
										string text3 = this.hidUser.Value.Replace(",", "','");
										dataTable = this.bllReboot.GetList("a.*,'" + Guid.Empty.ToString() + "' GradeId", "dbo.ecb_classbrands a LEFT JOIN dbo.ecb_loupai_info b ON a.ClassId=b.ID", string.Concat(new string[]
										{
											" a.ColumnId='",
											base.modelAreaUser.ColumnID.ToString(),
											"' AND ClassId IN ('",
											text3,
											"') AND b.Id IS NOT NULL"
										})).Tables[0];
									}
									else
									{
										dataTable = this.bllReboot.GetList("a.*,'" + Guid.Empty.ToString() + "' GradeId", "dbo.ecb_classbrands a LEFT JOIN dbo.ecb_loupai_info b ON a.ClassId=b.ID", " a.ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "' AND b.Id IS NOT NULL").Tables[0];
									}
								}
							}
						}
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.bllReboot.DeleteClass(new Guid(dataRow["ClassId"].ToString()));
						for (int j = 1; j <= 7; j++)
						{
							bool flag34 = false;
							ECB.PC.Model.ecb_reboot_config ecb_reboot_config2 = new ECB.PC.Model.ecb_reboot_config();
							ecb_reboot_config2.ColumnId = new int?(base.modelAreaUser.ColumnID);
							ecb_reboot_config2.ColumnPath = base.modelAreaUser.ColumnPath;
							ecb_reboot_config2.GradeId = new Guid(dataRow["GradeId"].ToString());
							ecb_reboot_config2.ClassId = new Guid(dataRow["ClassId"].ToString());
							ecb_reboot_config2.IsEnable = 1;
							ecb_reboot_config2.SeriaNo = dataRow["SeriaNo"].ToString();
							ecb_reboot_config2.WeekId = j;
							bool flag35 = j == 1;
							if (flag35)
							{
								bool flag36 = this.txtBootTime1.Text.Trim() != "";
								if (flag36)
								{
									ecb_reboot_config2.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime1.Text)));
									flag34 = true;
								}
								bool flag37 = this.txtOffTime1.Text.Trim() != "";
								if (flag37)
								{
									ecb_reboot_config2.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime1.Text)));
									flag34 = true;
								}
							}
							else
							{
								bool flag38 = j == 2;
								if (flag38)
								{
									bool flag39 = this.txtBootTime2.Text.Trim() != "";
									if (flag39)
									{
										ecb_reboot_config2.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime2.Text)));
										flag34 = true;
									}
									bool flag40 = this.txtOffTime2.Text.Trim() != "";
									if (flag40)
									{
										ecb_reboot_config2.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime2.Text)));
										flag34 = true;
									}
								}
								else
								{
									bool flag41 = j == 3;
									if (flag41)
									{
										bool flag42 = this.txtBootTime3.Text.Trim() != "";
										if (flag42)
										{
											ecb_reboot_config2.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime3.Text)));
											flag34 = true;
										}
										bool flag43 = this.txtOffTime3.Text.Trim() != "";
										if (flag43)
										{
											ecb_reboot_config2.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime3.Text)));
											flag34 = true;
										}
									}
									else
									{
										bool flag44 = j == 4;
										if (flag44)
										{
											bool flag45 = this.txtBootTime4.Text.Trim() != "";
											if (flag45)
											{
												ecb_reboot_config2.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime4.Text)));
												flag34 = true;
											}
											bool flag46 = this.txtOffTime4.Text.Trim() != "";
											if (flag46)
											{
												ecb_reboot_config2.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime4.Text)));
												flag34 = true;
											}
										}
										else
										{
											bool flag47 = j == 5;
											if (flag47)
											{
												bool flag48 = this.txtBootTime5.Text.Trim() != "";
												if (flag48)
												{
													ecb_reboot_config2.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime5.Text)));
													flag34 = true;
												}
												bool flag49 = this.txtOffTime5.Text.Trim() != "";
												if (flag49)
												{
													ecb_reboot_config2.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime5.Text)));
													flag34 = true;
												}
											}
											else
											{
												bool flag50 = j == 6;
												if (flag50)
												{
													bool flag51 = this.txtBootTime6.Text.Trim() != "";
													if (flag51)
													{
														ecb_reboot_config2.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime6.Text)));
														flag34 = true;
													}
													bool flag52 = this.txtOffTime6.Text.Trim() != "";
													if (flag52)
													{
														ecb_reboot_config2.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime6.Text)));
														flag34 = true;
													}
												}
												else
												{
													bool flag53 = j == 7;
													if (flag53)
													{
														bool flag54 = this.txtBootTime7.Text.Trim() != "";
														if (flag54)
														{
															ecb_reboot_config2.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtBootTime7.Text)));
															flag34 = true;
														}
														bool flag55 = this.txtOffTime7.Text.Trim() != "";
														if (flag55)
														{
															ecb_reboot_config2.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + this.txtOffTime7.Text)));
															flag34 = true;
														}
													}
												}
											}
										}
									}
								}
							}
							bool flag56 = flag34;
							if (flag56)
							{
								this.bllReboot.Add(ecb_reboot_config2);
							}
						}
					}
					MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
				}
				catch (Exception)
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
				}
			}
		}

		// Token: 0x04000049 RID: 73
		private ECB.PC.BLL.ecb_ClassBrands bllClassBrande = new ECB.PC.BLL.ecb_ClassBrands();

		// Token: 0x0400004A RID: 74
		private ECB.PC.Model.ecb_ClassBrands modelClassBrande = new ECB.PC.Model.ecb_ClassBrands();

		// Token: 0x0400004B RID: 75
		private ECB.PC.BLL.ecb_reboot_config bllReboot = new ECB.PC.BLL.ecb_reboot_config();

		// Token: 0x0400004C RID: 76
		public Guid Id = Guid.Empty;

		// Token: 0x0400004D RID: 77
		protected HtmlForm form1;

		// Token: 0x0400004E RID: 78
		protected HtmlGenericControl divTitle;

		// Token: 0x0400004F RID: 79
		protected Label lblSeria;

		// Token: 0x04000050 RID: 80
		protected Label lblClass;

		// Token: 0x04000051 RID: 81
		protected HtmlGenericControl divAllBrande;

		// Token: 0x04000052 RID: 82
		protected RadioButtonList rblListRole_school;

		// Token: 0x04000053 RID: 83
		protected TextBox txtUser;

		// Token: 0x04000054 RID: 84
		protected HiddenField hidUser;

		// Token: 0x04000055 RID: 85
		protected HiddenField hidModel;

		// Token: 0x04000056 RID: 86
		protected HiddenField hidselectType;

		// Token: 0x04000057 RID: 87
		protected TextBox txtBootTime1;

		// Token: 0x04000058 RID: 88
		protected TextBox txtOffTime1;

		// Token: 0x04000059 RID: 89
		protected TextBox txtBootTime2;

		// Token: 0x0400005A RID: 90
		protected TextBox txtOffTime2;

		// Token: 0x0400005B RID: 91
		protected TextBox txtBootTime3;

		// Token: 0x0400005C RID: 92
		protected TextBox txtOffTime3;

		// Token: 0x0400005D RID: 93
		protected TextBox txtBootTime4;

		// Token: 0x0400005E RID: 94
		protected TextBox txtOffTime4;

		// Token: 0x0400005F RID: 95
		protected TextBox txtBootTime5;

		// Token: 0x04000060 RID: 96
		protected TextBox txtOffTime5;

		// Token: 0x04000061 RID: 97
		protected TextBox txtBootTime6;

		// Token: 0x04000062 RID: 98
		protected TextBox txtOffTime6;

		// Token: 0x04000063 RID: 99
		protected TextBox txtBootTime7;

		// Token: 0x04000064 RID: 100
		protected TextBox txtOffTime7;

		// Token: 0x04000065 RID: 101
		protected Button btnSubmit;
	}
}
