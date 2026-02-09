using System;
using System.Collections.Generic;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using NXWRZ.BLL;
using NXWRZ.Common;
using NXWRZ.Model;
using YunEdu.Authority;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000010 RID: 16
	public class nxwrz_bracket_item : AdminCommonJC
	{
		// Token: 0x06000063 RID: 99 RVA: 0x0000C620 File Offset: 0x0000A820
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.Id);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["BracketID"]))
			{
				Guid.TryParse(base.Request.QueryString["BracketID"], out this.BracketId);
			}
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000C6B8 File Offset: 0x0000A8B8
		public void Show()
		{
			if (this.Id != Guid.Empty)
			{
				this.model_items = this.bll_items.GetModel(this.Id);
				this.model_bracket = this.bll_bracket.GetModel(this.BracketId);
				if (this.model_items != null && this.model_bracket != null)
				{
					if (Convert.ToInt32(this.model_items.ItemType) == 1)
					{
						this.rbtnSortType_1.Text = "获得分数越低，分档得分越高";
						this.rbtnSortType_2.Text = "获得分数越高，分档得分越高";
					}
					this.lblItemName.Text = this.model_items.Description;
					this.lblBracketName.Text = this.model_bracket.Name;
					if (!string.IsNullOrEmpty(this.model_items.SortType))
					{
						Convert.ToInt32(this.model_items.SortType);
						if (this.model_items.SortType == "0")
						{
							this.rbtnSortType_1.Checked = true;
							return;
						}
						if (this.model_items.SortType == "1")
						{
							this.rbtnSortType_2.Checked = true;
						}
					}
				}
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000C7E8 File Offset: 0x0000A9E8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = false;
				this.bll_bracket_item.DeleteByItem(this.Id, this.BracketId);
				this.model_items = this.bll_items.GetModel(this.Id);
				if (this.model_items != null)
				{
					if (this.rbtnSortType_1.Checked)
					{
						this.model_items.SortType = Convert.ToInt32(CommonEnum.SortType.sx).ToString();
					}
					else
					{
						this.model_items.SortType = Convert.ToInt32(CommonEnum.SortType.jx).ToString();
					}
					this.bll_items.Update(this.model_items);
				}
				List<NXWRZ.Model.nxwrz_bracket_item> list = JsonConvert.DeserializeObject<List<NXWRZ.Model.nxwrz_bracket_item>>(this.inrwid.Value);
				if (list != null && list.Count > 0)
				{
					foreach (NXWRZ.Model.nxwrz_bracket_item nxwrz_bracket_item in list)
					{
						this.model_bracket_item = new NXWRZ.Model.nxwrz_bracket_item();
						this.model_bracket_item.ItemId = this.Id;
						this.model_bracket_item.ColumnId = new int?(base.modelAreaUser.ColumnID);
						this.model_bracket_item.ColumnPath = base.modelAreaUser.ColumnPath;
						this.model_bracket_item.BracketId = this.BracketId;
						this.model_bracket_item.Rate = nxwrz_bracket_item.Rate;
						this.model_bracket_item.Score = nxwrz_bracket_item.Score;
						this.model_bracket_item.Creator = new Guid(base.UserId);
						this.model_bracket_item.CreateTime = new DateTime?(DateTime.Now);
						flag = this.bll_bracket_item.Add(this.model_bracket_item);
					}
				}
				if (flag)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功！');ColseWindow();</script>");
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x04000092 RID: 146
		public Guid Id = Guid.Empty;

		// Token: 0x04000093 RID: 147
		public Guid BracketId = Guid.Empty;

		// Token: 0x04000094 RID: 148
		private NXWRZ.Model.nxwrz_bracket model_bracket = new NXWRZ.Model.nxwrz_bracket();

		// Token: 0x04000095 RID: 149
		private NXWRZ.BLL.nxwrz_bracket bll_bracket = new NXWRZ.BLL.nxwrz_bracket();

		// Token: 0x04000096 RID: 150
		private NXWRZ.Model.nxwrz_items model_items = new NXWRZ.Model.nxwrz_items();

		// Token: 0x04000097 RID: 151
		private NXWRZ.BLL.nxwrz_items bll_items = new NXWRZ.BLL.nxwrz_items();

		// Token: 0x04000098 RID: 152
		private NXWRZ.Model.nxwrz_bracket_item model_bracket_item = new NXWRZ.Model.nxwrz_bracket_item();

		// Token: 0x04000099 RID: 153
		private NXWRZ.BLL.nxwrz_bracket_item bll_bracket_item = new NXWRZ.BLL.nxwrz_bracket_item();

		// Token: 0x0400009A RID: 154
		protected HtmlForm form1;

		// Token: 0x0400009B RID: 155
		protected Label lblItemName;

		// Token: 0x0400009C RID: 156
		protected Panel pnlszOrder;

		// Token: 0x0400009D RID: 157
		protected RadioButton rbtnSortType_1;

		// Token: 0x0400009E RID: 158
		protected RadioButton rbtnSortType_2;

		// Token: 0x0400009F RID: 159
		protected Label lblmsg;

		// Token: 0x040000A0 RID: 160
		protected Panel pnlszBracket;

		// Token: 0x040000A1 RID: 161
		protected Label lblBracketName;

		// Token: 0x040000A2 RID: 162
		protected HyperLink btnAdd;

		// Token: 0x040000A3 RID: 163
		protected Button btnSubmit;

		// Token: 0x040000A4 RID: 164
		protected Button btnExit;

		// Token: 0x040000A5 RID: 165
		protected HtmlInputHidden inrwid;

		// Token: 0x040000A6 RID: 166
		protected HtmlInputHidden inIndex;
	}
}
