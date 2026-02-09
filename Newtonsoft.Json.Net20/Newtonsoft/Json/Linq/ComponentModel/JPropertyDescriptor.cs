using System;
using System.ComponentModel;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq.ComponentModel
{
	// Token: 0x02000011 RID: 17
	public class JPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x060000CA RID: 202 RVA: 0x000051AC File Offset: 0x000033AC
		public JPropertyDescriptor(string name, Type propertyType) : base(name, null)
		{
			ValidationUtils.ArgumentNotNull(name, "name");
			ValidationUtils.ArgumentNotNull(propertyType, "propertyType");
			this._propertyType = propertyType;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000051D4 File Offset: 0x000033D4
		private static JObject CastInstance(object instance)
		{
			return (JObject)instance;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000051DC File Offset: 0x000033DC
		public override bool CanResetValue(object component)
		{
			return false;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000051E0 File Offset: 0x000033E0
		public override object GetValue(object component)
		{
			return JPropertyDescriptor.CastInstance(component)[this.Name];
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00005204 File Offset: 0x00003404
		public override void ResetValue(object component)
		{
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00005208 File Offset: 0x00003408
		public override void SetValue(object component, object value)
		{
			JToken value2 = (value is JToken) ? ((JToken)value) : new JValue(value);
			JPropertyDescriptor.CastInstance(component)[this.Name] = value2;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00005248 File Offset: 0x00003448
		public override bool ShouldSerializeValue(object component)
		{
			return false;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x0000524C File Offset: 0x0000344C
		public override Type ComponentType
		{
			get
			{
				return typeof(JObject);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00005258 File Offset: 0x00003458
		public override bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x0000525C File Offset: 0x0000345C
		public override Type PropertyType
		{
			get
			{
				return this._propertyType;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00005264 File Offset: 0x00003464
		protected override int NameHashCode
		{
			get
			{
				return base.NameHashCode;
			}
		}

		// Token: 0x0400003D RID: 61
		private readonly Type _propertyType;
	}
}
