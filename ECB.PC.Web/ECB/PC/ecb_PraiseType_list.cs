using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000048 RID: 72
	public class ecb_PraiseType_list : AdminCommonJC
	{
		// Token: 0x060001B9 RID: 441 RVA: 0x00020268 File Offset: 0x0001E468
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				bool flag2 = new ECB.PC.BLL.Ecb_PraiseType().GetRecordCount("ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'") <= 0;
				if (flag2)
				{
					this.btnDefault.Visible = true;
				}
				this.BindShowCount();
				this.BindLevel();
				this.Bind();
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x000202E0 File Offset: 0x0001E4E0
		public void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlShowCount.SelectedValue);
			string text = "Ecb_PraiseType ";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, this.strWhere(), null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.strWhere(), "OrderId", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00020370 File Offset: 0x0001E570
		public void BindLevel()
		{
			DataTable dt = this.bllPraiseType.GetList(string.Concat(new string[]
			{
				" ParentId='",
				Guid.Empty.ToString(),
				"' AND ColumnId='",
				base.modelAreaUser.ColumnID.ToString(),
				"' ORDER BY OrderId"
			})).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlLevel, dt, "", "Name", "ID", "请选择类别", "-1");
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0002040C File Offset: 0x0001E60C
		private string strWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			stringBuilder.Append(" and ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'");
			bool flag = !string.IsNullOrEmpty(this.ddlLevel.SelectedValue) && this.ddlLevel.SelectedValue != "-1";
			if (flag)
			{
				stringBuilder.Append(" and ParentId='" + this.ddlLevel.SelectedValue + "'");
			}
			bool flag2 = !string.IsNullOrEmpty(this.txtKeywords.Text.Trim());
			if (flag2)
			{
				stringBuilder.Append(" and charindex('" + DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()) + "',Name)>0");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000204F4 File Offset: 0x0001E6F4
		private void BindShowCount()
		{
			this.ddlShowCount.Items.Add(new ListItem("10", "10"));
			this.ddlShowCount.Items.Add(new ListItem("25", "25"));
			this.ddlShowCount.Items.Add(new ListItem("50", "50"));
			this.ddlShowCount.Items.Add(new ListItem("100", "100"));
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00020584 File Offset: 0x0001E784
		public string NewsCategoryName(string Name, Guid ParentId)
		{
			bool flag = ParentId == Guid.Empty;
			string text;
			if (flag)
			{
				text = Name;
			}
			else
			{
				text = "&nbsp;&nbsp;&nbsp;" + Name;
			}
			bool flag2 = text.Length > 50;
			if (flag2)
			{
				text.Substring(0, 50);
			}
			return text;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000205D8 File Offset: 0x0001E7D8
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = Convert.ToInt32(e.CommandArgument);
			Guid guid = new Guid(this.gvInfo.DataKeys[index][0].ToString());
			bool flag = e.CommandName == "Up";
			if (flag)
			{
				this.bllPraiseType.MoveUp(guid);
				this.Bind();
			}
			else
			{
				bool flag2 = e.CommandName == "Down";
				if (flag2)
				{
					this.bllPraiseType.MoveDown(guid);
					this.Bind();
				}
			}
			bool flag3 = e.CommandName == "Del";
			if (flag3)
			{
				ECB.PC.BLL.Ecb_PraiseType ecb_PraiseType = this.bllPraiseType;
				string str = "ParentId='";
				Guid guid2 = guid;
				bool flag4 = ecb_PraiseType.GetRecordCount(str + guid2.ToString() + "'") > 0;
				if (flag4)
				{
					MessageBox.ResponseScript(this, "showMessage('false','存在子节点，请先清空子节点！',0)");
				}
				else
				{
					ECB.PC.BLL.ecb_Praise ecb_Praise = this.bllPraise;
					string[] array = new string[5];
					array[0] = "TypeId = '";
					int num = 1;
					guid2 = guid;
					array[num] = guid2.ToString();
					array[2] = "' AND  ColumnId = '";
					array[3] = base.modelAreaUser.ColumnID.ToString();
					array[4] = "'";
					bool flag5 = ecb_Praise.GetList(string.Concat(array)).Tables[0].Rows.Count > 0;
					if (flag5)
					{
						MessageBox.ResponseScript(this, "showMessage('false','该类别下存在表扬，请删除表扬列表中的数据后再删除栏目！',0)");
					}
					else
					{
						bool flag6 = this.bllPraiseType.Delete(guid);
						if (flag6)
						{
							MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
							this.Bind();
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','删除失败！',2)");
						}
					}
				}
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00020787 File Offset: 0x0001E987
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00020787 File Offset: 0x0001E987
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00020794 File Offset: 0x0001E994
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbnUp");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("lbnDown");
				LinkButton linkButton3 = e.Row.FindControl("lbDel") as LinkButton;
				linkButton3.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton2.CommandArgument = e.Row.RowIndex.ToString();
				linkButton3.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否真的要删除该类型！');");
				this.modelPraiseType = this.bllPraiseType.GetModel(new Guid(dataRowView["Id"].ToString()));
				bool flag2 = this.bllPraiseType.GetRecordCount(" ParentId='" + new Guid(dataRowView["Id"].ToString()).ToString() + "'") > 0;
				if (flag2)
				{
					linkButton3.Visible = false;
				}
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("hlkAdd");
				Guid a = new Guid(dataRowView["ParentId"].ToString());
				bool flag3 = a != Guid.Empty;
				if (flag3)
				{
					hyperLink.Visible = false;
				}
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00020787 File Offset: 0x0001E987
		protected void ddlLevel_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00020787 File Offset: 0x0001E987
		protected void ddlShowCount_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0002093C File Offset: 0x0001EB3C
		protected void btnDefault_Click(object sender, EventArgs e)
		{
			bool flag = new ECB.PC.BLL.Ecb_PraiseType().GetRecordCount("ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'") <= 0;
			if (flag)
			{
				Guid guid = Guid.NewGuid();
				this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
				this.modelPraiseType.ID = guid;
				this.modelPraiseType.Name = "德";
				this.modelPraiseType.ParentId = Guid.Empty;
				this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
				this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelPraiseType.ImgPath = "/userfiles/images/42477/cefbdf1b-e94e-4ea1-a073-032be9416a64/2019/07//2019724155742744.png";
				bool flag2 = this.bllPraiseType.UP_Add(this.modelPraiseType);
				if (flag2)
				{
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "彬彬有礼";
					this.modelPraiseType.ParentId = guid;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988153457815.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "拾金不昧";
					this.modelPraiseType.ParentId = guid;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988153528634.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "帮助他人";
					this.modelPraiseType.ParentId = guid;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988153549872.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "严以律己";
					this.modelPraiseType.ParentId = guid;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//20198815368152.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "态度端正";
					this.modelPraiseType.ParentId = guid;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988153624936.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "尊敬师长";
					this.modelPraiseType.ParentId = guid;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988153641368.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "不骄不躁";
					this.modelPraiseType.ParentId = guid;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988153653451.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
				}
				Guid guid2 = Guid.NewGuid();
				this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
				this.modelPraiseType.ID = guid2;
				this.modelPraiseType.Name = "智";
				this.modelPraiseType.ParentId = Guid.Empty;
				this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
				this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelPraiseType.ImgPath = "/userfiles/images/42477/cefbdf1b-e94e-4ea1-a073-032be9416a64/2019/07//201972417294943.png";
				bool flag3 = this.bllPraiseType.UP_Add(this.modelPraiseType);
				if (flag3)
				{
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "作业认真";
					this.modelPraiseType.ParentId = guid2;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988153720150.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "积极发言";
					this.modelPraiseType.ParentId = guid2;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988153737289.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "注意力集中";
					this.modelPraiseType.ParentId = guid2;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988153834455.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "成绩进步";
					this.modelPraiseType.ParentId = guid2;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988153850936.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "学习主动";
					this.modelPraiseType.ParentId = guid2;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988153924748.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "勤奋好学";
					this.modelPraiseType.ParentId = guid2;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//20198815394938.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
				}
				Guid guid3 = Guid.NewGuid();
				this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
				this.modelPraiseType.ID = guid3;
				this.modelPraiseType.Name = "体";
				this.modelPraiseType.ParentId = Guid.Empty;
				this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
				this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelPraiseType.ImgPath = "/userfiles/images/42477/cefbdf1b-e94e-4ea1-a073-032be9416a64/2019/07//201972417308994.png";
				bool flag4 = this.bllPraiseType.UP_Add(this.modelPraiseType);
				if (flag4)
				{
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "运动健将";
					this.modelPraiseType.ParentId = guid3;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/cefbdf1b-e94e-4ea1-a073-032be9416a64/2019/07//201972417308994.png";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "热爱运动";
					this.modelPraiseType.ParentId = guid3;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988154112724.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "坚持运动";
					this.modelPraiseType.ParentId = guid3;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988154132485.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "精神抖擞";
					this.modelPraiseType.ParentId = guid3;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988154149781.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
				}
				Guid guid4 = Guid.NewGuid();
				this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
				this.modelPraiseType.ID = guid4;
				this.modelPraiseType.Name = "美";
				this.modelPraiseType.ParentId = Guid.Empty;
				this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
				this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelPraiseType.ImgPath = "/userfiles/images/42477/cefbdf1b-e94e-4ea1-a073-032be9416a64/2019/07//2019724173026769.png";
				bool flag5 = this.bllPraiseType.UP_Add(this.modelPraiseType);
				if (flag5)
				{
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "独具慧眼";
					this.modelPraiseType.ParentId = guid4;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988154216916.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "有品位";
					this.modelPraiseType.ParentId = guid4;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//20198815431950.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "欣赏能力强";
					this.modelPraiseType.ParentId = guid4;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988154324857.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "精神抖擞";
					this.modelPraiseType.ParentId = guid4;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988154338567.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
				}
				Guid guid5 = Guid.NewGuid();
				this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
				this.modelPraiseType.ID = guid5;
				this.modelPraiseType.Name = "劳";
				this.modelPraiseType.ParentId = Guid.Empty;
				this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
				this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelPraiseType.ImgPath = "/userfiles/images/42477/cefbdf1b-e94e-4ea1-a073-032be9416a64/2019/07//2019724173042804.png";
				bool flag6 = this.bllPraiseType.UP_Add(this.modelPraiseType);
				if (flag6)
				{
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "值日认真";
					this.modelPraiseType.ParentId = guid5;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//2019881544382.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "热爱劳动";
					this.modelPraiseType.ParentId = guid5;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988154425495.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "勤俭节约";
					this.modelPraiseType.ParentId = guid5;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988154439267.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = "吃苦耐劳";
					this.modelPraiseType.ParentId = guid5;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelPraiseType.ImgPath = "/userfiles/images/42477/3ebfeb79-c879-4fdc-b56b-393c927f854a/2019/08//201988154451551.jpg";
					this.bllPraiseType.UP_Add(this.modelPraiseType);
				}
			}
		}

		// Token: 0x040003DB RID: 987
		private ECB.PC.Model.Ecb_PraiseType modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();

		// Token: 0x040003DC RID: 988
		private ECB.PC.BLL.Ecb_PraiseType bllPraiseType = new ECB.PC.BLL.Ecb_PraiseType();

		// Token: 0x040003DD RID: 989
		private ECB.PC.BLL.ecb_Praise bllPraise = new ECB.PC.BLL.ecb_Praise();

		// Token: 0x040003DE RID: 990
		protected HtmlForm form1;

		// Token: 0x040003DF RID: 991
		protected Panel pnlPage;

		// Token: 0x040003E0 RID: 992
		protected Panel PnlJSearch;

		// Token: 0x040003E1 RID: 993
		protected DropDownList ddlShowCount;

		// Token: 0x040003E2 RID: 994
		protected DropDownList ddlLevel;

		// Token: 0x040003E3 RID: 995
		protected TextBox txtKeywords;

		// Token: 0x040003E4 RID: 996
		protected Button btnSearch;

		// Token: 0x040003E5 RID: 997
		protected Button btnDefault;

		// Token: 0x040003E6 RID: 998
		protected GridView gvInfo;

		// Token: 0x040003E7 RID: 999
		protected AspNetPager AspNetPager1;
	}
}
