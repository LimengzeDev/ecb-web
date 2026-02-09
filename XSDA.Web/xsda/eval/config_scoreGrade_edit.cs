using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.eval
{
	// Token: 0x02000025 RID: 37
	public class config_scoreGrade_edit : AdminCommonJC
	{
		// Token: 0x06000104 RID: 260 RVA: 0x0001181C File Offset: 0x0000FA1C
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this._strLeiXingCommonTypeId = this._bllCommonType.GetList("TypeValue = 'zhszfd' ").Tables[0].Rows[0][0].ToString();
			this._strXiMuCommonTypeId = this._bllCommonType.GetList("TypeValue = 'fddetail' ").Tables[0].Rows[0][0].ToString();
			this.hidLeiXing.Value = this._strLeiXingCommonTypeId;
			this.hidXiMu.Value = this._strXiMuCommonTypeId;
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
				{
					this.Bind();
					this.hidID.Value = base.Request.QueryString["id"];
					this.tr_dll.Visible = false;
					return;
				}
				if (this.Area_Basic1.CurrentLevel > 3)
				{
					this.BindDDL();
					this.CheckCommonType();
					return;
				}
				GetRecordByPageOrder.BindDropDownList(this.ddlCommonType, null, "", "", "", "请先选择分档类型!", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlCommon, null, "", "", "", "请先添加分档类型!", "");
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000119A4 File Offset: 0x0000FBA4
		private void Bind()
		{
			Guid id = new Guid(base.Request.QueryString["id"]);
			this._modelScoreGrade = this._bllScoreGrade.GetModel(id);
			this.txtStartScore.Text = this._modelScoreGrade.StartScore.ToString();
			this.txtEndScore.Text = this._modelScoreGrade.EndScore.ToString();
			this._strEditTypeId = this._modelScoreGrade.ItemValue;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00011A38 File Offset: 0x0000FC38
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (!this.CheckNum())
			{
				return;
			}
			if (!this.CheckCommon())
			{
				return;
			}
			bool flag;
			if (!string.IsNullOrEmpty(this.hidID.Value))
			{
				this._modelScoreGrade = this._bllScoreGrade.GetModel(new Guid(this.hidID.Value));
				this._modelScoreGrade.SchoolColumnId = this.Area_Basic1.CurrentColumnId;
				this._modelScoreGrade.SchoolColumnPath = this.Area_Basic1.CurrentColumnPath;
				this._modelScoreGrade.StartScore = new int?(int.Parse(this.txtStartScore.Text));
				this._modelScoreGrade.EndScore = new int?(int.Parse(this.txtEndScore.Text));
				flag = this._bllScoreGrade.Update(this._modelScoreGrade);
			}
			else
			{
				this._modelScoreGrade.SchoolColumnId = this.Area_Basic1.CurrentColumnId;
				this._modelScoreGrade.SchoolColumnPath = this.Area_Basic1.CurrentColumnPath;
				this._modelScoreGrade.StartScore = new int?(int.Parse(this.txtStartScore.Text));
				this._modelScoreGrade.EndScore = new int?(int.Parse(this.txtEndScore.Text));
				this._modelScoreGrade.DisplayName = this.ddlCommon.SelectedItem.Text;
				this._modelScoreGrade.ItemValue = this.ddlCommon.SelectedValue;
				flag = this._bllScoreGrade.Add(this._modelScoreGrade);
			}
			if (flag)
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "1", "<script>alert('保存成功！');CloseBox(1);</script>");
				return;
			}
			MessageBox.Show(this, "保存失败，请重试");
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00011BEC File Offset: 0x0000FDEC
		private bool CheckNum()
		{
			bool result = false;
			int num = int.Parse(this.txtStartScore.Text);
			int num2 = int.Parse(this.txtEndScore.Text);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SchoolColumnId = " + this.Area_Basic1.CurrentColumnId);
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				stringBuilder.Append(" AND  ID != '" + base.Request.QueryString["id"].ToString() + "'");
			}
			DataSet list = this._bllScoreGrade.GetList(stringBuilder.ToString());
			DataTable dataTable = list.Tables[0];
			int count = dataTable.Rows.Count;
			if (string.IsNullOrEmpty(this.txtStartScore.Text))
			{
				MessageBox.Show(this, "开始分数不能为空");
			}
			else if (string.IsNullOrEmpty(this.txtEndScore.Text))
			{
				MessageBox.Show(this, "结束分数不能为空");
			}
			else if (string.IsNullOrEmpty(base.Request.QueryString["id"]) && string.IsNullOrEmpty(this.ddlCommon.Text))
			{
				MessageBox.Show(this, "分档显示名称不能为空");
			}
			else if (num2 < 0 || num < 0)
			{
				MessageBox.Show(this, "请输入大于0的分数");
			}
			else if (num < num2)
			{
				if (dataTable.Rows.Count == 0)
				{
					result = true;
				}
				else
				{
					int num3 = 0;
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						int num4 = int.Parse(dataTable.Rows[i][2].ToString());
						int num5 = int.Parse(dataTable.Rows[i][3].ToString());
						if (num <= num5 && num2 >= num4)
						{
							MessageBox.Show(this, "各个分档间分数不能重合，请重新设置");
							num3++;
						}
					}
					if (num3 == 0)
					{
						result = true;
					}
				}
			}
			else
			{
				MessageBox.Show(this, "开始分数要小于结束分数，请重新设置！");
			}
			return result;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00011E08 File Offset: 0x00010008
		private void CheckCommonType()
		{
			string strWhere = "SchoolColumnId = '" + this.Area_Basic1.CurrentColumnId + "'";
			DataTable dataTable = this._bllScoreGrade.GetList(strWhere).Tables[0];
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00011E50 File Offset: 0x00010050
		private bool CheckCommon()
		{
			string selectedValue = this.ddlCommon.SelectedValue;
			string strWhere = string.Concat(new object[]
			{
				"ItemValue = '",
				selectedValue,
				"' and SchoolColumnId='",
				this.Area_Basic1.CurrentColumnId,
				"'"
			});
			DataTable dataTable = this._bllScoreGrade.GetList(strWhere).Tables[0];
			if (dataTable.Rows.Count > 0 && dataTable != null)
			{
				MessageBox.Show(this, "档位选择重复，请重新设置");
				return false;
			}
			return true;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00011EE0 File Offset: 0x000100E0
		private void BindDDL()
		{
			string text = string.Concat(new object[]
			{
				"CommonTypeId='",
				this._strLeiXingCommonTypeId,
				"'  and SchoolColumnId = '",
				this.Area_Basic1.CurrentColumnId,
				"'"
			});
			string dataText = "ItemText";
			string dataValue = "ItemValue";
			string defaultText = "请选择类别";
			if (this._bllCommon.GetList(text).Tables[0].Rows.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlCommon, null, "", dataText, dataValue, "请选择档位", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlCommonType, this._bllCommon.GetList(text + " order by OrderId").Tables[0], "", dataText, dataValue, defaultText, "");
				return;
			}
			GetRecordByPageOrder.BindDropDownList(this.ddlCommonType, null, "", dataText, dataValue, "请先设置分档类型!", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlCommon, null, "", dataText, dataValue, "请先添加分档类型!", "");
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00012000 File Offset: 0x00010200
		private void BindEditDll()
		{
			string text = string.Concat(new object[]
			{
				"CommonTypeId='",
				this._strLeiXingCommonTypeId,
				"'  and SchoolColumnId = '",
				this.Area_Basic1.CurrentColumnId,
				"'"
			});
			string dataText = "ItemText";
			string dataValue = "ItemValue";
			string defaultText = "请选择类别";
			if (this._bllCommon.GetList(text).Tables[0].Rows.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlCommonType, this._bllCommon.GetList(text + " order by OrderId").Tables[0], "", dataText, dataValue, defaultText, "");
			}
			string strWhere = string.Concat(new object[]
			{
				"CommonTypeId='",
				this._strXiMuCommonTypeId,
				"' and ItemValue like '%",
				this._strEditTypeId,
				"%' and ItemValue != '",
				this.ddlCommonType.SelectedValue,
				"' and SchoolColumnId = '",
				this.Area_Basic1.CurrentColumnId,
				"' "
			});
			string dataText2 = "ItemText";
			string dataValue2 = "ItemValue";
			string defaultText2 = "请选择档位";
			if (this._bllCommon.GetList(strWhere).Tables[0].Rows.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlCommon, this._bllCommon.GetList(text + " order by OrderId").Tables[0], "", dataText2, dataValue2, defaultText2, "");
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000121B4 File Offset: 0x000103B4
		protected void ddlCommon_SelectedIndexChanged(object sender, EventArgs e)
		{
			this._strXiMuCommonTypeId = this.hidXiMu.Value;
			this._strLeiXingCommonTypeId = this.hidLeiXing.Value;
			if (string.IsNullOrEmpty(this.ddlCommonType.SelectedValue))
			{
				this.BindDDL();
				return;
			}
			string text = string.Concat(new object[]
			{
				"CommonTypeId='",
				this._strXiMuCommonTypeId,
				"' and ItemValue like '",
				this.ddlCommonType.SelectedValue,
				"%' and ItemValue != '",
				this.ddlCommonType.SelectedValue,
				"' and SchoolColumnId = '",
				this.Area_Basic1.CurrentColumnId,
				"' "
			});
			string dataText = "ItemText";
			string dataValue = "ItemValue";
			string defaultText = "请选择档位";
			if (this._bllCommon.GetList(text).Tables[0].Rows.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlCommon, this._bllCommon.GetList(text + " order by OrderId").Tables[0], "", dataText, dataValue, defaultText, "");
				return;
			}
			this.ddlCommon.Items.Add(new ListItem("请先添加分档细目", ""));
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00012308 File Offset: 0x00010508
		protected void Area_Basic1_SchoolSelectChanged(object sender, EventArgs e)
		{
			this.BindDDL();
			this.CheckCommonType();
		}

		// Token: 0x040001E1 RID: 481
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040001E2 RID: 482
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040001E3 RID: 483
		private XSDA.Model.DA_Config_ScoreGrade _modelScoreGrade = new XSDA.Model.DA_Config_ScoreGrade();

		// Token: 0x040001E4 RID: 484
		private XSDA.BLL.DA_Config_ScoreGrade _bllScoreGrade = new XSDA.BLL.DA_Config_ScoreGrade();

		// Token: 0x040001E5 RID: 485
		private XSDA.Model.DA_ZD_Common _modelCommon = new XSDA.Model.DA_ZD_Common();

		// Token: 0x040001E6 RID: 486
		private XSDA.BLL.DA_ZD_Common _bllCommon = new XSDA.BLL.DA_ZD_Common();

		// Token: 0x040001E7 RID: 487
		private XSDA.Model.DA_ZD_CommonType _modelCommonType = new XSDA.Model.DA_ZD_CommonType();

		// Token: 0x040001E8 RID: 488
		private XSDA.BLL.DA_ZD_CommonType _bllCommonType = new XSDA.BLL.DA_ZD_CommonType();

		// Token: 0x040001E9 RID: 489
		public string _strCommonTypeId;

		// Token: 0x040001EA RID: 490
		public string _strXiMuCommonTypeId;

		// Token: 0x040001EB RID: 491
		public string _strLeiXingCommonTypeId;

		// Token: 0x040001EC RID: 492
		public string _strEditTypeId;

		// Token: 0x040001ED RID: 493
		protected HtmlForm form1;

		// Token: 0x040001EE RID: 494
		protected HtmlTableRow area;

		// Token: 0x040001EF RID: 495
		protected Area_Basic Area_Basic1;

		// Token: 0x040001F0 RID: 496
		protected CustomValidator CustomValidator1;

		// Token: 0x040001F1 RID: 497
		protected TextBox txtStartScore;

		// Token: 0x040001F2 RID: 498
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040001F3 RID: 499
		protected TextBox txtEndScore;

		// Token: 0x040001F4 RID: 500
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040001F5 RID: 501
		protected HtmlTableRow tr_dll;

		// Token: 0x040001F6 RID: 502
		protected DropDownList ddlCommonType;

		// Token: 0x040001F7 RID: 503
		protected DropDownList ddlCommon;

		// Token: 0x040001F8 RID: 504
		protected Button btnSubmit;

		// Token: 0x040001F9 RID: 505
		protected HiddenField hidID;

		// Token: 0x040001FA RID: 506
		protected HiddenField hidLeiXing;

		// Token: 0x040001FB RID: 507
		protected HiddenField hidXiMu;
	}
}
