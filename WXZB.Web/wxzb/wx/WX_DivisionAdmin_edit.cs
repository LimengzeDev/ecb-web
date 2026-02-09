using System;
using System.Collections;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x0200003B RID: 59
	public class WX_DivisionAdmin_edit : AdminCommonJC
	{
		// Token: 0x0600014D RID: 333 RVA: 0x000171FC File Offset: 0x000153FC
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			this.id = base.Request.QueryString["id"];
			if (!base.IsPostBack)
			{
				this.InitPage();
				if (!string.IsNullOrEmpty(this.id))
				{
					this.InitData(this.id);
				}
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00017260 File Offset: 0x00015460
		private void InitPage()
		{
			string text = "1=1 ";
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				text += string.Format("and (ColumnId={0} or (ColumnId='{1}' and IsPublish=1))", base.modelAreaUser.ColumnID, base.modelAreaUser.ColumnPath.Split(new char[]
				{
					'|'
				})[2]);
			}
			else
			{
				text = text + "and IsPublish=0 and ColumnId=" + base.modelAreaUser.ColumnID;
			}
			DataTable groupNameList = this.bllType.GetGroupNameList(text);
			this.cblistType.DataTextField = "GroupName";
			this.cblistType.DataValueField = "ID";
			this.cblistType.DataSource = groupNameList;
			this.cblistType.DataBind();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00017334 File Offset: 0x00015534
		private void InitData(string id)
		{
			DataTable dataTable = this.bllDetail.GetList("GroupId='" + id + "'").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				ListItem listItem = this.cblistType.Items.FindByValue(dataRow["TypeId"].ToString());
				if (listItem != null)
				{
					listItem.Selected = true;
				}
			}
			this.modelGroup = this.bllGroup.GetModel(new Guid(id));
			if (this.modelGroup != null)
			{
				this.textGroupName.Text = this.modelGroup.GroupName;
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00017438 File Offset: 0x00015638
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.id))
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add(string.Concat(new string[]
				{
					"update ZB_DivisionGroup set GroupName='",
					StringPlus.Filter(this.textGroupName.Text, "sql"),
					"' where id='",
					this.id,
					"'"
				}));
				arrayList.Add("delete from ZB_DivisionDetail where GroupId='" + StringPlus.Filter(this.id, "sql") + "'");
				foreach (object obj in this.cblistType.Items)
				{
					ListItem listItem = (ListItem)obj;
					if (listItem.Selected)
					{
						arrayList.Add(string.Format("insert into ZB_DivisionDetail(Id,GroupId,TypeId,ColumnId,ColumnPath,UserId,CreateDate) values ('{0}','{1}',{2},{3},'{4}','{5}','{6}')", new object[]
						{
							Guid.NewGuid(),
							this.id,
							listItem.Value,
							base.modelAreaUser.ColumnID,
							base.modelAreaUser.ColumnPath,
							base.UserId,
							DateTime.Now
						}));
					}
				}
				if (this.bllGroup.ExecuteSqlTran(arrayList))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功!'); ColseWindow();</script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存失败!'); ColseWindow();</script>");
				}
			}
			else
			{
				ArrayList arrayList = new ArrayList();
				Guid guid = Guid.NewGuid();
				arrayList.Add(string.Format("insert into ZB_DivisionGroup(Id,ColumnId,ColumnPath,GroupName,UserId,CreateDate) values ('{0}',{1},'{2}','{3}','{4}','{5}')", new object[]
				{
					guid,
					base.modelAreaUser.ColumnID,
					base.modelAreaUser.ColumnPath,
					StringPlus.Filter(this.textGroupName.Text, "sql"),
					base.UserId,
					DateTime.Now
				}));
				foreach (object obj2 in this.cblistType.Items)
				{
					ListItem listItem = (ListItem)obj2;
					if (listItem.Selected)
					{
						arrayList.Add(string.Format("insert into ZB_DivisionDetail(Id,GroupId,TypeId,ColumnId,ColumnPath,UserId,CreateDate) values ('{0}','{1}',{2},{3},'{4}','{5}','{6}')", new object[]
						{
							Guid.NewGuid(),
							guid,
							listItem.Value,
							base.modelAreaUser.ColumnID,
							base.modelAreaUser.ColumnPath,
							base.UserId,
							DateTime.Now
						}));
					}
				}
				if (this.bllGroup.ExecuteSqlTran(arrayList))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功!'); ColseWindow();</script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存失败!'); ColseWindow();</script>");
				}
			}
		}

		// Token: 0x040002FC RID: 764
		private string id = "";

		// Token: 0x040002FD RID: 765
		private WXZB.BLL.ZB_TypeInfo bllType = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040002FE RID: 766
		private WXZB.BLL.ZB_DivisionDetail bllDetail = new WXZB.BLL.ZB_DivisionDetail();

		// Token: 0x040002FF RID: 767
		private WXZB.BLL.ZB_DivisionGroup bllGroup = new WXZB.BLL.ZB_DivisionGroup();

		// Token: 0x04000300 RID: 768
		private WXZB.Model.ZB_DivisionGroup modelGroup = new WXZB.Model.ZB_DivisionGroup();

		// Token: 0x04000301 RID: 769
		protected HtmlForm form1;

		// Token: 0x04000302 RID: 770
		protected TextBox textGroupName;

		// Token: 0x04000303 RID: 771
		protected CheckBoxList cblistType;

		// Token: 0x04000304 RID: 772
		protected Button btnSave;
	}
}
