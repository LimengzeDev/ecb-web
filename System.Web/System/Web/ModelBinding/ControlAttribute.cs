using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000638 RID: 1592
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class ControlAttribute : ValueProviderSourceAttribute
	{
		// Token: 0x170016D4 RID: 5844
		// (get) Token: 0x06004F06 RID: 20230 RVA: 0x00112BF9 File Offset: 0x00110DF9
		// (set) Token: 0x06004F07 RID: 20231 RVA: 0x00112C01 File Offset: 0x00110E01
		public string ControlID { get; private set; }

		// Token: 0x170016D5 RID: 5845
		// (get) Token: 0x06004F08 RID: 20232 RVA: 0x00112C0A File Offset: 0x00110E0A
		// (set) Token: 0x06004F09 RID: 20233 RVA: 0x00112C12 File Offset: 0x00110E12
		public string PropertyName { get; private set; }

		// Token: 0x06004F0A RID: 20234 RVA: 0x00112C1B File Offset: 0x00110E1B
		public ControlAttribute() : this(null, null)
		{
		}

		// Token: 0x06004F0B RID: 20235 RVA: 0x00112C25 File Offset: 0x00110E25
		public ControlAttribute(string controlID) : this(controlID, null)
		{
		}

		// Token: 0x06004F0C RID: 20236 RVA: 0x00112C2F File Offset: 0x00110E2F
		public ControlAttribute(string controlID, string propertyName)
		{
			this.ControlID = controlID;
			this.PropertyName = propertyName;
		}

		// Token: 0x06004F0D RID: 20237 RVA: 0x00112C45 File Offset: 0x00110E45
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new ControlValueProvider(modelBindingExecutionContext, this.PropertyName);
		}

		// Token: 0x06004F0E RID: 20238 RVA: 0x00112C61 File Offset: 0x00110E61
		public override string GetModelName()
		{
			return this.ControlID;
		}
	}
}
