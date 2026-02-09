using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using XYArea.Grade;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000053 RID: 83
	public class ecb_RedFlag : AdminCommonJC
	{
		// Token: 0x06000215 RID: 533 RVA: 0x000280A8 File Offset: 0x000262A8
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Grade1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Grade1.RoleLevel = base.RoleLevel;
				this.Area_Grade1.UserName = base.UserName;
				this.Area_Grade1.UserId = base.UserId;
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00028128 File Offset: 0x00026328
		protected void Page_Render(object sender, EventArgs e)
		{
			int? currentLevel = this.Area_Grade1.CurrentLevel;
			int num = 3;
			bool flag = currentLevel.GetValueOrDefault() > num & currentLevel != null;
			if (flag)
			{
				this.Bind();
			}
			this.OnLoadComplete(e);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0002816C File Offset: 0x0002636C
		public void Bind()
		{
			this.strWhere = this.GetStrWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_ClassInfos", this.strWhere, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_ClassInfos a LEFT JOIN dbo.ecb_RedFlag b ON b.ClassId=a.ID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.IsEnabled", this.strWhere, " b.IsEnabled desc,OrderId,ClassName", null);
			this.gvData.DataBind();
		}

		// Token: 0x06000219 RID: 537 RVA: 0x000281EC File Offset: 0x000263EC
		private string GetStrWhere()
		{
			base.CheckIsHistory(this.Area_Grade1.IsHistory);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(CHARINDEX('{0}|',SchoolColumnPath)>0 OR SchoolId={1}) and  SchoolYear='{2}'", this.Area_Grade1.CurrentColumnPath, this.Area_Grade1.CurrentColumnId, this.Area_Grade1.SelectedSchoolYear);
			bool flag = !string.IsNullOrEmpty(this.Area_Grade1.GradeId);
			if (flag)
			{
				stringBuilder.AppendFormat(" AND GradeId='{0}'", this.Area_Grade1.GradeId);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00028280 File Offset: 0x00026480
		public string GetType(object obj, string typeName)
		{
			string result = string.Empty;
			bool flag = obj != null;
			if (flag)
			{
				this.dtType.DefaultView.RowFilter = "DictTypeNo='" + typeName + "'";
				bool flag2 = this.dtType.DefaultView.Count > 0;
				if (flag2)
				{
					this.ds.Clear();
					YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
					string[] array = new string[5];
					array[0] = "DictTypeId=";
					int num = 1;
					object obj2 = this.dtType.DefaultView.ToTable().Rows[0]["DictTypeId"];
					array[num] = ((obj2 != null) ? obj2.ToString() : null);
					array[2] = " AND DictValue='";
					array[3] = obj.ToString();
					array[4] = "'";
					this.ds = site_Dictionary.GetList(string.Concat(array));
					bool flag3 = this.ds.Tables[0].Rows.Count > 0;
					if (flag3)
					{
						result = this.ds.Tables[0].Rows[0]["DictText"].ToString();
					}
				}
			}
			return result;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x000283B4 File Offset: 0x000265B4
		public string GetSchool(object obj)
		{
			string result = string.Empty;
			bool flag = obj != null;
			if (flag)
			{
				YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
				bm_Areas = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(obj.ToString()));
				bool flag2 = bm_Areas != null;
				if (flag2)
				{
					result = bm_Areas.AreaName;
				}
			}
			return result;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00028404 File Offset: 0x00026604
		public string GetGrade(object obj)
		{
			string result = string.Empty;
			bool flag = obj != null;
			if (flag)
			{
				YunEdu.Model.JC_GradeInfos jc_GradeInfos = new YunEdu.Model.JC_GradeInfos();
				jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(obj.ToString()));
				bool flag2 = jc_GradeInfos != null;
				if (flag2)
				{
					result = jc_GradeInfos.GradeName;
				}
			}
			return result;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00028454 File Offset: 0x00026654
		public string getImageUrl(string Value)
		{
			string text = Value;
			bool flag = string.IsNullOrEmpty(text);
			if (flag)
			{
				text = "false";
			}
			return text;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0002847C File Offset: 0x0002667C
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			Guid guid = Guid.Parse(e.CommandArgument.ToString());
			bool flag = guid != Guid.Empty;
			if (flag)
			{
				ECB.PC.Model.ecb_config model = new ECB.PC.BLL.ecb_config().GetModel(this.Area_Grade1.CurrentColumnPath.ToString());
				bool flag2;
				if (model != null)
				{
					int? redFlagCount = model.RedFlagCount;
					int num = 0;
					flag2 = (redFlagCount.GetValueOrDefault() > num & redFlagCount != null);
				}
				else
				{
					flag2 = false;
				}
				bool flag3 = flag2;
				if (flag3)
				{
					int recordCount = this.bllRedFlag.GetRecordCount("IsEnabled=1 and ColumnId=" + this.Area_Grade1.CurrentColumnId.ToString());
					int? redFlagCount = model.RedFlagCount;
					bool flag4 = (recordCount >= redFlagCount.GetValueOrDefault() & redFlagCount != null) && e.CommandName == "Bind";
					if (flag4)
					{
						MessageBox.ResponseScript(this, "showMessage('false','已指定" + model.RedFlagCount.ToString() + "个流动红旗，请取消一个！',2)");
					}
					else
					{
						ECB.PC.BLL.JC_ClassInfos jc_ClassInfos = new ECB.PC.BLL.JC_ClassInfos();
						string str = "Id='";
						Guid guid2 = guid;
						DataTable dataTable = jc_ClassInfos.GetClassList(str + guid2.ToString() + "'").Tables[0];
						bool flag5 = dataTable.Rows.Count > 0;
						if (flag5)
						{
							this.modelRedFlag = this.bllRedFlag.GetModelByClass(guid);
							bool flag6 = this.modelRedFlag != null;
							if (flag6)
							{
								this.modelRedFlag.IsEnabled = !this.modelRedFlag.IsEnabled;
								bool flag7 = this.bllRedFlag.Update(this.modelRedFlag);
								if (flag7)
								{
									MessageBox.ResponseScript(this, "showMessage('true','操作成功！',1)");
									this.Bind();
								}
								else
								{
									MessageBox.ResponseScript(this, "showMessage('false','操作失败！',2)");
								}
							}
							else
							{
								ECB.PC.Model.ecb_RedFlag ecb_RedFlag = new ECB.PC.Model.ecb_RedFlag();
								ecb_RedFlag.ColumnId = int.Parse(this.Area_Grade1.CurrentColumnId.ToString());
								ecb_RedFlag.ColumnPath = this.Area_Grade1.CurrentColumnPath;
								ecb_RedFlag.TermId = new Guid(dataTable.Rows[0]["termId"].ToString());
								ecb_RedFlag.ClassId = guid;
								ecb_RedFlag.CreateTime = DateTime.Now;
								ecb_RedFlag.IsEnabled = true;
								bool flag8 = this.bllRedFlag.Add(ecb_RedFlag);
								if (flag8)
								{
									MessageBox.ResponseScript(this, "showMessage('true','操作成功！',1)");
									this.Bind();
								}
								else
								{
									MessageBox.ResponseScript(this, "showMessage('flase','操作失败！',2)");
								}
							}
						}
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('flase','未设置流动红旗的个数，请前往设置！',2)");
				}
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00028738 File Offset: 0x00026938
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lkbBind");
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				bool flag2 = dataRowView["IsEnabled"].ToString().ToLower() == "true";
				if (flag2)
				{
					linkButton.Text = "取消指定";
					linkButton.CommandName = "cancelBind";
				}
				else
				{
					linkButton.CommandName = "Bind";
				}
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x000287CE File Offset: 0x000269CE
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000221 RID: 545 RVA: 0x000287CE File Offset: 0x000269CE
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400048F RID: 1167
		private DataSet ds = new DataSet();

		// Token: 0x04000490 RID: 1168
		private string strWhere = string.Empty;

		// Token: 0x04000491 RID: 1169
		private ECB.PC.BLL.ecb_RedFlag bllRedFlag = new ECB.PC.BLL.ecb_RedFlag();

		// Token: 0x04000492 RID: 1170
		private ECB.PC.Model.ecb_RedFlag modelRedFlag = new ECB.PC.Model.ecb_RedFlag();

		// Token: 0x04000493 RID: 1171
		private DataTable dtType = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];

		// Token: 0x04000494 RID: 1172
		protected HtmlForm form1;

		// Token: 0x04000495 RID: 1173
		protected HtmlGenericControl ClassInfos;

		// Token: 0x04000496 RID: 1174
		protected Panel pnlButtons;

		// Token: 0x04000497 RID: 1175
		protected Area_Grade Area_Grade1;

		// Token: 0x04000498 RID: 1176
		protected TextBox txtAreaName;

		// Token: 0x04000499 RID: 1177
		protected Button btnSearch;

		// Token: 0x0400049A RID: 1178
		protected GridView gvData;

		// Token: 0x0400049B RID: 1179
		protected AspNetPager AspNetPager1;
	}
}
