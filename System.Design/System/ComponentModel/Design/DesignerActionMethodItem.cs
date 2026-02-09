using System;
using System.Design;
using System.Reflection;

namespace System.ComponentModel.Design
{
	// Token: 0x020001A2 RID: 418
	public class DesignerActionMethodItem : DesignerActionItem
	{
		// Token: 0x06000F54 RID: 3924 RVA: 0x00057A85 File Offset: 0x00055C85
		public DesignerActionMethodItem(DesignerActionList actionList, string memberName, string displayName, string category, string description, bool includeAsDesignerVerb) : base(displayName, category, description)
		{
			this.actionList = actionList;
			this.memberName = memberName;
			this.includeAsDesignerVerb = includeAsDesignerVerb;
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x00057AA8 File Offset: 0x00055CA8
		public DesignerActionMethodItem(DesignerActionList actionList, string memberName, string displayName) : this(actionList, memberName, displayName, null, null, false)
		{
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x00057AB6 File Offset: 0x00055CB6
		public DesignerActionMethodItem(DesignerActionList actionList, string memberName, string displayName, bool includeAsDesignerVerb) : this(actionList, memberName, displayName, null, null, includeAsDesignerVerb)
		{
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00057AC5 File Offset: 0x00055CC5
		public DesignerActionMethodItem(DesignerActionList actionList, string memberName, string displayName, string category) : this(actionList, memberName, displayName, category, null, false)
		{
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00057AD4 File Offset: 0x00055CD4
		public DesignerActionMethodItem(DesignerActionList actionList, string memberName, string displayName, string category, bool includeAsDesignerVerb) : this(actionList, memberName, displayName, category, null, includeAsDesignerVerb)
		{
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00057AE4 File Offset: 0x00055CE4
		public DesignerActionMethodItem(DesignerActionList actionList, string memberName, string displayName, string category, string description) : this(actionList, memberName, displayName, category, description, false)
		{
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x00057AF4 File Offset: 0x00055CF4
		internal DesignerActionMethodItem()
		{
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x00057AFC File Offset: 0x00055CFC
		public virtual string MemberName
		{
			get
			{
				return this.memberName;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000F5C RID: 3932 RVA: 0x00057B04 File Offset: 0x00055D04
		// (set) Token: 0x06000F5D RID: 3933 RVA: 0x00057B0C File Offset: 0x00055D0C
		public IComponent RelatedComponent
		{
			get
			{
				return this.relatedComponent;
			}
			set
			{
				this.relatedComponent = value;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000F5E RID: 3934 RVA: 0x00057B15 File Offset: 0x00055D15
		public virtual bool IncludeAsDesignerVerb
		{
			get
			{
				return this.includeAsDesignerVerb;
			}
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00057B1D File Offset: 0x00055D1D
		internal void Invoke(object sender, EventArgs args)
		{
			this.Invoke();
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00057B28 File Offset: 0x00055D28
		public virtual void Invoke()
		{
			if (this.methodInfo == null)
			{
				this.methodInfo = this.actionList.GetType().GetMethod(this.memberName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			if (this.methodInfo != null)
			{
				this.methodInfo.Invoke(this.actionList, null);
				return;
			}
			throw new InvalidOperationException(SR.GetString("DesignerActionPanel_CouldNotFindMethod", new object[]
			{
				this.MemberName
			}));
		}

		// Token: 0x040008F1 RID: 2289
		private string memberName;

		// Token: 0x040008F2 RID: 2290
		private bool includeAsDesignerVerb;

		// Token: 0x040008F3 RID: 2291
		private DesignerActionList actionList;

		// Token: 0x040008F4 RID: 2292
		private MethodInfo methodInfo;

		// Token: 0x040008F5 RID: 2293
		private IComponent relatedComponent;
	}
}
