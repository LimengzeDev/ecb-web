using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x02000078 RID: 120
	internal sealed class DescriptorPool
	{
		// Token: 0x06000A29 RID: 2601 RVA: 0x000173E0 File Offset: 0x000155E0
		internal DescriptorPool(FileDescriptor[] dependencyFiles)
		{
			this.dependencies = new DescriptorPool[dependencyFiles.Length];
			for (int i = 0; i < dependencyFiles.Length; i++)
			{
				this.dependencies[i] = dependencyFiles[i].DescriptorPool;
			}
			foreach (FileDescriptor fileDescriptor in dependencyFiles)
			{
				this.AddPackage(fileDescriptor.Package, fileDescriptor);
			}
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00017464 File Offset: 0x00015664
		internal T FindSymbol<T>(string fullName) where T : class, IDescriptor
		{
			IDescriptor descriptor;
			this.descriptorsByName.TryGetValue(fullName, out descriptor);
			T t = descriptor as T;
			if (t != null)
			{
				return t;
			}
			foreach (DescriptorPool descriptorPool in this.dependencies)
			{
				descriptorPool.descriptorsByName.TryGetValue(fullName, out descriptor);
				t = (descriptor as T);
				if (t != null)
				{
					return t;
				}
			}
			return default(T);
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x000174EC File Offset: 0x000156EC
		internal void AddPackage(string fullName, FileDescriptor file)
		{
			int num = fullName.LastIndexOf('.');
			string text;
			if (num != -1)
			{
				this.AddPackage(fullName.Substring(0, num), file);
				text = fullName.Substring(num + 1);
			}
			else
			{
				text = fullName;
			}
			IDescriptor descriptor;
			if (this.descriptorsByName.TryGetValue(fullName, out descriptor) && !(descriptor is PackageDescriptor))
			{
				throw new DescriptorValidationException(file, string.Concat(new string[]
				{
					"\"",
					text,
					"\" is already defined (as something other than a package) in file \"",
					descriptor.File.Name,
					"\"."
				}));
			}
			this.descriptorsByName[fullName] = new PackageDescriptor(text, fullName, file);
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00017590 File Offset: 0x00015790
		internal void AddSymbol(IDescriptor descriptor)
		{
			DescriptorPool.ValidateSymbolName(descriptor);
			string fullName = descriptor.FullName;
			IDescriptor descriptor2;
			if (this.descriptorsByName.TryGetValue(fullName, out descriptor2))
			{
				int num = fullName.LastIndexOf('.');
				string description;
				if (descriptor.File == descriptor2.File)
				{
					if (num == -1)
					{
						description = "\"" + fullName + "\" is already defined.";
					}
					else
					{
						description = string.Concat(new string[]
						{
							"\"",
							fullName.Substring(num + 1),
							"\" is already defined in \"",
							fullName.Substring(0, num),
							"\"."
						});
					}
				}
				else
				{
					description = string.Concat(new string[]
					{
						"\"",
						fullName,
						"\" is already defined in file \"",
						descriptor2.File.Name,
						"\"."
					});
				}
				throw new DescriptorValidationException(descriptor, description);
			}
			this.descriptorsByName[fullName] = descriptor;
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00017688 File Offset: 0x00015888
		private static void ValidateSymbolName(IDescriptor descriptor)
		{
			if (descriptor.Name == "")
			{
				throw new DescriptorValidationException(descriptor, "Missing name.");
			}
			if (!DescriptorPool.ValidationRegex.IsMatch(descriptor.Name))
			{
				throw new DescriptorValidationException(descriptor, "\"" + descriptor.Name + "\" is not a valid identifier.");
			}
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x000176E4 File Offset: 0x000158E4
		internal FieldDescriptor FindFieldByNumber(MessageDescriptor messageDescriptor, int number)
		{
			FieldDescriptor result;
			this.fieldsByNumber.TryGetValue(new DescriptorPool.DescriptorIntPair(messageDescriptor, number), out result);
			return result;
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00017708 File Offset: 0x00015908
		internal EnumValueDescriptor FindEnumValueByNumber(EnumDescriptor enumDescriptor, int number)
		{
			EnumValueDescriptor result;
			this.enumValuesByNumber.TryGetValue(new DescriptorPool.DescriptorIntPair(enumDescriptor, number), out result);
			return result;
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0001772C File Offset: 0x0001592C
		internal void AddFieldByNumber(FieldDescriptor field)
		{
			DescriptorPool.DescriptorIntPair key = new DescriptorPool.DescriptorIntPair(field.ContainingType, field.FieldNumber);
			FieldDescriptor fieldDescriptor;
			if (this.fieldsByNumber.TryGetValue(key, out fieldDescriptor))
			{
				throw new DescriptorValidationException(field, string.Concat(new object[]
				{
					"Field number ",
					field.FieldNumber,
					"has already been used in \"",
					field.ContainingType.FullName,
					"\" by field \"",
					fieldDescriptor.Name,
					"\"."
				}));
			}
			this.fieldsByNumber[key] = field;
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x000177C4 File Offset: 0x000159C4
		internal void AddEnumValueByNumber(EnumValueDescriptor enumValue)
		{
			DescriptorPool.DescriptorIntPair key = new DescriptorPool.DescriptorIntPair(enumValue.EnumDescriptor, enumValue.Number);
			if (!this.enumValuesByNumber.ContainsKey(key))
			{
				this.enumValuesByNumber[key] = enumValue;
			}
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00017800 File Offset: 0x00015A00
		public IDescriptor LookupSymbol(string name, IDescriptor relativeTo)
		{
			IDescriptor descriptor;
			if (name.StartsWith("."))
			{
				descriptor = this.FindSymbol<IDescriptor>(name.Substring(1));
			}
			else
			{
				int num = name.IndexOf('.');
				string value = (num == -1) ? name : name.Substring(0, num);
				StringBuilder stringBuilder = new StringBuilder(relativeTo.FullName);
				for (;;)
				{
					int num2 = stringBuilder.ToString().LastIndexOf(".");
					if (num2 == -1)
					{
						break;
					}
					stringBuilder.Length = num2 + 1;
					stringBuilder.Append(value);
					descriptor = this.FindSymbol<IDescriptor>(stringBuilder.ToString());
					if (descriptor != null)
					{
						goto Block_4;
					}
					stringBuilder.Length = num2;
				}
				descriptor = this.FindSymbol<IDescriptor>(name);
				goto IL_B7;
				Block_4:
				if (num != -1)
				{
					int num2;
					stringBuilder.Length = num2 + 1;
					stringBuilder.Append(name);
					descriptor = this.FindSymbol<IDescriptor>(stringBuilder.ToString());
				}
			}
			IL_B7:
			if (descriptor == null)
			{
				throw new DescriptorValidationException(relativeTo, "\"" + name + "\" is not defined.");
			}
			return descriptor;
		}

		// Token: 0x04000229 RID: 553
		private readonly IDictionary<string, IDescriptor> descriptorsByName = new Dictionary<string, IDescriptor>();

		// Token: 0x0400022A RID: 554
		private readonly IDictionary<DescriptorPool.DescriptorIntPair, FieldDescriptor> fieldsByNumber = new Dictionary<DescriptorPool.DescriptorIntPair, FieldDescriptor>();

		// Token: 0x0400022B RID: 555
		private readonly IDictionary<DescriptorPool.DescriptorIntPair, EnumValueDescriptor> enumValuesByNumber = new Dictionary<DescriptorPool.DescriptorIntPair, EnumValueDescriptor>();

		// Token: 0x0400022C RID: 556
		private readonly DescriptorPool[] dependencies;

		// Token: 0x0400022D RID: 557
		private static readonly Regex ValidationRegex = new Regex("^[_A-Za-z][_A-Za-z0-9]*$", RegexOptions.Compiled);

		// Token: 0x02000079 RID: 121
		private struct DescriptorIntPair : IEquatable<DescriptorPool.DescriptorIntPair>
		{
			// Token: 0x06000A34 RID: 2612 RVA: 0x000178F1 File Offset: 0x00015AF1
			internal DescriptorIntPair(IDescriptor descriptor, int number)
			{
				this.number = number;
				this.descriptor = descriptor;
			}

			// Token: 0x06000A35 RID: 2613 RVA: 0x00017901 File Offset: 0x00015B01
			public bool Equals(DescriptorPool.DescriptorIntPair other)
			{
				return this.descriptor == other.descriptor && this.number == other.number;
			}

			// Token: 0x06000A36 RID: 2614 RVA: 0x00017923 File Offset: 0x00015B23
			public override bool Equals(object obj)
			{
				return obj is DescriptorPool.DescriptorIntPair && this.Equals((DescriptorPool.DescriptorIntPair)obj);
			}

			// Token: 0x06000A37 RID: 2615 RVA: 0x0001793B File Offset: 0x00015B3B
			public override int GetHashCode()
			{
				return this.descriptor.GetHashCode() * 65535 + this.number;
			}

			// Token: 0x0400022E RID: 558
			private readonly int number;

			// Token: 0x0400022F RID: 559
			private readonly IDescriptor descriptor;
		}
	}
}
