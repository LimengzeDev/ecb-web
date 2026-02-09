using System;

namespace System.ComponentModel
{
	// Token: 0x0200053C RID: 1340
	[AttributeUsage(AttributeTargets.All)]
	[__DynamicallyInvokable]
	public class DefaultValueAttribute : Attribute
	{
		// Token: 0x0600327B RID: 12923 RVA: 0x000E1984 File Offset: 0x000DFB84
		[__DynamicallyInvokable]
		public DefaultValueAttribute(Type type, string value)
		{
			try
			{
				this.value = TypeDescriptor.GetConverter(type).ConvertFromInvariantString(value);
			}
			catch
			{
			}
		}

		// Token: 0x0600327C RID: 12924 RVA: 0x000E19C0 File Offset: 0x000DFBC0
		[__DynamicallyInvokable]
		public DefaultValueAttribute(char value)
		{
			this.value = value;
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x000E19D4 File Offset: 0x000DFBD4
		[__DynamicallyInvokable]
		public DefaultValueAttribute(byte value)
		{
			this.value = value;
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x000E19E8 File Offset: 0x000DFBE8
		[__DynamicallyInvokable]
		public DefaultValueAttribute(short value)
		{
			this.value = value;
		}

		// Token: 0x0600327F RID: 12927 RVA: 0x000E19FC File Offset: 0x000DFBFC
		[__DynamicallyInvokable]
		public DefaultValueAttribute(int value)
		{
			this.value = value;
		}

		// Token: 0x06003280 RID: 12928 RVA: 0x000E1A10 File Offset: 0x000DFC10
		[__DynamicallyInvokable]
		public DefaultValueAttribute(long value)
		{
			this.value = value;
		}

		// Token: 0x06003281 RID: 12929 RVA: 0x000E1A24 File Offset: 0x000DFC24
		[__DynamicallyInvokable]
		public DefaultValueAttribute(float value)
		{
			this.value = value;
		}

		// Token: 0x06003282 RID: 12930 RVA: 0x000E1A38 File Offset: 0x000DFC38
		[__DynamicallyInvokable]
		public DefaultValueAttribute(double value)
		{
			this.value = value;
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x000E1A4C File Offset: 0x000DFC4C
		[__DynamicallyInvokable]
		public DefaultValueAttribute(bool value)
		{
			this.value = value;
		}

		// Token: 0x06003284 RID: 12932 RVA: 0x000E1A60 File Offset: 0x000DFC60
		[__DynamicallyInvokable]
		public DefaultValueAttribute(string value)
		{
			this.value = value;
		}

		// Token: 0x06003285 RID: 12933 RVA: 0x000E1A6F File Offset: 0x000DFC6F
		[__DynamicallyInvokable]
		public DefaultValueAttribute(object value)
		{
			this.value = value;
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06003286 RID: 12934 RVA: 0x000E1A7E File Offset: 0x000DFC7E
		[__DynamicallyInvokable]
		public virtual object Value
		{
			[__DynamicallyInvokable]
			get
			{
				return this.value;
			}
		}

		// Token: 0x06003287 RID: 12935 RVA: 0x000E1A88 File Offset: 0x000DFC88
		[__DynamicallyInvokable]
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DefaultValueAttribute defaultValueAttribute = obj as DefaultValueAttribute;
			if (defaultValueAttribute == null)
			{
				return false;
			}
			if (this.Value != null)
			{
				return this.Value.Equals(defaultValueAttribute.Value);
			}
			return defaultValueAttribute.Value == null;
		}

		// Token: 0x06003288 RID: 12936 RVA: 0x000E1ACA File Offset: 0x000DFCCA
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06003289 RID: 12937 RVA: 0x000E1AD2 File Offset: 0x000DFCD2
		protected void SetValue(object value)
		{
			this.value = value;
		}

		// Token: 0x04002961 RID: 10593
		private object value;
	}
}
