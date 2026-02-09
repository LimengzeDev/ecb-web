using System;
using System.Reflection;

namespace System.ComponentModel
{
	// Token: 0x020005BF RID: 1471
	[AttributeUsage(AttributeTargets.All)]
	public class PropertyTabAttribute : Attribute
	{
		// Token: 0x0600371A RID: 14106 RVA: 0x000EF0C7 File Offset: 0x000ED2C7
		public PropertyTabAttribute()
		{
			this.tabScopes = new PropertyTabScope[0];
			this.tabClassNames = new string[0];
		}

		// Token: 0x0600371B RID: 14107 RVA: 0x000EF0E7 File Offset: 0x000ED2E7
		public PropertyTabAttribute(Type tabClass) : this(tabClass, PropertyTabScope.Component)
		{
		}

		// Token: 0x0600371C RID: 14108 RVA: 0x000EF0F1 File Offset: 0x000ED2F1
		public PropertyTabAttribute(string tabClassName) : this(tabClassName, PropertyTabScope.Component)
		{
		}

		// Token: 0x0600371D RID: 14109 RVA: 0x000EF0FC File Offset: 0x000ED2FC
		public PropertyTabAttribute(Type tabClass, PropertyTabScope tabScope)
		{
			this.tabClasses = new Type[]
			{
				tabClass
			};
			if (tabScope < PropertyTabScope.Document)
			{
				throw new ArgumentException(SR.GetString("PropertyTabAttributeBadPropertyTabScope"), "tabScope");
			}
			this.tabScopes = new PropertyTabScope[]
			{
				tabScope
			};
		}

		// Token: 0x0600371E RID: 14110 RVA: 0x000EF148 File Offset: 0x000ED348
		public PropertyTabAttribute(string tabClassName, PropertyTabScope tabScope)
		{
			this.tabClassNames = new string[]
			{
				tabClassName
			};
			if (tabScope < PropertyTabScope.Document)
			{
				throw new ArgumentException(SR.GetString("PropertyTabAttributeBadPropertyTabScope"), "tabScope");
			}
			this.tabScopes = new PropertyTabScope[]
			{
				tabScope
			};
		}

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x0600371F RID: 14111 RVA: 0x000EF194 File Offset: 0x000ED394
		public Type[] TabClasses
		{
			get
			{
				if (this.tabClasses == null && this.tabClassNames != null)
				{
					this.tabClasses = new Type[this.tabClassNames.Length];
					for (int i = 0; i < this.tabClassNames.Length; i++)
					{
						int num = this.tabClassNames[i].IndexOf(',');
						string text = null;
						string text2;
						if (num != -1)
						{
							text2 = this.tabClassNames[i].Substring(0, num).Trim();
							text = this.tabClassNames[i].Substring(num + 1).Trim();
						}
						else
						{
							text2 = this.tabClassNames[i];
						}
						this.tabClasses[i] = Type.GetType(text2, false);
						if (this.tabClasses[i] == null)
						{
							if (text == null)
							{
								throw new TypeLoadException(SR.GetString("PropertyTabAttributeTypeLoadException", new object[]
								{
									text2
								}));
							}
							Assembly assembly = Assembly.Load(text);
							if (assembly != null)
							{
								this.tabClasses[i] = assembly.GetType(text2, true);
							}
						}
					}
				}
				return this.tabClasses;
			}
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06003720 RID: 14112 RVA: 0x000EF298 File Offset: 0x000ED498
		protected string[] TabClassNames
		{
			get
			{
				if (this.tabClassNames != null)
				{
					return (string[])this.tabClassNames.Clone();
				}
				return null;
			}
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06003721 RID: 14113 RVA: 0x000EF2B4 File Offset: 0x000ED4B4
		public PropertyTabScope[] TabScopes
		{
			get
			{
				return this.tabScopes;
			}
		}

		// Token: 0x06003722 RID: 14114 RVA: 0x000EF2BC File Offset: 0x000ED4BC
		public override bool Equals(object other)
		{
			return other is PropertyTabAttribute && this.Equals((PropertyTabAttribute)other);
		}

		// Token: 0x06003723 RID: 14115 RVA: 0x000EF2D4 File Offset: 0x000ED4D4
		public bool Equals(PropertyTabAttribute other)
		{
			if (other == this)
			{
				return true;
			}
			if (other.TabClasses.Length != this.TabClasses.Length || other.TabScopes.Length != this.TabScopes.Length)
			{
				return false;
			}
			for (int i = 0; i < this.TabClasses.Length; i++)
			{
				if (this.TabClasses[i] != other.TabClasses[i] || this.TabScopes[i] != other.TabScopes[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003724 RID: 14116 RVA: 0x000EF34C File Offset: 0x000ED54C
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06003725 RID: 14117 RVA: 0x000EF354 File Offset: 0x000ED554
		protected void InitializeArrays(string[] tabClassNames, PropertyTabScope[] tabScopes)
		{
			this.InitializeArrays(tabClassNames, null, tabScopes);
		}

		// Token: 0x06003726 RID: 14118 RVA: 0x000EF35F File Offset: 0x000ED55F
		protected void InitializeArrays(Type[] tabClasses, PropertyTabScope[] tabScopes)
		{
			this.InitializeArrays(null, tabClasses, tabScopes);
		}

		// Token: 0x06003727 RID: 14119 RVA: 0x000EF36C File Offset: 0x000ED56C
		private void InitializeArrays(string[] tabClassNames, Type[] tabClasses, PropertyTabScope[] tabScopes)
		{
			if (tabClasses != null)
			{
				if (tabScopes != null && tabClasses.Length != tabScopes.Length)
				{
					throw new ArgumentException(SR.GetString("PropertyTabAttributeArrayLengthMismatch"));
				}
				this.tabClasses = (Type[])tabClasses.Clone();
			}
			else if (tabClassNames != null)
			{
				if (tabScopes != null && tabClasses.Length != tabScopes.Length)
				{
					throw new ArgumentException(SR.GetString("PropertyTabAttributeArrayLengthMismatch"));
				}
				this.tabClassNames = (string[])tabClassNames.Clone();
				this.tabClasses = null;
			}
			else if (this.tabClasses == null && this.tabClassNames == null)
			{
				throw new ArgumentException(SR.GetString("PropertyTabAttributeParamsBothNull"));
			}
			if (tabScopes != null)
			{
				for (int i = 0; i < tabScopes.Length; i++)
				{
					if (tabScopes[i] < PropertyTabScope.Document)
					{
						throw new ArgumentException(SR.GetString("PropertyTabAttributeBadPropertyTabScope"));
					}
				}
				this.tabScopes = (PropertyTabScope[])tabScopes.Clone();
				return;
			}
			this.tabScopes = new PropertyTabScope[tabClasses.Length];
			for (int j = 0; j < this.TabScopes.Length; j++)
			{
				this.tabScopes[j] = PropertyTabScope.Component;
			}
		}

		// Token: 0x04002AAF RID: 10927
		private PropertyTabScope[] tabScopes;

		// Token: 0x04002AB0 RID: 10928
		private Type[] tabClasses;

		// Token: 0x04002AB1 RID: 10929
		private string[] tabClassNames;
	}
}
