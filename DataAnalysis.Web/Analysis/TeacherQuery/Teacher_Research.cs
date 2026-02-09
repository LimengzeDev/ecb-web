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
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.TeacherQuery
{
	// Token: 0x0200003C RID: 60
	public class Teacher_Research : AdminCommonJC
	{
		// Token: 0x0600012C RID: 300 RVA: 0x00016748 File Offset: 0x00014948
		protected void Page_Load(object sender, EventArgs e)
		{
			this._menuId = base.Request.QueryString["MenuId"];
			if (Guid.TryParse(base.Request.QueryString["id"], out this._teacherId))
			{
				if (!base.IsPostBack)
				{
					this.Bind();
				}
				return;
			}
			throw new Exception("参数错误!");
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000167BC File Offset: 0x000149BC
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			if (base.RoleLevel.Contains(6.ToString()) && base.Request.QueryString["module"] != null && base.Request.QueryString["module"].ToLower() == "teacher")
			{
				this.gvData.Columns[1].Visible = (this.gvData.Columns[2].Visible = false);
			}
			else if (base.RoleLevel.Contains(4.ToString()))
			{
				this.gvData.Columns[1].Visible = false;
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0001689C File Offset: 0x00014A9C
		public void Bind()
		{
			try
			{
				string where = this.GetWhere();
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", where, null);
				this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_TeacherResearchs", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, "CreateDate DESC", null);
				this.gvData.DataBind();
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00016928 File Offset: 0x00014B28
		public string GetTeacherName(object obj)
		{
			string result;
			try
			{
				YunEdu.Model.UserInfos modelByUserNo = new YunEdu.BLL.UserInfos().GetModelByUserNo(obj.ToString());
				result = ((modelByUserNo == null) ? "" : modelByUserNo.TName);
			}
			catch (Exception ex)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00016974 File Offset: 0x00014B74
		public string GetType(object obj, string typeName)
		{
			string result;
			try
			{
				string text = string.Empty;
				if (obj != null)
				{
					this.dtType.DefaultView.RowFilter = "DictTypeNo='" + typeName + "'";
					if (this.dtType.DefaultView.Count > 0)
					{
						this.ds.Clear();
						this.ds = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
						{
							"DictTypeId=",
							this.dtType.DefaultView.ToTable().Rows[0]["DictTypeId"],
							" AND DictValue='",
							obj.ToString(),
							"'"
						}));
						if (this.ds.Tables[0].Rows.Count > 0)
						{
							text = this.ds.Tables[0].Rows[0]["DictText"].ToString();
						}
					}
				}
				result = text;
			}
			catch (Exception ex)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00016AC8 File Offset: 0x00014CC8
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(" TeacherNo='{0}'", new YunEdu.BLL.aspnet_Users().GetUserName(this._teacherId));
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and(ResearchName like '%{0}%' or AwardsName like '%{0}%' or ToAwardsUnit like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00016B40 File Offset: 0x00014D40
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

		// Token: 0x06000133 RID: 307 RVA: 0x00016B88 File Offset: 0x00014D88
		public string FormatTime(object time)
		{
			string empty;
			try
			{
				if (time != null && time.ToString() != string.Empty)
				{
					DateTime dateTime = default(DateTime);
					if (DateTime.TryParse(time.ToString(), out dateTime))
					{
						return dateTime.ToString("yyyy-MM-dd");
					}
				}
				empty = string.Empty;
			}
			catch (Exception ex)
			{
				throw;
			}
			return empty;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00016C04 File Offset: 0x00014E04
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.AspNetPager1.CurrentPageIndex = 1;
			this.Bind();
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00016C1B File Offset: 0x00014E1B
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00016C28 File Offset: 0x00014E28
		protected void gvRepeat_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			try
			{
				if (e.Row.RowType == DataControlRowType.DataRow)
				{
					DropDownList dropDownList = e.Row.FindControl("ddlRepeatTeacher") as DropDownList;
					DataRowView dataRowView = (DataRowView)e.Row.DataItem;
					string[] array = dataRowView["TeacherNo"].ToString().Split(new char[]
					{
						','
					});
					for (int i = 0; i < array.Length; i++)
					{
						dropDownList.Items.Add(new ListItem(array[i], array[i]));
					}
				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		// Token: 0x040002C7 RID: 711
		private DataSet ds = new DataSet();

		// Token: 0x040002C8 RID: 712
		private DataTable dtType = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];

		// Token: 0x040002C9 RID: 713
		public string _menuId;

		// Token: 0x040002CA RID: 714
		private Guid _teacherId;

		// Token: 0x040002CB RID: 715
		protected HtmlForm form1;

		// Token: 0x040002CC RID: 716
		protected Panel pnlButtons;

		// Token: 0x040002CD RID: 717
		protected TextBox txtKeywords;

		// Token: 0x040002CE RID: 718
		protected Button btnSearch;

		// Token: 0x040002CF RID: 719
		protected GridView gvData;

		// Token: 0x040002D0 RID: 720
		protected Panel pnlPage;

		// Token: 0x040002D1 RID: 721
		protected AspNetPager AspNetPager1;
	}
}
