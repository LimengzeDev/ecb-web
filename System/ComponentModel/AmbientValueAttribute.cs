using System;

namespace System.ComponentModel
{
	// Token: 0x0200050C RID: 1292
	[AttributeUsage(AttributeTargets.All)]
	public sealed class AmbientValueAttribute : Attribute
	{
		// Token: 0x060030FF RID: 12543 RVA: 0x000DE0B4 File Offset: 0x000DC2B4
		public AmbientValueAttribute(Type type, string value)
		{
			try
			{
				this.value = TypeDescriptor.GetConverter(type).ConvertFromInvariantString(value);
			}
			catch
			{
			}
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x000DE0F0 File Offset: 0x000DC2F0
		public AmbientValueAttribute(char value)
		{
			this.value = value;
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x000DE104 File Offset: 0x000DC304
		public AmbientValueAttribute(byte value)
		{
			this.value = value;
		}

		// Token: 0x06003102 RID: 12546 RVA: 0x000DE118 File Offset: 0x000DC318
		public AmbientValueAttribute(short value)
		{
			this.value = value;
		}

		// Token: 0x06003103 RID: 12547 RVA: 0x000DE12C File Offset: 0x000DC32C
		public AmbientValueAttribute(int value)
		{
			this.value = value;
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x000DE140 File Offset: 0x000DC340
		public AmbientValueAttribute(long value)
		{
			this.value = value;
		}

		// Token: 0x06003105 RID: 12549 RVA: 0x000DE154 File Offset: 0x000DC354
		public AmbientValueAttribute(float value)
		{
			this.value = value;
		}

		// Token: 0x06003106 RID: 12550 RVA: 0x000DE168 File Offset: 0x000DC368
		public AmbientValueAttribute(double value)
		{
			this.value = value;
		}

		// Token: 0x06003107 RID: 12551 RVA: 0x000DE17C File Offset: 0x000DC37C
		public AmbientValueAttribute(bool value)
		{
			this.value = value;
		}

		// Token: 0x06003108 RID: 12552 RVA: 0x000DE190 File Offset: 0x000DC390
		public AmbientValueAttribute(string value)
		{
			this.value = value;
		}

		// Token: 0x06003109 RID: 12553 RVA: 0x000DE19F File Offset: 0x000DC39F
		public AmbientValueAttribute(object value)
		{
			this.value = value;
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x0600310A RID: 12554 RVA: 0x000DE1AE File Offset: 0x000DC3AE
		public object Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x0600310B RID: 12555 RVA: 0x000DE1B8 File Offset: 0x000DC3B8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			AmbientValueAttribute ambientValueAttribute = obj as AmbientValueAttribute;
			if (ambientValueAttribute == null)
			{
				return false;
			}
			if (this.value != null)
			{
				return this.value.Equals(ambientValueAttribute.Value);
			}
			return ambientValueAttribute.Value == null;
		}

		// Token: 0x0600310C RID: 12556 RVA: 0x000DE1FA File Offset: 0x000DC3FA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x040028E5 RID: 10469
		private readonly object value;
	}
}
