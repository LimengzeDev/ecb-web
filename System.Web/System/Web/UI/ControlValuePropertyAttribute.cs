using System;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000266 RID: 614
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ControlValuePropertyAttribute : Attribute
	{
		// Token: 0x06001D3D RID: 7485 RVA: 0x0005F061 File Offset: 0x0005D261
		public ControlValuePropertyAttribute(string name)
		{
			this._name = name;
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x0005F070 File Offset: 0x0005D270
		public ControlValuePropertyAttribute(string name, object defaultValue)
		{
			this._name = name;
			this._defaultValue = defaultValue;
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x0005F088 File Offset: 0x0005D288
		public ControlValuePropertyAttribute(string name, Type type, string defaultValue)
		{
			this._name = name;
			try
			{
				this._defaultValue = TypeDescriptor.GetConverter(type).ConvertFromInvariantString(defaultValue);
			}
			catch
			{
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06001D40 RID: 7488 RVA: 0x0005F0CC File Offset: 0x0005D2CC
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06001D41 RID: 7489 RVA: 0x0005F0D4 File Offset: 0x0005D2D4
		public object DefaultValue
		{
			get
			{
				return this._defaultValue;
			}
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x0005F0DC File Offset: 0x0005D2DC
		public override bool Equals(object obj)
		{
			ControlValuePropertyAttribute controlValuePropertyAttribute = obj as ControlValuePropertyAttribute;
			if (controlValuePropertyAttribute == null || !string.Equals(this._name, controlValuePropertyAttribute.Name, StringComparison.Ordinal))
			{
				return false;
			}
			if (this._defaultValue != null)
			{
				return this._defaultValue.Equals(controlValuePropertyAttribute.DefaultValue);
			}
			return controlValuePropertyAttribute.DefaultValue == null;
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x0005F12C File Offset: 0x0005D32C
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes((this.Name != null) ? this.Name.GetHashCode() : 0, (this.DefaultValue != null) ? this.DefaultValue.GetHashCode() : 0);
		}

		// Token: 0x0400194D RID: 6477
		private readonly string _name;

		// Token: 0x0400194E RID: 6478
		private readonly object _defaultValue;
	}
}
