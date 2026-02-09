using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.TeacherQuery
{
	// Token: 0x02000038 RID: 56
	public class Teacher_Honor : AdminCommonJC
	{
		// Token: 0x0600010B RID: 267 RVA: 0x00012F28 File Offset: 0x00011128
		protected void Page_Load(object sender, EventArgs e)
		{
			this._menuId = base.Request.QueryString["MenuId"];
			if (Guid.TryParse(base.Request.QueryString["id"], out this._teacherId))
			{
				if (!base.IsPostBack)
				{
					this.ddlType.DataSource = this.bllDictionary.GetList("DictTypeId IN(SELECT DictTypeId FROM Site_DictType WHERE DictTypeNo='JSHJLB')").Tables[0];
					this.ddlType.DataTextField = "DictText";
					this.ddlType.DataValueField = "DictValue";
					this.ddlType.DataBind();
					this.ddlType.Items.Insert(0, new ListItem("==类别==", ""));
					this.ddlLeve.DataSource = this.bllDictionary.GetList("DictTypeId IN(SELECT DictTypeId FROM Site_DictType WHERE DictTypeNo='JB')").Tables[0];
					this.ddlLeve.DataTextField = "DictText";
					this.ddlLeve.DataValueField = "DictValue";
					this.ddlLeve.DataBind();
					this.ddlLeve.Items.Insert(0, new ListItem("==级别==", ""));
					this.ddlRank.DataSource = this.bllDictionary.GetList("DictTypeId IN(SELECT DictTypeId FROM Site_DictType WHERE DictTypeNo='JLDJ')").Tables[0];
					this.ddlRank.DataTextField = "DictText";
					this.ddlRank.DataValueField = "DictValue";
					this.ddlRank.DataBind();
					this.ddlRank.Items.Insert(0, new ListItem("==等级==", ""));
					this.Bind();
				}
				return;
			}
			throw new Exception("参数错误!");
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00013104 File Offset: 0x00011304
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			if (base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(6.ToString()))
			{
				this.gvData.Columns[1].Visible = false;
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0001316C File Offset: 0x0001136C
		public void Bind()
		{
			string where = this.GetWhere();
			string orderField = "CreateDate desc";
			if (base.modelAreaUser.ColumnDepth == 1)
			{
				orderField = "IsPassProvince,CreateDate desc";
			}
			else if (base.modelAreaUser.ColumnDepth == 2)
			{
				orderField = "IsPassCity,CreateDate desc";
			}
			else if (base.modelAreaUser.ColumnDepth == 3)
			{
				orderField = "IsPassCounty,CreateDate desc";
			}
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_TeacherHonors", where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_TeacherHonors", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0001323C File Offset: 0x0001143C
		public string GetSchoolName(string SchoolId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(SchoolId))
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(SchoolId));
				if (model != null)
				{
					result = model.AreaName;
				}
			}
			return result;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00013284 File Offset: 0x00011484
		public string GetTeacherName(object obj)
		{
			YunEdu.Model.UserInfos modelByUserNo = new YunEdu.BLL.UserInfos().GetModelByUserNo(obj.ToString());
			string result;
			if (modelByUserNo != null)
			{
				result = modelByUserNo.TName;
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000132C0 File Offset: 0x000114C0
		public string GetType(object obj, string typeName)
		{
			DataTable dataTable = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
			string result = string.Empty;
			if (obj != null)
			{
				dataTable.DefaultView.RowFilter = "DictTypeNo='" + typeName + "'";
				if (dataTable.DefaultView.Count > 0)
				{
					this.ds.Clear();
					this.ds = this.bllDictionary.GetList(string.Concat(new object[]
					{
						"DictTypeId=",
						dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"],
						" AND DictValue='",
						obj.ToString(),
						"'"
					}));
					if (this.ds.Tables[0].Rows.Count > 0)
					{
						result = this.ds.Tables[0].Rows[0]["DictText"].ToString();
					}
				}
			}
			return result;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000133FC File Offset: 0x000115FC
		public string GetIdCard(string str)
		{
			string result;
			if (!string.IsNullOrEmpty(str))
			{
				result = DESEncrypt.Decrypt(str);
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00013428 File Offset: 0x00011628
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.AspNetPager1.CurrentPageIndex = 1;
			this.Bind();
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00013440 File Offset: 0x00011640
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(" TeacherNo='{0}'", new YunEdu.BLL.aspnet_Users().GetUserName(this._teacherId));
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat("and (AwardsName like '%{0}%' or ToAwardsUnit like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtStart.Text))
			{
				stringBuilder.Append(" and AwardsDate>='" + this.txtStart.Text + " 0:0:0'");
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text))
			{
				stringBuilder.Append(" and AwardsDate<='" + this.txtEnd.Text + " 23:59:59'");
			}
			if (!string.IsNullOrEmpty(this.ddlRank.SelectedValue))
			{
				stringBuilder.Append(" and RankCode='" + this.ddlRank.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.ddlLeve.SelectedValue))
			{
				stringBuilder.Append(" and LeveCode='" + this.ddlLeve.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.ddlType.SelectedValue))
			{
				stringBuilder.Append(" and TypeCode='" + this.ddlType.SelectedValue + "'");
			}
			string selectedValue = this.ddlPassStatus.SelectedValue;
			if (selectedValue != null)
			{
				if (!(selectedValue == "1"))
				{
					if (!(selectedValue == "2"))
					{
						if (!(selectedValue == "3"))
						{
							if (selectedValue == "4")
							{
								stringBuilder.Append(" and IsPassProvince=1 ");
							}
						}
						else
						{
							stringBuilder.Append(" and IsPassCity=1 ");
						}
					}
					else
					{
						stringBuilder.Append(" and IsPassCounty=1 ");
					}
				}
				else
				{
					stringBuilder.Append(" and IsPassSchool=1 ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00013646 File Offset: 0x00011846
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00013650 File Offset: 0x00011850
		public string FormatTime(object time)
		{
			if (time != null && time.ToString() != string.Empty)
			{
				DateTime dateTime = default(DateTime);
				if (DateTime.TryParse(time.ToString(), out dateTime))
				{
					return dateTime.ToString("yyyy-MM-dd");
				}
			}
			return string.Empty;
		}

		// Token: 0x04000231 RID: 561
		private DataSet ds = new DataSet();

		// Token: 0x04000232 RID: 562
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000233 RID: 563
		public string _menuId;

		// Token: 0x04000234 RID: 564
		private Guid _teacherId;

		// Token: 0x04000235 RID: 565
		protected HtmlForm form1;

		// Token: 0x04000236 RID: 566
		protected Panel PnlList1;

		// Token: 0x04000237 RID: 567
		protected Panel pnlAdminTop;

		// Token: 0x04000238 RID: 568
		protected TextBox txtStart;

		// Token: 0x04000239 RID: 569
		protected TextBox txtEnd;

		// Token: 0x0400023A RID: 570
		protected DropDownList ddlLeve;

		// Token: 0x0400023B RID: 571
		protected DropDownList ddlType;

		// Token: 0x0400023C RID: 572
		protected DropDownList ddlRank;

		// Token: 0x0400023D RID: 573
		protected DropDownList ddlPassStatus;

		// Token: 0x0400023E RID: 574
		protected TextBox txtKeywords;

		// Token: 0x0400023F RID: 575
		protected Button btnSearch;

		// Token: 0x04000240 RID: 576
		protected Panel pnlAdminMB;

		// Token: 0x04000241 RID: 577
		protected Panel pnlMb;

		// Token: 0x04000242 RID: 578
		protected Button btnOpen;

		// Token: 0x04000243 RID: 579
		protected GridView gvData;

		// Token: 0x04000244 RID: 580
		protected Panel pnlPage;

		// Token: 0x04000245 RID: 581
		protected AspNetPager AspNetPager1;
	}
}
