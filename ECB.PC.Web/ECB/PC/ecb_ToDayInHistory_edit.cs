using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000071 RID: 113
	public class ecb_ToDayInHistory_edit : AdminCommonJC
	{
		// Token: 0x060002C1 RID: 705 RVA: 0x00033734 File Offset: 0x00031934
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

		// Token: 0x060002C2 RID: 706 RVA: 0x0003379C File Offset: 0x0003199C
		public void Show()
		{
			this.modelToDayInHistory = this.bllToDayInHistory.GetModel(this.Id);
			bool flag = this.modelToDayInHistory != null;
			if (flag)
			{
				this.txtTitle.Text = this.modelToDayInHistory.Title;
				this.txtToDay.Text = this.modelToDayInHistory.ToDay.ToString("MM-dd");
				this.txtZhaiYao.Text = this.modelToDayInHistory.ZhaiYao;
				this.txtContents.Text = this.modelToDayInHistory.Content;
				this.txtImgPath.Text = this.modelToDayInHistory.ImgUrl;
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00033854 File Offset: 0x00031A54
		protected void btnSave_Click(object sender, EventArgs e)
		{
			bool flag = string.IsNullOrEmpty(this.txtContents.Text.Trim());
			if (flag)
			{
				MessageBox.ResponseScript(this, "layer.msg('请填写内容描述！')");
			}
			else
			{
				ECB.PC.BLL.ecb_ToDayInHistory ecb_ToDayInHistory = this.bllToDayInHistory;
				string[] array = new string[7];
				array[0] = " ColumnId=";
				array[1] = base.modelAreaUser.ColumnID.ToString();
				array[2] = "  and Title='";
				array[3] = this.txtTitle.Text.Trim();
				array[4] = "' and Id!='";
				int num = 5;
				Guid id = this.Id;
				array[num] = id.ToString();
				array[6] = "' ";
				bool flag2 = ecb_ToDayInHistory.GetRecordCount(string.Concat(array)) > 0;
				if (flag2)
				{
					MessageBox.ResponseScript(this, "layer.msg('文摘标题存在重复，请修改！')");
				}
				else
				{
					bool flag3 = this.Id != Guid.Empty;
					if (flag3)
					{
						this.modelToDayInHistory = this.bllToDayInHistory.GetModel(this.Id);
						bool flag4 = this.modelToDayInHistory != null;
						if (flag4)
						{
							this.modelToDayInHistory.Title = StringHelper.FilterIllegalWords(this.txtTitle.Text.Trim());
							this.modelToDayInHistory.ToDay = Convert.ToDateTime(DateTime.Now.Year.ToString() + "-" + this.txtToDay.Text);
							this.modelToDayInHistory.ColumnId = base.modelAreaUser.ColumnID;
							this.modelToDayInHistory.ColumnPath = base.modelAreaUser.ColumnPath;
							this.modelToDayInHistory.RecordUserId = new Guid(base.UserId);
							this.modelToDayInHistory.RecordDate = DateTime.Now;
							bool flag5 = !string.IsNullOrEmpty(this.hidImageUrl.Value.Trim());
							if (flag5)
							{
								this.modelToDayInHistory.ImgUrl = this.hidImageUrl.Value.Trim();
							}
							bool flag6 = !string.IsNullOrEmpty(this.txtZhaiYao.Text.Trim());
							if (flag6)
							{
								this.modelToDayInHistory.ZhaiYao = StringHelper.FilterIllegalWords(this.txtZhaiYao.Text.Trim());
							}
							else
							{
								bool flag7 = !string.IsNullOrEmpty(this.txtContents.Text);
								if (flag7)
								{
									bool flag8 = this.txtContents.Text.Length > 255;
									if (flag8)
									{
										this.modelToDayInHistory.ZhaiYao = StringHelper.FilterIllegalWords(this.txtContents.Text).Substring(0, 255);
									}
									else
									{
										this.modelToDayInHistory.ZhaiYao = StringHelper.FilterIllegalWords(this.txtContents.Text);
									}
								}
							}
							bool flag9 = !string.IsNullOrEmpty(this.txtContents.Text.Trim());
							if (flag9)
							{
								this.modelToDayInHistory.Content = StringHelper.FilterIllegalWords(this.txtContents.Text.Trim());
							}
							bool flag10 = this.bllToDayInHistory.Update(this.modelToDayInHistory);
							if (flag10)
							{
								MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
							}
							else
							{
								MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
							}
						}
					}
					else
					{
						this.modelToDayInHistory = new ECB.PC.Model.ecb_ToDayInHistory();
						this.modelToDayInHistory.Title = StringHelper.FilterIllegalWords(this.txtTitle.Text.Trim());
						this.modelToDayInHistory.ToDay = Convert.ToDateTime(DateTime.Now.Year.ToString() + "-" + this.txtToDay.Text);
						this.modelToDayInHistory.ColumnId = base.modelAreaUser.ColumnID;
						this.modelToDayInHistory.ColumnPath = base.modelAreaUser.ColumnPath;
						this.modelToDayInHistory.RecordUserId = new Guid(base.UserId);
						this.modelToDayInHistory.RecordDate = DateTime.Now;
						bool flag11 = !string.IsNullOrEmpty(this.hidImageUrl.Value.Trim());
						if (flag11)
						{
							this.modelToDayInHistory.ImgUrl = this.hidImageUrl.Value.Trim();
						}
						bool flag12 = !string.IsNullOrEmpty(this.txtZhaiYao.Text.Trim());
						if (flag12)
						{
							this.modelToDayInHistory.ZhaiYao = StringHelper.FilterIllegalWords(this.txtZhaiYao.Text.Trim());
						}
						else
						{
							bool flag13 = !string.IsNullOrEmpty(this.txtContents.Text);
							if (flag13)
							{
								bool flag14 = this.txtContents.Text.Length > 255;
								if (flag14)
								{
									this.modelToDayInHistory.ZhaiYao = StringHelper.FilterIllegalWords(this.txtContents.Text).Substring(0, 255);
								}
								else
								{
									this.modelToDayInHistory.ZhaiYao = StringHelper.FilterIllegalWords(this.txtContents.Text);
								}
							}
						}
						bool flag15 = !string.IsNullOrEmpty(this.txtContents.Text.Trim());
						if (flag15)
						{
							this.modelToDayInHistory.Content = StringHelper.FilterIllegalWords(this.txtContents.Text.Trim());
						}
						bool flag16 = this.bllToDayInHistory.Add(this.modelToDayInHistory);
						if (flag16)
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
		}

		// Token: 0x040005C7 RID: 1479
		private ECB.PC.Model.ecb_ToDayInHistory modelToDayInHistory = new ECB.PC.Model.ecb_ToDayInHistory();

		// Token: 0x040005C8 RID: 1480
		private ECB.PC.BLL.ecb_ToDayInHistory bllToDayInHistory = new ECB.PC.BLL.ecb_ToDayInHistory();

		// Token: 0x040005C9 RID: 1481
		public Guid Id = Guid.Empty;

		// Token: 0x040005CA RID: 1482
		protected HtmlForm form1;

		// Token: 0x040005CB RID: 1483
		protected TextBox txtTitle;

		// Token: 0x040005CC RID: 1484
		protected TextBox txtToDay;

		// Token: 0x040005CD RID: 1485
		protected TextBox txtImgPath;

		// Token: 0x040005CE RID: 1486
		protected HtmlInputFile uploadify;

		// Token: 0x040005CF RID: 1487
		protected HiddenField hidColumnId;

		// Token: 0x040005D0 RID: 1488
		protected HiddenField hidImageUrl;

		// Token: 0x040005D1 RID: 1489
		protected TextBox txtZhaiYao;

		// Token: 0x040005D2 RID: 1490
		protected TextBox txtContents;

		// Token: 0x040005D3 RID: 1491
		protected Button btnSave;
	}
}
