using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace System.Net
{
	// Token: 0x02000229 RID: 553
	internal class TrackingValidationObjectDictionary : StringDictionary
	{
		// Token: 0x06001455 RID: 5205 RVA: 0x0006B787 File Offset: 0x00069987
		internal TrackingValidationObjectDictionary(IDictionary<string, TrackingValidationObjectDictionary.ValidateAndParseValue> validators)
		{
			this.IsChanged = false;
			this.validators = validators;
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x0006B7A0 File Offset: 0x000699A0
		private void PersistValue(string key, string value, bool addValue)
		{
			key = key.ToLowerInvariant();
			if (!string.IsNullOrEmpty(value))
			{
				if (this.validators != null && this.validators.ContainsKey(key))
				{
					object obj = this.validators[key](value);
					if (this.internalObjects == null)
					{
						this.internalObjects = new Dictionary<string, object>();
					}
					if (addValue)
					{
						this.internalObjects.Add(key, obj);
						base.Add(key, obj.ToString());
					}
					else
					{
						this.internalObjects[key] = obj;
						base[key] = obj.ToString();
					}
				}
				else if (addValue)
				{
					base.Add(key, value);
				}
				else
				{
					base[key] = value;
				}
				this.IsChanged = true;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06001457 RID: 5207 RVA: 0x0006B853 File Offset: 0x00069A53
		// (set) Token: 0x06001458 RID: 5208 RVA: 0x0006B85B File Offset: 0x00069A5B
		internal bool IsChanged { get; set; }

		// Token: 0x06001459 RID: 5209 RVA: 0x0006B864 File Offset: 0x00069A64
		internal object InternalGet(string key)
		{
			if (this.internalObjects != null && this.internalObjects.ContainsKey(key))
			{
				return this.internalObjects[key];
			}
			return base[key];
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x0006B890 File Offset: 0x00069A90
		internal void InternalSet(string key, object value)
		{
			if (this.internalObjects == null)
			{
				this.internalObjects = new Dictionary<string, object>();
			}
			this.internalObjects[key] = value;
			base[key] = value.ToString();
			this.IsChanged = true;
		}

		// Token: 0x1700043D RID: 1085
		public override string this[string key]
		{
			get
			{
				return base[key];
			}
			set
			{
				this.PersistValue(key, value, false);
			}
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x0006B8DA File Offset: 0x00069ADA
		public override void Add(string key, string value)
		{
			this.PersistValue(key, value, true);
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x0006B8E5 File Offset: 0x00069AE5
		public override void Clear()
		{
			if (this.internalObjects != null)
			{
				this.internalObjects.Clear();
			}
			base.Clear();
			this.IsChanged = true;
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x0006B907 File Offset: 0x00069B07
		public override void Remove(string key)
		{
			if (this.internalObjects != null && this.internalObjects.ContainsKey(key))
			{
				this.internalObjects.Remove(key);
			}
			base.Remove(key);
			this.IsChanged = true;
		}

		// Token: 0x04001612 RID: 5650
		private IDictionary<string, object> internalObjects;

		// Token: 0x04001613 RID: 5651
		private readonly IDictionary<string, TrackingValidationObjectDictionary.ValidateAndParseValue> validators;

		// Token: 0x02000768 RID: 1896
		// (Invoke) Token: 0x06004235 RID: 16949
		internal delegate object ValidateAndParseValue(object valueToValidate);
	}
}
