using System;

namespace System.Web.UI
{
	// Token: 0x02000311 RID: 785
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class TemplateInstanceAttribute : Attribute
	{
		// Token: 0x0600245F RID: 9311 RVA: 0x00076CF6 File Offset: 0x00074EF6
		public TemplateInstanceAttribute(TemplateInstance instances)
		{
			this._instances = instances;
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06002460 RID: 9312 RVA: 0x00076D05 File Offset: 0x00074F05
		public TemplateInstance Instances
		{
			get
			{
				return this._instances;
			}
		}

		// Token: 0x06002461 RID: 9313 RVA: 0x00076D10 File Offset: 0x00074F10
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			TemplateInstanceAttribute templateInstanceAttribute = obj as TemplateInstanceAttribute;
			return templateInstanceAttribute != null && templateInstanceAttribute.Instances == this.Instances;
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x00076D3D File Offset: 0x00074F3D
		public override int GetHashCode()
		{
			return this._instances.GetHashCode();
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x00076D50 File Offset: 0x00074F50
		public override bool IsDefaultAttribute()
		{
			return this.Equals(TemplateInstanceAttribute.Default);
		}

		// Token: 0x04001D04 RID: 7428
		public static readonly TemplateInstanceAttribute Multiple = new TemplateInstanceAttribute(TemplateInstance.Multiple);

		// Token: 0x04001D05 RID: 7429
		public static readonly TemplateInstanceAttribute Single = new TemplateInstanceAttribute(TemplateInstance.Single);

		// Token: 0x04001D06 RID: 7430
		public static readonly TemplateInstanceAttribute Default = TemplateInstanceAttribute.Multiple;

		// Token: 0x04001D07 RID: 7431
		private TemplateInstance _instances;
	}
}
