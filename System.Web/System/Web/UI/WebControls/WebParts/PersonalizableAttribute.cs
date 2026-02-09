using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000553 RID: 1363
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class PersonalizableAttribute : Attribute
	{
		// Token: 0x0600454C RID: 17740 RVA: 0x000E4A3D File Offset: 0x000E2C3D
		public PersonalizableAttribute() : this(true, PersonalizationScope.User, false)
		{
		}

		// Token: 0x0600454D RID: 17741 RVA: 0x000E4A48 File Offset: 0x000E2C48
		public PersonalizableAttribute(bool isPersonalizable) : this(isPersonalizable, PersonalizationScope.User, false)
		{
		}

		// Token: 0x0600454E RID: 17742 RVA: 0x000E4A53 File Offset: 0x000E2C53
		public PersonalizableAttribute(PersonalizationScope scope) : this(true, scope, false)
		{
		}

		// Token: 0x0600454F RID: 17743 RVA: 0x000E4A5E File Offset: 0x000E2C5E
		public PersonalizableAttribute(PersonalizationScope scope, bool isSensitive) : this(true, scope, isSensitive)
		{
		}

		// Token: 0x06004550 RID: 17744 RVA: 0x000E4A69 File Offset: 0x000E2C69
		private PersonalizableAttribute(bool isPersonalizable, PersonalizationScope scope, bool isSensitive)
		{
			this._isPersonalizable = isPersonalizable;
			this._isSensitive = isSensitive;
			if (this._isPersonalizable)
			{
				this._scope = scope;
			}
		}

		// Token: 0x17001472 RID: 5234
		// (get) Token: 0x06004551 RID: 17745 RVA: 0x000E4A8E File Offset: 0x000E2C8E
		public bool IsPersonalizable
		{
			get
			{
				return this._isPersonalizable;
			}
		}

		// Token: 0x17001473 RID: 5235
		// (get) Token: 0x06004552 RID: 17746 RVA: 0x000E4A96 File Offset: 0x000E2C96
		public bool IsSensitive
		{
			get
			{
				return this._isSensitive;
			}
		}

		// Token: 0x17001474 RID: 5236
		// (get) Token: 0x06004553 RID: 17747 RVA: 0x000E4A9E File Offset: 0x000E2C9E
		public PersonalizationScope Scope
		{
			get
			{
				return this._scope;
			}
		}

		// Token: 0x06004554 RID: 17748 RVA: 0x000E4AA8 File Offset: 0x000E2CA8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			PersonalizableAttribute personalizableAttribute = obj as PersonalizableAttribute;
			return personalizableAttribute != null && (personalizableAttribute.IsPersonalizable == this.IsPersonalizable && personalizableAttribute.Scope == this.Scope) && personalizableAttribute.IsSensitive == this.IsSensitive;
		}

		// Token: 0x06004555 RID: 17749 RVA: 0x000E4AF3 File Offset: 0x000E2CF3
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this._isPersonalizable.GetHashCode(), this._scope.GetHashCode(), this._isSensitive.GetHashCode());
		}

		// Token: 0x06004556 RID: 17750 RVA: 0x000E4B24 File Offset: 0x000E2D24
		public static ICollection GetPersonalizableProperties(Type type)
		{
			PersonalizableTypeEntry personalizableTypeEntry = (PersonalizableTypeEntry)PersonalizableAttribute.PersonalizableTypeTable[type];
			if (personalizableTypeEntry == null)
			{
				personalizableTypeEntry = new PersonalizableTypeEntry(type);
				PersonalizableAttribute.PersonalizableTypeTable[type] = personalizableTypeEntry;
			}
			return personalizableTypeEntry.PropertyInfos;
		}

		// Token: 0x06004557 RID: 17751 RVA: 0x000E4B60 File Offset: 0x000E2D60
		internal static IDictionary GetPersonalizablePropertyEntries(Type type)
		{
			PersonalizableTypeEntry personalizableTypeEntry = (PersonalizableTypeEntry)PersonalizableAttribute.PersonalizableTypeTable[type];
			if (personalizableTypeEntry == null)
			{
				personalizableTypeEntry = new PersonalizableTypeEntry(type);
				PersonalizableAttribute.PersonalizableTypeTable[type] = personalizableTypeEntry;
			}
			return personalizableTypeEntry.PropertyEntries;
		}

		// Token: 0x06004558 RID: 17752 RVA: 0x000E4B9C File Offset: 0x000E2D9C
		internal static IDictionary GetPersonalizablePropertyValues(Control control, PersonalizationScope scope, bool excludeSensitive)
		{
			IDictionary dictionary = null;
			IDictionary personalizablePropertyEntries = PersonalizableAttribute.GetPersonalizablePropertyEntries(control.GetType());
			if (personalizablePropertyEntries.Count != 0)
			{
				foreach (object obj in personalizablePropertyEntries)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text = (string)dictionaryEntry.Key;
					PersonalizablePropertyEntry personalizablePropertyEntry = (PersonalizablePropertyEntry)dictionaryEntry.Value;
					if ((!excludeSensitive || !personalizablePropertyEntry.IsSensitive) && (scope != PersonalizationScope.User || personalizablePropertyEntry.Scope != PersonalizationScope.Shared))
					{
						if (dictionary == null)
						{
							dictionary = new HybridDictionary(personalizablePropertyEntries.Count, false);
						}
						object property = FastPropertyAccessor.GetProperty(control, text, control.DesignMode);
						dictionary[text] = new Pair(personalizablePropertyEntry.PropertyInfo, property);
					}
				}
			}
			if (dictionary == null)
			{
				dictionary = new HybridDictionary(false);
			}
			return dictionary;
		}

		// Token: 0x06004559 RID: 17753 RVA: 0x000E4C7C File Offset: 0x000E2E7C
		public override bool IsDefaultAttribute()
		{
			return this.Equals(PersonalizableAttribute.Default);
		}

		// Token: 0x0600455A RID: 17754 RVA: 0x000E4C8C File Offset: 0x000E2E8C
		public override bool Match(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			PersonalizableAttribute personalizableAttribute = obj as PersonalizableAttribute;
			return personalizableAttribute != null && personalizableAttribute.IsPersonalizable == this.IsPersonalizable;
		}

		// Token: 0x04002658 RID: 9816
		internal static readonly Type PersonalizableAttributeType = typeof(PersonalizableAttribute);

		// Token: 0x04002659 RID: 9817
		private static readonly IDictionary PersonalizableTypeTable = Hashtable.Synchronized(new Hashtable());

		// Token: 0x0400265A RID: 9818
		public static readonly PersonalizableAttribute NotPersonalizable = new PersonalizableAttribute(false);

		// Token: 0x0400265B RID: 9819
		public static readonly PersonalizableAttribute Personalizable = new PersonalizableAttribute(true);

		// Token: 0x0400265C RID: 9820
		public static readonly PersonalizableAttribute UserPersonalizable = new PersonalizableAttribute(PersonalizationScope.User);

		// Token: 0x0400265D RID: 9821
		public static readonly PersonalizableAttribute SharedPersonalizable = new PersonalizableAttribute(PersonalizationScope.Shared);

		// Token: 0x0400265E RID: 9822
		public static readonly PersonalizableAttribute Default = PersonalizableAttribute.NotPersonalizable;

		// Token: 0x0400265F RID: 9823
		private bool _isPersonalizable;

		// Token: 0x04002660 RID: 9824
		private bool _isSensitive;

		// Token: 0x04002661 RID: 9825
		private PersonalizationScope _scope;
	}
}
