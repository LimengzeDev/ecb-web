using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.Admin.pkc_manage
{
	// Token: 0x020000B9 RID: 185
	public class pkc_setting : Page
	{
		// Token: 0x0600051A RID: 1306 RVA: 0x00073AB4 File Offset: 0x00071CB4
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				this.id = base.Request.QueryString["id"].ToString();
			}
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00073B00 File Offset: 0x00071D00
		protected void btnInput_Click(object sender, EventArgs e)
		{
			bool flag = this.id != null;
			if (flag)
			{
				int count = GetRecordByPageOrder.GetCount("PKC_Rooms", "TestId='" + this.id + "'and (RoomNum=0 or RoomNum is NULL)", null);
				bool flag2 = count == 0;
				if (flag2)
				{
					int count2 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "'", null);
					int num = 0;
					foreach (object obj in GetRecordByPageOrder.GetListByVW("PKC_Rooms", 0, "RoomLayout", "TestId='" + this.id + "'and IsEnabled = 1", "RoomNum asc", null).Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						try
						{
							string text = dataRow["RoomLayout"].ToString();
							string[] array = text.Split(new char[]
							{
								'|'
							});
							int[] array2 = new int[array.Length];
							for (int i = 0; i < array.Length; i++)
							{
								array2[i] = Convert.ToInt32(array[i]);
							}
							for (int j = 0; j < array2.Length; j++)
							{
								num += array2[j];
							}
						}
						catch (Exception)
						{
						}
					}
					bool flag3 = count2 <= num;
					if (flag3)
					{
						bool @checked = this.option1.Checked;
						if (@checked)
						{
							this.PaiKaoChang(false);
						}
						else
						{
							bool checked2 = this.option2.Checked;
							if (checked2)
							{
								this.PaiKaoChang(true);
							}
							else
							{
								bool checked3 = this.option3.Checked;
								if (checked3)
								{
									this.modeltests = this.blltests.GetModel(new Guid(this.id));
									bool flag4 = this.modeltests != null;
									if (flag4)
									{
										DataTable dataTable = new YunEdu.BLL.PKC_Rooms().GetList(string.Concat(new string[]
										{
											"TestId='",
											this.id,
											"' and ClassId IN (SELECT ID FROM dbo.JC_ClassInfos WHERE GradeId='",
											this.modeltests.GradeId.ToString(),
											"')"
										})).Tables[0];
										bool flag5 = new YunEdu.BLL.JC_ClassInfos().GetRecordCount("GradeId='" + this.modeltests.GradeId.ToString() + "'") <= dataTable.Rows.Count;
										if (!flag5)
										{
											MessageBox.Show(this, "请先安排考试班级的考场！");
											return;
										}
										DateTime now = DateTime.Now;
										int num2 = 1;
										int num3 = 1;
										string a = "";
										DataTable dataTable2 = this.blltestusers.GetList(0, "TestId='" + this.id + "'", "MyClassId").Tables[0];
										foreach (object obj2 in dataTable2.Rows)
										{
											DataRow dataRow2 = (DataRow)obj2;
											DataRow[] array3 = dataTable.Select("ClassId='" + dataRow2["MyClassId"].ToString() + "'");
											bool flag6 = array3.Length != 0;
											if (!flag6)
											{
												MessageBox.Show(this, "请先安排考试班级的考场！");
												return;
											}
											this.modeltestusers = this.blltestusers.GetModel(new Guid(dataRow2["TestUserId"].ToString()));
											this.modeltestusers.SeatNumber = new int?(num2);
											this.modeltestusers.RoomId = new Guid(array3[0]["RoomId"].ToString());
											this.modeltestusers.CreateTime = new DateTime?(now);
											this.modeltestusers.TicketNumber = DateTime.Parse(this.modeltests.TestStartDate.ToString()).ToString("yyyyMMdd") + num3.ToString();
											this.blltestusers.Update(this.modeltestusers);
											num2++;
											num3++;
											bool flag7 = a != dataRow2["MyClassId"].ToString();
											if (flag7)
											{
												num2 = 1;
											}
											a = dataRow2["MyClassId"].ToString();
											bool flag8 = GetRecordByPageOrder.GetCount("PKC_TestUsers", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and RoomId='",
												new Guid(array3[0]["RoomId"].ToString()).ToString(),
												"'"
											}), null) != 0;
											if (flag8)
											{
												this.modelrooms = this.bllrooms.GetModel(new Guid(array3[0]["RoomId"].ToString()));
												this.modelrooms.IsUsing = true;
												this.bllrooms.Update(this.modelrooms);
											}
										}
									}
								}
							}
						}
						int count3 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "'", null);
						int count4 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and isnull(TicketNumber,'')<>'' ", null);
						int num4 = count3 - count4;
						bool flag9 = num4 > 0;
						if (flag9)
						{
							MessageBox.Show(this, string.Concat(new string[]
							{
								"考场编排完成！总的学生数",
								count3.ToString(),
								"人，已排完的学生数",
								count4.ToString(),
								"人，还有",
								num4.ToString(),
								"考生未安排考场，建议全部删除考生，然后导入考生，适当增加考场或考场的布局容量重新排一次考场"
							}));
						}
						else
						{
							MessageBox.Show(this, "考场编排完成！");
						}
						this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>Reload();</script>");
					}
					else
					{
						MessageBox.Show(this, "考场座位总数小于考试人数，缺少" + (count2 - num).ToString() + "个座位！");
					}
				}
				else
				{
					MessageBox.Show(this, "存在考场未设置考场号或设置考场号为0，请进入“考场管理”为每个考场设置唯一考场号！");
				}
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x000741CC File Offset: 0x000723CC
		private void PaiKaoChang(bool IsRand)
		{
			bool flag = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and isnull(TicketNumber,'')<>'' ", null) != 0;
			if (!flag)
			{
				this.modeltests = this.blltests.GetModel(new Guid(this.id));
				string testTitle = this.modeltests.TestTitle;
				string text = this.modeltests.GradeId.ToString();
				DateTime now = DateTime.Now;
				bool flag2 = false;
				int count = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and SeatNumber is null and PropertyCode=" + 1.ToString(), null);
				int count2 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and SeatNumber is null and PropertyCode=" + 2.ToString(), null);
				DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_Rooms", 0, "RoomId,RoomType,RoomLayout", "TestId='" + this.id + "' and IsEnabled = 1", "RoomNum", null);
				foreach (object obj in listByVW.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					bool flag3 = flag2;
					if (flag3)
					{
						break;
					}
					string text2 = dataRow["RoomLayout"].ToString();
					string a = "s";
					bool flag4 = (int)dataRow["RoomType"] == 1;
					if (flag4)
					{
						a = "s";
					}
					bool flag5 = (int)dataRow["RoomType"] == 2;
					if (flag5)
					{
						a = "c";
					}
					string[] array = text2.Split(new char[]
					{
						'|'
					});
					int[] array2 = new int[array.Length];
					int num = 0;
					for (int i = 0; i < array.Length; i++)
					{
						array2[i] = Convert.ToInt32(array[i]);
					}
					for (int j = 0; j < array.Length; j++)
					{
						bool flag6 = num < array2[j];
						if (flag6)
						{
							num = array2[j];
						}
					}
					string text3 = dataRow["RoomId"].ToString();
					bool flag7 = !IsRand;
					if (flag7)
					{
						bool flag8 = count != 0 && count2 != 0;
						if (flag8)
						{
							bool flag9 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and SeatNumber is null and PropertyCode=" + 2.ToString(), null) != 0;
							if (flag9)
							{
								int artOrMath = 2;
								bool flag10 = a == "s";
								if (flag10)
								{
									flag2 = this.PKCMathOrArtS(array.Length, num, text3, now, flag2, artOrMath);
								}
								else
								{
									flag2 = this.PKCMathOrArtC(array.Length, num, array2, text3, now, flag2, artOrMath);
								}
							}
							else
							{
								int artOrMath = 1;
								bool flag11 = a == "s";
								if (flag11)
								{
									flag2 = this.PKCMathOrArtS(array.Length, num, text3, now, flag2, artOrMath);
								}
								else
								{
									flag2 = this.PKCMathOrArtC(array.Length, num, array2, text3, now, flag2, artOrMath);
								}
							}
						}
						else
						{
							bool flag12 = a == "s";
							if (flag12)
							{
								flag2 = this.PaiKaoChangS(array.Length, num, text3, now, flag2);
							}
							else
							{
								flag2 = this.PaiKaoChangC(array.Length, num, array2, text3, now, flag2);
							}
						}
					}
					else
					{
						bool flag13 = count != 0 && count2 != 0;
						if (flag13)
						{
							bool flag14 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and SeatNumber is null and PropertyCode=" + 2.ToString(), null) != 0;
							if (flag14)
							{
								int artOrMath = 2;
								bool flag15 = a == "s";
								if (flag15)
								{
									flag2 = this.PKCMathOrArtRandS(array.Length, num, text3, now, flag2, artOrMath);
								}
								else
								{
									flag2 = this.PKCMathOrArtRandC(array.Length, num, array2, text3, now, flag2, artOrMath);
								}
							}
							else
							{
								int artOrMath = 1;
								bool flag16 = a == "s";
								if (flag16)
								{
									flag2 = this.PKCMathOrArtRandS(array.Length, num, text3, now, flag2, artOrMath);
								}
								else
								{
									flag2 = this.PKCMathOrArtRandC(array.Length, num, array2, text3, now, flag2, artOrMath);
								}
							}
						}
						else
						{
							bool flag17 = a == "s";
							if (flag17)
							{
								flag2 = this.PKCRandS(array.Length, num, text3, now, flag2);
							}
							else
							{
								flag2 = this.PKCRandC(array.Length, num, array2, text3, now, flag2);
							}
						}
					}
					bool flag18 = GetRecordByPageOrder.GetCount("PKC_TestUsers", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"' and RoomId='",
						text3,
						"'"
					}), null) != 0;
					if (flag18)
					{
						this.modelrooms = this.bllrooms.GetModel(new Guid(text3));
						this.modelrooms.IsUsing = true;
						this.bllrooms.Update(this.modelrooms);
					}
				}
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x000746F0 File Offset: 0x000728F0
		public bool PaiKaoChangC(int MaxColum, int MaxRow, int[] a, string roomid, DateTime createTime, bool IsOver)
		{
			int num = 1;
			bool flag = false;
			string text = "'" + default(Guid).ToString() + "'";
			string[,] array = new string[MaxRow * MaxColum, 3];
			for (int i = 0; i < MaxColum; i++)
			{
				bool flag2 = flag;
				if (flag2)
				{
					break;
				}
				bool flag3 = i == 0;
				if (flag3)
				{
					DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"' and UserId not in(",
						text,
						") and SeatNumber is null"
					}), "AbilityValue desc", null);
					bool flag4 = listByVW != null && listByVW.Tables.Count != 0 && listByVW.Tables[0].Rows.Count != 0;
					if (!flag4)
					{
						bool result;
						IsOver = (result = true);
						return result;
					}
					array[0, 0] = listByVW.Tables[0].Rows[0]["MyClassId"].ToString();
					array[0, 1] = listByVW.Tables[0].Rows[0]["UserId"].ToString();
					array[0, 2] = num.ToString();
					num++;
					text = text + ",'" + array[0, 1] + "'";
					for (int j = 1; j < MaxRow; j++)
					{
						bool flag5 = j < a[i];
						if (flag5)
						{
							DataSet listByVW2 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId<>'",
								array[j - 1, 0],
								"' and UserId not in(",
								text,
								") and SeatNumber is null"
							}), "AbilityValue desc", null);
							bool flag6 = listByVW2 != null && listByVW2.Tables.Count != 0 && listByVW2.Tables[0].Rows.Count != 0;
							if (flag6)
							{
								array[j, 0] = listByVW2.Tables[0].Rows[0]["MyClassId"].ToString();
								array[j, 1] = listByVW2.Tables[0].Rows[0]["UserId"].ToString();
								array[j, 2] = num.ToString();
								text = text + ",'" + array[j, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW3 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and SeatNumber is null"
								}), "AbilityValue desc", null);
								bool flag7 = listByVW3 != null && listByVW3.Tables.Count != 0 && listByVW3.Tables[0].Rows.Count != 0;
								if (!flag7)
								{
									flag = true;
									IsOver = true;
									break;
								}
								array[j, 0] = listByVW3.Tables[0].Rows[0]["MyClassId"].ToString();
								array[j, 1] = listByVW3.Tables[0].Rows[0]["UserId"].ToString();
								array[j, 2] = num.ToString();
								text = text + ",'" + array[j, 1] + "'";
								num++;
							}
						}
						else
						{
							array[j, 0] = (0.ToString() ?? "");
							array[j, 1] = (0.ToString() ?? "");
							array[j, 2] = (0.ToString() ?? "");
						}
					}
				}
				else
				{
					bool flag8 = i % 2 != 0;
					if (flag8)
					{
						int k = i * MaxRow;
						int num2 = 1;
						while (k < (i + 1) * MaxRow)
						{
							bool flag9 = k - i * MaxRow >= MaxRow - a[i];
							if (flag9)
							{
								bool flag10 = array[k - 1, 0] == "0" && array[k - num2, 0] == "0";
								DataSet listByVW4;
								if (flag10)
								{
									listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null"
									}), "AbilityValue desc", null);
								}
								else
								{
									bool flag11 = array[k - 1, 0] == "0";
									if (flag11)
									{
										listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
										{
											"TestId='",
											this.id,
											"' and MyClassId <>'",
											array[k - num2, 0],
											"' and UserId not in(",
											text,
											") and SeatNumber is null"
										}), "AbilityValue desc", null);
									}
									else
									{
										bool flag12 = array[k - num2, 0] == "0";
										if (flag12)
										{
											listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId <>'",
												array[k - 1, 0],
												"' and UserId not in(",
												text,
												") and SeatNumber is null"
											}), "AbilityValue desc", null);
										}
										else
										{
											listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId not in('",
												array[k - 1, 0],
												"','",
												array[k - num2, 0],
												"') and UserId not in(",
												text,
												") and SeatNumber is null"
											}), "AbilityValue desc", null);
										}
									}
								}
								bool flag13 = listByVW4 != null && listByVW4.Tables.Count != 0 && listByVW4.Tables[0].Rows.Count != 0;
								if (flag13)
								{
									array[k, 0] = listByVW4.Tables[0].Rows[0]["MyClassId"].ToString();
									array[k, 1] = listByVW4.Tables[0].Rows[0]["UserId"].ToString();
									array[k, 2] = num.ToString();
									num++;
									text = text + ",'" + array[k, 1] + "'";
								}
								else
								{
									DataSet listByVW5 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null"
									}), "AbilityValue desc", null);
									bool flag14 = listByVW5 != null && listByVW5.Tables.Count != 0 && listByVW5.Tables[0].Rows.Count != 0;
									if (!flag14)
									{
										flag = true;
										IsOver = true;
										break;
									}
									array[k, 0] = listByVW5.Tables[0].Rows[0]["MyClassId"].ToString();
									array[k, 1] = listByVW5.Tables[0].Rows[0]["UserId"].ToString();
									array[k, 2] = num.ToString();
									text = text + ",'" + array[k, 1] + "'";
									num++;
								}
							}
							else
							{
								array[k, 0] = (0.ToString() ?? "");
								array[k, 1] = (0.ToString() ?? "");
								array[k, 2] = (0.ToString() ?? "");
							}
							k++;
							num2 += 2;
						}
					}
					else
					{
						int l = i * MaxRow;
						int num3 = 1;
						while (l < (i + 1) * MaxRow)
						{
							bool flag15 = l - i * MaxRow < a[i];
							if (flag15)
							{
								bool flag16 = array[l - 1, 0] == "0" && array[l - num3, 0] == "0";
								DataSet listByVW6;
								if (flag16)
								{
									listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null"
									}), "AbilityValue desc", null);
								}
								else
								{
									bool flag17 = array[l - 1, 0] == "0";
									if (flag17)
									{
										listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
										{
											"TestId='",
											this.id,
											"' and MyClassId <>'",
											array[l - num3, 0],
											"' and UserId not in(",
											text,
											") and SeatNumber is null"
										}), "AbilityValue desc", null);
									}
									else
									{
										bool flag18 = array[l - num3, 0] == "0";
										if (flag18)
										{
											listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId <>'",
												array[l - 1, 0],
												"' and UserId not in(",
												text,
												") and SeatNumber is null"
											}), "AbilityValue desc", null);
										}
										else
										{
											listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId not in('",
												array[l - 1, 0],
												"','",
												array[l - num3, 0],
												"') and UserId not in(",
												text,
												") and SeatNumber is null"
											}), "AbilityValue desc", null);
										}
									}
								}
								bool flag19 = listByVW6.Tables[0].Rows.Count != 0;
								if (flag19)
								{
									array[l, 0] = listByVW6.Tables[0].Rows[0]["MyClassId"].ToString();
									array[l, 1] = listByVW6.Tables[0].Rows[0]["UserId"].ToString();
									array[l, 2] = num.ToString();
									text = text + ",'" + array[l, 1] + "'";
									num++;
								}
								else
								{
									DataSet listByVW7 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null"
									}), "AbilityValue desc", null);
									bool flag20 = listByVW7.Tables[0].Rows.Count != 0;
									if (!flag20)
									{
										flag = true;
										IsOver = true;
										break;
									}
									array[l, 0] = listByVW7.Tables[0].Rows[0]["MyClassId"].ToString();
									array[l, 1] = listByVW7.Tables[0].Rows[0]["UserId"].ToString();
									array[l, 2] = num.ToString();
									text = text + ",'" + array[l, 1] + "'";
									num++;
								}
							}
							else
							{
								array[l, 0] = (0.ToString() ?? "");
								array[l, 1] = (0.ToString() ?? "");
								array[l, 2] = (0.ToString() ?? "");
							}
							l++;
							num3 += 2;
						}
					}
				}
			}
			for (int m = 0; m < MaxColum * MaxRow; m++)
			{
				bool flag21 = array[m, 0] != null;
				if (!flag21)
				{
					bool result;
					IsOver = (result = true);
					return result;
				}
				bool flag22 = array[m, 1].ToString() != "0";
				if (flag22)
				{
					string g = GetRecordByPageOrder.GetModelField("PKC_TestUsers", "TestUserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"'and UserId='",
						array[m, 1],
						"'"
					})).ToString();
					bool flag23 = this.ticketNum > 10000;
					string str;
					if (flag23)
					{
						str = this.ticketNum.ToString();
					}
					else
					{
						str = this.ticketNum.ToString().PadLeft(5, '0');
					}
					this.modeltestusers = this.blltestusers.GetModel(new Guid(g));
					this.modeltestusers.SeatNumber = new int?(int.Parse(array[m, 2]));
					this.modeltestusers.RoomId = new Guid(roomid);
					this.modeltestusers.CreateTime = new DateTime?(createTime);
					this.modeltestusers.TicketNumber = DateTime.Parse(this.modeltests.TestStartDate.ToString()).ToString("yyyyMMdd") + str;
					this.ticketNum++;
					this.blltestusers.Update(this.modeltestusers);
				}
			}
			return IsOver;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x000755FC File Offset: 0x000737FC
		public bool PaiKaoChangS(int MaxColum, int MaxRow, string roomid, DateTime createTime, bool IsOver)
		{
			int num = 1;
			bool flag = false;
			string text = "'" + default(Guid).ToString() + "'";
			string[,] array = new string[MaxRow * MaxColum, 3];
			for (int i = 0; i < MaxRow; i++)
			{
				bool flag2 = flag;
				if (flag2)
				{
					break;
				}
				bool flag3 = i == 0;
				if (flag3)
				{
					DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"' and UserId not in(",
						text,
						") and SeatNumber is null"
					}), "AbilityValue desc", null);
					bool flag4 = listByVW != null && listByVW.Tables.Count != 0 && listByVW.Tables[0].Rows.Count != 0;
					if (!flag4)
					{
						bool result;
						IsOver = (result = true);
						return result;
					}
					array[0, 0] = listByVW.Tables[0].Rows[0]["MyClassId"].ToString();
					array[0, 1] = listByVW.Tables[0].Rows[0]["UserId"].ToString();
					array[0, 2] = (num.ToString() ?? "");
					text = text + ",'" + array[0, 1] + "'";
					num++;
					for (int j = 1; j < MaxColum; j++)
					{
						DataSet listByVW2 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
						{
							"TestId='",
							this.id,
							"' and MyClassId<>'",
							array[j - 1, 0],
							"' and UserId not in(",
							text,
							")  and SeatNumber is null"
						}), "AbilityValue desc", null);
						bool flag5 = listByVW2 != null && listByVW2.Tables.Count != 0 && listByVW2.Tables[0].Rows.Count != 0;
						if (flag5)
						{
							array[j, 0] = listByVW2.Tables[0].Rows[0]["MyClassId"].ToString();
							array[j, 1] = listByVW2.Tables[0].Rows[0]["UserId"].ToString();
							array[j, 2] = (num.ToString() ?? "");
							text = text + ",'" + array[j, 1] + "'";
							num++;
						}
						else
						{
							DataSet listByVW3 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and UserId not in(",
								text,
								") and SeatNumber is null"
							}), "AbilityValue desc", null);
							bool flag6 = listByVW3 != null && listByVW3.Tables.Count != 0 && listByVW3.Tables[0].Rows.Count != 0;
							if (!flag6)
							{
								flag = true;
								IsOver = true;
								break;
							}
							array[j, 0] = listByVW3.Tables[0].Rows[0]["MyClassId"].ToString();
							array[j, 1] = listByVW3.Tables[0].Rows[0]["UserId"].ToString();
							array[j, 2] = num.ToString();
							text = text + ",'" + array[j, 1] + "'";
							num++;
						}
					}
				}
				else
				{
					bool flag7 = i % 2 != 0;
					if (flag7)
					{
						int k = i * MaxColum;
						int num2 = 1;
						while (k < (i + 1) * MaxColum)
						{
							DataSet listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId not in('",
								array[k - 1, 0],
								"','",
								array[k - num2, 0],
								"') and UserId not in(",
								text,
								") and SeatNumber is null"
							}), "AbilityValue desc", null);
							bool flag8 = listByVW4 != null && listByVW4.Tables.Count != 0 && listByVW4.Tables[0].Rows.Count != 0;
							if (flag8)
							{
								array[k, 0] = listByVW4.Tables[0].Rows[0]["MyClassId"].ToString();
								array[k, 1] = listByVW4.Tables[0].Rows[0]["UserId"].ToString();
								array[k, 2] = (num.ToString() ?? "");
								text = text + ",'" + array[k, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW5 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and SeatNumber is null"
								}), "AbilityValue desc", null);
								bool flag9 = listByVW5 != null && listByVW5.Tables.Count != 0 && listByVW5.Tables[0].Rows.Count != 0;
								if (!flag9)
								{
									flag = true;
									IsOver = true;
									break;
								}
								array[k, 0] = listByVW5.Tables[0].Rows[0]["MyClassId"].ToString();
								array[k, 1] = listByVW5.Tables[0].Rows[0]["UserId"].ToString();
								array[k, 2] = num.ToString();
								text = text + ",'" + array[k, 1] + "'";
								num++;
							}
							num2 += 2;
							k++;
						}
					}
					else
					{
						int l = i * MaxColum;
						int num3 = 1;
						while (l < (i + 1) * MaxColum)
						{
							DataSet listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId not in('",
								array[l - 1, 0],
								"','",
								array[l - num3, 0],
								"') and UserId not in(",
								text,
								") and SeatNumber is null"
							}), "AbilityValue desc", null);
							bool flag10 = listByVW6.Tables[0].Rows.Count != 0;
							if (flag10)
							{
								array[l, 0] = listByVW6.Tables[0].Rows[0]["MyClassId"].ToString();
								array[l, 1] = listByVW6.Tables[0].Rows[0]["UserId"].ToString();
								array[l, 2] = (num.ToString() ?? "");
								text = text + ",'" + array[l, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW7 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and SeatNumber is null"
								}), "AbilityValue desc", null);
								bool flag11 = listByVW7.Tables[0].Rows.Count != 0;
								if (!flag11)
								{
									flag = true;
									IsOver = true;
									break;
								}
								array[l, 0] = listByVW7.Tables[0].Rows[0]["MyClassId"].ToString();
								array[l, 1] = listByVW7.Tables[0].Rows[0]["UserId"].ToString();
								array[l, 2] = num.ToString();
								text = text + ",'" + array[l, 1] + "'";
								num++;
							}
							num3 += 2;
							l++;
						}
					}
				}
			}
			for (int m = 0; m < MaxColum * MaxRow; m++)
			{
				bool flag12 = array[m, 0] != null;
				if (!flag12)
				{
					bool result;
					IsOver = (result = true);
					return result;
				}
				bool flag13 = array[m, 1].ToString() != "0";
				if (flag13)
				{
					string g = GetRecordByPageOrder.GetModelField("PKC_TestUsers", "TestUserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"'and UserId='",
						array[m, 1],
						"'"
					})).ToString();
					bool flag14 = this.ticketNum > 10000;
					string str;
					if (flag14)
					{
						str = this.ticketNum.ToString();
					}
					else
					{
						str = this.ticketNum.ToString().PadLeft(5, '0');
					}
					this.modeltestusers = this.blltestusers.GetModel(new Guid(g));
					this.modeltestusers.SeatNumber = new int?(int.Parse(array[m, 2]));
					this.modeltestusers.RoomId = new Guid(roomid);
					this.modeltestusers.CreateTime = new DateTime?(createTime);
					this.modeltestusers.TicketNumber = DateTime.Parse(this.modeltests.TestStartDate.ToString()).ToString("yyyyMMdd") + str;
					this.ticketNum++;
					this.blltestusers.Update(this.modeltestusers);
				}
			}
			return IsOver;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x000760D8 File Offset: 0x000742D8
		public bool PKCMathOrArtC(int MaxColum, int MaxRow, int[] a, string roomid, DateTime createTime, bool IsOver, int ArtOrMath)
		{
			int num = 1;
			bool flag = false;
			string text = "'" + default(Guid).ToString() + "'";
			string[,] array = new string[MaxRow * MaxColum, 3];
			for (int i = 0; i < MaxColum; i++)
			{
				bool flag2 = flag;
				if (flag2)
				{
					break;
				}
				bool flag3 = i == 0;
				if (flag3)
				{
					DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"' and UserId not in(",
						text,
						") and SeatNumber is null and PropertyCode=",
						ArtOrMath.ToString()
					}), "AbilityValue desc", null);
					bool flag4 = listByVW != null && listByVW.Tables.Count != 0 && listByVW.Tables[0].Rows.Count != 0;
					if (!flag4)
					{
						bool flag5 = ArtOrMath == 2;
						bool result;
						if (flag5)
						{
							IsOver = (result = false);
						}
						else
						{
							IsOver = (result = true);
						}
						return result;
					}
					array[0, 0] = listByVW.Tables[0].Rows[0]["MyClassId"].ToString();
					array[0, 1] = listByVW.Tables[0].Rows[0]["UserId"].ToString();
					array[0, 2] = num.ToString();
					num++;
					text = text + ",'" + array[0, 1] + "'";
					for (int j = 1; j < MaxRow; j++)
					{
						bool flag6 = j < a[i];
						if (flag6)
						{
							DataSet listByVW2 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId<>'",
								array[j - 1, 0],
								"' and UserId not in(",
								text,
								") and SeatNumber is null and PropertyCode=",
								ArtOrMath.ToString()
							}), "AbilityValue desc", null);
							bool flag7 = listByVW2 != null && listByVW2.Tables.Count != 0 && listByVW2.Tables[0].Rows.Count != 0;
							if (flag7)
							{
								array[j, 0] = listByVW2.Tables[0].Rows[0]["MyClassId"].ToString();
								array[j, 1] = listByVW2.Tables[0].Rows[0]["UserId"].ToString();
								array[j, 2] = num.ToString();
								text = text + ",'" + array[j, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW3 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and SeatNumber is null and PropertyCode=",
									ArtOrMath.ToString()
								}), "AbilityValue desc", null);
								bool flag8 = listByVW3 != null && listByVW3.Tables.Count != 0 && listByVW3.Tables[0].Rows.Count != 0;
								if (flag8)
								{
									array[j, 0] = listByVW3.Tables[0].Rows[0]["MyClassId"].ToString();
									array[j, 1] = listByVW3.Tables[0].Rows[0]["UserId"].ToString();
									array[j, 2] = num.ToString();
									text = text + ",'" + array[j, 1] + "'";
									num++;
								}
								else
								{
									bool flag9 = ArtOrMath == 2;
									if (flag9)
									{
										flag = true;
										IsOver = false;
										break;
									}
									flag = true;
									IsOver = true;
									break;
								}
							}
						}
						else
						{
							array[j, 0] = (0.ToString() ?? "");
							array[j, 1] = (0.ToString() ?? "");
							array[j, 2] = (0.ToString() ?? "");
						}
					}
				}
				else
				{
					bool flag10 = i % 2 != 0;
					if (flag10)
					{
						int k = i * MaxRow;
						int num2 = 1;
						while (k < (i + 1) * MaxRow)
						{
							bool flag11 = k - i * MaxRow >= MaxRow - a[i];
							if (flag11)
							{
								bool flag12 = array[k - 1, 0] == "0" && array[k - num2, 0] == "0";
								DataSet listByVW4;
								if (flag12)
								{
									listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null and PropertyCode=",
										ArtOrMath.ToString()
									}), "AbilityValue desc", null);
								}
								else
								{
									bool flag13 = array[k - 1, 0] == "0";
									if (flag13)
									{
										listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
										{
											"TestId='",
											this.id,
											"' and MyClassId <>'",
											array[k - num2, 0],
											"' and UserId not in(",
											text,
											") and SeatNumber is null and PropertyCode=",
											ArtOrMath.ToString()
										}), "AbilityValue desc", null);
									}
									else
									{
										bool flag14 = array[k - num2, 0] == "0";
										if (flag14)
										{
											listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId <>'",
												array[k - 1, 0],
												"' and UserId not in(",
												text,
												") and SeatNumber is null and PropertyCode=",
												ArtOrMath.ToString()
											}), "AbilityValue desc", null);
										}
										else
										{
											listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId not in('",
												array[k - 1, 0],
												"','",
												array[k - num2, 0],
												"') and UserId not in(",
												text,
												") and SeatNumber is null and PropertyCode=",
												ArtOrMath.ToString()
											}), "AbilityValue desc", null);
										}
									}
								}
								bool flag15 = listByVW4 != null && listByVW4.Tables.Count != 0 && listByVW4.Tables[0].Rows.Count != 0;
								if (flag15)
								{
									array[k, 0] = listByVW4.Tables[0].Rows[0]["MyClassId"].ToString();
									array[k, 1] = listByVW4.Tables[0].Rows[0]["UserId"].ToString();
									array[k, 2] = num.ToString();
									num++;
									text = text + ",'" + array[k, 1] + "'";
								}
								else
								{
									DataSet listByVW5 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null and PropertyCode=",
										ArtOrMath.ToString()
									}), "AbilityValue desc", null);
									bool flag16 = listByVW5 != null && listByVW5.Tables.Count != 0 && listByVW5.Tables[0].Rows.Count != 0;
									if (flag16)
									{
										array[k, 0] = listByVW5.Tables[0].Rows[0]["MyClassId"].ToString();
										array[k, 1] = listByVW5.Tables[0].Rows[0]["UserId"].ToString();
										array[k, 2] = num.ToString();
										text = text + ",'" + array[k, 1] + "'";
										num++;
									}
									else
									{
										bool flag17 = ArtOrMath == 2;
										if (flag17)
										{
											flag = true;
											IsOver = false;
											break;
										}
										flag = true;
										IsOver = true;
										break;
									}
								}
							}
							else
							{
								array[k, 0] = (0.ToString() ?? "");
								array[k, 1] = (0.ToString() ?? "");
								array[k, 2] = (0.ToString() ?? "");
							}
							k++;
							num2 += 2;
						}
					}
					else
					{
						int l = i * MaxRow;
						int num3 = 1;
						while (l < (i + 1) * MaxRow)
						{
							bool flag18 = l - i * MaxRow < a[i];
							if (flag18)
							{
								bool flag19 = array[l - 1, 0] == "0" && array[l - num3, 0] == "0";
								DataSet listByVW6;
								if (flag19)
								{
									listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null and PropertyCode=",
										ArtOrMath.ToString()
									}), "AbilityValue desc", null);
								}
								else
								{
									bool flag20 = array[l - 1, 0] == "0";
									if (flag20)
									{
										listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
										{
											"TestId='",
											this.id,
											"' and MyClassId <>'",
											array[l - num3, 0],
											"' and UserId not in(",
											text,
											") and SeatNumber is null and PropertyCode=",
											ArtOrMath.ToString()
										}), "AbilityValue desc", null);
									}
									else
									{
										bool flag21 = array[l - num3, 0] == "0";
										if (flag21)
										{
											listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId <>'",
												array[l - 1, 0],
												"' and UserId not in(",
												text,
												") and SeatNumber is null and PropertyCode=",
												ArtOrMath.ToString()
											}), "AbilityValue desc", null);
										}
										else
										{
											listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId not in('",
												array[l - 1, 0],
												"','",
												array[l - num3, 0],
												"') and UserId not in(",
												text,
												") and SeatNumber is null and PropertyCode=",
												ArtOrMath.ToString()
											}), "AbilityValue desc", null);
										}
									}
								}
								bool flag22 = listByVW6.Tables[0].Rows.Count != 0;
								if (flag22)
								{
									array[l, 0] = listByVW6.Tables[0].Rows[0]["MyClassId"].ToString();
									array[l, 1] = listByVW6.Tables[0].Rows[0]["UserId"].ToString();
									array[l, 2] = num.ToString();
									text = text + ",'" + array[l, 1] + "'";
									num++;
								}
								else
								{
									DataSet listByVW7 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null and PropertyCode=",
										ArtOrMath.ToString()
									}), "AbilityValue desc", null);
									bool flag23 = listByVW7.Tables[0].Rows.Count != 0;
									if (flag23)
									{
										array[l, 0] = listByVW7.Tables[0].Rows[0]["MyClassId"].ToString();
										array[l, 1] = listByVW7.Tables[0].Rows[0]["UserId"].ToString();
										array[l, 2] = num.ToString();
										text = text + ",'" + array[l, 1] + "'";
										num++;
									}
									else
									{
										bool flag24 = ArtOrMath == 2;
										if (flag24)
										{
											flag = true;
											IsOver = false;
											break;
										}
										flag = true;
										IsOver = true;
										break;
									}
								}
							}
							else
							{
								array[l, 0] = (0.ToString() ?? "");
								array[l, 1] = (0.ToString() ?? "");
								array[l, 2] = (0.ToString() ?? "");
							}
							l++;
							num3 += 2;
						}
					}
				}
			}
			int m = 0;
			while (m < MaxColum * MaxRow)
			{
				bool flag25 = array[m, 0] != null;
				if (flag25)
				{
					bool flag26 = array[m, 1].ToString() != "0";
					if (flag26)
					{
						string g = GetRecordByPageOrder.GetModelField("PKC_TestUsers", "TestUserId", string.Concat(new string[]
						{
							"TestId='",
							this.id,
							"'and UserId='",
							array[m, 1],
							"'"
						})).ToString();
						bool flag27 = this.ticketNum > 10000;
						string str;
						if (flag27)
						{
							str = this.ticketNum.ToString();
						}
						else
						{
							str = this.ticketNum.ToString().PadLeft(5, '0');
						}
						this.modeltestusers = this.blltestusers.GetModel(new Guid(g));
						this.modeltestusers.SeatNumber = new int?(int.Parse(array[m, 2]));
						this.modeltestusers.RoomId = new Guid(roomid);
						this.modeltestusers.CreateTime = new DateTime?(createTime);
						this.modeltestusers.TicketNumber = DateTime.Parse(this.modeltests.TestStartDate.ToString()).ToString("yyyyMMdd") + str;
						this.ticketNum++;
						this.blltestusers.Update(this.modeltestusers);
					}
					m++;
				}
				else
				{
					bool flag28 = ArtOrMath == 2;
					bool result;
					if (flag28)
					{
						IsOver = (result = false);
						return result;
					}
					IsOver = (result = true);
					return result;
				}
			}
			return IsOver;
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x000770E0 File Offset: 0x000752E0
		public bool PKCMathOrArtS(int MaxColum, int MaxRow, string roomid, DateTime createTime, bool IsOver, int ArtOrMath)
		{
			int num = 1;
			bool flag = false;
			string text = "'" + default(Guid).ToString() + "'";
			string[,] array = new string[MaxRow * MaxColum, 3];
			for (int i = 0; i < MaxRow; i++)
			{
				bool flag2 = flag;
				if (flag2)
				{
					break;
				}
				bool flag3 = i == 0;
				if (flag3)
				{
					DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"' and UserId not in(",
						text,
						") and SeatNumber is null and PropertyCode=",
						ArtOrMath.ToString()
					}), "AbilityValue desc", null);
					bool flag4 = listByVW != null && listByVW.Tables.Count != 0 && listByVW.Tables[0].Rows.Count != 0;
					if (!flag4)
					{
						bool flag5 = ArtOrMath == 2;
						bool result;
						if (flag5)
						{
							IsOver = (result = false);
						}
						else
						{
							IsOver = (result = true);
						}
						return result;
					}
					array[0, 0] = listByVW.Tables[0].Rows[0]["MyClassId"].ToString();
					array[0, 1] = listByVW.Tables[0].Rows[0]["UserId"].ToString();
					array[0, 2] = (num.ToString() ?? "");
					text = text + ",'" + array[0, 1] + "'";
					num++;
					for (int j = 1; j < MaxColum; j++)
					{
						DataSet listByVW2 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
						{
							"TestId='",
							this.id,
							"' and MyClassId<>'",
							array[j - 1, 0],
							"' and UserId not in(",
							text,
							")  and SeatNumber is null and PropertyCode=",
							ArtOrMath.ToString()
						}), "AbilityValue desc", null);
						bool flag6 = listByVW2 != null && listByVW2.Tables.Count != 0 && listByVW2.Tables[0].Rows.Count != 0;
						if (flag6)
						{
							array[j, 0] = listByVW2.Tables[0].Rows[0]["MyClassId"].ToString();
							array[j, 1] = listByVW2.Tables[0].Rows[0]["UserId"].ToString();
							array[j, 2] = (num.ToString() ?? "");
							text = text + ",'" + array[j, 1] + "'";
							num++;
						}
						else
						{
							DataSet listByVW3 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and UserId not in(",
								text,
								") and SeatNumber is null and PropertyCode=",
								ArtOrMath.ToString()
							}), "AbilityValue desc", null);
							bool flag7 = listByVW3 != null && listByVW3.Tables.Count != 0 && listByVW3.Tables[0].Rows.Count != 0;
							if (flag7)
							{
								array[j, 0] = listByVW3.Tables[0].Rows[0]["MyClassId"].ToString();
								array[j, 1] = listByVW3.Tables[0].Rows[0]["UserId"].ToString();
								array[j, 2] = num.ToString();
								text = text + ",'" + array[j, 1] + "'";
								num++;
							}
							else
							{
								bool flag8 = ArtOrMath == 2;
								if (flag8)
								{
									flag = true;
									IsOver = false;
									break;
								}
								flag = true;
								IsOver = true;
								break;
							}
						}
					}
				}
				else
				{
					bool flag9 = i % 2 != 0;
					if (flag9)
					{
						int k = i * MaxColum;
						int num2 = 1;
						while (k < (i + 1) * MaxColum)
						{
							DataSet listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId not in('",
								array[k - 1, 0],
								"','",
								array[k - num2, 0],
								"') and UserId not in(",
								text,
								") and SeatNumber is null and PropertyCode=",
								ArtOrMath.ToString()
							}), "AbilityValue desc", null);
							bool flag10 = listByVW4 != null && listByVW4.Tables.Count != 0 && listByVW4.Tables[0].Rows.Count != 0;
							if (flag10)
							{
								array[k, 0] = listByVW4.Tables[0].Rows[0]["MyClassId"].ToString();
								array[k, 1] = listByVW4.Tables[0].Rows[0]["UserId"].ToString();
								array[k, 2] = (num.ToString() ?? "");
								text = text + ",'" + array[k, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW5 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and SeatNumber is null and PropertyCode=",
									ArtOrMath.ToString()
								}), "AbilityValue desc", null);
								bool flag11 = listByVW5 != null && listByVW5.Tables.Count != 0 && listByVW5.Tables[0].Rows.Count != 0;
								if (flag11)
								{
									array[k, 0] = listByVW5.Tables[0].Rows[0]["MyClassId"].ToString();
									array[k, 1] = listByVW5.Tables[0].Rows[0]["UserId"].ToString();
									array[k, 2] = num.ToString();
									text = text + ",'" + array[k, 1] + "'";
									num++;
								}
								else
								{
									bool flag12 = ArtOrMath == 2;
									if (flag12)
									{
										flag = true;
										IsOver = false;
										break;
									}
									flag = true;
									IsOver = true;
									break;
								}
							}
							num2 += 2;
							k++;
						}
					}
					else
					{
						int l = i * MaxColum;
						int num3 = 1;
						while (l < (i + 1) * MaxColum)
						{
							DataSet listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId not in('",
								array[l - 1, 0],
								"','",
								array[l - num3, 0],
								"') and UserId not in(",
								text,
								") and SeatNumber is null and PropertyCode=",
								ArtOrMath.ToString()
							}), "AbilityValue desc", null);
							bool flag13 = listByVW6.Tables[0].Rows.Count != 0;
							if (flag13)
							{
								array[l, 0] = listByVW6.Tables[0].Rows[0]["MyClassId"].ToString();
								array[l, 1] = listByVW6.Tables[0].Rows[0]["UserId"].ToString();
								array[l, 2] = (num.ToString() ?? "");
								text = text + ",'" + array[l, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW7 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and SeatNumber is null and PropertyCode=",
									ArtOrMath.ToString()
								}), "AbilityValue desc", null);
								bool flag14 = listByVW7.Tables[0].Rows.Count != 0;
								if (flag14)
								{
									array[l, 0] = listByVW7.Tables[0].Rows[0]["MyClassId"].ToString();
									array[l, 1] = listByVW7.Tables[0].Rows[0]["UserId"].ToString();
									array[l, 2] = num.ToString();
									text = text + ",'" + array[l, 1] + "'";
									num++;
								}
								else
								{
									bool flag15 = ArtOrMath == 2;
									if (flag15)
									{
										flag = true;
										IsOver = false;
										break;
									}
									flag = true;
									IsOver = true;
									break;
								}
							}
							num3 += 2;
							l++;
						}
					}
				}
			}
			int m = 0;
			while (m < MaxColum * MaxRow)
			{
				bool flag16 = array[m, 0] != null;
				if (flag16)
				{
					bool flag17 = array[m, 1].ToString() != "0";
					if (flag17)
					{
						string g = GetRecordByPageOrder.GetModelField("PKC_TestUsers", "TestUserId", string.Concat(new string[]
						{
							"TestId='",
							this.id,
							"'and UserId='",
							array[m, 1],
							"'"
						})).ToString();
						bool flag18 = this.ticketNum > 10000;
						string str;
						if (flag18)
						{
							str = this.ticketNum.ToString();
						}
						else
						{
							str = this.ticketNum.ToString().PadLeft(5, '0');
						}
						this.modeltestusers = this.blltestusers.GetModel(new Guid(g));
						this.modeltestusers.SeatNumber = new int?(int.Parse(array[m, 2]));
						this.modeltestusers.RoomId = new Guid(roomid);
						this.modeltestusers.CreateTime = new DateTime?(createTime);
						this.modeltestusers.TicketNumber = DateTime.Parse(this.modeltests.TestStartDate.ToString()).ToString("yyyyMMdd") + str;
						this.ticketNum++;
						this.blltestusers.Update(this.modeltestusers);
					}
					m++;
				}
				else
				{
					bool flag19 = ArtOrMath == 2;
					bool result;
					if (flag19)
					{
						IsOver = (result = false);
						return result;
					}
					IsOver = (result = true);
					return result;
				}
			}
			return IsOver;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00077C6C File Offset: 0x00075E6C
		public bool PKCRandC(int MaxColum, int MaxRow, int[] a, string roomid, DateTime createTime, bool IsOver)
		{
			int num = 1;
			bool flag = false;
			string text = "'" + default(Guid).ToString() + "'";
			string[,] array = new string[MaxRow * MaxColum, 3];
			for (int i = 0; i < MaxColum; i++)
			{
				bool flag2 = flag;
				if (flag2)
				{
					break;
				}
				bool flag3 = i == 0;
				if (flag3)
				{
					DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"' and UserId not in(",
						text,
						") and SeatNumber is null"
					}), "newid()", null);
					bool flag4 = listByVW != null && listByVW.Tables.Count != 0 && listByVW.Tables[0].Rows.Count != 0;
					if (!flag4)
					{
						bool result;
						IsOver = (result = true);
						return result;
					}
					array[0, 0] = listByVW.Tables[0].Rows[0]["MyClassId"].ToString();
					array[0, 1] = listByVW.Tables[0].Rows[0]["UserId"].ToString();
					array[0, 2] = num.ToString();
					num++;
					text = text + ",'" + array[0, 1] + "'";
					for (int j = 1; j < MaxRow; j++)
					{
						bool flag5 = j < a[i];
						if (flag5)
						{
							DataSet listByVW2 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId<>'",
								array[j - 1, 0],
								"' and UserId not in(",
								text,
								") and SeatNumber is null"
							}), "newid()", null);
							bool flag6 = listByVW2 != null && listByVW2.Tables.Count != 0 && listByVW2.Tables[0].Rows.Count != 0;
							if (flag6)
							{
								array[j, 0] = listByVW2.Tables[0].Rows[0]["MyClassId"].ToString();
								array[j, 1] = listByVW2.Tables[0].Rows[0]["UserId"].ToString();
								array[j, 2] = num.ToString();
								text = text + ",'" + array[j, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW3 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and SeatNumber is null"
								}), "newid()", null);
								bool flag7 = listByVW3 != null && listByVW3.Tables.Count != 0 && listByVW3.Tables[0].Rows.Count != 0;
								if (!flag7)
								{
									flag = true;
									IsOver = true;
									break;
								}
								array[j, 0] = listByVW3.Tables[0].Rows[0]["MyClassId"].ToString();
								array[j, 1] = listByVW3.Tables[0].Rows[0]["UserId"].ToString();
								array[j, 2] = num.ToString();
								text = text + ",'" + array[j, 1] + "'";
								num++;
							}
						}
						else
						{
							array[j, 0] = (0.ToString() ?? "");
							array[j, 1] = (0.ToString() ?? "");
							array[j, 2] = (0.ToString() ?? "");
						}
					}
				}
				else
				{
					bool flag8 = i % 2 != 0;
					if (flag8)
					{
						int k = i * MaxRow;
						int num2 = 1;
						while (k < (i + 1) * MaxRow)
						{
							bool flag9 = k - i * MaxRow >= MaxRow - a[i];
							if (flag9)
							{
								bool flag10 = array[k - 1, 0] == "0" && array[k - num2, 0] == "0";
								DataSet listByVW4;
								if (flag10)
								{
									listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null"
									}), "newid()", null);
								}
								else
								{
									bool flag11 = array[k - 1, 0] == "0";
									if (flag11)
									{
										listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
										{
											"TestId='",
											this.id,
											"' and MyClassId <>'",
											array[k - num2, 0],
											"' and UserId not in(",
											text,
											") and SeatNumber is null"
										}), "newid()", null);
									}
									else
									{
										bool flag12 = array[k - num2, 0] == "0";
										if (flag12)
										{
											listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId <>'",
												array[k - 1, 0],
												"' and UserId not in(",
												text,
												") and SeatNumber is null"
											}), "newid()", null);
										}
										else
										{
											listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId not in('",
												array[k - 1, 0],
												"','",
												array[k - num2, 0],
												"') and UserId not in(",
												text,
												") and SeatNumber is null"
											}), "newid()", null);
										}
									}
								}
								bool flag13 = listByVW4 != null && listByVW4.Tables.Count != 0 && listByVW4.Tables[0].Rows.Count != 0;
								if (flag13)
								{
									array[k, 0] = listByVW4.Tables[0].Rows[0]["MyClassId"].ToString();
									array[k, 1] = listByVW4.Tables[0].Rows[0]["UserId"].ToString();
									array[k, 2] = num.ToString();
									num++;
									text = text + ",'" + array[k, 1] + "'";
								}
								else
								{
									DataSet listByVW5 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null"
									}), "newid()", null);
									bool flag14 = listByVW5 != null && listByVW5.Tables.Count != 0 && listByVW5.Tables[0].Rows.Count != 0;
									if (!flag14)
									{
										flag = true;
										IsOver = true;
										break;
									}
									array[k, 0] = listByVW5.Tables[0].Rows[0]["MyClassId"].ToString();
									array[k, 1] = listByVW5.Tables[0].Rows[0]["UserId"].ToString();
									array[k, 2] = num.ToString();
									text = text + ",'" + array[k, 1] + "'";
									num++;
								}
							}
							else
							{
								array[k, 0] = (0.ToString() ?? "");
								array[k, 1] = (0.ToString() ?? "");
								array[k, 2] = (0.ToString() ?? "");
							}
							k++;
							num2 += 2;
						}
					}
					else
					{
						int l = i * MaxRow;
						int num3 = 1;
						while (l < (i + 1) * MaxRow)
						{
							bool flag15 = l - i * MaxRow < a[i];
							if (flag15)
							{
								bool flag16 = array[l - 1, 0] == "0" && array[l - num3, 0] == "0";
								DataSet listByVW6;
								if (flag16)
								{
									listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null"
									}), "newid()", null);
								}
								else
								{
									bool flag17 = array[l - 1, 0] == "0";
									if (flag17)
									{
										listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
										{
											"TestId='",
											this.id,
											"' and MyClassId <>'",
											array[l - num3, 0],
											"' and UserId not in(",
											text,
											") and SeatNumber is null"
										}), "newid()", null);
									}
									else
									{
										bool flag18 = array[l - num3, 0] == "0";
										if (flag18)
										{
											listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId <>'",
												array[l - 1, 0],
												"' and UserId not in(",
												text,
												") and SeatNumber is null"
											}), "newid()", null);
										}
										else
										{
											listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId not in('",
												array[l - 1, 0],
												"','",
												array[l - num3, 0],
												"') and UserId not in(",
												text,
												") and SeatNumber is null"
											}), "newid()", null);
										}
									}
								}
								bool flag19 = listByVW6.Tables[0].Rows.Count != 0;
								if (flag19)
								{
									array[l, 0] = listByVW6.Tables[0].Rows[0]["MyClassId"].ToString();
									array[l, 1] = listByVW6.Tables[0].Rows[0]["UserId"].ToString();
									array[l, 2] = num.ToString();
									text = text + ",'" + array[l, 1] + "'";
									num++;
								}
								else
								{
									DataSet listByVW7 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null"
									}), "newid()", null);
									bool flag20 = listByVW7.Tables[0].Rows.Count != 0;
									if (!flag20)
									{
										flag = true;
										IsOver = true;
										break;
									}
									array[l, 0] = listByVW7.Tables[0].Rows[0]["MyClassId"].ToString();
									array[l, 1] = listByVW7.Tables[0].Rows[0]["UserId"].ToString();
									array[l, 2] = num.ToString();
									text = text + ",'" + array[l, 1] + "'";
									num++;
								}
							}
							else
							{
								array[l, 0] = (0.ToString() ?? "");
								array[l, 1] = (0.ToString() ?? "");
								array[l, 2] = (0.ToString() ?? "");
							}
							l++;
							num3 += 2;
						}
					}
				}
			}
			for (int m = 0; m < MaxColum * MaxRow; m++)
			{
				bool flag21 = array[m, 0] != null;
				if (!flag21)
				{
					bool result;
					IsOver = (result = true);
					return result;
				}
				bool flag22 = array[m, 1].ToString() != "0";
				if (flag22)
				{
					string g = GetRecordByPageOrder.GetModelField("PKC_TestUsers", "TestUserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"'and UserId='",
						array[m, 1],
						"'"
					})).ToString();
					bool flag23 = this.ticketNum > 10000;
					string str;
					if (flag23)
					{
						str = this.ticketNum.ToString();
					}
					else
					{
						str = this.ticketNum.ToString().PadLeft(5, '0');
					}
					this.modeltestusers = this.blltestusers.GetModel(new Guid(g));
					this.modeltestusers.SeatNumber = new int?(int.Parse(array[m, 2]));
					this.modeltestusers.RoomId = new Guid(roomid);
					this.modeltestusers.CreateTime = new DateTime?(createTime);
					this.modeltestusers.TicketNumber = DateTime.Parse(this.modeltests.TestStartDate.ToString()).ToString("yyyyMMdd") + str;
					this.ticketNum++;
					this.blltestusers.Update(this.modeltestusers);
				}
			}
			return IsOver;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00078B78 File Offset: 0x00076D78
		public bool PKCRandS(int MaxColum, int MaxRow, string roomid, DateTime createTime, bool IsOver)
		{
			int num = 1;
			bool flag = false;
			string text = "'" + default(Guid).ToString() + "'";
			string[,] array = new string[MaxRow * MaxColum, 3];
			for (int i = 0; i < MaxRow; i++)
			{
				bool flag2 = flag;
				if (flag2)
				{
					break;
				}
				bool flag3 = i == 0;
				if (flag3)
				{
					DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"' and UserId not in(",
						text,
						") and SeatNumber is null"
					}), "newid()", null);
					bool flag4 = listByVW != null && listByVW.Tables.Count != 0 && listByVW.Tables[0].Rows.Count != 0;
					if (!flag4)
					{
						bool result;
						IsOver = (result = true);
						return result;
					}
					array[0, 0] = listByVW.Tables[0].Rows[0]["MyClassId"].ToString();
					array[0, 1] = listByVW.Tables[0].Rows[0]["UserId"].ToString();
					array[0, 2] = (num.ToString() ?? "");
					text = text + ",'" + array[0, 1] + "'";
					num++;
					for (int j = 1; j < MaxColum; j++)
					{
						DataSet listByVW2 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
						{
							"TestId='",
							this.id,
							"' and MyClassId<>'",
							array[j - 1, 0],
							"' and UserId not in(",
							text,
							")  and SeatNumber is null"
						}), "newid()", null);
						bool flag5 = listByVW2 != null && listByVW2.Tables.Count != 0 && listByVW2.Tables[0].Rows.Count != 0;
						if (flag5)
						{
							array[j, 0] = listByVW2.Tables[0].Rows[0]["MyClassId"].ToString();
							array[j, 1] = listByVW2.Tables[0].Rows[0]["UserId"].ToString();
							array[j, 2] = (num.ToString() ?? "");
							text = text + ",'" + array[j, 1] + "'";
							num++;
						}
						else
						{
							DataSet listByVW3 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and UserId not in(",
								text,
								") and SeatNumber is null"
							}), "newid()", null);
							bool flag6 = listByVW3 != null && listByVW3.Tables.Count != 0 && listByVW3.Tables[0].Rows.Count != 0;
							if (!flag6)
							{
								flag = true;
								IsOver = true;
								break;
							}
							array[j, 0] = listByVW3.Tables[0].Rows[0]["MyClassId"].ToString();
							array[j, 1] = listByVW3.Tables[0].Rows[0]["UserId"].ToString();
							array[j, 2] = num.ToString();
							text = text + ",'" + array[j, 1] + "'";
							num++;
						}
					}
				}
				else
				{
					bool flag7 = i % 2 != 0;
					if (flag7)
					{
						int k = i * MaxColum;
						int num2 = 1;
						while (k < (i + 1) * MaxColum)
						{
							DataSet listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId not in('",
								array[k - 1, 0],
								"','",
								array[k - num2, 0],
								"') and UserId not in(",
								text,
								") and SeatNumber is null"
							}), "newid()", null);
							bool flag8 = listByVW4 != null && listByVW4.Tables.Count != 0 && listByVW4.Tables[0].Rows.Count != 0;
							if (flag8)
							{
								array[k, 0] = listByVW4.Tables[0].Rows[0]["MyClassId"].ToString();
								array[k, 1] = listByVW4.Tables[0].Rows[0]["UserId"].ToString();
								array[k, 2] = (num.ToString() ?? "");
								text = text + ",'" + array[k, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW5 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and SeatNumber is null"
								}), "newid()", null);
								bool flag9 = listByVW5 != null && listByVW5.Tables.Count != 0 && listByVW5.Tables[0].Rows.Count != 0;
								if (!flag9)
								{
									flag = true;
									IsOver = true;
									break;
								}
								array[k, 0] = listByVW5.Tables[0].Rows[0]["MyClassId"].ToString();
								array[k, 1] = listByVW5.Tables[0].Rows[0]["UserId"].ToString();
								array[k, 2] = num.ToString();
								text = text + ",'" + array[k, 1] + "'";
								num++;
							}
							num2 += 2;
							k++;
						}
					}
					else
					{
						int l = i * MaxColum;
						int num3 = 1;
						while (l < (i + 1) * MaxColum)
						{
							DataSet listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId not in('",
								array[l - 1, 0],
								"','",
								array[l - num3, 0],
								"') and UserId not in(",
								text,
								") and SeatNumber is null"
							}), "newid()", null);
							bool flag10 = listByVW6.Tables[0].Rows.Count != 0;
							if (flag10)
							{
								array[l, 0] = listByVW6.Tables[0].Rows[0]["MyClassId"].ToString();
								array[l, 1] = listByVW6.Tables[0].Rows[0]["UserId"].ToString();
								array[l, 2] = (num.ToString() ?? "");
								text = text + ",'" + array[l, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW7 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and SeatNumber is null"
								}), "newid()", null);
								bool flag11 = listByVW7.Tables[0].Rows.Count != 0;
								if (!flag11)
								{
									flag = true;
									IsOver = true;
									break;
								}
								array[l, 0] = listByVW7.Tables[0].Rows[0]["MyClassId"].ToString();
								array[l, 1] = listByVW7.Tables[0].Rows[0]["UserId"].ToString();
								array[l, 2] = num.ToString();
								text = text + ",'" + array[l, 1] + "'";
								num++;
							}
							num3 += 2;
							l++;
						}
					}
				}
			}
			for (int m = 0; m < MaxColum * MaxRow; m++)
			{
				bool flag12 = array[m, 0] != null;
				if (!flag12)
				{
					bool result;
					IsOver = (result = true);
					return result;
				}
				bool flag13 = array[m, 1].ToString() != "0";
				if (flag13)
				{
					string g = GetRecordByPageOrder.GetModelField("PKC_TestUsers", "TestUserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"'and UserId='",
						array[m, 1],
						"'"
					})).ToString();
					bool flag14 = this.ticketNum > 10000;
					string str;
					if (flag14)
					{
						str = this.ticketNum.ToString();
					}
					else
					{
						str = this.ticketNum.ToString().PadLeft(5, '0');
					}
					this.modeltestusers = this.blltestusers.GetModel(new Guid(g));
					this.modeltestusers.SeatNumber = new int?(int.Parse(array[m, 2]));
					this.modeltestusers.RoomId = new Guid(roomid);
					this.modeltestusers.CreateTime = new DateTime?(createTime);
					this.modeltestusers.TicketNumber = DateTime.Parse(this.modeltests.TestStartDate.ToString()).ToString("yyyyMMdd") + str;
					this.ticketNum++;
					this.blltestusers.Update(this.modeltestusers);
				}
			}
			return IsOver;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00079654 File Offset: 0x00077854
		public bool PKCMathOrArtRandC(int MaxColum, int MaxRow, int[] a, string roomid, DateTime createTime, bool IsOver, int ArtOrMath)
		{
			int num = 1;
			bool flag = false;
			string text = "'" + default(Guid).ToString() + "'";
			string[,] array = new string[MaxRow * MaxColum, 3];
			for (int i = 0; i < MaxColum; i++)
			{
				bool flag2 = flag;
				if (flag2)
				{
					break;
				}
				bool flag3 = i == 0;
				if (flag3)
				{
					DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"' and UserId not in(",
						text,
						") and SeatNumber is null and PropertyCode=",
						ArtOrMath.ToString()
					}), "newid()", null);
					bool flag4 = listByVW != null && listByVW.Tables.Count != 0 && listByVW.Tables[0].Rows.Count != 0;
					if (!flag4)
					{
						bool flag5 = ArtOrMath == 2;
						bool result;
						if (flag5)
						{
							IsOver = (result = false);
						}
						else
						{
							IsOver = (result = true);
						}
						return result;
					}
					array[0, 0] = listByVW.Tables[0].Rows[0]["MyClassId"].ToString();
					array[0, 1] = listByVW.Tables[0].Rows[0]["UserId"].ToString();
					array[0, 2] = num.ToString();
					num++;
					text = text + ",'" + array[0, 1] + "'";
					for (int j = 1; j < MaxRow; j++)
					{
						bool flag6 = j < a[i];
						if (flag6)
						{
							DataSet listByVW2 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId<>'",
								array[j - 1, 0],
								"' and UserId not in(",
								text,
								") and SeatNumber is null and PropertyCode=",
								ArtOrMath.ToString()
							}), "newid()", null);
							bool flag7 = listByVW2 != null && listByVW2.Tables.Count != 0 && listByVW2.Tables[0].Rows.Count != 0;
							if (flag7)
							{
								array[j, 0] = listByVW2.Tables[0].Rows[0]["MyClassId"].ToString();
								array[j, 1] = listByVW2.Tables[0].Rows[0]["UserId"].ToString();
								array[j, 2] = num.ToString();
								text = text + ",'" + array[j, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW3 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and SeatNumber is null and PropertyCode=",
									ArtOrMath.ToString()
								}), "newid()", null);
								bool flag8 = listByVW3 != null && listByVW3.Tables.Count != 0 && listByVW3.Tables[0].Rows.Count != 0;
								if (flag8)
								{
									array[j, 0] = listByVW3.Tables[0].Rows[0]["MyClassId"].ToString();
									array[j, 1] = listByVW3.Tables[0].Rows[0]["UserId"].ToString();
									array[j, 2] = num.ToString();
									text = text + ",'" + array[j, 1] + "'";
									num++;
								}
								else
								{
									bool flag9 = ArtOrMath == 2;
									if (flag9)
									{
										flag = true;
										IsOver = false;
										break;
									}
									flag = true;
									IsOver = true;
									break;
								}
							}
						}
						else
						{
							array[j, 0] = (0.ToString() ?? "");
							array[j, 1] = (0.ToString() ?? "");
							array[j, 2] = (0.ToString() ?? "");
						}
					}
				}
				else
				{
					bool flag10 = i % 2 != 0;
					if (flag10)
					{
						int k = i * MaxRow;
						int num2 = 1;
						while (k < (i + 1) * MaxRow)
						{
							bool flag11 = k - i * MaxRow >= MaxRow - a[i];
							if (flag11)
							{
								bool flag12 = array[k - 1, 0] == "0" && array[k - num2, 0] == "0";
								DataSet listByVW4;
								if (flag12)
								{
									listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null and PropertyCode=",
										ArtOrMath.ToString()
									}), "newid()", null);
								}
								else
								{
									bool flag13 = array[k - 1, 0] == "0";
									if (flag13)
									{
										listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
										{
											"TestId='",
											this.id,
											"' and MyClassId <>'",
											array[k - num2, 0],
											"' and UserId not in(",
											text,
											") and SeatNumber is null and PropertyCode=",
											ArtOrMath.ToString()
										}), "newid()", null);
									}
									else
									{
										bool flag14 = array[k - num2, 0] == "0";
										if (flag14)
										{
											listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId <>'",
												array[k - 1, 0],
												"' and UserId not in(",
												text,
												") and SeatNumber is null and PropertyCode=",
												ArtOrMath.ToString()
											}), "newid()", null);
										}
										else
										{
											listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId not in('",
												array[k - 1, 0],
												"','",
												array[k - num2, 0],
												"') and UserId not in(",
												text,
												") and SeatNumber is null and PropertyCode=",
												ArtOrMath.ToString()
											}), "newid()", null);
										}
									}
								}
								bool flag15 = listByVW4 != null && listByVW4.Tables.Count != 0 && listByVW4.Tables[0].Rows.Count != 0;
								if (flag15)
								{
									array[k, 0] = listByVW4.Tables[0].Rows[0]["MyClassId"].ToString();
									array[k, 1] = listByVW4.Tables[0].Rows[0]["UserId"].ToString();
									array[k, 2] = num.ToString();
									num++;
									text = text + ",'" + array[k, 1] + "'";
								}
								else
								{
									DataSet listByVW5 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null and PropertyCode=",
										ArtOrMath.ToString()
									}), "newid()", null);
									bool flag16 = listByVW5 != null && listByVW5.Tables.Count != 0 && listByVW5.Tables[0].Rows.Count != 0;
									if (flag16)
									{
										array[k, 0] = listByVW5.Tables[0].Rows[0]["MyClassId"].ToString();
										array[k, 1] = listByVW5.Tables[0].Rows[0]["UserId"].ToString();
										array[k, 2] = num.ToString();
										text = text + ",'" + array[k, 1] + "'";
										num++;
									}
									else
									{
										bool flag17 = ArtOrMath == 2;
										if (flag17)
										{
											flag = true;
											IsOver = false;
											break;
										}
										flag = true;
										IsOver = true;
										break;
									}
								}
							}
							else
							{
								array[k, 0] = (0.ToString() ?? "");
								array[k, 1] = (0.ToString() ?? "");
								array[k, 2] = (0.ToString() ?? "");
							}
							k++;
							num2 += 2;
						}
					}
					else
					{
						int l = i * MaxRow;
						int num3 = 1;
						while (l < (i + 1) * MaxRow)
						{
							bool flag18 = l - i * MaxRow < a[i];
							if (flag18)
							{
								bool flag19 = array[l - 1, 0] == "0" && array[l - num3, 0] == "0";
								DataSet listByVW6;
								if (flag19)
								{
									listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null and PropertyCode=",
										ArtOrMath.ToString()
									}), "newid()", null);
								}
								else
								{
									bool flag20 = array[l - 1, 0] == "0";
									if (flag20)
									{
										listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
										{
											"TestId='",
											this.id,
											"' and MyClassId <>'",
											array[l - num3, 0],
											"' and UserId not in(",
											text,
											") and SeatNumber is null and PropertyCode=",
											ArtOrMath.ToString()
										}), "newid()", null);
									}
									else
									{
										bool flag21 = array[l - num3, 0] == "0";
										if (flag21)
										{
											listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId <>'",
												array[l - 1, 0],
												"' and UserId not in(",
												text,
												") and SeatNumber is null and PropertyCode=",
												ArtOrMath.ToString()
											}), "newid()", null);
										}
										else
										{
											listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId not in('",
												array[l - 1, 0],
												"','",
												array[l - num3, 0],
												"') and UserId not in(",
												text,
												") and SeatNumber is null and PropertyCode=",
												ArtOrMath.ToString()
											}), "newid()", null);
										}
									}
								}
								bool flag22 = listByVW6.Tables[0].Rows.Count != 0;
								if (flag22)
								{
									array[l, 0] = listByVW6.Tables[0].Rows[0]["MyClassId"].ToString();
									array[l, 1] = listByVW6.Tables[0].Rows[0]["UserId"].ToString();
									array[l, 2] = num.ToString();
									text = text + ",'" + array[l, 1] + "'";
									num++;
								}
								else
								{
									DataSet listByVW7 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and SeatNumber is null and PropertyCode=",
										ArtOrMath.ToString()
									}), "newid()", null);
									bool flag23 = listByVW7.Tables[0].Rows.Count != 0;
									if (flag23)
									{
										array[l, 0] = listByVW7.Tables[0].Rows[0]["MyClassId"].ToString();
										array[l, 1] = listByVW7.Tables[0].Rows[0]["UserId"].ToString();
										array[l, 2] = num.ToString();
										text = text + ",'" + array[l, 1] + "'";
										num++;
									}
									else
									{
										bool flag24 = ArtOrMath == 2;
										if (flag24)
										{
											flag = true;
											IsOver = false;
											break;
										}
										flag = true;
										IsOver = true;
										break;
									}
								}
							}
							else
							{
								array[l, 0] = (0.ToString() ?? "");
								array[l, 1] = (0.ToString() ?? "");
								array[l, 2] = (0.ToString() ?? "");
							}
							l++;
							num3 += 2;
						}
					}
				}
			}
			int m = 0;
			while (m < MaxColum * MaxRow)
			{
				bool flag25 = array[m, 0] != null;
				if (flag25)
				{
					bool flag26 = array[m, 1].ToString() != "0";
					if (flag26)
					{
						string g = GetRecordByPageOrder.GetModelField("PKC_TestUsers", "TestUserId", string.Concat(new string[]
						{
							"TestId='",
							this.id,
							"'and UserId='",
							array[m, 1],
							"'"
						})).ToString();
						bool flag27 = this.ticketNum > 10000;
						string str;
						if (flag27)
						{
							str = this.ticketNum.ToString();
						}
						else
						{
							str = this.ticketNum.ToString().PadLeft(5, '0');
						}
						this.modeltestusers = this.blltestusers.GetModel(new Guid(g));
						this.modeltestusers.SeatNumber = new int?(int.Parse(array[m, 2]));
						this.modeltestusers.RoomId = new Guid(roomid);
						this.modeltestusers.CreateTime = new DateTime?(createTime);
						this.modeltestusers.TicketNumber = DateTime.Parse(this.modeltests.TestStartDate.ToString()).ToString("yyyyMMdd") + str;
						this.ticketNum++;
						this.blltestusers.Update(this.modeltestusers);
					}
					m++;
				}
				else
				{
					bool flag28 = ArtOrMath == 2;
					bool result;
					if (flag28)
					{
						IsOver = (result = false);
						return result;
					}
					IsOver = (result = true);
					return result;
				}
			}
			return IsOver;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0007A65C File Offset: 0x0007885C
		public bool PKCMathOrArtRandS(int MaxColum, int MaxRow, string roomid, DateTime createTime, bool IsOver, int ArtOrMath)
		{
			int num = 1;
			bool flag = false;
			string text = "'" + default(Guid).ToString() + "'";
			string[,] array = new string[MaxRow * MaxColum, 3];
			for (int i = 0; i < MaxRow; i++)
			{
				bool flag2 = flag;
				if (flag2)
				{
					break;
				}
				bool flag3 = i == 0;
				if (flag3)
				{
					DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"' and UserId not in(",
						text,
						") and SeatNumber is null and PropertyCode=",
						ArtOrMath.ToString()
					}), "newid()", null);
					bool flag4 = listByVW != null && listByVW.Tables.Count != 0 && listByVW.Tables[0].Rows.Count != 0;
					if (!flag4)
					{
						bool flag5 = ArtOrMath == 2;
						bool result;
						if (flag5)
						{
							IsOver = (result = false);
						}
						else
						{
							IsOver = (result = true);
						}
						return result;
					}
					array[0, 0] = listByVW.Tables[0].Rows[0]["MyClassId"].ToString();
					array[0, 1] = listByVW.Tables[0].Rows[0]["UserId"].ToString();
					array[0, 2] = (num.ToString() ?? "");
					text = text + ",'" + array[0, 1] + "'";
					num++;
					for (int j = 1; j < MaxColum; j++)
					{
						DataSet listByVW2 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
						{
							"TestId='",
							this.id,
							"' and MyClassId<>'",
							array[j - 1, 0],
							"' and UserId not in(",
							text,
							")  and SeatNumber is null and PropertyCode=",
							ArtOrMath.ToString()
						}), "newid()", null);
						bool flag6 = listByVW2 != null && listByVW2.Tables.Count != 0 && listByVW2.Tables[0].Rows.Count != 0;
						if (flag6)
						{
							array[j, 0] = listByVW2.Tables[0].Rows[0]["MyClassId"].ToString();
							array[j, 1] = listByVW2.Tables[0].Rows[0]["UserId"].ToString();
							array[j, 2] = (num.ToString() ?? "");
							text = text + ",'" + array[j, 1] + "'";
							num++;
						}
						else
						{
							DataSet listByVW3 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and UserId not in(",
								text,
								") and SeatNumber is null and PropertyCode=",
								ArtOrMath.ToString()
							}), "newid()", null);
							bool flag7 = listByVW3 != null && listByVW3.Tables.Count != 0 && listByVW3.Tables[0].Rows.Count != 0;
							if (flag7)
							{
								array[j, 0] = listByVW3.Tables[0].Rows[0]["MyClassId"].ToString();
								array[j, 1] = listByVW3.Tables[0].Rows[0]["UserId"].ToString();
								array[j, 2] = num.ToString();
								text = text + ",'" + array[j, 1] + "'";
								num++;
							}
							else
							{
								bool flag8 = ArtOrMath == 2;
								if (flag8)
								{
									flag = true;
									IsOver = false;
									break;
								}
								flag = true;
								IsOver = true;
								break;
							}
						}
					}
				}
				else
				{
					bool flag9 = i % 2 != 0;
					if (flag9)
					{
						int k = i * MaxColum;
						int num2 = 1;
						while (k < (i + 1) * MaxColum)
						{
							DataSet listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId not in('",
								array[k - 1, 0],
								"','",
								array[k - num2, 0],
								"') and UserId not in(",
								text,
								") and SeatNumber is null and PropertyCode=",
								ArtOrMath.ToString()
							}), "newid()", null);
							bool flag10 = listByVW4 != null && listByVW4.Tables.Count != 0 && listByVW4.Tables[0].Rows.Count != 0;
							if (flag10)
							{
								array[k, 0] = listByVW4.Tables[0].Rows[0]["MyClassId"].ToString();
								array[k, 1] = listByVW4.Tables[0].Rows[0]["UserId"].ToString();
								array[k, 2] = (num.ToString() ?? "");
								text = text + ",'" + array[k, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW5 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and SeatNumber is null and PropertyCode=",
									ArtOrMath.ToString()
								}), "newid()", null);
								bool flag11 = listByVW5 != null && listByVW5.Tables.Count != 0 && listByVW5.Tables[0].Rows.Count != 0;
								if (flag11)
								{
									array[k, 0] = listByVW5.Tables[0].Rows[0]["MyClassId"].ToString();
									array[k, 1] = listByVW5.Tables[0].Rows[0]["UserId"].ToString();
									array[k, 2] = num.ToString();
									text = text + ",'" + array[k, 1] + "'";
									num++;
								}
								else
								{
									bool flag12 = ArtOrMath == 2;
									if (flag12)
									{
										flag = true;
										IsOver = false;
										break;
									}
									flag = true;
									IsOver = true;
									break;
								}
							}
							num2 += 2;
							k++;
						}
					}
					else
					{
						int l = i * MaxColum;
						int num3 = 1;
						while (l < (i + 1) * MaxColum)
						{
							DataSet listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId not in('",
								array[l - 1, 0],
								"','",
								array[l - num3, 0],
								"') and UserId not in(",
								text,
								") and SeatNumber is null and PropertyCode=",
								ArtOrMath.ToString()
							}), "newid()", null);
							bool flag13 = listByVW6.Tables[0].Rows.Count != 0;
							if (flag13)
							{
								array[l, 0] = listByVW6.Tables[0].Rows[0]["MyClassId"].ToString();
								array[l, 1] = listByVW6.Tables[0].Rows[0]["UserId"].ToString();
								array[l, 2] = (num.ToString() ?? "");
								text = text + ",'" + array[l, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW7 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and SeatNumber is null and PropertyCode=",
									ArtOrMath.ToString()
								}), "newid()", null);
								bool flag14 = listByVW7.Tables[0].Rows.Count != 0;
								if (flag14)
								{
									array[l, 0] = listByVW7.Tables[0].Rows[0]["MyClassId"].ToString();
									array[l, 1] = listByVW7.Tables[0].Rows[0]["UserId"].ToString();
									array[l, 2] = num.ToString();
									text = text + ",'" + array[l, 1] + "'";
									num++;
								}
								else
								{
									bool flag15 = ArtOrMath == 2;
									if (flag15)
									{
										flag = true;
										IsOver = false;
										break;
									}
									flag = true;
									IsOver = true;
									break;
								}
							}
							num3 += 2;
							l++;
						}
					}
				}
			}
			int m = 0;
			while (m < MaxColum * MaxRow)
			{
				bool flag16 = array[m, 0] != null;
				if (flag16)
				{
					bool flag17 = array[m, 1].ToString() != "0";
					if (flag17)
					{
						string g = GetRecordByPageOrder.GetModelField("PKC_TestUsers", "TestUserId", string.Concat(new string[]
						{
							"TestId='",
							this.id,
							"'and UserId='",
							array[m, 1],
							"'"
						})).ToString();
						bool flag18 = this.ticketNum > 10000;
						string str;
						if (flag18)
						{
							str = this.ticketNum.ToString();
						}
						else
						{
							str = this.ticketNum.ToString().PadLeft(5, '0');
						}
						this.modeltestusers = this.blltestusers.GetModel(new Guid(g));
						this.modeltestusers.SeatNumber = new int?(int.Parse(array[m, 2]));
						this.modeltestusers.RoomId = new Guid(roomid);
						this.modeltestusers.CreateTime = new DateTime?(createTime);
						this.modeltestusers.TicketNumber = DateTime.Parse(this.modeltests.TestStartDate.ToString()).ToString("yyyyMMdd") + str;
						this.ticketNum++;
						this.blltestusers.Update(this.modeltestusers);
					}
					m++;
				}
				else
				{
					bool flag19 = ArtOrMath == 2;
					bool result;
					if (flag19)
					{
						IsOver = (result = false);
						return result;
					}
					IsOver = (result = true);
					return result;
				}
			}
			return IsOver;
		}

		// Token: 0x04000A5B RID: 2651
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x04000A5C RID: 2652
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x04000A5D RID: 2653
		private YunEdu.BLL.PKC_TestUsers blltestusers = new YunEdu.BLL.PKC_TestUsers();

		// Token: 0x04000A5E RID: 2654
		private YunEdu.Model.PKC_TestUsers modeltestusers = new YunEdu.Model.PKC_TestUsers();

		// Token: 0x04000A5F RID: 2655
		private YunEdu.Model.PKC_Rooms modelrooms = new YunEdu.Model.PKC_Rooms();

		// Token: 0x04000A60 RID: 2656
		private YunEdu.BLL.PKC_Rooms bllrooms = new YunEdu.BLL.PKC_Rooms();

		// Token: 0x04000A61 RID: 2657
		private YunEdu.BLL.JC_Message bllmessage = new YunEdu.BLL.JC_Message();

		// Token: 0x04000A62 RID: 2658
		private string id = "";

		// Token: 0x04000A63 RID: 2659
		public int ticketNum = 1;

		// Token: 0x04000A64 RID: 2660
		protected HtmlForm form1;

		// Token: 0x04000A65 RID: 2661
		protected HtmlInputRadioButton option1;

		// Token: 0x04000A66 RID: 2662
		protected HtmlInputRadioButton option2;

		// Token: 0x04000A67 RID: 2663
		protected HtmlInputRadioButton option3;

		// Token: 0x04000A68 RID: 2664
		protected Button btnInput;
	}
}
