using System;
using System.Runtime.Serialization;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	internal class SerializableRegistryKey
	{
		// Token: 0x06000026 RID: 38 RVA: 0x00002BB0 File Offset: 0x00000DB0
		public SerializableRegistryKey(RegistryKey keyToSave)
		{
			this.CopyFromRegistry(keyToSave);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002BC0 File Offset: 0x00000DC0
		public void CopyFromRegistry(RegistryKey keyToSave)
		{
			if (keyToSave == null)
			{
				throw new ArgumentNullException("keyToSave");
			}
			this.ValueNames = keyToSave.GetValueNames();
			if (this.ValueNames == null)
			{
				this.ValueNames = new string[0];
			}
			this.Values = new object[this.ValueNames.Length];
			this.ValueKinds = new RegistryValueKind[this.ValueNames.Length];
			for (int i = 0; i < this.ValueNames.Length; i++)
			{
				this.Values[i] = keyToSave.GetValue(this.ValueNames[i], null, RegistryValueOptions.DoNotExpandEnvironmentNames);
				this.ValueKinds[i] = keyToSave.GetValueKind(this.ValueNames[i]);
			}
			this.KeyNames = keyToSave.GetSubKeyNames();
			if (this.KeyNames == null)
			{
				this.KeyNames = new string[0];
			}
			this.Keys = new SerializableRegistryKey[this.KeyNames.Length];
			for (int j = 0; j < this.KeyNames.Length; j++)
			{
				this.Keys[j] = new SerializableRegistryKey(keyToSave.OpenSubKey(this.KeyNames[j]));
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002CC4 File Offset: 0x00000EC4
		public void CopyToRegistry(RegistryKey baseKey)
		{
			if (baseKey == null)
			{
				throw new ArgumentNullException("baseKey");
			}
			if (this.Values != null)
			{
				for (int i = 0; i < this.Values.Length; i++)
				{
					if (this.ValueKinds != null)
					{
						baseKey.SetValue(this.ValueNames[i], this.Values[i], this.ValueKinds[i]);
					}
					else
					{
						baseKey.SetValue(this.ValueNames[i], this.Values[i]);
					}
				}
			}
			if (this.Keys != null)
			{
				for (int j = 0; j < this.Keys.Length; j++)
				{
					RegistryKey baseKey2 = baseKey.CreateSubKey(this.KeyNames[j]);
					this.Keys[j].CopyToRegistry(baseKey2);
				}
			}
		}

		// Token: 0x040000AB RID: 171
		public string[] ValueNames;

		// Token: 0x040000AC RID: 172
		public object[] Values;

		// Token: 0x040000AD RID: 173
		[OptionalField(VersionAdded = 2)]
		public RegistryValueKind[] ValueKinds;

		// Token: 0x040000AE RID: 174
		public string[] KeyNames;

		// Token: 0x040000AF RID: 175
		public SerializableRegistryKey[] Keys;
	}
}
