using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004E0 RID: 1248
	[DefaultProperty("MethodName")]
	[Designer("System.Web.UI.Design.WebControls.SubstitutionDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	public class Substitution : Control
	{
		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x06003E61 RID: 15969 RVA: 0x000C90F8 File Offset: 0x000C72F8
		// (set) Token: 0x06003E62 RID: 15970 RVA: 0x000C9125 File Offset: 0x000C7325
		[DefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("Substitution_MethodNameDescr")]
		public virtual string MethodName
		{
			get
			{
				string text = this.ViewState["MethodName"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["MethodName"] = value;
			}
		}

		// Token: 0x06003E63 RID: 15971 RVA: 0x0006099F File Offset: 0x0005EB9F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x06003E64 RID: 15972 RVA: 0x000C9138 File Offset: 0x000C7338
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		private HttpResponseSubstitutionCallback GetDelegate(Type targetType, string methodName)
		{
			return (HttpResponseSubstitutionCallback)Delegate.CreateDelegate(typeof(HttpResponseSubstitutionCallback), targetType, methodName);
		}

		// Token: 0x06003E65 RID: 15973 RVA: 0x000C9150 File Offset: 0x000C7350
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			for (Control parent = this.Parent; parent != null; parent = parent.Parent)
			{
				if (parent is BasePartialCachingControl)
				{
					throw new HttpException(SR.GetString("Substitution_CannotBeInCachedControl"));
				}
			}
		}

		// Token: 0x06003E66 RID: 15974 RVA: 0x000C918F File Offset: 0x000C738F
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.RenderMarkup(writer);
		}

		// Token: 0x06003E67 RID: 15975 RVA: 0x000C9198 File Offset: 0x000C7398
		internal void RenderMarkup(HtmlTextWriter writer)
		{
			if (this.MethodName.Length == 0)
			{
				return;
			}
			TemplateControl templateControl = base.TemplateControl;
			if (templateControl == null)
			{
				return;
			}
			HttpResponseSubstitutionCallback httpResponseSubstitutionCallback = null;
			try
			{
				httpResponseSubstitutionCallback = this.GetDelegate(templateControl.GetType(), this.MethodName);
			}
			catch
			{
			}
			if (httpResponseSubstitutionCallback == null)
			{
				throw new HttpException(SR.GetString("Substitution_BadMethodName", new object[]
				{
					this.MethodName
				}));
			}
			this.Page.Response.WriteSubstitution(httpResponseSubstitutionCallback);
		}
	}
}
