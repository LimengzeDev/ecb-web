using System;
using System.ComponentModel;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000047 RID: 71
	public class JPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x060002C4 RID: 708 RVA: 0x0000B068 File Offset: 0x00009268
		public JPropertyDescriptor(string name, Type propertyType) : base(name, null)
		{
			ValidationUtils.ArgumentNotNull(name, "name");
			ValidationUtils.ArgumentNotNull(propertyType, "propertyType");
			this._propertyType = propertyType;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000B08F File Offset: 0x0000928F
		private static JObject CastInstance(object instance)
		{
			return (JObject)instance;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000B097 File Offset: 0x00009297
		public override bool CanResetValue(object component)
		{
			return false;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000B09C File Offset: 0x0000929C
		public override object GetValue(object component)
		{
			return JPropertyDescriptor.CastInstance(component)[this.Name];
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000B0BC File Offset: 0x000092BC
		public override void ResetValue(object component)
		{
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000B0C0 File Offset: 0x000092C0
		public override void SetValue(object component, object value)
		{
			JToken value2 = (value is JToken) ? ((JToken)value) : new JValue(value);
			JPropertyDescriptor.CastInstance(component)[this.Name] = value2;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000B0F6 File Offset: 0x000092F6
		public override bool ShouldSerializeValue(object component)
		{
			return false;
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060002CB RID: 715 RVA: 0x0000B0F9 File Offset: 0x000092F9
		public override Type ComponentType
		{
			get
			{
				return typeof(JObject);
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0000B105 File Offset: 0x00009305
		public override bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0000B108 File Offset: 0x00009308
		public override Type PropertyType
		{
			get
			{
				return this._propertyType;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0000B110 File Offset: 0x00009310
		protected override int NameHashCode
		{
			get
			{
				return base.NameHashCode;
			}
		}

		// Token: 0x040000EA RID: 234
		private readonly Type _propertyType;
	}
}
