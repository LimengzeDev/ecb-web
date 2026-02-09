using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.PK
{
	// Token: 0x0200000D RID: 13
	public class xk_select_list : AdminCommonJC
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00008D98 File Offset: 0x00006F98
		protected void Page_Load(object sender, EventArgs e)
		{
			this.modelTermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (this.modelTermInfos == null)
			{
				throw new Exception("学校未设置当前学期");
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00008DF4 File Offset: 0x00006FF4
		private void Bind()
		{
			this.rptSelect.DataSource = new ZBPK.BLL.xk_select_config().GetList("TermId='" + this.modelTermInfos.ID + "'order by createtime");
			this.rptSelect.DataBind();
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00008E43 File Offset: 0x00007043
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00008E50 File Offset: 0x00007050
		public string GetObjname(object gradeId)
		{
			string result = "";
			YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(gradeId.ToString()));
			if (model != null)
			{
				result = string.Concat(new object[]
				{
					model.EnterSchoolYear,
					"级",
					model.GradeName,
					"选课分班"
				});
			}
			return result;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00008EC4 File Offset: 0x000070C4
		public string GetModuleMenu(object dataItem)
		{
			DataRowView dataRowView = dataItem as DataRowView;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<a href='javascript:' class='flow' onclick=\"doEnterSetp('" + dataRowView["Id"] + "',1)\"><span class='flow-img flow-img-1'></span><div class='flow-content'><h4 class='flow-name'><span>发布选课</span></h4><p class='flow-txt'><span>设置并发布选课</span></p></div></a>");
			string text = " class='flow disabled' ";
			string format = text;
			if (bool.Parse(dataRowView["IsEnable"].ToString()))
			{
				format = " class='flow' onclick=\"doEnterSetp('" + dataRowView["Id"] + "',2);\"";
			}
			stringBuilder.AppendFormat("<a href='javascript:'{0}><span class='flow-img flow-img-2'></span><div class='flow-content'><h4 class='flow-name'><span>开课设置</span></h4><p class='flow-txt'><span>生成各科课程</span></p></div></a>", string.Format(format, new object[0]));
			string format2 = text;
			string format3 = text;
			if (new ZBPK.BLL.xk_course().GetRecordCount(string.Concat(new object[]
			{
				"TermId='",
				dataRowView["TermId"],
				"'AND GradeId='",
				dataRowView["GradeId"],
				"'"
			})) > 0)
			{
				format2 = " class='flow' onclick=\"doEnterSetp('" + dataRowView["Id"] + "',3);\"";
				format3 = " class='flow' onclick=\"doEnterSetp('" + dataRowView["Id"] + "',4);\"";
			}
			stringBuilder.AppendFormat("<a href='javascript:'{0}><span class='flow-img flow-img-3'></span><div class='flow-content'><h4 class='flow-name'><span>查看学生</span></h4><p class='flow-txt'><span>学生信息详细</span></p></div></a>", string.Format(format2, new object[0]));
			stringBuilder.AppendFormat("<a href='javascript:'{0}><span class='flow-img flow-img-4'></span><div class='flow-content'><h4 class='flow-name'><span>参考成绩</span></h4><p class='flow-txt'><span>导入参考成绩</span></p></div></a>", string.Format(format3, new object[0]));
			if (new ZBPK.BLL.fb_students().GetRecordCount("GradeId='" + dataRowView["GradeId"] + "'") > 0)
			{
				text = " class='flow' onclick=\"doEnterSetp('" + dataRowView["Id"] + "',{0});\"";
			}
			stringBuilder.AppendFormat("<a href='javascript:'{0}><span class='flow-img flow-img-5'></span><div class='flow-content'><h4 class='flow-name'><span>选课结果</span></h4><p class='flow-txt'><span>学生选课结果</span></p></div></a>", string.Format(text, 5));
			stringBuilder.AppendFormat("<a href='javascript:'{0}><span class='flow-img flow-img-6'></span><div class='flow-content'><h4 class='flow-name'><span>开班安排</span></h4><p class='flow-txt'><span>手动与自动开班</span></p></div></a>", string.Format(text, 6));
			return stringBuilder.ToString();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000090B4 File Offset: 0x000072B4
		protected void btnDel_Command(object sender, CommandEventArgs e)
		{
			ZBPK.Model.xk_select_config model = this.bllSelect_config.GetModel(new Guid(e.CommandArgument.ToString()));
			if (model != null)
			{
				if (model.IsEnable)
				{
					MessageBox.ResponseScript(this, "layer.msg('删除失败：选课已发布！');");
					return;
				}
				new ZBPK.BLL.xk_select_config().Delete(model.Id);
				new ZBPK.BLL.xk_select_config().DeleteRelated(model.TermId, model.GradeId);
			}
			this.Bind();
			MessageBox.ResponseScript(this, "layer.msg('删除成功！');");
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00009140 File Offset: 0x00007340
		protected void btnRelease_Command(object sender, CommandEventArgs e)
		{
			ZBPK.Model.xk_select_config model = this.bllSelect_config.GetModel(new Guid(e.CommandArgument.ToString()));
			if (model != null)
			{
				if (e.CommandName == "cancal")
				{
					model.IsEnable = false;
					MessageBox.ResponseScript(this, "layer.msg('停止发布成功!');");
				}
				else
				{
					model.IsEnable = true;
					MessageBox.ResponseScript(this, "layer.msg('发布成功!');");
				}
				this.bllSelect_config.Update(model);
			}
			this.Bind();
		}

		// Token: 0x040000BC RID: 188
		private YunEdu.Model.JC_TermInfos modelTermInfos = new YunEdu.Model.JC_TermInfos();

		// Token: 0x040000BD RID: 189
		private ZBPK.BLL.xk_select_config bllSelect_config = new ZBPK.BLL.xk_select_config();

		// Token: 0x040000BE RID: 190
		protected HtmlForm form1;

		// Token: 0x040000BF RID: 191
		protected Button btnAdd;

		// Token: 0x040000C0 RID: 192
		protected Repeater rptSelect;
	}
}
