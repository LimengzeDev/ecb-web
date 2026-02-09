using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	// Token: 0x02000663 RID: 1635
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeReference : CodeObject
	{
		// Token: 0x06003B35 RID: 15157 RVA: 0x000F4630 File Offset: 0x000F2830
		public CodeTypeReference()
		{
			this.baseType = string.Empty;
			this.arrayRank = 0;
			this.arrayElementType = null;
		}

		// Token: 0x06003B36 RID: 15158 RVA: 0x000F4654 File Offset: 0x000F2854
		public CodeTypeReference(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (type.IsArray)
			{
				this.arrayRank = type.GetArrayRank();
				this.arrayElementType = new CodeTypeReference(type.GetElementType());
				this.baseType = null;
			}
			else
			{
				this.InitializeFromType(type);
				this.arrayRank = 0;
				this.arrayElementType = null;
			}
			this.isInterface = type.IsInterface;
		}

		// Token: 0x06003B37 RID: 15159 RVA: 0x000F46CA File Offset: 0x000F28CA
		public CodeTypeReference(Type type, CodeTypeReferenceOptions codeTypeReferenceOption) : this(type)
		{
			this.referenceOptions = codeTypeReferenceOption;
		}

		// Token: 0x06003B38 RID: 15160 RVA: 0x000F46DA File Offset: 0x000F28DA
		public CodeTypeReference(string typeName, CodeTypeReferenceOptions codeTypeReferenceOption)
		{
			this.Initialize(typeName, codeTypeReferenceOption);
		}

		// Token: 0x06003B39 RID: 15161 RVA: 0x000F46EA File Offset: 0x000F28EA
		public CodeTypeReference(string typeName)
		{
			this.Initialize(typeName);
		}

		// Token: 0x06003B3A RID: 15162 RVA: 0x000F46FC File Offset: 0x000F28FC
		private void InitializeFromType(Type type)
		{
			this.baseType = type.Name;
			if (!type.IsGenericParameter)
			{
				Type type2 = type;
				while (type2.IsNested)
				{
					type2 = type2.DeclaringType;
					this.baseType = type2.Name + "+" + this.baseType;
				}
				if (!string.IsNullOrEmpty(type.Namespace))
				{
					this.baseType = type.Namespace + "." + this.baseType;
				}
			}
			if (type.IsGenericType && !type.ContainsGenericParameters)
			{
				Type[] genericArguments = type.GetGenericArguments();
				for (int i = 0; i < genericArguments.Length; i++)
				{
					this.TypeArguments.Add(new CodeTypeReference(genericArguments[i]));
				}
				return;
			}
			if (!type.IsGenericTypeDefinition)
			{
				this.needsFixup = true;
			}
		}

		// Token: 0x06003B3B RID: 15163 RVA: 0x000F47BE File Offset: 0x000F29BE
		private void Initialize(string typeName)
		{
			this.Initialize(typeName, this.referenceOptions);
		}

		// Token: 0x06003B3C RID: 15164 RVA: 0x000F47D0 File Offset: 0x000F29D0
		private void Initialize(string typeName, CodeTypeReferenceOptions options)
		{
			this.Options = options;
			if (typeName == null || typeName.Length == 0)
			{
				typeName = typeof(void).FullName;
				this.baseType = typeName;
				this.arrayRank = 0;
				this.arrayElementType = null;
				return;
			}
			typeName = this.RipOffAssemblyInformationFromTypeName(typeName);
			int num = typeName.Length - 1;
			int i = num;
			this.needsFixup = true;
			Queue queue = new Queue();
			while (i >= 0)
			{
				int num2 = 1;
				if (typeName[i--] != ']')
				{
					break;
				}
				while (i >= 0 && typeName[i] == ',')
				{
					num2++;
					i--;
				}
				if (i < 0 || typeName[i] != '[')
				{
					break;
				}
				queue.Enqueue(num2);
				i--;
				num = i;
			}
			i = num;
			ArrayList arrayList = new ArrayList();
			Stack stack = new Stack();
			if (i > 0 && typeName[i--] == ']')
			{
				this.needsFixup = false;
				int num3 = 1;
				int num4 = num;
				while (i >= 0)
				{
					if (typeName[i] == '[')
					{
						if (--num3 == 0)
						{
							break;
						}
					}
					else if (typeName[i] == ']')
					{
						num3++;
					}
					else if (typeName[i] == ',' && num3 == 1)
					{
						if (i + 1 < num4)
						{
							stack.Push(typeName.Substring(i + 1, num4 - i - 1));
						}
						num4 = i;
					}
					i--;
				}
				if (i > 0 && num - i - 1 > 0)
				{
					if (i + 1 < num4)
					{
						stack.Push(typeName.Substring(i + 1, num4 - i - 1));
					}
					while (stack.Count > 0)
					{
						string typeName2 = this.RipOffAssemblyInformationFromTypeName((string)stack.Pop());
						arrayList.Add(new CodeTypeReference(typeName2));
					}
					num = i - 1;
				}
			}
			if (num < 0)
			{
				this.baseType = typeName;
				return;
			}
			if (queue.Count > 0)
			{
				CodeTypeReference codeTypeReference = new CodeTypeReference(typeName.Substring(0, num + 1), this.Options);
				for (int j = 0; j < arrayList.Count; j++)
				{
					codeTypeReference.TypeArguments.Add((CodeTypeReference)arrayList[j]);
				}
				while (queue.Count > 1)
				{
					codeTypeReference = new CodeTypeReference(codeTypeReference, (int)queue.Dequeue());
				}
				this.baseType = null;
				this.arrayRank = (int)queue.Dequeue();
				this.arrayElementType = codeTypeReference;
			}
			else if (arrayList.Count > 0)
			{
				for (int k = 0; k < arrayList.Count; k++)
				{
					this.TypeArguments.Add((CodeTypeReference)arrayList[k]);
				}
				this.baseType = typeName.Substring(0, num + 1);
			}
			else
			{
				this.baseType = typeName;
			}
			if (this.baseType != null && this.baseType.IndexOf('`') != -1)
			{
				this.needsFixup = false;
			}
		}

		// Token: 0x06003B3D RID: 15165 RVA: 0x000F4A8D File Offset: 0x000F2C8D
		public CodeTypeReference(string typeName, params CodeTypeReference[] typeArguments) : this(typeName)
		{
			if (typeArguments != null && typeArguments.Length != 0)
			{
				this.TypeArguments.AddRange(typeArguments);
			}
		}

		// Token: 0x06003B3E RID: 15166 RVA: 0x000F4AA9 File Offset: 0x000F2CA9
		public CodeTypeReference(CodeTypeParameter typeParameter) : this((typeParameter == null) ? null : typeParameter.Name)
		{
			this.referenceOptions = CodeTypeReferenceOptions.GenericTypeParameter;
		}

		// Token: 0x06003B3F RID: 15167 RVA: 0x000F4AC4 File Offset: 0x000F2CC4
		public CodeTypeReference(string baseType, int rank)
		{
			this.baseType = null;
			this.arrayRank = rank;
			this.arrayElementType = new CodeTypeReference(baseType);
		}

		// Token: 0x06003B40 RID: 15168 RVA: 0x000F4AE6 File Offset: 0x000F2CE6
		public CodeTypeReference(CodeTypeReference arrayType, int rank)
		{
			this.baseType = null;
			this.arrayRank = rank;
			this.arrayElementType = arrayType;
		}

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06003B41 RID: 15169 RVA: 0x000F4B03 File Offset: 0x000F2D03
		// (set) Token: 0x06003B42 RID: 15170 RVA: 0x000F4B0B File Offset: 0x000F2D0B
		public CodeTypeReference ArrayElementType
		{
			get
			{
				return this.arrayElementType;
			}
			set
			{
				this.arrayElementType = value;
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06003B43 RID: 15171 RVA: 0x000F4B14 File Offset: 0x000F2D14
		// (set) Token: 0x06003B44 RID: 15172 RVA: 0x000F4B1C File Offset: 0x000F2D1C
		public int ArrayRank
		{
			get
			{
				return this.arrayRank;
			}
			set
			{
				this.arrayRank = value;
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06003B45 RID: 15173 RVA: 0x000F4B25 File Offset: 0x000F2D25
		internal int NestedArrayDepth
		{
			get
			{
				if (this.arrayElementType == null)
				{
					return 0;
				}
				return 1 + this.arrayElementType.NestedArrayDepth;
			}
		}

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06003B46 RID: 15174 RVA: 0x000F4B40 File Offset: 0x000F2D40
		// (set) Token: 0x06003B47 RID: 15175 RVA: 0x000F4BBF File Offset: 0x000F2DBF
		public string BaseType
		{
			get
			{
				if (this.arrayRank > 0 && this.arrayElementType != null)
				{
					return this.arrayElementType.BaseType;
				}
				if (string.IsNullOrEmpty(this.baseType))
				{
					return string.Empty;
				}
				string text = this.baseType;
				if (this.needsFixup && this.TypeArguments.Count > 0)
				{
					text = text + "`" + this.TypeArguments.Count.ToString(CultureInfo.InvariantCulture);
				}
				return text;
			}
			set
			{
				this.baseType = value;
				this.Initialize(this.baseType);
			}
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06003B48 RID: 15176 RVA: 0x000F4BD4 File Offset: 0x000F2DD4
		// (set) Token: 0x06003B49 RID: 15177 RVA: 0x000F4BDC File Offset: 0x000F2DDC
		[ComVisible(false)]
		public CodeTypeReferenceOptions Options
		{
			get
			{
				return this.referenceOptions;
			}
			set
			{
				this.referenceOptions = value;
			}
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06003B4A RID: 15178 RVA: 0x000F4BE5 File Offset: 0x000F2DE5
		[ComVisible(false)]
		public CodeTypeReferenceCollection TypeArguments
		{
			get
			{
				if (this.arrayRank > 0 && this.arrayElementType != null)
				{
					return this.arrayElementType.TypeArguments;
				}
				if (this.typeArguments == null)
				{
					this.typeArguments = new CodeTypeReferenceCollection();
				}
				return this.typeArguments;
			}
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06003B4B RID: 15179 RVA: 0x000F4C1D File Offset: 0x000F2E1D
		internal bool IsInterface
		{
			get
			{
				return this.isInterface;
			}
		}

		// Token: 0x06003B4C RID: 15180 RVA: 0x000F4C28 File Offset: 0x000F2E28
		private string RipOffAssemblyInformationFromTypeName(string typeName)
		{
			int i = 0;
			int num = typeName.Length - 1;
			string result = typeName;
			while (i < typeName.Length)
			{
				if (!char.IsWhiteSpace(typeName[i]))
				{
					break;
				}
				i++;
			}
			while (num >= 0 && char.IsWhiteSpace(typeName[num]))
			{
				num--;
			}
			if (i < num)
			{
				if (typeName[i] == '[' && typeName[num] == ']')
				{
					i++;
					num--;
				}
				if (typeName[num] != ']')
				{
					int num2 = 0;
					for (int j = num; j >= i; j--)
					{
						if (typeName[j] == ',')
						{
							num2++;
							if (num2 == 4)
							{
								result = typeName.Substring(i, j - i);
								break;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x04002C21 RID: 11297
		private string baseType;

		// Token: 0x04002C22 RID: 11298
		[OptionalField]
		private bool isInterface;

		// Token: 0x04002C23 RID: 11299
		private int arrayRank;

		// Token: 0x04002C24 RID: 11300
		private CodeTypeReference arrayElementType;

		// Token: 0x04002C25 RID: 11301
		[OptionalField]
		private CodeTypeReferenceCollection typeArguments;

		// Token: 0x04002C26 RID: 11302
		[OptionalField]
		private CodeTypeReferenceOptions referenceOptions;

		// Token: 0x04002C27 RID: 11303
		[OptionalField]
		private bool needsFixup;
	}
}
