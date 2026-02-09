using System;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace OA.Web.oa.FlowManager.ajax
{
	// Token: 0x020000EE RID: 238
	public class userchoise : IHttpHandler
	{
		// Token: 0x06000582 RID: 1410 RVA: 0x0006FA1C File Offset: 0x0006DC1C
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			context.Response.Charset = "utf-8";
			string text = context.Request["Method"];
			string a;
			if ((a = text) != null)
			{
				if (a == "getdept")
				{
					this.GetDepts(context);
					return;
				}
				if (a == "getuser")
				{
					this.GetDeptUser(context);
					return;
				}
				if (a == "getgroup")
				{
					this.GetGroup(context);
					return;
				}
				if (!(a == "getgroupuser"))
				{
					return;
				}
				this.GetGroupUser(context);
			}
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0006FAB4 File Offset: 0x0006DCB4
		private void GetDepts(HttpContext context)
		{
			int num = 0;
			if (int.TryParse(context.Request.QueryString["deptid"], out num))
			{
				OA.BLL.JC_Department jc_Department = new OA.BLL.JC_Department();
				DataTable value = jc_Department.GetDeptList(string.Concat(new object[]
				{
					"ColumnId='",
					this.ac.modelAreaUser.ColumnID,
					"' AND ParentId='",
					num,
					"' "
				}), "OrderId").Tables[0];
				context.Response.Write(JsonConvert.SerializeObject(value));
				return;
			}
			OA.BLL.JC_Department jc_Department2 = new OA.BLL.JC_Department();
			DataTable value2 = jc_Department2.GetDeptList("ColumnId='" + this.ac.modelAreaUser.ColumnID + "' AND ParentId=0 AND DeptDepth=1", "OrderId").Tables[0];
			context.Response.Write(JsonConvert.SerializeObject(value2));
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0006FBB4 File Offset: 0x0006DDB4
		private void GetDeptUser(HttpContext context)
		{
			int id = 0;
			if (!int.TryParse(context.Request.QueryString["deptid"], out id))
			{
				context.Response.Write("{\"msg\":\"错误\"}");
				return;
			}
			OA.BLL.JC_TeacherDept jc_TeacherDept = new OA.BLL.JC_TeacherDept();
			YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
			YunEdu.Model.JC_Department model = jc_Department.GetModel(id);
			if (model != null)
			{
				DataTable value = jc_TeacherDept.GetDeptUsers(model.ColumnId.Value, model.DeptPath).Tables[0];
				context.Response.Write(JsonConvert.SerializeObject(value));
				return;
			}
			context.Response.Write("{\"msg\":\"错误\"}");
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0006FC54 File Offset: 0x0006DE54
		private void GetGroup(HttpContext context)
		{
			OA.BLL.UserGroup userGroup = new OA.BLL.UserGroup();
			DataTable value = userGroup.GetList(string.Concat(new object[]
			{
				" ColumnID=",
				this.ac.modelAreaUser.ColumnID,
				" and Creator='",
				this.ac.UserId,
				"'  ORDER BY OrderId"
			})).Tables[0];
			context.Response.Write(JsonConvert.SerializeObject(value));
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0006FCD8 File Offset: 0x0006DED8
		private void GetGroupUser(HttpContext context)
		{
			Guid empty = Guid.Empty;
			if (Guid.TryParse(context.Request.QueryString["groupid"], out empty))
			{
				YunEdu.BLL.UserGroup_detail userGroup_detail = new YunEdu.BLL.UserGroup_detail();
				DataTable value = userGroup_detail.GetListByGroupId(empty).Tables[0];
				context.Response.Write(JsonConvert.SerializeObject(value));
				return;
			}
			YunEdu.BLL.UserGroup_detail userGroup_detail2 = new YunEdu.BLL.UserGroup_detail();
			DataTable value2 = userGroup_detail2.GetList(string.Concat(new object[]
			{
				" GroupId IN (SELECT Id FROM dbo.UserGroup WHERE ColumnID=",
				this.ac.modelAreaUser.ColumnID,
				" and Creator='",
				this.ac.UserId,
				"') "
			})).Tables[0];
			context.Response.Write(JsonConvert.SerializeObject(value2));
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0006FDB1 File Offset: 0x0006DFB1
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000AAB RID: 2731
		private AdminCommonJC ac = new AdminCommonJC();
	}
}
