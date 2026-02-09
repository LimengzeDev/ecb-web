using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.report
{
	// Token: 0x02000081 RID: 129
	public class report_config : AdminCommonJC
	{
		// Token: 0x06000315 RID: 789 RVA: 0x00037D28 File Offset: 0x00035F28
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["AppId"]))
			{
				this._appId = new Guid(base.Request.QueryString["AppId"]);
				this.hidAppId.Value = this._appId.ToString();
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ColumnId"]))
			{
				this._cloumnId = int.Parse(base.Request.QueryString["ColumnId"]);
				this.hidColumnId.Value = this._cloumnId.ToString();
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ReportCode"]))
			{
				this._ReportCode = int.Parse(base.Request.QueryString["ReportCode"]);
				this.hidReportCode.Value = this._ReportCode.ToString();
			}
			if (!base.IsPostBack && this._ReportCode > 0)
			{
				this.InitData();
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00037E48 File Offset: 0x00036048
		private void InitData()
		{
			CodeTable.BindDropDownList(this.ddlDataType, typeof(CodeTable.RtDataType));
			CodeTable.BindDropDownList(this.ddlDisplayType, typeof(CodeTable.RtParamDisplayType));
			this.model_report_subsys = this.bll_report_subsys.GetModel(this._appId, this._cloumnId, this._ReportCode);
			if (this.model_report_subsys != null)
			{
				this.lblRepairCode.Text = this.model_report_subsys.ReportCode.ToString();
				this.lblReportName.Text = this.model_report_subsys.ReportName;
				this.model_report_data = this.bll_report_data.GetModel(this._appId, this._cloumnId, this.model_report_subsys.ReportCode);
				if (this.model_report_data != null)
				{
					this.txtDisplayReportName.Text = this.model_report_data.ReportName;
					this.txtTemplate.Text = this.model_report_data.ReportTemplate;
					this.txtSql.Text = this.model_report_data.ReportSql;
				}
				List<YunEdu.Model.rt_report_params> modelList = this.bll_report_params.GetModelList(0, string.Concat(new object[]
				{
					"AppId='",
					this.model_report_subsys.AppId,
					"' AND ColumnId=",
					this.model_report_subsys.ColumnId,
					" AND ReportCode=",
					this.model_report_subsys.ReportCode
				}), "SortId,ParamName");
				this.hidParams.Value = JsonConvert.SerializeObject(modelList);
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00038008 File Offset: 0x00036208
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.model_report_subsys = this.bll_report_subsys.GetModel(this._appId, this._cloumnId, this._ReportCode);
			if (this.model_report_subsys != null)
			{
				Dictionary<string, Regex> dictionary = new Dictionary<string, Regex>
				{
					{
						"delete",
						new Regex("(?<undelete>\\bdelete\\b\\s+\\bfrom\\b\\s+#\\s*\\w+)|(?<undelete>\\bdelete\\b\\s+#\\s*\\w+)|(?<delete>\\bdelete\\b\\s+\\bfrom\\b\\s+[^#]\\s*\\w+)|(?<delete>\\bdelete\\b\\s+\\w+)", RegexOptions.IgnoreCase)
					},
					{
						"drop",
						new Regex("(?<undrop>\\bdrop\\b\\s+\\btable\\b\\s+#\\s*\\w+)|(?<undrop>\\bdrop\\b\\s+#\\s*\\w+)|(?<drop>\\bdrop\\b\\s+\\btable\\b\\s+[^#]\\s*\\w+)|(?<drop>\\bdrop\\b\\s+\\w+)", RegexOptions.IgnoreCase)
					},
					{
						"truncate",
						new Regex("(?<untruncate>\\btruncate\\b\\s+\\btable\\b\\s+#\\s*\\w+)|(?<untruncate>\\btruncate\\b\\s+#\\s*\\w+)|(?<truncate>\\btruncate\\b\\s+\\btable\\b\\s+[^#]\\s*\\w+)|(?<truncate>\\btruncate\\b\\s+\\w+)", RegexOptions.IgnoreCase)
					},
					{
						"insert",
						new Regex("(?<uninsert>\\binsert\\b\\s+\\binto\\b\\s+#\\s*\\w+)|(?<uninsert>\\binsert\\b\\s+#\\s*\\w+)|(?<insert>\\binsert\\b\\s+\\binto\\b\\s+[^#]\\s*\\w+)|(?<insert>\\binsert\\b\\s+\\w+)", RegexOptions.IgnoreCase)
					}
				};
				string input = this.txtSql.Text.Trim();
				bool flag = true;
				using (Dictionary<string, Regex>.Enumerator enumerator = dictionary.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, Regex> item = enumerator.Current;
						KeyValuePair<string, Regex> item3 = item;
						MatchCollection matchCollection = item3.Value.Matches(input);
						if (matchCollection.Count > 0)
						{
							List<Match> source = matchCollection.Cast<Match>().ToList<Match>();
							IEnumerable<Match> source2 = source.Where(delegate(Match match)
							{
								GroupCollection groups = match.Groups;
								KeyValuePair<string, Regex> item2 = item;
								return groups[item2.Key].Success;
							});
							if (source2.Count<Match>() > 0)
							{
								flag = false;
								break;
							}
						}
					}
				}
				if (!flag)
				{
					MessageBox.ResponseScript(this, "layer.msg('数据源SQL包含不安全语法，请仔细检查！')");
					return;
				}
				this.model_report_data = new YunEdu.Model.rt_report_data();
				this.model_report_data.AppId = this.model_report_subsys.AppId;
				this.model_report_data.ColumnId = this.model_report_subsys.ColumnId;
				this.model_report_data.ColumnPath = this.model_report_subsys.ColumnPath;
				this.model_report_data.ReportCode = this.model_report_subsys.ReportCode;
				this.model_report_data.ReportName = this.txtDisplayReportName.Text.Trim();
				this.model_report_data.ReportTemplate = this.txtTemplate.Text.Trim();
				this.model_report_data.ReportSql = this.txtSql.Text.Trim();
				YunEdu.Model.rt_report_data model = this.bll_report_data.GetModel(this._appId, this._cloumnId, this.model_report_subsys.ReportCode);
				if (model != null)
				{
					this.model_report_data.ID = model.ID;
					this.bll_report_data.Update(this.model_report_data);
				}
				else
				{
					this.bll_report_data.Add(this.model_report_data);
				}
				List<YunEdu.Model.rt_report_params> modelList = this.bll_report_params.GetModelList(0, string.Concat(new object[]
				{
					"AppId='",
					this.model_report_subsys.AppId,
					"' AND ColumnId=",
					this.model_report_subsys.ColumnId,
					" AND ReportCode=",
					this.model_report_subsys.ReportCode
				}), "SortId,ParamName");
				this.hidParams.Value = JsonConvert.SerializeObject(modelList);
				MessageBox.ResponseScript(this, "layer.msg('保存成功！')");
			}
		}

		// Token: 0x04000613 RID: 1555
		private YunEdu.Model.rt_report_subsys model_report_subsys = new YunEdu.Model.rt_report_subsys();

		// Token: 0x04000614 RID: 1556
		private YunEdu.Model.rt_report_data model_report_data = new YunEdu.Model.rt_report_data();

		// Token: 0x04000615 RID: 1557
		private YunEdu.BLL.rt_report_data bll_report_data = new YunEdu.BLL.rt_report_data();

		// Token: 0x04000616 RID: 1558
		private YunEdu.BLL.rt_report_params bll_report_params = new YunEdu.BLL.rt_report_params();

		// Token: 0x04000617 RID: 1559
		private YunEdu.BLL.rt_report_subsys bll_report_subsys = new YunEdu.BLL.rt_report_subsys();

		// Token: 0x04000618 RID: 1560
		private Guid _appId;

		// Token: 0x04000619 RID: 1561
		private int _cloumnId;

		// Token: 0x0400061A RID: 1562
		private int _ReportCode;

		// Token: 0x0400061B RID: 1563
		protected HtmlForm form1;

		// Token: 0x0400061C RID: 1564
		protected Label lblRepairCode;

		// Token: 0x0400061D RID: 1565
		protected Label lblReportName;

		// Token: 0x0400061E RID: 1566
		protected TextBox txtDisplayReportName;

		// Token: 0x0400061F RID: 1567
		protected TextBox txtTemplate;

		// Token: 0x04000620 RID: 1568
		protected TextBox txtSql;

		// Token: 0x04000621 RID: 1569
		protected Button btnSubmit;

		// Token: 0x04000622 RID: 1570
		protected TextBox txtParamName;

		// Token: 0x04000623 RID: 1571
		protected TextBox txtParamLabel;

		// Token: 0x04000624 RID: 1572
		protected DropDownList ddlDataType;

		// Token: 0x04000625 RID: 1573
		protected TextBox txtDefaultValue;

		// Token: 0x04000626 RID: 1574
		protected TextBox txtLogicName;

		// Token: 0x04000627 RID: 1575
		protected DropDownList ddlDisplayType;

		// Token: 0x04000628 RID: 1576
		protected TextBox txtParamDataSql;

		// Token: 0x04000629 RID: 1577
		protected TextBox txtLinkParamId;

		// Token: 0x0400062A RID: 1578
		protected TextBox txtGlobalVar;

		// Token: 0x0400062B RID: 1579
		protected TextBox txtSortId;

		// Token: 0x0400062C RID: 1580
		protected HiddenField hidParamId;

		// Token: 0x0400062D RID: 1581
		protected HiddenField hidAppId;

		// Token: 0x0400062E RID: 1582
		protected HiddenField hidColumnId;

		// Token: 0x0400062F RID: 1583
		protected HiddenField hidReportCode;

		// Token: 0x04000630 RID: 1584
		protected HiddenField hidParams;
	}
}
