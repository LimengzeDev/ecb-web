using System;
using System.Globalization;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004A4 RID: 1188
	internal class Com2Enum
	{
		// Token: 0x0600505A RID: 20570 RVA: 0x0014CEC0 File Offset: 0x0014B0C0
		public Com2Enum(string[] names, object[] values, bool allowUnknownValues)
		{
			this.allowUnknownValues = allowUnknownValues;
			if (names == null || values == null || names.Length != values.Length)
			{
				throw new ArgumentException(SR.GetString("COM2NamesAndValuesNotEqual"));
			}
			this.PopulateArrays(names, values);
		}

		// Token: 0x170013DA RID: 5082
		// (get) Token: 0x0600505B RID: 20571 RVA: 0x0014CEF5 File Offset: 0x0014B0F5
		public bool IsStrictEnum
		{
			get
			{
				return !this.allowUnknownValues;
			}
		}

		// Token: 0x170013DB RID: 5083
		// (get) Token: 0x0600505C RID: 20572 RVA: 0x0014CF00 File Offset: 0x0014B100
		public virtual object[] Values
		{
			get
			{
				return (object[])this.values.Clone();
			}
		}

		// Token: 0x170013DC RID: 5084
		// (get) Token: 0x0600505D RID: 20573 RVA: 0x0014CF12 File Offset: 0x0014B112
		public virtual string[] Names
		{
			get
			{
				return (string[])this.names.Clone();
			}
		}

		// Token: 0x0600505E RID: 20574 RVA: 0x0014CF24 File Offset: 0x0014B124
		public virtual object FromString(string s)
		{
			int num = -1;
			for (int i = 0; i < this.stringValues.Length; i++)
			{
				if (string.Compare(this.names[i], s, true, CultureInfo.InvariantCulture) == 0 || string.Compare(this.stringValues[i], s, true, CultureInfo.InvariantCulture) == 0)
				{
					return this.values[i];
				}
				if (num == -1 && string.Compare(this.names[i], s, true, CultureInfo.InvariantCulture) == 0)
				{
					num = i;
				}
			}
			if (num != -1)
			{
				return this.values[num];
			}
			if (!this.allowUnknownValues)
			{
				return null;
			}
			return s;
		}

		// Token: 0x0600505F RID: 20575 RVA: 0x0014CFB0 File Offset: 0x0014B1B0
		protected virtual void PopulateArrays(string[] names, object[] values)
		{
			this.names = new string[names.Length];
			this.stringValues = new string[names.Length];
			this.values = new object[names.Length];
			for (int i = 0; i < names.Length; i++)
			{
				this.names[i] = names[i];
				this.values[i] = values[i];
				if (values[i] != null)
				{
					this.stringValues[i] = values[i].ToString();
				}
			}
		}

		// Token: 0x06005060 RID: 20576 RVA: 0x0014D020 File Offset: 0x0014B220
		public virtual string ToString(object v)
		{
			if (v != null)
			{
				if (this.values.Length != 0 && v.GetType() != this.values[0].GetType())
				{
					try
					{
						v = Convert.ChangeType(v, this.values[0].GetType(), CultureInfo.InvariantCulture);
					}
					catch
					{
					}
				}
				string text = v.ToString();
				for (int i = 0; i < this.values.Length; i++)
				{
					if (string.Compare(this.stringValues[i], text, true, CultureInfo.InvariantCulture) == 0)
					{
						return this.names[i];
					}
				}
				if (this.allowUnknownValues)
				{
					return text;
				}
			}
			return "";
		}

		// Token: 0x04003410 RID: 13328
		private string[] names;

		// Token: 0x04003411 RID: 13329
		private object[] values;

		// Token: 0x04003412 RID: 13330
		private string[] stringValues;

		// Token: 0x04003413 RID: 13331
		private bool allowUnknownValues;
	}
}
